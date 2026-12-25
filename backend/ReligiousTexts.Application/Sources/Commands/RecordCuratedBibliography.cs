using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Sources.Commands;

/// <summary>
/// Records the curated bibliographic references (M07-D). The whole file is checked through the domain before anything is
/// read from the database; then, under the bibliography lock, every reference is compared with the recorded one of the
/// same key, and everything is written in one transaction:
/// <list type="bullet">
/// <item>a new key is recorded;</item>
/// <item>a recorded reference with exactly the same values (ordinal comparison, no normalization) is left unchanged;</item>
/// <item>any difference, including a different verification level, check date or basis, is a conflict, and then nothing
/// at all is written. A recorded reference is never overwritten, deleted, upgraded or downgraded by this command.
/// Recorded references the file no longer lists are reported and kept.</item>
/// </list>
/// A second run while one holds the lock is refused without waiting. Repeating the command with the same file changes
/// nothing.
/// </summary>
public sealed record RecordCuratedBibliography : ICommand<BibliographyCurationResult>;

/// <param name="Outcome"><c>Recorded</c> when this run wrote at least one reference, <c>Unchanged</c> otherwise. Failures throw.</param>
/// <param name="Recorded">The keys of the references written by this run.</param>
/// <param name="Unchanged">The keys of the curated references that were already recorded identically.</param>
/// <param name="NotInCuratedFile">The keys of recorded references that the file does not list. They are reported and left unchanged.</param>
public sealed record BibliographyCurationResult(
    string Outcome,
    IReadOnlyList<string> Recorded,
    IReadOnlyList<string> Unchanged,
    IReadOnlyList<string> NotInCuratedFile);

internal sealed class RecordCuratedBibliographyHandler(
    IAppDbContext db, ICuratedBibliographySource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCuratedBibliography, BibliographyCurationResult>
{
    public const string LockName = "bibliography";

    public async Task<BibliographyCurationResult> Handle(RecordCuratedBibliography request, CancellationToken cancellationToken)
    {
        var curated = source.Load().References;
        CheckFile(curated);

        // The domain checks every value before anything is read from the database.
        var now = clock.GetUtcNow();
        var candidates = curated.Select(r => BibliographicReference.Create(
                r.Key,
                r.Authors,
                r.Title,
                LanguageTag.Parse(r.TitleLanguage),
                r.Container,
                r.Volume,
                r.Edition,
                r.Year,
                r.PageStart,
                r.PageEnd,
                r.Doi,
                (r.Links ?? []).Select(l => (l.Url, l.Label)),
                VerificationLevels.Parse(r.Verification.Level),
                ParseDate(r.Verification.CheckedOn, r.Key),
                r.Verification.Basis,
                r.DecisionReference,
                now))
            .ToList();

        await using var held = await exclusiveLock.TryAcquireAsync(LockName, cancellationToken)
            ?? throw new DomainRuleException("Another bibliography curation is running. Nothing was changed.");

        var stored = await db.BibliographicReferences.ToDictionaryAsync(r => r.Key, StringComparer.Ordinal, cancellationToken);
        var recorded = new List<string>();
        var unchanged = new List<string>();
        var conflicts = new List<string>();
        foreach (var candidate in candidates)
        {
            if (!stored.TryGetValue(candidate.Key, out var existing))
            {
                db.BibliographicReferences.Add(candidate);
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
                $"The curated bibliography conflicts with the recorded references: {string.Join(", ", conflicts)}. " +
                "Recorded references are never overwritten, and their verification level is never changed by this command, " +
                "so nothing was changed.");
        }

        await db.SaveChangesAsync(cancellationToken);

        var curatedKeys = candidates.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        return new BibliographyCurationResult(
            recorded.Count > 0 ? "Recorded" : "Unchanged",
            recorded,
            unchanged,
            stored.Keys.Where(k => !curatedKeys.Contains(k)).Order(StringComparer.Ordinal).ToList());
    }

    /// <summary>The file's own shape: no null entries, and every key at most once.</summary>
    private static void CheckFile(IReadOnlyList<CuratedBibliographicReference> curated)
    {
        var problems = new List<string>();
        for (var index = 0; index < curated.Count; index++)
        {
            var reference = curated[index];
            if (reference is null)
            {
                problems.Add($"reference {index + 1} is null");
                continue;
            }

            if (reference.Authors.Any(a => a is null))
            {
                problems.Add($"reference {index + 1} has a null author");
            }

            if (reference.Links?.Any(l => l is null) == true)
            {
                problems.Add($"reference {index + 1} has a null link");
            }
        }

        var duplicates = curated.Where(r => r is not null).GroupBy(r => r.Key, StringComparer.Ordinal)
            .Where(g => g.Count() > 1).Select(g => $"'{g.Key}'").ToList();
        if (duplicates.Count > 0)
        {
            problems.Add($"key(s) {string.Join(", ", duplicates)} are listed more than once");
        }

        if (problems.Count > 0)
        {
            throw new DomainInvariantException($"The curated bibliography is inconsistent: {string.Join("; ", problems)}. Nothing was changed.");
        }
    }

    private static DateOnly ParseDate(string value, string key) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : throw new DomainInvariantException($"The check date of bibliographic reference '{key}' must be a date written yyyy-MM-dd.");

    private static List<string> Differences(BibliographicReference stored, BibliographicReference candidate)
    {
        var differences = new List<string>();
        void Compare(string? recorded, string? file, string what)
        {
            if (!string.Equals(recorded, file, StringComparison.Ordinal))
            {
                differences.Add($"its {what} differs");
            }
        }

        if (!stored.Authors.OrderBy(a => a.Position).Select(a => a.Name)
                .SequenceEqual(candidate.Authors.OrderBy(a => a.Position).Select(a => a.Name), StringComparer.Ordinal))
        {
            differences.Add("its authors or their order differ");
        }

        Compare(stored.Title, candidate.Title, "title");
        Compare(stored.TitleLanguage.Value, candidate.TitleLanguage.Value, "title language");
        Compare(stored.Container, candidate.Container, "container");
        Compare(stored.Volume, candidate.Volume, "volume");
        Compare(stored.Edition, candidate.Edition, "edition");
        Compare(stored.Year, candidate.Year, "year");
        Compare(stored.PageStart, candidate.PageStart, "first page");
        Compare(stored.PageEnd, candidate.PageEnd, "last page");
        Compare(stored.Doi, candidate.Doi, "DOI");

        static string Describe(BibliographicLink l) => $"{l.Url}\u0001{l.Label}";
        if (!stored.Links.OrderBy(l => l.Position).Select(Describe)
                .SequenceEqual(candidate.Links.OrderBy(l => l.Position).Select(Describe), StringComparer.Ordinal))
        {
            differences.Add("its links or their order differ");
        }

        if (stored.VerificationLevel != candidate.VerificationLevel)
        {
            differences.Add($"its verification level differs (recorded {VerificationLevels.Code(stored.VerificationLevel)}, " +
                $"file {VerificationLevels.Code(candidate.VerificationLevel)})");
        }

        if (stored.CheckedOn != candidate.CheckedOn)
        {
            differences.Add("its check date differs");
        }

        Compare(stored.VerificationBasis, candidate.VerificationBasis, "verification basis");
        Compare(stored.DecisionReference, candidate.DecisionReference, "decision reference");
        return differences;
    }
}
