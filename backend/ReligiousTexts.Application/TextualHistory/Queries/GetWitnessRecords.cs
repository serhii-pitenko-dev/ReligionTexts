using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Contracts.TextualHistory;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Application.Library.Queries;
using ReligiousTexts.Application.Sources.Citations;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;
using ReligiousTexts.Domain.TextualHistory;

namespace ReligiousTexts.Application.TextualHistory.Queries;

/// <summary>The recorded witnesses with their manuscript facts, or only the witness <paramref name="Key"/> (404 when it is not recorded).</summary>
public sealed record GetWitnessRecords(string? Key) : IQuery<WitnessRecordsDto>;

/// <summary>
/// Reads the witnesses and their holdings and production date claims (M08, Bridge run 20261120-004). The display rule of
/// DOMAIN_MODEL §6.10 applies to both kinds of record in the database query: only levels V and VA are served, so an RS
/// record is stored but never shown. A witness's transcriptions are listed only when the witness passage would show them:
/// the current revision is published and the dataset's PrivateReading verdict is Allowed (D-094; the rule of
/// <see cref="GetWitnessPassageHandler"/>). <see cref="ReadableTextVersions.Query"/> is not used: it excludes
/// transcriptions by design. The identity basis is served attributed to the witness's registration (run 20261121-001):
/// it is the immutable text recorded then, and the current state of the manuscript facts comes only from the records.
/// Read-only.
/// </summary>
internal sealed class GetWitnessRecordsHandler(IAppDbContext db) : IRequestHandler<GetWitnessRecords, WitnessRecordsDto>
{
    public async Task<WitnessRecordsDto> Handle(GetWitnessRecords request, CancellationToken cancellationToken)
    {
        var query = db.Witnesses.AsNoTracking();
        if (request.Key is not null)
        {
            var key = ReadableTextVersions.ValidateKey(request.Key, "witness");
            query = query.Where(w => w.Key == key);
        }

        var witnesses = (await query.ToListAsync(cancellationToken)).OrderBy(w => w.Key, StringComparer.Ordinal).ToList();
        if (request.Key is not null && witnesses.Count == 0)
        {
            throw new NotFoundException($"Witness '{request.Key}' is not recorded.");
        }

        var ids = witnesses.Select(w => w.Id).ToList();
        var holdings = await DisplayableHoldings(db).Where(h => ids.Contains(h.WitnessId)).ToListAsync(cancellationToken);
        var claims = await DisplayableDateClaims(db).Where(c => ids.Contains(c.WitnessId)).ToListAsync(cancellationToken);
        var transcriptions = await (
                from textVersion in db.TextVersions.AsNoTracking()
                    .Where(t => t.Kind == TextVersionKind.Transcription && t.WitnessId != null && ids.Contains(t.WitnessId.Value))
                from revision in db.Revisions.AsNoTracking()
                    .Where(r => r.Id == textVersion.CurrentRevisionId && r.Status == TextVersionRevisionStatus.Published)
                from datasetVersion in db.DatasetVersions.AsNoTracking().Where(v => v.Id == revision.DatasetVersionId)
                where db.UsageVerdicts.Any(u =>
                    u.DatasetId == datasetVersion.DatasetId && u.Use == ReadableTextVersions.ReadingUse && u.Outcome == UsageVerdictOutcome.Allowed)
                select new { WitnessId = textVersion.WitnessId!.Value, textVersion.Key })
            .ToListAsync(cancellationToken);

        // One query for every cited reference: holdings' citations, then each claim's citations and status citations.
        var orderedHoldings = holdings.OrderBy(h => h.Position).ThenBy(h => h.Key, StringComparer.Ordinal).ToList();
        var orderedClaims = claims.OrderBy(c => c.Key, StringComparer.Ordinal).ToList();
        var lists = orderedHoldings.Select(h => Ordered(h.Citations))
            .Concat(orderedClaims.SelectMany(c => new[] { Ordered(c.Claim.Citations), Ordered(c.Claim.StatusCitations) }))
            .ToList();
        var citationDtos = await CitationValues.ToDtosAsync(db, lists.SelectMany(l => l).ToList(), cancellationToken);
        var offset = 0;
        var holdingDtos = new Dictionary<Guid, WitnessHoldingDto>();
        foreach (var holding in orderedHoldings)
        {
            var citations = citationDtos.Skip(offset).Take(holding.Citations.Count).ToList();
            offset += holding.Citations.Count;
            holdingDtos[holding.Id] = new WitnessHoldingDto(
                holding.Key, holding.Position, holding.Extent.ToString(), holding.Institution, holding.Place, holding.Shelfmark,
                holding.Contents, Verification(holding.VerificationLevel, holding.CheckedOn, holding.VerificationBasis), citations,
                holding.DecisionReference);
        }

        var claimDtos = new Dictionary<Guid, WitnessDateClaimDto>();
        foreach (var dateClaim in orderedClaims)
        {
            var claim = dateClaim.Claim;
            var citations = citationDtos.Skip(offset).Take(claim.Citations.Count).ToList();
            var statusCitations = citationDtos.Skip(offset + claim.Citations.Count).Take(claim.StatusCitations.Count).ToList();
            offset += claim.Citations.Count + claim.StatusCitations.Count;
            claimDtos[dateClaim.Id] = new WitnessDateClaimDto(
                dateClaim.Key, claim.EventType.ToString(), DatingReads.Date(claim.Date), claim.ClaimType.ToString(), claim.Basis.ToString(),
                new DatingStatusDto(claim.Status.ToString(), statusCitations),
                Verification(claim.VerificationLevel, claim.CheckedOn, claim.VerificationBasis), citations, dateClaim.DecisionReference);
        }

        return new WitnessRecordsDto(witnesses.Select(w =>
        {
            var held = orderedHoldings.Where(h => h.WitnessId == w.Id).Select(h => holdingDtos[h.Id]).ToList();
            var dated = orderedClaims.Where(c => c.WitnessId == w.Id).Select(c => claimDtos[c.Id]).ToList();
            return new WitnessRecordDto(
                w.Key, w.Siglum, w.SiglumSystem, w.Designation, IdentityBasis(w),
                transcriptions.Where(t => t.WitnessId == w.Id).Select(t => t.Key).Order(StringComparer.Ordinal).ToList(),
                held.Count == 0, held, dated.Count == 0, dated, "NotRecorded");
        }).ToList());
    }

