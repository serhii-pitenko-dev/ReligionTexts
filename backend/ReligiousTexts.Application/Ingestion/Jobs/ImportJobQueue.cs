using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Sources;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Ingestion;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Ingestion.Jobs;

/// <param name="Joined">True when an active job with the same input already existed and is returned instead of a new one.</param>
public sealed record EnqueuedJob(Guid JobId, string ProfileKey, Guid DatasetVersionId, string IdempotencyKey, ImportJobStatus Status, bool Joined);

/// <summary>
/// Creates import jobs (M08). The checks that need nothing but the curated record and the stored rights run here, before
/// a job exists: an unknown profile, a profile whose scope the owner has not authorized, a missing dataset version and a
/// denied local storage are refused without a job. A second request for the same input while a job is active joins it.
/// </summary>
internal sealed class ImportJobQueue(
    IAppDbContext db,
    ICuratedSourceCatalog catalog,
    SourceAdapters adapters,
    ImportJobOptions options,
    TimeProvider clock)
{
    public async Task<EnqueuedJob> EnqueueAsync(string profileKey, string requestedBy, CancellationToken cancellationToken)
    {
        var (source, profile) = catalog.FindImportProfile(profileKey)
            ?? throw new NotFoundException($"Import profile '{profileKey}' is not defined in the curated sources.");
        ImportInput.EnsureScopeAuthorized(profile);
        var adapter = adapters.For(profile);
        ImportInput.EnsureAdapter(profile, adapter);

        var dataset = await db.LoadAggregateAsync(source.Key, cancellationToken)
            ?? throw new DomainRuleException($"Dataset '{source.Key}' is not registered. Run 'acquire {source.Key}' first.");
        dataset.EnsureAllowed(UsageType.LocalStorage);
        var version = ImportInput.NewestVersion(dataset);
        var configuration = ImportInput.Configuration(profile, adapter, version, version.Files.Single());
        var key = ImportInput.IdempotencyKey(configuration);

        for (var round = 0; round < 2; round++)
        {
            var active = await db.ImportJobs.AsNoTracking()
                .SingleOrDefaultAsync(j => j.ProfileKey == profile.Key && (j.Status == ImportJobStatus.Queued || j.Status == ImportJobStatus.Running), cancellationToken);
            if (active is not null)
            {
                return active.IdempotencyKey == key
                    ? new EnqueuedJob(active.Id, active.ProfileKey, active.DatasetVersionId, active.IdempotencyKey, active.Status, Joined: true)
                    : throw new DomainRuleException(
                        $"Import job {active.Id} for profile '{profile.Key}' is {active.Status} with another input (dataset version " +
                        $"{active.DatasetVersionId}). Wait for it to finish or cancel it (jobs cancel {active.Id}). Nothing was queued.");
            }

            var now = clock.GetUtcNow();
            var job = ImportJob.Enqueue(profile.Key, version.Id, key, configuration, options.MaxAttempts, requestedBy, now);
            db.ImportJobs.Add(job);
            db.ImportJobEvents.Add(ImportJobEvent.Create(job.Id, now, ImportJobEventKind.Enqueued, null, null,
                $"Queued by '{requestedBy}' for dataset version {version.Id} (file {version.Files.Single().Sha256}); up to {options.MaxAttempts} attempts."));
            try
            {
                await db.SaveChangesAsync(cancellationToken);
                return new EnqueuedJob(job.Id, job.ProfileKey, job.DatasetVersionId, job.IdempotencyKey, job.Status, Joined: false);
            }
            catch (DbUpdateException) when (round == 0)
            {
                // Another request created the profile's active job at the same moment (unique index); join it.
                db.ChangeTracker.Clear();
            }
        }

        throw new DomainRuleException($"Could not queue or join an import job for '{profile.Key}'. Nothing was queued.");
    }
}
