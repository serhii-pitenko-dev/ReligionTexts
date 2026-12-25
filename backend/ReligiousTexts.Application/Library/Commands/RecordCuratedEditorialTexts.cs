using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Library.Curation;
using ReligiousTexts.Application.Sources.Citations;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Application.Library.Commands;

/// <summary>
/// Records the curated editorial texts of traditions (M07-F). The file's shape and every value that needs no database
/// (language, revision, body, basis, state, review evidence) are checked through the domain first. Then, under the
/// editorial lock, every tradition and every cited bibliographic reference must exist, each text is built and compared
/// with the recorded one of the same key, and everything is written in one transaction:
/// <list type="bullet">
/// <item>a new key is recorded, as a draft or, with complete review evidence, as a reviewed text;</item>
/// <item>a recorded text with exactly the same values (ordinal comparison, no normalization; citations in the same order)
/// is left unchanged, with no row or timestamp touched;</item>
/// <item>a recorded <b>draft</b> listed as <c>Reviewed</c> with exactly the same wording, sources and references becomes
/// reviewed: only its state and review evidence are written;</item>
/// <item>any other difference is a conflict, and then nothing at all is written: a changed wording, language, revision,
/// basis, AI flag, citation or curation reference; a reviewed text listed as a draft; other review evidence for a reviewed
/// text. A reviewed text is never changed or returned to draft; a new wording is a new key with a higher revision.</item>
/// </list>
/// A new key whose revision is not higher than every recorded text of its tradition and language also refuses the whole
/// file. Recorded texts the file no longer lists are reported and kept. A missing tradition or reference refuses the whole file
/// before anything is written. A second run while one holds the lock is refused without waiting. Repeating the command
/// with the same file changes nothing.
/// </summary>
public sealed record RecordCuratedEditorialTexts : ICommand<EditorialCurationResult>;

/// <param name="Outcome"><c>Recorded</c> when this run wrote anything, <c>Unchanged</c> otherwise. Failures throw.</param>
/// <param name="Recorded">The keys of the texts this run recorded (drafts or reviewed).</param>
/// <param name="Reviewed">The keys of the recorded drafts this run marked as reviewed.</param>
/// <param name="Unchanged">The keys of the curated texts that were already recorded identically.</param>
/// <param name="NotInCuratedFile">The keys of recorded texts the file does not list. They are reported and left unchanged.</param>
public sealed record EditorialCurationResult(
    string Outcome,
    IReadOnlyList<string> Recorded,
    IReadOnlyList<string> Reviewed,
    IReadOnlyList<string> Unchanged,
    IReadOnlyList<string> NotInCuratedFile);

