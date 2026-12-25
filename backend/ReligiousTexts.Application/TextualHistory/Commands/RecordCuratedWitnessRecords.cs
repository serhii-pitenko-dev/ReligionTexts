using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Locking;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Library.Commands;
using ReligiousTexts.Application.Sources.Citations;
using ReligiousTexts.Application.TextualHistory.Curation;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;
using ReligiousTexts.Domain.TextualHistory;

namespace ReligiousTexts.Application.TextualHistory.Commands;

/// <summary>
/// Records the curated manuscript facts (M08, Bridge run 20261120-004; <c>witnesses record</c>): the holdings and the
/// production date claims of recorded witnesses, as <c>RecordCuratedPublicationDates</c> records the dates of
/// publications. The file's shape and every value that needs no database are checked through the domain first. Then, under
/// one lock, every witness and every cited reference must exist, and everything is written in one transaction:
/// <list type="bullet">
/// <item>a new key is recorded with its citations in their order;</item>
/// <item>a recorded holding or claim with exactly the same values (ordinal comparison; lists in the same order; the
/// holding's position among its witness's holdings included) is left unchanged, with no row touched;</item>
/// <item>any difference, including another verification level, check date or citation, is a conflict, and then nothing at
/// all is written. A recorded record is never overwritten, deleted, upgraded or downgraded; recorded records the file no
/// longer lists are reported and kept.</item>
/// </list>
/// A witness that has a <c>Whole</c> holding has no other holding. The command never creates a witness, a reference or a
/// coverage statement. A second run while one holds the lock is refused without waiting; repeating it changes nothing.
/// </summary>
public sealed record RecordCuratedWitnessRecords : ICommand<WitnessRecordsCurationResult>;

/// <param name="Outcome"><c>Recorded</c> when this run wrote at least one record, <c>Unchanged</c> otherwise. Failures throw.</param>
/// <param name="NotInCuratedFile">The keys of recorded holdings and date claims that the file does not list; kept unchanged.</param>
public sealed record WitnessRecordsCurationResult(
    string Outcome,
    IReadOnlyList<string> RecordedHoldings,
    IReadOnlyList<string> UnchangedHoldings,
    IReadOnlyList<string> RecordedDateClaims,
    IReadOnlyList<string> UnchangedDateClaims,
    IReadOnlyList<string> NotInCuratedFile);

