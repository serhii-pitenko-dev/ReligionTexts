using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Sources;

internal static class DatasetLoading
{
    /// <summary>Loads a dataset aggregate with everything its rights and acquisition rules need (tracked).</summary>
    /// <remarks>
    /// One query (Application has no relational EF Core for split queries). The aggregate is small: a few versions,
    /// files, evaluations and authorizations and nine verdicts.
    /// </remarks>
    public static Task<Dataset?> LoadAggregateAsync(this IAppDbContext db, string key, CancellationToken cancellationToken) =>
        db.Datasets
            .Include(d => d.Versions).ThenInclude(v => v.Files)
            .Include(d => d.RightsEvaluations)
            .Include(d => d.Authorizations)
            .Include(d => d.Verdicts)
            .SingleOrDefaultAsync(d => d.Key == key, cancellationToken);
}
