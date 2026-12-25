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
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Library.Commands;

/// <summary>
/// Records the curated dating hypotheses of works (M07-E). The file's shape and every value that needs no database (event,
/// date, claim type, basis, status, verification) are checked through the domain first. Then, under the dating lock,
/// every work and every cited bibliographic reference must exist, each hypothesis is built and compared with the recorded
/// one of the same key, and everything is written in one transaction:
/// <list type="bullet">
/// <item>a new key is recorded with its citations in their order;</item>
/// <item>a recorded hypothesis with exactly the same values (ordinal comparison, no normalization; citations in the same
/// order) is left unchanged, with no row or timestamp touched;</item>
/// <item>any difference, including another status, verification level, check date or citation, is a conflict, and then
/// nothing at all is written. A recorded hypothesis is never overwritten, deleted, upgraded or downgraded by this
/// command; recorded hypotheses the file no longer lists are reported and kept.</item>
/// </list>
/// A missing work or reference refuses the whole file before anything is written; a citation never creates a reference.
/// A second run while one holds the lock is refused without waiting. Repeating the command with the same file changes
/// nothing.
/// </summary>
public sealed record RecordCuratedDatings : ICommand<DatingCurationResult>;

/// <param name="Outcome"><c>Recorded</c> when this run wrote at least one hypothesis, <c>Unchanged</c> otherwise. Failures throw.</param>
/// <param name="Recorded">The keys of the hypotheses written by this run.</param>
/// <param name="Unchanged">The keys of the curated hypotheses that were already recorded identically.</param>
/// <param name="NotInCuratedFile">The keys of recorded hypotheses that the file does not list. They are reported and left unchanged.</param>
public sealed record DatingCurationResult(
    string Outcome,
    IReadOnlyList<string> Recorded,
    IReadOnlyList<string> Unchanged,
    IReadOnlyList<string> NotInCuratedFile);