    /// <summary>The holdings that are served: levels V and VA only (DOMAIN_MODEL §6.10). Shared with the witness passage.</summary>
    internal static IQueryable<WitnessHolding> DisplayableHoldings(IAppDbContext db) =>
        db.WitnessHoldings.AsNoTracking()
            .Where(h => h.VerificationLevel == VerificationLevel.Verified || h.VerificationLevel == VerificationLevel.VerifiedFromArchive);

    /// <summary>The production date claims that are served: levels V and VA only (DOMAIN_MODEL §6.10). Shared with the witness passage.</summary>
    internal static IQueryable<WitnessDateClaim> DisplayableDateClaims(IAppDbContext db) =>
        db.WitnessDateClaims.AsNoTracking()
            .Where(c => c.Claim.VerificationLevel == VerificationLevel.Verified || c.Claim.VerificationLevel == VerificationLevel.VerifiedFromArchive);

    /// <summary>The recorded identity basis, attributed to the witness's registration (the stored text is immutable and never rewritten).</summary>
    internal static WitnessIdentityBasisDto IdentityBasis(Witness witness) =>
        new(WitnessIdentityBasisDto.Registration, witness.IdentityBasis);

    private static List<Citation> Ordered(IReadOnlyList<Citation> citations) => citations.OrderBy(c => c.Position).ToList();

    private static DatingVerificationDto Verification(VerificationLevel level, DateOnly checkedOn, string basis) =>
        DateClaim.IsDisplayableLevel(level)
            ? new DatingVerificationDto(VerificationLevels.Code(level), checkedOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), basis)
            : throw new InvalidOperationException("A witness record that is not displayable reached the read contract.");
}
