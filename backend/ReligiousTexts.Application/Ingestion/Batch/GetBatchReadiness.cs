using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Files;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Sources;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Ingestion;
using ReligiousTexts.Domain.Sources;

using ReligiousTexts.Application.Library.Curation;

namespace ReligiousTexts.Application.Ingestion.Batch;

/// <summary>
/// The state of every entry of the curated batch manifest against the curated profiles and the database (<c>batch
/// readiness</c>): read-only; nothing is downloaded, parsed or written.
/// </summary>
public sealed record GetBatchReadiness : IQuery<BatchReadiness>;

/// <param name="Release">The state of the curated release scope, or null when the manifest curates none.</param>
public sealed record BatchReadiness(string Batch, string Title, IReadOnlyList<BatchEntryReadiness> Entries, ReleaseReadiness? Release = null);

/// <summary>
/// The curated release scope against the entries (M08, Bridge run 20261120-004): <paramref name="Complete"/> is true only
/// when every listed entry exists once, is Authorized and is <c>up-to-date</c> (its newest dataset version is published).
/// </summary>
/// <param name="States">The number of listed entries in each readiness state.</param>
/// <param name="Problems">Why the scope is not complete: unknown, repeated, unauthorized or not up-to-date entries.</param>
public sealed record ReleaseReadiness(
    string Key, string Basis, IReadOnlyList<string> Entries, IReadOnlyDictionary<string, int> States, bool Complete, IReadOnlyList<string> Problems);

/// <param name="State">
/// <c>up-to-date</c> (the newest dataset version is published), <c>ready-to-import</c>, <c>held-awaiting-decision</c>,
/// <c>rejected</c> (the owner rejected a revision of exactly the newest input; a new input is needed),
/// <c>import-active</c>, <c>not-acquired</c>, <c>not-registered</c>, <c>storage-not-allowed</c>, <c>file-missing</c>,
/// <c>inconsistent</c> (manifest and profile disagree), or the manifest status for entries that may not be imported
/// (<c>pending</c>, <c>deferred</c>, <c>blocked</c>, <c>excluded</c>).
/// </param>
/// <param name="OwnerDecisionsNeeded">
/// The owner decisions still missing before the entry can be imported and read: dataset uses without an owner
/// authorization (a recorded terms evaluation is not one) and an import scope that is not authorized.
/// </param>
/// <param name="TechnicalStepsNeeded">
/// The technical work still missing, kept apart from the decisions: what is not established in the profile, the
/// acquisition, the expected coverage and a curated locator mapping for a work that has a canonical reference scheme.
/// </param>
public sealed record BatchEntryReadiness(
    string Key,
    string Candidate,
    string Dataset,
    string? Profile,
    string Status,
    string State,
    string Reference,
    int? DatasetVersions,
    Guid? NewestDatasetVersion,
    Guid? PublishedRevision,
    string? PublishedContentDigest,
    Guid? HeldRevision,
    Guid? ActiveJob,
    string? LastJob,
    IReadOnlyList<string> Findings,
    IReadOnlyList<string> OwnerDecisionsNeeded,
    IReadOnlyList<string> TechnicalStepsNeeded);

