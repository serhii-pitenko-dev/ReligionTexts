using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Application.Library.Queries;

/// <summary>Every recorded reference scheme, ordered by key (M07-C). Schemes are citation metadata, not text.</summary>
public sealed record GetReferenceSchemes(string? Lang) : IQuery<IReadOnlyList<ReferenceSchemeDto>>;

/// <summary>One reference scheme with its levels.</summary>
public sealed record GetReferenceScheme(string Key, string? Lang) : IQuery<ReferenceSchemeDto>;

/// <summary>
/// The locators of a text version's current revision (M07-C), only when the text version is readable (the reader's
/// rights-aware selection): otherwise 404, as for its text. <paramref name="Scheme"/> defaults to the work's canonical
/// scheme; <paramref name="Division"/> limits the locators to one division (ordinal from 1).
/// </summary>
public sealed record GetSegmentLocators(string Key, string? Scheme, int? Division) : IQuery<SegmentLocatorsDto>;

internal static class ReferenceSchemeReads
{
    public static ReferenceSchemeDto ToDto(ReferenceScheme scheme, string? lang) => new(
        scheme.Key,
        scheme.Syntax.ToString(),
        scheme.Levels.OrderBy(l => l.Depth).Select(l => new ReferenceSchemeLevelDto(l.Depth, l.Key, LocalizedValues.Choose(l.Names, lang))).ToList(),
        scheme.DecisionReference);
}

internal sealed class GetReferenceSchemesHandler(IAppDbContext db) : IRequestHandler<GetReferenceSchemes, IReadOnlyList<ReferenceSchemeDto>>
{
    public async Task<IReadOnlyList<ReferenceSchemeDto>> Handle(GetReferenceSchemes request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var schemes = await db.ReferenceSchemes.AsNoTracking().Include(s => s.Levels).ToListAsync(cancellationToken);
        return schemes.OrderBy(s => s.Key, StringComparer.Ordinal).Select(s => ReferenceSchemeReads.ToDto(s, lang)).ToList();
    }
}

internal sealed class GetReferenceSchemeHandler(IAppDbContext db) : IRequestHandler<GetReferenceScheme, ReferenceSchemeDto>
{
    public async Task<ReferenceSchemeDto> Handle(GetReferenceScheme request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var key = ReadableTextVersions.ValidateKey(request.Key, "reference scheme");
        var scheme = await db.ReferenceSchemes.AsNoTracking().Include(s => s.Levels).SingleOrDefaultAsync(s => s.Key == key, cancellationToken)
            ?? throw new NotFoundException($"Reference scheme '{key}' does not exist.");
        return ReferenceSchemeReads.ToDto(scheme, lang);
    }
}

internal sealed class GetSegmentLocatorsHandler(IAppDbContext db) : IRequestHandler<GetSegmentLocators, SegmentLocatorsDto>
{
    public async Task<SegmentLocatorsDto> Handle(GetSegmentLocators request, CancellationToken cancellationToken)
    {
        if (request.Division is < 1)
        {
            throw RequestValidationException.For("division", "A division is an ordinal from 1.");
        }

        var schemeKey = request.Scheme is null ? null
            : string.IsNullOrWhiteSpace(request.Scheme) || request.Scheme.Length > 200
                ? throw RequestValidationException.For("scheme", "A reference scheme key, when given, is not blank and has at most 200 characters.")
                : request.Scheme;
        var readable = await ReadableTextVersions.GetAsync(db, request.Key, cancellationToken);
        var textVersionKey = readable.TextVersion.Key;

        ReferenceScheme? scheme;
        if (schemeKey is null)
        {
            var assignment = await db.WorkCanonicalSchemes.AsNoTracking().SingleOrDefaultAsync(a => a.WorkId == readable.TextVersion.WorkId, cancellationToken);
            scheme = assignment is null ? null : await db.ReferenceSchemes.AsNoTracking().SingleOrDefaultAsync(s => s.Id == assignment.SchemeId, cancellationToken);
            if (scheme is null)
            {
                throw new NotFoundException($"Text version '{textVersionKey}' has no locators: its work has no canonical reference scheme.");
            }
        }
        else
        {
            scheme = await db.ReferenceSchemes.AsNoTracking().SingleOrDefaultAsync(s => s.Key == schemeKey, cancellationToken)
                ?? throw new NotFoundException($"Reference scheme '{schemeKey}' does not exist.");
        }

        var revisionId = readable.Revision.Id;
        var set = await db.SegmentLocatorSets.AsNoTracking().SingleOrDefaultAsync(s => s.RevisionId == revisionId && s.SchemeId == scheme.Id, cancellationToken)
            ?? throw new NotFoundException($"Text version '{textVersionKey}' has no locators recorded in reference scheme '{scheme.Key}'.");

        if (request.Division is { } ordinal
            && !await db.Divisions.AsNoTracking().AnyAsync(d => d.RevisionId == revisionId && d.Ordinal == ordinal, cancellationToken))
        {
            throw new NotFoundException($"Text version '{textVersionKey}' has no division {ordinal}.");
        }

        // The segment's text is never selected.
        var locators = await (
                from locator in db.SegmentLocators.AsNoTracking().Where(l => l.SetId == set.Id)
                join segment in db.Segments.AsNoTracking() on locator.SegmentId equals segment.Id
                join division in db.Divisions.AsNoTracking() on segment.DivisionId equals division.Id
                where request.Division == null || division.Ordinal == request.Division
                orderby locator.SortKey
                select new SegmentLocatorDto(
                    segment.Key, division.Ordinal, segment.Sequence, locator.SourceLabel, locator.LocatorVerbatim, locator.LocusPath, locator.SortKey))
            .ToListAsync(cancellationToken);

        return new SegmentLocatorsDto(
            textVersionKey, scheme.Key, scheme.Syntax.ToString(), set.Method.ToString(), set.MethodVersion, set.LocatorCount, set.Digest,
            request.Division, locators);
    }
}
