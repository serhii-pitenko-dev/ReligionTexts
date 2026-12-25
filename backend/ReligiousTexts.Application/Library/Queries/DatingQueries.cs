using System.Globalization;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Application.Sources.Citations;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Library.Queries;

/// <summary>
/// The displayable dating hypotheses of one work (M07-E). The work is described only when it has a readable text version,
/// as <c>GetWork</c> does; otherwise 404, exactly like an unknown work. A work without a displayable hypothesis is
/// returned as undated, with an empty list.
/// </summary>
public sealed record GetWorkDates(string Key, string? Lang) : IQuery<WorkDatesDto>;

/// <summary>
/// One displayable dating hypothesis by key. An RS hypothesis, an unknown key and a hypothesis of a work without a readable
/// version all answer the same 404.
/// </summary>
public sealed record GetDatingHypothesis(string Key, string? Lang) : IQuery<DatingHypothesisDto>;

internal static class DatingReads
{
    /// <summary>
    /// The display rule of DOMAIN_MODEL §6.10 as a database filter: only V and VA claims. Every read of dating hypotheses
    /// applies it in its query, so an RS claim is never loaded by a read endpoint (W-09). It names the admitted levels, so a
    /// level added later is excluded until the rule names it.
    /// </summary>
    public static readonly Expression<Func<DatingHypothesis, bool>> Displayable = h =>
        h.Claim.VerificationLevel == VerificationLevel.Verified || h.Claim.VerificationLevel == VerificationLevel.VerifiedFromArchive;

    /// <summary>The read contracts of <paramref name="hypotheses"/> of one work, in the given order. One query for all cited references.</summary>
    public static async Task<IReadOnlyList<DatingHypothesisDto>> ToDtosAsync(
        IAppDbContext db, Work work, IReadOnlyList<DatingHypothesis> hypotheses, string? lang, CancellationToken cancellationToken)
    {
        if (hypotheses.Any(h => !DateClaim.IsDisplayableLevel(h.Claim.VerificationLevel)))
        {
            // The queries filter in the database; this guards the mapping itself against a future caller that does not.
            throw new InvalidOperationException("A dating hypothesis that is not displayable reached the read contract.");
        }

        var lists = hypotheses
            .SelectMany(h => new[] { Ordered(h.Claim.Citations), Ordered(h.Claim.StatusCitations) })
            .ToList();
        var dtos = await CitationValues.ToDtosAsync(db, lists.SelectMany(l => l).ToList(), cancellationToken);
        var title = ReadableTextVersions.ChooseTitle(work, lang);

        var result = new List<DatingHypothesisDto>();
        var offset = 0;
        foreach (var hypothesis in hypotheses)
        {
            var claim = hypothesis.Claim;
            var citations = dtos.Skip(offset).Take(claim.Citations.Count).ToList();
            var statusCitations = dtos.Skip(offset + claim.Citations.Count).Take(claim.StatusCitations.Count).ToList();
            offset += claim.Citations.Count + claim.StatusCitations.Count;
            result.Add(new DatingHypothesisDto(
                hypothesis.Key,
                work.Key,
                title,
                claim.EventType.ToString(),
                Date(claim.Date),
                claim.ClaimType.ToString(),
                claim.Basis.ToString(),
                new DatingStatusDto(claim.Status.ToString(), statusCitations),
                new DatingVerificationDto(
                    VerificationLevels.Code(claim.VerificationLevel),
                    claim.CheckedOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    claim.VerificationBasis),
                citations,
                hypothesis.DecisionReference));
        }

        return result;
    }

    /// <summary>The order of a work's hypotheses: by event type, then by key. It states no preference among them.</summary>
    public static IReadOnlyList<DatingHypothesis> InWorkOrder(IEnumerable<DatingHypothesis> hypotheses) =>
        hypotheses.OrderBy(h => h.Claim.EventType).ThenBy(h => h.Key, StringComparer.Ordinal).ToList();

    /// <summary>A work is described only when one of its text versions is readable (as GetWork); otherwise null.</summary>
    public static async Task<Work?> ReadableWorkAsync(IAppDbContext db, Expression<Func<Work, bool>> which, CancellationToken cancellationToken)
    {
        var work = await db.Works.AsNoTracking()
            .Where(which)
            .SingleOrDefaultAsync(cancellationToken);
        return work is not null && await ReadableTextVersions.Query(db).AnyAsync(r => r.TextVersion.WorkId == work.Id, cancellationToken)
            ? work
            : null;
    }

    private static List<Citation> Ordered(IReadOnlyList<Citation> citations) => citations.OrderBy(c => c.Position).ToList();

    /// <summary>The read contract of a date (shared with the witness date claims, M08).</summary>
    internal static HistoricalDateDto Date(HistoricalDate date) => new(
        date.Kind.ToString(),
        Year(date.EarliestYear),
        Year(date.LatestYear),
        date.Precision?.ToString(),
        date.Circa,
        date.SourceExpression);

    private static HistoricalYearDto? Year(int? astronomical)
    {
        if (astronomical is not { } value)
        {
            return null;
        }

        var (year, era) = HistoricalYears.ToEra(value);
        return new HistoricalYearDto(value, year, era == Era.Bce ? "BCE" : "CE");
    }
}

internal sealed class GetWorkDatesHandler(IAppDbContext db) : IRequestHandler<GetWorkDates, WorkDatesDto>
{
    public async Task<WorkDatesDto> Handle(GetWorkDates request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var key = ReadableTextVersions.ValidateKey(request.Key, "work");
        var work = await DatingReads.ReadableWorkAsync(db, w => w.Key == key, cancellationToken)
            ?? throw new NotFoundException($"Work '{key}' does not exist or has no version available for reading.");

        var hypotheses = await db.DatingHypotheses.AsNoTracking()
            .Where(h => h.WorkId == work.Id)
            .Where(DatingReads.Displayable)
            .ToListAsync(cancellationToken);
        var dtos = await DatingReads.ToDtosAsync(db, work, DatingReads.InWorkOrder(hypotheses), lang, cancellationToken);
        return new WorkDatesDto(work.Key, ReadableTextVersions.ChooseTitle(work, lang), dtos.Count == 0, dtos);
    }
}

internal sealed class GetDatingHypothesisHandler(IAppDbContext db) : IRequestHandler<GetDatingHypothesis, DatingHypothesisDto>
{
    public async Task<DatingHypothesisDto> Handle(GetDatingHypothesis request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var key = ReadableTextVersions.ValidateKey(request.Key, "dating hypothesis");
        var notFound = new NotFoundException($"Dating hypothesis '{key}' does not exist or is not available for display.");

        var hypothesis = await db.DatingHypotheses.AsNoTracking()
            .Where(DatingReads.Displayable)
            .SingleOrDefaultAsync(h => h.Key == key, cancellationToken) ?? throw notFound;
        var work = await DatingReads.ReadableWorkAsync(db, w => w.Id == hypothesis.WorkId, cancellationToken) ?? throw notFound;
        return (await DatingReads.ToDtosAsync(db, work, [hypothesis], lang, cancellationToken))[0];
    }
}
