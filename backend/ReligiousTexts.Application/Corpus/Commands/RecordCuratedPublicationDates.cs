using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Corpus.Curation;
using ReligiousTexts.Application.Library.Commands;
using ReligiousTexts.Application.Sources.Citations;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Corpus.Commands;

/// <summary>
/// Records the curated date claims of publications (M07, Bridge run 20261115-001), as <c>RecordCuratedDatings</c> records
/// those of works. The file's shape and every value that needs no database (event, date, claim type, basis, status,
/// verification, retrieval times) are checked through the domain first. Then, under the publication-date lock, every
/// publication, every dataset named by source metadata evidence and every cited reference must exist; each evidence
/// dataset must be one that the publication's text comes from (a dataset version of one of its text version revisions).
/// Each claim is built and compared with the recorded one of the same key, and everything is written in one transaction:
/// <list type="bullet">
/// <item>a new key is recorded with its citations and evidence in their order;</item>
/// <item>a recorded claim with exactly the same values (ordinal comparison, no normalization; lists in the same order)
/// is left unchanged, with no row or timestamp touched;</item>
/// <item>any difference, including another verification level, check date, citation or evidence value, is a conflict,
/// and then nothing at all is written. A recorded claim is never overwritten, deleted, upgraded or downgraded by this
/// command; recorded claims the file no longer lists are reported and kept.</item>
/// </list>
/// A refusal writes nothing; a citation never creates a reference and evidence never creates a dataset. A second run while
/// one holds the lock is refused without waiting. Repeating the command with the same file changes nothing.
/// </summary>
public sealed record RecordCuratedPublicationDates : ICommand<PublicationDateCurationResult>;

/// <param name="Outcome"><c>Recorded</c> when this run wrote at least one claim, <c>Unchanged</c> otherwise. Failures throw.</param>
/// <param name="Recorded">The keys of the claims written by this run.</param>
/// <param name="Unchanged">The keys of the curated claims that were already recorded identically.</param>
/// <param name="NotInCuratedFile">The keys of recorded claims that the file does not list. They are reported and left unchanged.</param>
public sealed record PublicationDateCurationResult(
    string Outcome,
    IReadOnlyList<string> Recorded,
    IReadOnlyList<string> Unchanged,
    IReadOnlyList<string> NotInCuratedFile);

