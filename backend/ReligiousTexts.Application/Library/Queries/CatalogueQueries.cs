using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Corpus;
using ReligiousTexts.Application.Contracts.Library;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Application.Library.Queries;

/// <summary>Every recorded tradition, ordered by key, with its name for the UI language <paramref name="Lang"/>.</summary>
/// <remarks>Traditions are listed whether or not any of their works is readable: they are catalogue metadata, not text.</remarks>
public sealed record GetTraditions(string? Lang) : IQuery<IReadOnlyList<TraditionSummaryDto>>;

/// <summary>
/// One tradition with the works the catalogue lists under it. A work is included only when at least one of its text
/// versions is readable, and only the readable versions are returned (the rights-aware selection of the reader).
/// </summary>
public sealed record GetTradition(string Key, string? Lang) : IQuery<TraditionDetailsDto>;

/// <summary>
/// One work with its traditions and its readable text versions. A work without a readable version is reported exactly
/// like an unknown one (404), as the text-version API does for an unreadable version.
/// </summary>
public sealed record GetWork(string Key, string? Lang) : IQuery<WorkDetailsDto>;

internal sealed class GetTraditionsHandler(IAppDbContext db) : IRequestHandler<GetTraditions, IReadOnlyList<TraditionSummaryDto>>
{
    public async Task<IReadOnlyList<TraditionSummaryDto>> Handle(GetTraditions request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var traditions = await db.Traditions.AsNoTracking().ToListAsync(cancellationToken);

        return traditions
            .OrderBy(t => t.Key, StringComparer.Ordinal)
            .Select(t => new TraditionSummaryDto(t.Key, LocalizedValues.Choose(t.Names, lang)))
            .ToList();
    }
}

internal sealed class GetTraditionHandler(IAppDbContext db) : IRequestHandler<GetTradition, TraditionDetailsDto>
{
    public async Task<TraditionDetailsDto> Handle(GetTradition request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var key = ReadableTextVersions.ValidateKey(request.Key, "tradition");
        var tradition = await db.Traditions.AsNoTracking().SingleOrDefaultAsync(t => t.Key == key, cancellationToken)
            ?? throw new NotFoundException($"Tradition '{key}' does not exist.");

        var associations = await db.WorkTraditionAssociations.AsNoTracking()
            .Where(a => a.TraditionId == tradition.Id)
            .ToDictionaryAsync(a => a.WorkId, cancellationToken);
        var workIds = associations.Keys.ToList();

        // One query for the readable versions of all associated works, then the fixed set of summary queries: no query
        // per work or per version.
        var rows = await ReadableTextVersions.Query(db)
            .Where(r => workIds.Contains(r.TextVersion.WorkId))
            .ToListAsync(cancellationToken);
        var summaries = await ReadableTextVersions.SummariesAsync(db, rows, lang, cancellationToken);

        var works = rows
            .Zip(summaries, (row, summary) => (row.TextVersion.WorkId, Summary: summary))
            .GroupBy(x => x.WorkId)
            .Select(group =>
            {
                var versions = ReadableTextVersions.InWorkOrder(group.Select(x => x.Summary));
                var first = versions[0];
                return new TraditionWorkDto(first.WorkKey, first.WorkTitle, Association(associations[group.Key]), versions);
            })
            .OrderBy(w => w.WorkKey, StringComparer.Ordinal)
            .ToList();

        return new TraditionDetailsDto(tradition.Key, LocalizedValues.Choose(tradition.Names, lang), tradition.DecisionReference, works);
    }

    internal static CatalogueAssociationDto Association(WorkTraditionAssociation association) =>
        new(association.Origin.ToString(), association.DecisionReference);
}

internal sealed class GetWorkHandler(IAppDbContext db) : IRequestHandler<GetWork, WorkDetailsDto>
{
    public async Task<WorkDetailsDto> Handle(GetWork request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var key = ReadableTextVersions.ValidateKey(request.Key, "work");
        var notFound = new NotFoundException($"Work '{key}' does not exist or has no version available for reading.");

        var work = await db.Works.AsNoTracking().SingleOrDefaultAsync(w => w.Key == key, cancellationToken) ?? throw notFound;
        var rows = await ReadableTextVersions.Query(db)
            .Where(r => r.TextVersion.WorkId == work.Id)
            .ToListAsync(cancellationToken);
        if (rows.Count == 0)
        {
            throw notFound;
        }

        var versions = ReadableTextVersions.InWorkOrder(await ReadableTextVersions.SummariesAsync(db, rows, lang, cancellationToken));

        var associations = await db.WorkTraditionAssociations.AsNoTracking()
            .Where(a => a.WorkId == work.Id)
            .ToDictionaryAsync(a => a.TraditionId, cancellationToken);
        var traditionIds = associations.Keys.ToList();
        var traditions = await db.Traditions.AsNoTracking()
            .Where(t => traditionIds.Contains(t.Id))
            .ToListAsync(cancellationToken);

        // The collections the work is a direct member of (M07-B). None of them is chosen as the work's parent.
        var memberships = await db.CollectionMembers.AsNoTracking()
            .Where(m => m.WorkId == work.Id)
            .ToListAsync(cancellationToken);
        var collectionIds = memberships.Select(m => m.CollectionId).ToList();
        var collections = await db.Collections.AsNoTracking()
            .Where(c => collectionIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        // The work's canonical reference scheme (M07-C), when one is recorded.
        var assignment = await db.WorkCanonicalSchemes.AsNoTracking().SingleOrDefaultAsync(a => a.WorkId == work.Id, cancellationToken);
        var scheme = assignment is null
            ? null
            : await db.ReferenceSchemes.AsNoTracking().SingleAsync(s => s.Id == assignment.SchemeId, cancellationToken);

        return new WorkDetailsDto(
            work.Key,
            ReadableTextVersions.ChooseTitle(work, lang),
            traditions
                .OrderBy(t => t.Key, StringComparer.Ordinal)
                .Select(t => new WorkTraditionDto(
                    t.Key, LocalizedValues.Choose(t.Names, lang), GetTraditionHandler.Association(associations[t.Id])))
                .ToList(),
            versions,
            memberships
                .Select(m => (Member: m, Collection: collections[m.CollectionId]))
                .OrderBy(x => x.Collection.Key, StringComparer.Ordinal)
                .Select(x => new WorkCollectionDto(
                    x.Collection.Key, LocalizedValues.Choose(x.Collection.Names, lang), x.Member.Position, x.Member.Label,
                    CollectionReads.Membership(x.Member)))
                .ToList(),
            scheme is null
                ? null
                : new WorkCanonicalSchemeDto(
                    scheme.Key, scheme.Syntax.ToString(), assignment!.LocusPrefix,
                    new CatalogueAssociationDto(assignment.Origin.ToString(), assignment.DecisionReference)));
    }
}