internal sealed class RecordCuratedDatingsHandler(
    IAppDbContext db, ICuratedDatingsSource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCuratedDatings, DatingCurationResult>
{
    public const string LockName = "dating";

    public async Task<DatingCurationResult> Handle(RecordCuratedDatings request, CancellationToken cancellationToken)
    {
        var curated = source.Load().Hypotheses;
        CheckFile(curated);

        // Every value that needs no database is checked through the domain before anything is read from it.
        var parsed = curated.Select(Parse).ToList();

        await using var held = await exclusiveLock.TryAcquireAsync(LockName, cancellationToken)
            ?? throw new DomainRuleException("Another dating curation is running. Nothing was changed.");

        var workKeys = curated.Select(h => h.Work).Distinct(StringComparer.Ordinal).ToList();
        var works = await db.Works.AsNoTracking().Where(w => workKeys.Contains(w.Key))
            .ToDictionaryAsync(w => w.Key, StringComparer.Ordinal, cancellationToken);
        var missingWorks = workKeys.Where(k => !works.ContainsKey(k)).ToList();
        if (missingWorks.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated dating hypotheses name work(s) {string.Join(", ", missingWorks.Select(k => $"'{k}'"))} that are not recorded. " +
                "Nothing was changed.");
        }

        // All citations of the file are resolved at once: one missing reference refuses the whole file.
        var allCitations = curated.SelectMany(h => h.Citations.Concat(h.StatusCitations ?? [])).ToList();
        var resolved = await CitationValues.ResolveAsync(db, allCitations, cancellationToken);

        var now = clock.GetUtcNow();
        var candidates = new List<DatingHypothesis>();
        var offset = 0;
        for (var index = 0; index < curated.Count; index++)
        {
            var entry = curated[index];
            var statusCount = entry.StatusCitations?.Count ?? 0;
            var citations = resolved.Skip(offset).Take(entry.Citations.Count).ToList();
            var statusCitations = resolved.Skip(offset + entry.Citations.Count).Take(statusCount).ToList();
            offset += entry.Citations.Count + statusCount;
            candidates.Add(InContext(entry.Key, () => DatingHypothesis.Create(
                entry.Key, works[entry.Work], parsed[index].ToClaim(statusCitations, citations), entry.DecisionReference, now)));
        }

        var stored = await db.DatingHypotheses.ToDictionaryAsync(h => h.Key, StringComparer.Ordinal, cancellationToken);
        var recorded = new List<string>();
        var unchanged = new List<string>();
        var conflicts = new List<string>();
        foreach (var candidate in candidates)
        {
            if (!stored.TryGetValue(candidate.Key, out var existing))
            {
                db.DatingHypotheses.Add(candidate);
                recorded.Add(candidate.Key);
            }
            else if (Differences(existing, candidate) is { Count: > 0 } differences)
            {
                conflicts.Add($"'{candidate.Key}' ({string.Join("; ", differences)})");
            }
            else
            {
                unchanged.Add(candidate.Key);
            }
        }

        if (conflicts.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated dating hypotheses conflict with the recorded ones: {string.Join(", ", conflicts)}. " +
                "Recorded hypotheses are never overwritten, and their status and verification level are never changed by this " +
                "command, so nothing was changed.");
        }

        await db.SaveChangesAsync(cancellationToken);

        var curatedKeys = candidates.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        return new DatingCurationResult(
            recorded.Count > 0 ? "Recorded" : "Unchanged",
            recorded,
            unchanged,
            stored.Keys.Where(k => !curatedKeys.Contains(k)).Order(StringComparer.Ordinal).ToList());
    }

    /// <summary>The file's own shape: no null entries or citations, and every key at most once.</summary>
    private static void CheckFile(IReadOnlyList<CuratedDatingHypothesis> curated)
    {
        var problems = new List<string>();
        for (var index = 0; index < curated.Count; index++)
        {
            var hypothesis = curated[index];
            if (hypothesis is null)
            {
                problems.Add($"hypothesis {index + 1} is null");
                continue;
            }

            if (hypothesis.Citations.Any(c => c is null) || hypothesis.StatusCitations?.Any(c => c is null) == true)
            {
                problems.Add($"hypothesis {index + 1} has a null citation");
            }
        }

        var duplicates = curated.Where(h => h is not null).GroupBy(h => h.Key, StringComparer.Ordinal)
            .Where(g => g.Count() > 1).Select(g => $"'{g.Key}'").ToList();
        if (duplicates.Count > 0)
        {
            problems.Add($"key(s) {string.Join(", ", duplicates)} are listed more than once");
        }

        if (problems.Count > 0)
        {
            throw new DomainInvariantException(
                $"The curated dating hypotheses are inconsistent: {string.Join("; ", problems)}. Nothing was changed.");
        }
    }

    private static ParsedClaim Parse(CuratedDatingHypothesis entry) => InContext(entry.Key, () => new ParsedClaim(
        ParseName<DatingEventType>(entry.EventType, "event type"),
        ParseDate(entry.Date),
        ParseName<DateClaimType>(entry.ClaimType, "claim type"),
        ParseName<DatingBasis>(entry.Basis, "basis"),
        ParseName<DatingStatus>(entry.Status, "status"),
        VerificationLevels.Parse(entry.Verification.Level),
        ParseCheckedOn(entry.Verification.CheckedOn),
        entry.Verification.Basis));

    /// <summary>A curated date checked through the domain. Shared with the publication date claims (same file format).</summary>
    internal static HistoricalDate ParseDate(CuratedHistoricalDate date) => HistoricalDate.Create(
        ParseName<HistoricalDateKind>(date.Kind, "date kind"),
        date.Earliest is null ? null : HistoricalYears.Parse(date.Earliest),
        date.Latest is null ? null : HistoricalYears.Parse(date.Latest),
        date.Precision is null ? null : ParseName<DatePrecision>(date.Precision, "date precision"),
        date.Circa,
        date.SourceExpression);

    /// <summary>A check date written <c>yyyy-MM-dd</c>.</summary>
    internal static DateOnly ParseCheckedOn(string text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var checkedOn)
            ? checkedOn
            : throw new DomainInvariantException("The check date must be a date written yyyy-MM-dd.");

    // An exact enum name (no number, no other case); the message lists the names.
    internal static TEnum ParseName<TEnum>(string value, string what)
        where TEnum : struct, Enum =>
        Enum.TryParse<TEnum>(value, ignoreCase: false, out var parsed) && Enum.IsDefined(parsed) && !int.TryParse(value, out _)
            && string.Equals(parsed.ToString(), value, StringComparison.Ordinal)
            ? parsed
            : throw new DomainInvariantException($"The {what} '{value}' is not supported; use {string.Join(", ", Enum.GetNames<TEnum>())}.");

    // Domain failures name the hypothesis, so that the curator finds the entry.
    private static T InContext<T>(string key, Func<T> build)
    {
        try
        {
            return build();
        }
        catch (DomainInvariantException exception)
        {
            throw new DomainInvariantException($"Dating hypothesis '{key}': {exception.Message} Nothing was changed.");
        }
    }

    private static List<string> Differences(DatingHypothesis stored, DatingHypothesis candidate)
    {
        var differences = new List<string>();
        var (s, c) = (stored.Claim, candidate.Claim);
        void Add(bool differs, string what)
        {
            if (differs)
            {
                differences.Add(what);
            }
        }

        static bool SameCitations(IReadOnlyList<Citation> recorded, IReadOnlyList<Citation> file) =>
            recorded.OrderBy(x => x.Position).ToList() is var ordered
            && ordered.Count == file.Count && ordered.Zip(file).All(pair => pair.First.SameAs(pair.Second));

        Add(stored.WorkId != candidate.WorkId, "its work differs");
        Add(s.EventType != c.EventType, "its event type differs");
        Add(!s.Date.SameAs(c.Date), "its date differs");
        Add(s.ClaimType != c.ClaimType, "its claim type differs");
        Add(s.Basis != c.Basis, "its basis differs");
        Add(s.Status != c.Status, $"its status differs (recorded {s.Status}, file {c.Status})");
        Add(!SameCitations(s.StatusCitations, c.StatusCitations), "its status citations or their order differ");
        Add(s.VerificationLevel != c.VerificationLevel,
            $"its verification level differs (recorded {VerificationLevels.Code(s.VerificationLevel)}, file {VerificationLevels.Code(c.VerificationLevel)})");
        Add(s.CheckedOn != c.CheckedOn, "its check date differs");
        Add(!string.Equals(s.VerificationBasis, c.VerificationBasis, StringComparison.Ordinal), "its verification basis differs");
        Add(!SameCitations(s.Citations, c.Citations), "its citations or their order differ");
        Add(!string.Equals(stored.DecisionReference, candidate.DecisionReference, StringComparison.Ordinal), "its decision reference differs");
        return differences;
    }

    private sealed record ParsedClaim(
        DatingEventType EventType,
        HistoricalDate Date,
        DateClaimType ClaimType,
        DatingBasis Basis,
        DatingStatus Status,
        VerificationLevel Level,
        DateOnly CheckedOn,
        string VerificationBasis)
    {
        public DateClaim ToClaim(IReadOnlyList<Citation> statusCitations, IReadOnlyList<Citation> citations) =>
            DateClaim.Create(EventType, Date, ClaimType, Basis, Status, statusCitations, Level, CheckedOn, VerificationBasis, citations);
    }
}