internal sealed class RecordCuratedPublicationDatesHandler(
    IAppDbContext db, ICuratedPublicationDatesSource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCuratedPublicationDates, PublicationDateCurationResult>
{
    public const string LockName = "publication-dates";

    public async Task<PublicationDateCurationResult> Handle(RecordCuratedPublicationDates request, CancellationToken cancellationToken)
    {
        var curated = source.Load().Claims;
        CheckFile(curated);

        // Every value that needs no database is checked through the domain before anything is read from it.
        var parsed = curated.Select(Parse).ToList();

        await using var held = await exclusiveLock.TryAcquireAsync(LockName, cancellationToken)
            ?? throw new DomainRuleException("Another publication date curation is running. Nothing was changed.");

        var publicationKeys = curated.Select(c => c.Publication).Distinct(StringComparer.Ordinal).ToList();
        var publications = await db.Publications.AsNoTracking().Where(p => publicationKeys.Contains(p.Key))
            .ToDictionaryAsync(p => p.Key, StringComparer.Ordinal, cancellationToken);
        Refuse(publicationKeys.Where(k => !publications.ContainsKey(k)).ToList(), "publication(s)", "that are not recorded");

        var datasetKeys = curated.SelectMany(c => c.SourceEvidence).Select(e => e.Dataset).Distinct(StringComparer.Ordinal).ToList();
        var datasets = await db.Datasets.AsNoTracking().Where(d => datasetKeys.Contains(d.Key))
            .ToDictionaryAsync(d => d.Key, StringComparer.Ordinal, cancellationToken);
        Refuse(datasetKeys.Where(k => !datasets.ContainsKey(k)).ToList(), "dataset(s)", "that are not recorded");

        // Evidence from a dataset's metadata supports a publication only when that publication's text comes from the dataset.
        var publicationIds = publications.Values.Select(p => p.Id).ToList();
        var sourcesOfText = (await (
                from version in db.TextVersions
                join revision in db.Revisions on version.Id equals revision.TextVersionId
                join datasetVersion in db.DatasetVersions on revision.DatasetVersionId equals datasetVersion.Id
                where publicationIds.Contains(version.PublicationId)
                select new { version.PublicationId, datasetVersion.DatasetId })
            .Distinct()
            .ToListAsync(cancellationToken))
            .Select(x => (x.PublicationId, x.DatasetId))
            .ToHashSet();
        Refuse(
            curated.SelectMany(c => c.SourceEvidence
                    .Where(e => !sourcesOfText.Contains((publications[c.Publication].Id, datasets[e.Dataset].Id)))
                    .Select(e => $"'{c.Key}' (dataset '{e.Dataset}', publication '{c.Publication}')"))
                .Distinct(StringComparer.Ordinal)
                .ToList(),
            "source metadata evidence of claim(s)",
            "whose dataset is not a source of the publication's text (no text version revision of the publication comes from a version of it)");

        // All citations of the file are resolved at once: one missing reference refuses the whole file.
        var allCitations = curated.SelectMany(c => c.Citations.Concat(c.StatusCitations ?? [])).ToList();
        var resolved = await CitationValues.ResolveAsync(db, allCitations, cancellationToken);

        var now = clock.GetUtcNow();
        var candidates = new List<PublicationDateClaim>();
        var offset = 0;
        for (var index = 0; index < curated.Count; index++)
        {
            var entry = curated[index];
            var statusCount = entry.StatusCitations?.Count ?? 0;
            var citations = resolved.Skip(offset).Take(entry.Citations.Count).ToList();
            var statusCitations = resolved.Skip(offset + entry.Citations.Count).Take(statusCount).ToList();
            offset += entry.Citations.Count + statusCount;
            var claim = parsed[index];
            candidates.Add(InContext(entry.Key, () => PublicationDateClaim.Create(
                entry.Key,
                publications[entry.Publication],
                claim.Event,
                claim.ToClaim(statusCitations, citations),
                entry.SourceEvidence.Select((e, i) => SourceMetadataEvidence.Create(
                    datasets[e.Dataset], e.SourceUrl, e.Locator, e.Value, claim.RetrievedAt[i], e.Sha256)),
                entry.DecisionReference,
                now)));
        }

        var stored = await db.PublicationDateClaims.ToDictionaryAsync(c => c.Key, StringComparer.Ordinal, cancellationToken);
        var recorded = new List<string>();
        var unchanged = new List<string>();
        var conflicts = new List<string>();
        foreach (var candidate in candidates)
        {
            if (!stored.TryGetValue(candidate.Key, out var existing))
            {
                db.PublicationDateClaims.Add(candidate);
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
                $"The curated publication date claims conflict with the recorded ones: {string.Join(", ", conflicts)}. " +
                "Recorded claims are never overwritten, and their verification level is never changed by this command, so " +
                "nothing was changed.");
        }

        await db.SaveChangesAsync(cancellationToken);

        var curatedKeys = candidates.Select(c => c.Key).ToHashSet(StringComparer.Ordinal);
        return new PublicationDateCurationResult(
            recorded.Count > 0 ? "Recorded" : "Unchanged",
            recorded,
            unchanged,
            stored.Keys.Where(k => !curatedKeys.Contains(k)).Order(StringComparer.Ordinal).ToList());
    }

    private static void Refuse(IReadOnlyList<string> problems, string what, string why)
    {
        if (problems.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated publication date claims name {what} {string.Join(", ", problems.Select(p => p.StartsWith('\'') ? p : $"'{p}'"))} " +
                $"{why}. Nothing was changed.");
        }
    }

    /// <summary>The file's own shape: no null entries, citations or evidence, and every key at most once.</summary>
    private static void CheckFile(IReadOnlyList<CuratedPublicationDateClaim> curated)
    {
        var problems = new List<string>();
        for (var index = 0; index < curated.Count; index++)
        {
            var claim = curated[index];
            if (claim is null)
            {
                problems.Add($"claim {index + 1} is null");
                continue;
            }

            if (claim.Citations.Any(c => c is null) || claim.StatusCitations?.Any(c => c is null) == true)
            {
                problems.Add($"claim {index + 1} has a null citation");
            }

            if (claim.SourceEvidence.Any(e => e is null))
            {
                problems.Add($"claim {index + 1} has a null source metadata value");
            }
        }

        var duplicates = curated.Where(c => c is not null).GroupBy(c => c.Key, StringComparer.Ordinal)
            .Where(g => g.Count() > 1).Select(g => $"'{g.Key}'").ToList();
        if (duplicates.Count > 0)
        {
            problems.Add($"key(s) {string.Join(", ", duplicates)} are listed more than once");
        }

        if (problems.Count > 0)
        {
            throw new DomainInvariantException(
                $"The curated publication date claims are inconsistent: {string.Join("; ", problems)}. Nothing was changed.");
        }
    }

    private static ParsedClaim Parse(CuratedPublicationDateClaim entry) => InContext(entry.Key, () =>
    {
        var dateEvent = RecordCuratedDatingsHandler.ParseName<PublicationDateEvent>(entry.Event, "event");
        return new ParsedClaim(
            dateEvent,
            RecordCuratedDatingsHandler.ParseDate(entry.Date),
            RecordCuratedDatingsHandler.ParseName<DateClaimType>(entry.ClaimType, "claim type"),
            RecordCuratedDatingsHandler.ParseName<DatingBasis>(entry.Basis, "basis"),
            RecordCuratedDatingsHandler.ParseName<DatingStatus>(entry.Status, "status"),
            VerificationLevels.Parse(entry.Verification.Level),
            RecordCuratedDatingsHandler.ParseCheckedOn(entry.Verification.CheckedOn),
            entry.Verification.Basis,
            entry.SourceEvidence.Select(e => ParseRetrievedAt(e.RetrievedAt)).ToList());
    });

    // A UTC time written yyyy-MM-ddTHH:mm:ssZ, optionally with fractional seconds; no other offset or form.
    private static DateTimeOffset ParseRetrievedAt(string text) =>
        DateTimeOffset.TryParseExact(text, ["yyyy-MM-dd'T'HH:mm:ss'Z'", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF'Z'"],
            CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var value)
            ? value
            : throw new DomainInvariantException(
                $"The retrieval time '{text}' of a source metadata value must be a UTC time written yyyy-MM-ddTHH:mm:ssZ.");

    // Domain failures name the claim, so that the curator finds the entry.
    private static T InContext<T>(string key, Func<T> build)
    {
        try
        {
            return build();
        }
        catch (DomainInvariantException exception)
        {
            throw new DomainInvariantException($"Publication date claim '{key}': {exception.Message} Nothing was changed.");
        }
    }

    private static List<string> Differences(PublicationDateClaim stored, PublicationDateClaim candidate)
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

        static bool SameEvidence(IReadOnlyList<SourceMetadataEvidence> recorded, IReadOnlyList<SourceMetadataEvidence> file) =>
            recorded.OrderBy(x => x.Position).ToList() is var ordered
            && ordered.Count == file.Count && ordered.Zip(file).All(pair => pair.First.SameAs(pair.Second));

        Add(stored.PublicationId != candidate.PublicationId, "its publication differs");
        Add(stored.Event != candidate.Event, "its event differs");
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
        Add(!SameEvidence(stored.SourceEvidence, candidate.SourceEvidence), "its source metadata evidence or its order differ");
        Add(!string.Equals(stored.DecisionReference, candidate.DecisionReference, StringComparison.Ordinal), "its decision reference differs");
        return differences;
    }

    private sealed record ParsedClaim(
        PublicationDateEvent Event,
        HistoricalDate Date,
        DateClaimType ClaimType,
        DatingBasis Basis,
        DatingStatus Status,
        VerificationLevel Level,
        DateOnly CheckedOn,
        string VerificationBasis,
        IReadOnlyList<DateTimeOffset> RetrievedAt)
    {
        public DateClaim ToClaim(IReadOnlyList<Citation> statusCitations, IReadOnlyList<Citation> citations) =>
            DateClaim.Create(PublicationDateClaim.EventTypeOf(Event), Date, ClaimType, Basis, Status, statusCitations, Level,
                CheckedOn, VerificationBasis, citations);
    }
}
