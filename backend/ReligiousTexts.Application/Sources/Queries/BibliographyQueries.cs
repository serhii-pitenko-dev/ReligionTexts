using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Sources;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Sources.Queries;

/// <summary>
/// Every recorded bibliographic reference, ordered by key (M07-D). <paramref name="Lang"/> is validated as on the other
/// read endpoints, but bibliographic metadata is never localized, so the answer is the same in every UI language.
/// </summary>
public sealed record GetBibliographicReferences(string? Lang) : IQuery<IReadOnlyList<BibliographicReferenceDto>>;

/// <summary>One bibliographic reference by key, or 404.</summary>
public sealed record GetBibliographicReference(string Key, string? Lang) : IQuery<BibliographicReferenceDto>;

internal static class BibliographyReads
{
    public static BibliographicReferenceDto ToDto(BibliographicReference reference) => new(
        reference.Key,
        reference.Authors.OrderBy(a => a.Position).Select(a => a.Name).ToList(),
        reference.Title,
        reference.TitleLanguage.Value,
        reference.Container,
        reference.Volume,
        reference.Edition,
        reference.Year,
        reference.PageStart,
        reference.PageEnd,
        reference.Doi,
        reference.Links.OrderBy(l => l.Position).Select(l => new BibliographicLinkDto(l.Url, l.Label)).ToList(),
        new BibliographicVerificationDto(
            VerificationLevels.Code(reference.VerificationLevel),
            reference.CheckedOn.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            reference.VerificationBasis),
        reference.DecisionReference);
}

internal sealed class GetBibliographicReferencesHandler(IAppDbContext db)
    : IRequestHandler<GetBibliographicReferences, IReadOnlyList<BibliographicReferenceDto>>
{
    public async Task<IReadOnlyList<BibliographicReferenceDto>> Handle(GetBibliographicReferences request, CancellationToken cancellationToken)
    {
        ReadableTextVersions.ValidateLanguage(request.Lang);
        var references = await db.BibliographicReferences.AsNoTracking().ToListAsync(cancellationToken);
        return references.OrderBy(r => r.Key, StringComparer.Ordinal).Select(BibliographyReads.ToDto).ToList();
    }
}

internal sealed class GetBibliographicReferenceHandler(IAppDbContext db) : IRequestHandler<GetBibliographicReference, BibliographicReferenceDto>
{
    public async Task<BibliographicReferenceDto> Handle(GetBibliographicReference request, CancellationToken cancellationToken)
    {
        ReadableTextVersions.ValidateLanguage(request.Lang);
        var key = ReadableTextVersions.ValidateKey(request.Key, "bibliographic reference");
        var reference = await db.BibliographicReferences.AsNoTracking().SingleOrDefaultAsync(r => r.Key == key, cancellationToken)
            ?? throw new NotFoundException($"Bibliographic reference '{key}' does not exist.");
        return BibliographyReads.ToDto(reference);
    }
}