internal sealed class RecordCuratedEditorialTextsHandler(
    IAppDbContext db, ICuratedEditorialTextsSource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCuratedEditorialTexts, EditorialCurationResult>
{
    public const string LockName = "editorial";

    public async Task<EditorialCurationResult> Handle(RecordCuratedEditorialTexts request, CancellationToken cancellationToken)
    {
        var curated = source.Load().Texts;
        CheckFile(curated);

        // Every value that needs no database is checked through the domain before anything is read from it.
        var parsed = curated.Select(Parse).ToList();

        await using var held = await exclusiveLock.TryAcquireAsync(LockName, cancellationToken)
            ?? throw new DomainRuleException("Another editorial curation is running. Nothing was changed.");

        var traditionKeys = curated.Select(t => t.Tradition).Distinct(StringComparer.Ordinal).ToList();
        var traditions = await db.Traditions.AsNoTracking().Where(t => traditionKeys.Contains(t.Key))
            .ToDictionaryAsync(t => t.Key, StringComparer.Ordinal, cancellationToken);
        var missing = traditionKeys.Where(k => !traditions.ContainsKey(k)).ToList();
        if (missing.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated editorial texts name tradition(s) {string.Join(", ", missing.Select(k => $"'{k}'"))} that are not recorded. " +
                "Nothing was changed.");
        }

        // All citations of the file are resolved at once: one missing reference refuses the whole file.
        var resolved = await CitationValues.ResolveAsync(db, curated.SelectMany(t => t.Citations).ToList(), cancellationToken);

        var now = clock.GetUtcNow();
        var candidates = new List<EditorialText>();
        var offset = 0;
        for (var index = 0; index < curated.Count; index++)
        {
            var entry = curated[index];
            var citations = resolved.Skip(offset).Take(entry.Citations.Count).ToList();
            offset += entry.Citations.Count;
            var values = parsed[index];
            candidates.Add(InContext(entry.Key, () => EditorialText.Create(
                entry.Key, traditions[entry.Tradition], values.Language, entry.Revision, entry.Body, entry.Basis, entry.AiAssisted,
                citations, entry.CurationReference, values.Review, now)));
        }

        var stored = await db.EditorialTexts.ToDictionaryAsync(t => t.Key, StringComparer.Ordinal, cancellationToken);
        var traditionKeysById = traditions.Values.ToDictionary(t => t.Id, t => t.Key);
        CheckRevisions(candidates, stored.Values, traditionKeysById);
        CheckNewRevisionsAreHigher(candidates, stored, traditionKeysById);

        var recorded = new List<string>();
        var reviewed = new List<string>();
        var unchanged = new List<string>();
        var conflicts = new List<string>();
        foreach (var candidate in candidates)
        {
            if (!stored.TryGetValue(candidate.Key, out var existing))
            {
                db.EditorialTexts.Add(candidate);
                recorded.Add(candidate.Key);
            }
            else if (!existing.SameContentAs(candidate))
            {
                conflicts.Add($"'{candidate.Key}' (its wording, language, revision, basis, AI flag, citations or curation reference differ)");
            }
            else if (existing.State == candidate.State)
            {
                if (candidate.State == EditorialTextState.Reviewed && existing.Review != candidate.Review)
                {
                    conflicts.Add($"'{candidate.Key}' (its review evidence differs; a reviewed text is never changed)");
                }
                else
                {
                    unchanged.Add(candidate.Key);
                }
            }
            else if (existing.State == EditorialTextState.Draft)
            {
                // The controlled transition: the same draft, now with complete review evidence.
                existing.MarkReviewed(candidate.Review!, now);
                reviewed.Add(candidate.Key);
            }
            else
            {
                conflicts.Add($"'{candidate.Key}' (it is recorded as reviewed and listed as a draft; a reviewed text never returns to draft)");
            }
        }

        if (conflicts.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated editorial texts conflict with the recorded ones: {string.Join(", ", conflicts)}. " +
                "Recorded texts are never rewritten (a new wording is a new revision), so nothing was changed.");
        }

        await db.SaveChangesAsync(cancellationToken);

        var curatedKeys = candidates.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        return new EditorialCurationResult(
            recorded.Count + reviewed.Count > 0 ? "Recorded" : "Unchanged",
            recorded,
            reviewed,
            unchanged,
            stored.Keys.Where(k => !curatedKeys.Contains(k)).Order(StringComparer.Ordinal).ToList());
    }

    /// <summary>The file's own shape: no null entries or citations, and every key at most once.</summary>
    private static void CheckFile(IReadOnlyList<CuratedEditorialText> curated)
    {
        var problems = new List<string>();
        for (var index = 0; index < curated.Count; index++)
        {
            var text = curated[index];
            if (text is null)
            {
                problems.Add($"text {index + 1} is null");
            }
            else if (text.Citations.Any(c => c is null))
            {
                problems.Add($"text {index + 1} has a null citation");
            }
        }

        var duplicates = curated.Where(t => t is not null).GroupBy(t => t.Key, StringComparer.Ordinal)
            .Where(g => g.Count() > 1).Select(g => $"'{g.Key}'").ToList();
        if (duplicates.Count > 0)
        {
            problems.Add($"key(s) {string.Join(", ", duplicates)} are listed more than once");
        }

        if (problems.Count > 0)
        {
            throw new DomainInvariantException(
                $"The curated editorial texts are inconsistent: {string.Join("; ", problems)}. Nothing was changed.");
        }
    }

    /// <summary>
    /// One text per tradition, language and revision, among the file's texts and the recorded ones of other keys
    /// (the database's unique index repeats this rule).
    /// </summary>
    private static void CheckRevisions(
        IReadOnlyList<EditorialText> candidates, IEnumerable<EditorialText> stored, IReadOnlyDictionary<Guid, string> traditionKeys)
    {
        var candidateKeys = candidates.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        var clashes = candidates
            .Concat(stored.Where(s => !candidateKeys.Contains(s.Key)))
            .GroupBy(t => (t.TraditionId, Language: t.Language.Value, t.Revision))
            .Where(g => g.Count() > 1)
            .Select(g => $"revision {g.Key.Revision} in '{g.Key.Language}' of '{(traditionKeys.TryGetValue(g.Key.TraditionId, out var key) ? key : g.Key.TraditionId.ToString())}' " +
                         $"({string.Join(", ", g.Select(t => $"'{t.Key}'").Order(StringComparer.Ordinal))})")
            .ToList();
        if (clashes.Count > 0)
        {
            throw new DomainInvariantException(
                $"The curated editorial texts give more than one text for the same tradition, language and revision: " +
                $"{string.Join("; ", clashes)}. Nothing was changed.");
        }
    }

    /// <summary>
    /// A new key (a new wording) gets a revision higher than every recorded text of the same tradition and language, so
    /// that the highest revision, which the read query serves, is always the latest wording (run 20261114-004). Gaps are
    /// allowed; new texts of one file need only be higher than the recorded ones (their uniqueness is checked above).
    /// </summary>
    private static void CheckNewRevisionsAreHigher(
        IReadOnlyList<EditorialText> candidates, IReadOnlyDictionary<string, EditorialText> stored,
        IReadOnlyDictionary<Guid, string> traditionKeys)
    {
        var highest = stored.Values
            .GroupBy(t => (t.TraditionId, Language: t.Language.Value))
            .ToDictionary(g => g.Key, g => g.Max(t => t.Revision));
        var lower = candidates
            .Where(c => !stored.ContainsKey(c.Key))
            .Where(c => highest.TryGetValue((c.TraditionId, c.Language.Value), out var max) && c.Revision <= max)
            .Select(c => $"'{c.Key}' (revision {c.Revision} in '{c.Language.Value}' of " +
                         $"'{(traditionKeys.TryGetValue(c.TraditionId, out var key) ? key : c.TraditionId.ToString())}'; " +
                         $"the highest recorded is {highest[(c.TraditionId, c.Language.Value)]})")
            .ToList();
        if (lower.Count > 0)
        {
            throw new DomainRuleException(
                $"A new editorial text needs a revision higher than the recorded texts of its tradition and language: " +
                $"{string.Join(", ", lower)}. Nothing was changed.");
        }
    }

    private static ParsedText Parse(CuratedEditorialText entry) => InContext(entry.Key, () =>
    {
        var state = ParseName<EditorialTextState>(entry.State, "state");
        var language = LanguageTag.Parse(entry.Language);
        if (!string.Equals(language.Value, entry.Language, StringComparison.Ordinal))
        {
            throw new DomainInvariantException($"The language tag '{entry.Language}' must be written '{language.Value}'.");
        }

        EditorialReview? review = null;
        switch (state)
        {
            case EditorialTextState.Draft when entry.Review is not null:
                throw new DomainInvariantException("A draft has no review evidence; leave 'review' out, or record the text as Reviewed.");
            case EditorialTextState.Reviewed when entry.Review is null:
                throw new DomainInvariantException(
                    "A reviewed text needs its review evidence: 'review' with the reviewer, the review date and the approval reference.");
            case EditorialTextState.Reviewed:
                review = EditorialReview.Create(
                    entry.Review!.Reviewer,
                    DateOnly.TryParseExact(entry.Review.ReviewedOn, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var on)
                        ? on
                        : throw new DomainInvariantException("The review date must be a date written yyyy-MM-dd."),
                    entry.Review.ApprovalReference);
                break;
        }

        return new ParsedText(language, review);
    });

    // An exact enum name (no number, no other case); the message lists the names.
    private static TEnum ParseName<TEnum>(string value, string what)
        where TEnum : struct, Enum =>
        Enum.TryParse<TEnum>(value, ignoreCase: false, out var parsed) && Enum.IsDefined(parsed) && !int.TryParse(value, out _)
            && string.Equals(parsed.ToString(), value, StringComparison.Ordinal)
            ? parsed
            : throw new DomainInvariantException($"The {what} '{value}' is not supported; use {string.Join(", ", Enum.GetNames<TEnum>())}.");

    // Domain failures name the text, so that the curator finds the entry.
    private static T InContext<T>(string key, Func<T> build)
    {
        try
        {
            return build();
        }
        catch (DomainInvariantException exception)
        {
            throw new DomainInvariantException($"Editorial text '{key}': {exception.Message} Nothing was changed.");
        }
    }

    private sealed record ParsedText(LanguageTag Language, EditorialReview? Review);
}