internal sealed class GetBatchReadinessHandler(
    IAppDbContext db, ICuratedBatchManifest manifest, ICuratedSourceCatalog catalog, IFileStore files, SourceAdapters adapters,
    ICuratedReferenceSchemesSource referenceSchemes)
    : IRequestHandler<GetBatchReadiness, BatchReadiness>
{
    public async Task<BatchReadiness> Handle(GetBatchReadiness request, CancellationToken cancellationToken)
    {
        var batch = manifest.Load();
        var entries = new List<BatchEntryReadiness>();
        foreach (var entry in batch.Entries)
        {
            entries.Add(await AssessAsync(entry, cancellationToken));
        }

        return new BatchReadiness(batch.Key, batch.Title, entries, batch.Release is { } release ? Release(release, batch, entries) : null);
    }

    private static ReleaseReadiness Release(CuratedBatchRelease release, CuratedBatch batch, IReadOnlyList<BatchEntryReadiness> entries)
    {
        var problems = new List<string>();
        if (release.Entries.Count == 0)
        {
            problems.Add("The release scope lists no entry.");
        }

        foreach (var repeated in release.Entries.GroupBy(k => k, StringComparer.Ordinal).Where(g => g.Count() > 1))
        {
            problems.Add($"Entry '{repeated.Key}' is listed {repeated.Count()} times.");
        }

        var listed = new List<BatchEntryReadiness>();
        foreach (var key in release.Entries.Distinct(StringComparer.Ordinal))
        {
            var curated = batch.Entries.Where(e => e.Key == key).ToList();
            var readiness = entries.FirstOrDefault(e => e.Key == key);
            if (curated.Count != 1 || readiness is null)
            {
                problems.Add($"Entry '{key}' is not exactly one entry of the batch.");
                continue;
            }

            listed.Add(readiness);
            if (curated[0].Status != BatchEntryStatus.Authorized)
            {
                problems.Add($"Entry '{key}' is {curated[0].Status}; a release entry is Authorized.");
            }
            else if (readiness.State != "up-to-date")
            {
                problems.Add($"Entry '{key}' is {readiness.State}, not up-to-date.");
            }
        }

        var states = listed.GroupBy(e => e.State, StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        return new ReleaseReadiness(release.Key, release.Basis, release.Entries, states, problems.Count == 0, problems);
    }

    private async Task<BatchEntryReadiness> AssessAsync(CuratedBatchEntry entry, CancellationToken cancellationToken)
    {
        var findings = new List<string>();
        var profile = entry.Profile is null ? null : catalog.FindImportProfile(entry.Profile);
        if (entry.Profile is not null && profile is null)
        {
            findings.Add($"Profile '{entry.Profile}' is not defined in the curated sources.");
        }

        if (profile is { } p)
        {
            var authorized = p.Profile.Scope.Status == ImportScopeStatus.Authorized;
            if (authorized != (entry.Status == BatchEntryStatus.Authorized))
            {
                findings.Add($"The manifest says {entry.Status}, the curated profile's scope says {p.Profile.Scope.Status}.");
            }

            if (p.Source.Key != entry.Dataset)
            {
                findings.Add($"The profile belongs to dataset '{p.Source.Key}', not '{entry.Dataset}'.");
            }

            if (adapters.Find(p.Profile.AdapterId) is not { } profileAdapter
                || (p.Profile.AdapterVersion is { } pinned && !profileAdapter.Versions.Contains(pinned, StringComparer.Ordinal)))
            {
                findings.Add($"The profile needs adapter '{p.Profile.AdapterId}' version {p.Profile.AdapterVersion}; this build has " +
                    $"{adapters.Describe()}.");
            }
        }

        var dataset = await db.LoadAggregateAsync(entry.Dataset, cancellationToken);
        var versions = dataset?.Versions.Count;
        var newest = dataset is { Versions.Count: > 0 } ? ImportInput.NewestVersion(dataset) : null;
        Guid? published = null, held = null, activeJob = null;
        string? publishedDigest = null, lastJob = null;
        var upToDate = false;
        var rejected = false;
        if (profile is { } q)
        {
            var textVersion = await db.TextVersions.AsNoTracking().SingleOrDefaultAsync(t => t.Key == q.Profile.TextVersionKey, cancellationToken);
            if (textVersion is not null)
            {
                published = textVersion.CurrentRevisionId;
                var current = published is null ? null : await db.Revisions.AsNoTracking().SingleAsync(r => r.Id == published, cancellationToken);
                publishedDigest = current?.ContentDigest;
                held = await db.Revisions.AsNoTracking()
                    .Where(r => r.TextVersionId == textVersion.Id && r.Status == TextVersionRevisionStatus.Validated)
                    .Select(r => (Guid?)r.Id).SingleOrDefaultAsync(cancellationToken);
                if (newest is not null && ImportInput.Unestablished(q.Profile).Count == 0 && adapters.Find(q.Profile.AdapterId) is { } adapter
                    && adapter.Versions.Contains(q.Profile.AdapterVersion!, StringComparer.Ordinal))
                {
                    var configuration = ImportInput.Configuration(q.Profile, adapter, newest, newest.Files.Single());
                    if (current is not null)
                    {
                        var run = await db.ImportRuns.AsNoTracking().SingleAsync(r => r.Id == current.ImportRunId, cancellationToken);
                        upToDate = ImportInput.SameConfiguration(run.Configuration, configuration);
                    }

                    // A revision of exactly this input that the owner rejected (discarded after validation, so with a digest).
                    var rejectedConfigurations = await db.Revisions.AsNoTracking()
                        .Where(r => r.TextVersionId == textVersion.Id && r.Status == TextVersionRevisionStatus.Discarded
                            && r.ContentDigest != null && r.DatasetVersionId == newest.Id)
                        .Join(db.ImportRuns.AsNoTracking(), r => r.ImportRunId, run => run.Id, (r, run) => run.Configuration)
                        .ToListAsync(cancellationToken);
                    rejected = rejectedConfigurations.Any(c => ImportInput.SameConfiguration(c, configuration));
                }
            }

            var jobs = await db.ImportJobs.AsNoTracking().Where(j => j.ProfileKey == q.Profile.Key)
                .OrderByDescending(j => j.CreatedAt).Take(1).ToListAsync(cancellationToken);
            if (jobs is [var job])
            {
                activeJob = job.IsActive ? job.Id : null;
                lastJob = $"{job.Id}: {job.Status}{(job.Outcome is { } o ? $" ({o})" : "")}, attempt {job.Attempts} of {job.MaxAttempts}";
            }
        }

        if (newest is not null)
        {
            var file = newest.Files.Single();
            if (entry.Status == BatchEntryStatus.Authorized && !files.Exists(file.StorageKey))
            {
                findings.Add($"The stored file {file.StorageKey} of the newest dataset version is missing.");
            }
        }

        var storageAllowed = dataset?.Verdicts.Any(v => v.Use == UsageType.LocalStorage && v.Outcome == UsageVerdictOutcome.Allowed) ?? false;
        var state = entry.Status switch
        {
            BatchEntryStatus.Pending => "pending",
            BatchEntryStatus.Deferred => "deferred",
            BatchEntryStatus.Blocked => "blocked",
            BatchEntryStatus.Excluded => "excluded",
            _ when findings.Count > 0 => "inconsistent",
            _ when dataset is null => "not-registered",
            _ when !storageAllowed => "storage-not-allowed",
            _ when newest is null => "not-acquired",
            _ when activeJob is not null => "import-active",
            _ when held is not null => "held-awaiting-decision",
            _ when upToDate => "up-to-date",
            _ when rejected => "rejected",
            _ => "ready-to-import",
        };

        var (decisions, steps) = Needed(entry, profile?.Profile, newest is not null);
        return new BatchEntryReadiness(entry.Key, entry.Candidate, entry.Dataset, entry.Profile, entry.Status.ToString(), state, entry.Reference,
            versions, newest?.Id, published, publishedDigest, held, activeJob, lastJob, findings, decisions, steps);
    }

    private (List<string> Decisions, List<string> Steps) Needed(CuratedBatchEntry entry, CuratedImportProfile? profile, bool acquired)
    {
        var decisions = new List<string>();
        var steps = new List<string>();
        if (entry.Status is BatchEntryStatus.Deferred or BatchEntryStatus.Blocked or BatchEntryStatus.Excluded)
        {
            decisions.Add($"{entry.Status}: {entry.Reference}");
            return (decisions, steps);
        }

        var source = catalog.Find(entry.Dataset);
        if (source is null)
        {
            decisions.Add($"A rights evaluation and the owner's authorization of the dataset's uses: {entry.Reference}");
            steps.Add("Prepare a curated source record and an import profile.");
            return (decisions, steps);
        }

        foreach (var use in new[] { UsageType.LocalStorage, UsageType.PrivateReading })
        {
            if (source.Authorizations.All(a => a.Use != use))
            {
                decisions.Add($"Authorize {use} for dataset '{source.Key}' (owner decision per dataset and use, D-084, D-094; the recorded terms evaluation is not an authorization).");
            }
        }

        if (profile is null)
        {
            steps.Add("Prepare an import profile.");
            return (decisions, steps);
        }

        if (profile.Scope.Status != ImportScopeStatus.Authorized)
        {
            decisions.Add($"Authorize the import scope of profile '{profile.Key}' (book {profile.BookCode} from dataset '{source.Key}').");
        }

        steps.AddRange(ImportInput.Unestablished(profile).Select(m => $"Establish {m}."));
        if (!acquired)
        {
            steps.Add($"Acquire the package {source.Package.Url} (refused until LocalStorage is authorized).");
        }

        if (profile.ExpectedCoverage.Chapters is null || profile.ExpectedCoverage.Verses is null)
        {
            steps.Add("Record the expected coverage (chapters, verses) from an independent recount of the acquired package.");
        }

        var schemes = referenceSchemes.Load();
        if (schemes.WorkSchemes.FirstOrDefault(w => w.Work == profile.WorkKey) is { } workScheme
            && schemes.LocatorMappings.All(m => m.TextVersion != profile.TextVersionKey))
        {
            steps.Add($"Add a curated locator mapping of '{profile.TextVersionKey}' in scheme '{workScheme.Scheme}' before the import, so that " +
                "its first publication records the segment locators.");
        }

        return (decisions, steps);
    }
}