internal sealed class RecordCuratedWitnessRecordsHandler(
    IAppDbContext db, ICuratedWitnessRecordsSource source, IExclusiveLock exclusiveLock, TimeProvider clock)
    : IRequestHandler<RecordCuratedWitnessRecords, WitnessRecordsCurationResult>
{
    public const string LockName = "witness-records";

    public async Task<WitnessRecordsCurationResult> Handle(RecordCuratedWitnessRecords request, CancellationToken cancellationToken)
    {
        var file = source.Load();
        CheckFile(file);

        // Every value that needs no database is checked through the domain before anything is read from it.
        var extents = file.Holdings.Select(h => InContext("Witness holding", h.Key, () => (
            Extent: RecordCuratedDatingsHandler.ParseName<WitnessHoldingExtent>(h.Extent, "extent"),
            Level: VerificationLevels.Parse(h.Verification.Level),
            CheckedOn: RecordCuratedDatingsHandler.ParseCheckedOn(h.Verification.CheckedOn)))).ToList();
        var claims = file.DateClaims.Select(c => InContext("Witness date claim", c.Key, () => new ParsedClaim(
            RecordCuratedDatingsHandler.ParseDate(c.Date),
            RecordCuratedDatingsHandler.ParseName<DateClaimType>(c.ClaimType, "claim type"),
            RecordCuratedDatingsHandler.ParseName<DatingBasis>(c.Basis, "basis"),
            RecordCuratedDatingsHandler.ParseName<DatingStatus>(c.Status, "status"),
            VerificationLevels.Parse(c.Verification.Level),
            RecordCuratedDatingsHandler.ParseCheckedOn(c.Verification.CheckedOn),
            c.Verification.Basis))).ToList();

        await using var held = await exclusiveLock.TryAcquireAsync(LockName, cancellationToken)
            ?? throw new DomainRuleException("Another witness record curation is running. Nothing was changed.");

        var witnessKeys = file.Holdings.Select(h => h.Witness).Concat(file.DateClaims.Select(c => c.Witness))
            .Distinct(StringComparer.Ordinal).ToList();
        var witnesses = await db.Witnesses.AsNoTracking().Where(w => witnessKeys.Contains(w.Key))
            .ToDictionaryAsync(w => w.Key, StringComparer.Ordinal, cancellationToken);
        var missing = witnessKeys.Where(k => !witnesses.ContainsKey(k)).ToList();
        if (missing.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated witness records name witness(es) {string.Join(", ", missing.Select(k => $"'{k}'"))} that are not " +
                "recorded (a witness is recorded by the import of its transcription; this command never creates one). Nothing was changed.");
        }

        // All citations of the file are resolved at once: one missing reference refuses the whole file.
        var allCitations = file.Holdings.SelectMany(h => h.Citations)
            .Concat(file.DateClaims.SelectMany(c => c.Citations.Concat(c.StatusCitations ?? [])))
            .ToList();
        var resolved = await CitationValues.ResolveAsync(db, allCitations, cancellationToken);

        var now = clock.GetUtcNow();
        var offset = 0;
        var positions = new Dictionary<string, int>(StringComparer.Ordinal);
        var holdingCandidates = new List<WitnessHolding>();
        for (var index = 0; index < file.Holdings.Count; index++)
        {
            var entry = file.Holdings[index];
            var citations = resolved.Skip(offset).Take(entry.Citations.Count).ToList();
            offset += entry.Citations.Count;
            var position = positions[entry.Witness] = positions.GetValueOrDefault(entry.Witness) + 1;
            var parsed = extents[index];
            holdingCandidates.Add(InContext("Witness holding", entry.Key, () => WitnessHolding.Create(
                entry.Key, witnesses[entry.Witness], position, parsed.Extent, entry.Institution, entry.Place, entry.Shelfmark,
                entry.Contents, citations, parsed.Level, parsed.CheckedOn, entry.Verification.Basis, file.DecisionReference, now)));
        }

        var claimCandidates = new List<WitnessDateClaim>();
        for (var index = 0; index < file.DateClaims.Count; index++)
        {
            var entry = file.DateClaims[index];
            var statusCount = entry.StatusCitations?.Count ?? 0;
            var citations = resolved.Skip(offset).Take(entry.Citations.Count).ToList();
            var statusCitations = resolved.Skip(offset + entry.Citations.Count).Take(statusCount).ToList();
            offset += entry.Citations.Count + statusCount;
            var claim = claims[index];
            claimCandidates.Add(InContext("Witness date claim", entry.Key, () => WitnessDateClaim.Create(
                entry.Key, witnesses[entry.Witness], claim.ToClaim(statusCitations, citations), file.DecisionReference, now)));
        }

        var storedHoldings = await db.WitnessHoldings.ToDictionaryAsync(h => h.Key, StringComparer.Ordinal, cancellationToken);
        var storedClaims = await db.WitnessDateClaims.ToDictionaryAsync(c => c.Key, StringComparer.Ordinal, cancellationToken);
        var conflicts = new List<string>();

        // The cross-row rules, over what will be stored: a whole holding stands alone, and positions are unique per witness.
        var finalHoldings = storedHoldings.Values
            .Where(s => holdingCandidates.All(c => c.Key != s.Key))
            .Concat(holdingCandidates)
            .ToList();
        foreach (var group in finalHoldings.GroupBy(h => h.WitnessId))
        {
            var witnessKey = witnesses.Values.FirstOrDefault(w => w.Id == group.Key)?.Key ?? group.Key.ToString();
            if (group.Count() > 1 && group.Any(h => h.Extent == WitnessHoldingExtent.Whole))
            {
                conflicts.Add($"witness '{witnessKey}' would have a Whole holding and other holdings");
            }

            foreach (var clash in group.GroupBy(h => h.Position).Where(p => p.Count() > 1))
            {
                conflicts.Add($"witness '{witnessKey}' would have holdings {string.Join(", ", clash.Select(h => $"'{h.Key}'"))} at position {clash.Key}");
            }
        }

        var recordedHoldings = new List<string>();
        var unchangedHoldings = new List<string>();
        foreach (var candidate in holdingCandidates)
        {
            if (!storedHoldings.TryGetValue(candidate.Key, out var existing))
            {
                db.WitnessHoldings.Add(candidate);
                recordedHoldings.Add(candidate.Key);
            }
            else if (HoldingDifferences(existing, candidate) is { Count: > 0 } differences)
            {
                conflicts.Add($"holding '{candidate.Key}' ({string.Join("; ", differences)})");
            }
            else
            {
                unchangedHoldings.Add(candidate.Key);
            }
        }

        var recordedClaims = new List<string>();
        var unchangedClaims = new List<string>();
        foreach (var candidate in claimCandidates)
        {
            if (!storedClaims.TryGetValue(candidate.Key, out var existing))
            {
                db.WitnessDateClaims.Add(candidate);
                recordedClaims.Add(candidate.Key);
            }
            else if (ClaimDifferences(existing, candidate) is { Count: > 0 } differences)
            {
                conflicts.Add($"date claim '{candidate.Key}' ({string.Join("; ", differences)})");
            }
            else
            {
                unchangedClaims.Add(candidate.Key);
            }
        }

        if (conflicts.Count > 0)
        {
            throw new DomainRuleException(
                $"The curated witness records conflict with the recorded ones: {string.Join(", ", conflicts)}. Recorded records are " +
                "never overwritten, and their verification level is never changed by this command, so nothing was changed.");
        }

        await db.SaveChangesAsync(cancellationToken);

        var curatedKeys = holdingCandidates.Select(h => h.Key).Concat(claimCandidates.Select(c => c.Key)).ToHashSet(StringComparer.Ordinal);
        return new WitnessRecordsCurationResult(
            recordedHoldings.Count + recordedClaims.Count > 0 ? "Recorded" : "Unchanged",
            recordedHoldings,
            unchangedHoldings,
            recordedClaims,
            unchangedClaims,
            storedHoldings.Keys.Concat(storedClaims.Keys).Where(k => !curatedKeys.Contains(k)).Order(StringComparer.Ordinal).ToList());
    }

    /// <summary>The file's own shape: no null entries or citations, and every key at most once in its list.</summary>
    private static void CheckFile(CuratedWitnessRecords file)
    {
        var problems = new List<string>();
        if (string.IsNullOrWhiteSpace(file.DecisionReference))
        {
            problems.Add("the decision reference is empty");
        }

        void Entries<T>(IReadOnlyList<T> list, string what, Func<T, string> key, Func<T, IEnumerable<CuratedCitation?>> citations)
            where T : class
        {
            for (var index = 0; index < list.Count; index++)
            {
                if (list[index] is not { } item)
                {
                    problems.Add($"{what} {index + 1} is null");
                }
                else if (citations(item).Any(c => c is null))
                {
                    problems.Add($"{what} {index + 1} has a null citation");
                }
            }

            var duplicates = list.Where(i => i is not null).GroupBy(key, StringComparer.Ordinal)
                .Where(g => g.Count() > 1).Select(g => $"'{g.Key}'").ToList();
            if (duplicates.Count > 0)
            {
                problems.Add($"{what} key(s) {string.Join(", ", duplicates)} are listed more than once");
            }
        }

        Entries(file.Holdings, "holding", h => h.Key, h => h.Citations);
        Entries(file.DateClaims, "date claim", c => c.Key, c => c.Citations.Concat(c.StatusCitations ?? []));
        if (problems.Count > 0)
        {
            throw new DomainInvariantException(
                $"The curated witness records are inconsistent: {string.Join("; ", problems)}. Nothing was changed.");
        }
    }

    // Domain failures name the record, so that the curator finds the entry.
    private static T InContext<T>(string what, string key, Func<T> build)
    {
        try
        {
            return build();
        }
        catch (DomainInvariantException exception)
        {
            throw new DomainInvariantException($"{what} '{key}': {exception.Message} Nothing was changed.");
        }
    }

    private static bool SameCitations(IReadOnlyList<Citation> recorded, IReadOnlyList<Citation> file) =>
        recorded.OrderBy(x => x.Position).ToList() is var ordered
        && ordered.Count == file.Count && ordered.Zip(file).All(pair => pair.First.SameAs(pair.Second));

    private static List<string> HoldingDifferences(WitnessHolding stored, WitnessHolding candidate)
    {
        var differences = new List<string>();
        void Add(bool differs, string what)
        {
            if (differs)
            {
                differences.Add(what);
            }
        }

        Add(stored.WitnessId != candidate.WitnessId, "its witness differs");
        Add(stored.Position != candidate.Position, $"its position differs (recorded {stored.Position}, file {candidate.Position})");
        Add(stored.Extent != candidate.Extent, "its extent differs");
        Add(!string.Equals(stored.Institution, candidate.Institution, StringComparison.Ordinal), "its institution differs");
        Add(!string.Equals(stored.Place, candidate.Place, StringComparison.Ordinal), "its place differs");
        Add(!string.Equals(stored.Shelfmark, candidate.Shelfmark, StringComparison.Ordinal), "its shelfmark differs");
        Add(!string.Equals(stored.Contents, candidate.Contents, StringComparison.Ordinal), "its contents differ");
        Add(!SameCitations(stored.Citations, candidate.Citations), "its citations or their order differ");
        Add(stored.VerificationLevel != candidate.VerificationLevel,
            $"its verification level differs (recorded {VerificationLevels.Code(stored.VerificationLevel)}, file {VerificationLevels.Code(candidate.VerificationLevel)})");
        Add(stored.CheckedOn != candidate.CheckedOn, "its check date differs");
        Add(!string.Equals(stored.VerificationBasis, candidate.VerificationBasis, StringComparison.Ordinal), "its verification basis differs");
        Add(!string.Equals(stored.DecisionReference, candidate.DecisionReference, StringComparison.Ordinal), "its decision reference differs");
        return differences;
    }

    private static List<string> ClaimDifferences(WitnessDateClaim stored, WitnessDateClaim candidate)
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

        Add(stored.WitnessId != candidate.WitnessId, "its witness differs");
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
        HistoricalDate Date,
        DateClaimType ClaimType,
        DatingBasis Basis,
        DatingStatus Status,
        VerificationLevel Level,
        DateOnly CheckedOn,
        string VerificationBasis)
    {
        public DateClaim ToClaim(IReadOnlyList<Citation> statusCitations, IReadOnlyList<Citation> citations) =>
            DateClaim.Create(DatingEventType.WitnessProduction, Date, ClaimType, Basis, Status, statusCitations, Level, CheckedOn,
                VerificationBasis, citations);
    }
}
