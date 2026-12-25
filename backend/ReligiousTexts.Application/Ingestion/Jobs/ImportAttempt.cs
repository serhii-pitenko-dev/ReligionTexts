using System.Globalization;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Files;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Library.Commands;
using ReligiousTexts.Application.Sources;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Ingestion;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;
using ReligiousTexts.Domain.TextualHistory;

namespace ReligiousTexts.Application.Ingestion.Jobs;

/// <param name="Outcome">Published, Unchanged or Held.</param>
public sealed record AttemptResult(
    ImportJobOutcome Outcome,
    Guid ImportRunId,
    Guid RevisionId,
    string TextVersionKey,
    int DivisionCount,
    int SegmentCount,
    string ContentDigest,
    string SourceFileSha256,
    string Message);

/// <summary>
/// One attempt of an import job (TEXT_STORAGE_STRATEGY §9, ONION_CQRS_MODULES §7, R-37): recover, check, parse, validate,
/// write in checkpointed batches, verify the stored content, then publish (or hold) in one short transaction.
/// </summary>
/// <remarks>
/// <para>
/// <b>Fencing:</b> every write transaction starts by locking the job row under this attempt's lease token
/// (<see cref="IImportJobLeases.EnsureHeldAsync"/>). A worker whose lease expired and was taken over can therefore write
/// nothing more, and a takeover cannot happen in the middle of one of its transactions.
/// </para>
/// <para>
/// <b>Recovery:</b> an attempt first settles what earlier attempts left: runs still running are abandoned (checked
/// against the stored revisions), and an unfinished (<c>importing</c>) revision of the text version has its partial content
/// removed and is marked <c>discarded</c>. Then the import starts again from the stored source file. Resuming inside a
/// revision is not done: the run that created a revision is part of its provenance.
/// </para>
/// <para>
/// <b>Idempotency:</b> the same input (profile, adapter version, dataset version, file) already published or held gives
/// <c>Unchanged</c> without writing content. A different input for a text version that already has a published revision
/// is validated and <c>held</c>: the published revision stays current until the owner decides (<c>import publish</c>).
/// </para>
/// <para>
/// <b>Truthful outcome:</b> the publication (or hold), the run's success and the job's success share one transaction. A
/// lost commit response is resolved from the stored job and run, never from the error.
/// </para>
/// </remarks>
internal sealed class ImportAttempt(
    IAppDbContext db,
    ICuratedSourceCatalog catalog,
    IFileStore files,
    SourceAdapters adapters,
    IImportJobLeases leases,
    PublicationLocators locators,
    ImportJobOptions options,
    TimeProvider clock)
{
    public async Task<AttemptResult> RunAsync(ClaimedJob claim, string worker, CancellationToken cancellationToken)
    {
        var job = await db.ImportJobs.AsNoTracking().SingleAsync(j => j.Id == claim.JobId, cancellationToken);
        var (source, profile) = catalog.FindImportProfile(job.ProfileKey)
            ?? throw new DomainRuleException($"Import profile '{job.ProfileKey}' is no longer defined in the curated sources.");
        ImportInput.EnsureScopeAuthorized(profile);
        var adapter = adapters.For(profile);
        ImportInput.EnsureAdapter(profile, adapter);

        var dataset = await db.LoadAggregateAsync(source.Key, cancellationToken)
            ?? throw new DomainRuleException($"Dataset '{source.Key}' is not registered. Run 'acquire {source.Key}' first.");
        dataset.EnsureAllowed(UsageType.LocalStorage);
        var version = dataset.Versions.SingleOrDefault(v => v.Id == job.DatasetVersionId)
            ?? throw new DomainRuleException($"Dataset version {job.DatasetVersionId} of '{source.Key}' is not recorded.");
        var file = version.Files.Single();
        var configuration = ImportInput.Configuration(profile, adapter, version, file);
        if (!ImportInput.SameConfiguration(configuration, job.Configuration))
        {
            throw new DomainRuleException(
                $"The curated profile '{profile.Key}' or the adapter version changed after job {job.Id} was enqueued. The job " +
                "imports only the input it was created for; enqueue a new job.");
        }

        await RecoverAsync(claim, worker, profile, cancellationToken);

        if (await FindSameInputAsync(profile, configuration, cancellationToken) is { } same)
        {
            return await CompleteUnchangedAsync(claim, version, profile, configuration, file, same, cancellationToken);
        }

        var run = ImportRun.Start(version.Id, profile.Key, configuration, adapter.AdapterId, profile.AdapterVersion!, clock.GetUtcNow(), claim.JobId, claim.Attempt);
        await InTransactionAsync(claim, async () =>
        {
            db.ImportRuns.Add(run);
            await db.SaveChangesAsync(cancellationToken);
            await leases.CheckpointAsync(claim.JobId, claim.LeaseToken, ImportJobPhase.Preparing, null, null, null,
                $"Attempt {claim.Attempt}: import run {run.Id} started for dataset version {version.Id}.", cancellationToken);
        }, cancellationToken);

        try
        {
            await VerifyStoredFileAsync(file, cancellationToken);
            await CheckpointAsync(claim, ImportJobPhase.Parsing, null, null, null, cancellationToken);
            ParsedBook book;
            await using (var stream = files.OpenRead(file.StorageKey))
            {
                book = Transcriptions.Read(adapter, stream, profile);
            }

            Validate(book, profile);
            return await WriteAndPublishAsync(claim, dataset, version, run, profile, file, book, cancellationToken);
        }
        catch (Exception exception)
        {
            await RecordRunFailureAsync(run.Id, exception);
            throw;
        }
    }

    /// <summary>
    /// Removes the partial content of revisions that this job's attempts left unfinished and marks them discarded, when the
    /// job ends without a result. Does nothing if the lease is no longer held (the next holder recovers instead).
    /// </summary>
    public async Task DiscardOwnPartialAsync(ClaimedJob claim, string reason, CancellationToken cancellationToken)
    {
        db.ChangeTracker.Clear();
        var partial = await db.Revisions
            .Where(r => r.Status == TextVersionRevisionStatus.Importing
                && db.ImportRuns.Any(run => run.Id == r.ImportRunId && run.ImportJobId == claim.JobId))
            .Select(r => r.Id)
            .ToListAsync(cancellationToken);
        if (partial.Count == 0)
        {
            return;
        }

        await InTransactionAsync(claim, async () =>
        {
            foreach (var id in partial)
            {
                var removed = await DiscardPartialRevisionAsync(id, reason, cancellationToken);
                await leases.AddEventAsync(claim.JobId, ImportJobEventKind.PartialDiscarded, claim.Attempt, null,
                    $"Revision {id}: removed {removed.Segments} segments and {removed.Divisions} divisions of an unfinished import; marked discarded. {reason}",
                    cancellationToken);
            }
        }, cancellationToken);
    }

    /// <summary>Marks the run of an attempt failed from the stored state (its status is a concurrency token), never by assumption.</summary>
    private async Task RecordRunFailureAsync(Guid runId, Exception exception)
    {
        try
        {
            db.ChangeTracker.Clear();
            var stored = await db.ImportRuns.SingleAsync(r => r.Id == runId, CancellationToken.None);
            if (stored.Status != ImportRunStatus.Running)
            {
                return;
            }

            stored.Fail(ImportJobFailure.Describe(exception), clock.GetUtcNow());
            await db.SaveChangesAsync(CancellationToken.None);
        }
        catch (DbUpdateConcurrencyException)
        {
            // The publication's commit stored the run's success after all; the processor reads it from the job.
        }
        catch (Exception)
        {
            // The run stays running; the next attempt of the profile settles it from the stored revisions.
        }
        finally
        {
            db.ChangeTracker.Clear();
        }
    }

    private async Task RecoverAsync(ClaimedJob claim, string worker, CuratedImportProfile profile, CancellationToken cancellationToken)
    {
        var runs = await db.ImportRuns
            .Where(r => r.ConfigurationKey == profile.Key
                && (r.Status == ImportRunStatus.Running
                    || (r.Status != ImportRunStatus.Succeeded
                        && db.Revisions.Any(v => v.ImportRunId == r.Id && v.Status == TextVersionRevisionStatus.Published))))
            .Select(r => r.Id)
            .ToListAsync(cancellationToken);
        var textVersionId = await db.TextVersions.Where(t => t.Key == profile.TextVersionKey).Select(t => (Guid?)t.Id).SingleOrDefaultAsync(cancellationToken);
        var partial = textVersionId is null
            ? []
            : await db.Revisions
                .Where(r => r.TextVersionId == textVersionId && r.Status == TextVersionRevisionStatus.Importing)
                .Select(r => r.Id)
                .ToListAsync(cancellationToken);
        if (runs.Count == 0 && partial.Count == 0)
        {
            return;
        }

        // The lease is held: no other attempt of this profile can write any more (see the class remarks).
        await InTransactionAsync(claim, async () =>
        {
            foreach (var runId in runs)
            {
                var run = await db.ImportRuns.SingleAsync(r => r.Id == runId, cancellationToken);
                var revision = await db.Revisions.AsNoTracking()
                    .Where(v => v.ImportRunId == run.Id)
                    .Select(v => new { v.Id, v.Status, v.PublishedAt })
                    .SingleOrDefaultAsync(cancellationToken);
                if (revision is { Status: TextVersionRevisionStatus.Published or TextVersionRevisionStatus.Superseded })
                {
                    var counts = await CountAsync(revision.Id, cancellationToken);
                    run.ReconcilePublished(revision.Id, counts.Divisions, counts.Segments, revision.PublishedAt!.Value, clock.GetUtcNow());
                }
                else
                {
                    run.Abandon(
                        revision is null
                            ? $"Found unfinished by attempt {claim.Attempt} of job {claim.JobId} (its process stopped or lost its lease). " +
                              "Checked: no revision of this run is stored, so nothing of it was published."
                            : $"Found unfinished by attempt {claim.Attempt} of job {claim.JobId} (its process stopped or lost its lease). " +
                              $"Checked: its revision {revision.Id} is stored as {revision.Status} and was never published.",
                        clock.GetUtcNow());
                }
            }

            await db.SaveChangesAsync(cancellationToken);
            foreach (var id in partial)
            {
                var removed = await DiscardPartialRevisionAsync(id,
                    $"Unfinished import found by attempt {claim.Attempt} of job {claim.JobId}; the import restarts from the stored source file.",
                    cancellationToken);
                await leases.AddEventAsync(claim.JobId, ImportJobEventKind.PartialDiscarded, claim.Attempt, worker,
                    $"Revision {id}: removed {removed.Segments} segments and {removed.Divisions} divisions left by an interrupted attempt; marked discarded.",
                    cancellationToken);
            }

            if (runs.Count > 0)
            {
                await leases.AddEventAsync(claim.JobId, ImportJobEventKind.Recovered, claim.Attempt, worker,
                    $"Settled {runs.Count} earlier import run(s) of profile '{profile.Key}' from the stored revisions.", cancellationToken);
            }
        }, cancellationToken);
    }

    private async Task<(int Segments, int Divisions)> DiscardPartialRevisionAsync(Guid revisionId, string reason, CancellationToken cancellationToken)
    {
        // Content can be deleted only while the revision is importing (database trigger); segments first (foreign key).
        var segments = await db.Segments.Where(s => s.RevisionId == revisionId).ExecuteDeleteAsync(cancellationToken);
        var divisions = await db.Divisions.Where(d => d.RevisionId == revisionId).ExecuteDeleteAsync(cancellationToken);
        var revision = await db.Revisions.SingleAsync(r => r.Id == revisionId, cancellationToken);
        revision.Discard(reason);
        await db.SaveChangesAsync(cancellationToken);
        return (segments, divisions);
    }

    private sealed record SameInput(TextVersionRevision Revision, bool Held);

    /// <summary>The published or held revision of the text version that came from exactly this input, if any.</summary>
    private async Task<SameInput?> FindSameInputAsync(CuratedImportProfile profile, string configuration, CancellationToken cancellationToken)
    {
        var adapter = adapters.For(profile);
        var textVersion = await db.TextVersions.AsNoTracking().SingleOrDefaultAsync(t => t.Key == profile.TextVersionKey, cancellationToken);
        if (textVersion is null)
        {
            return null;
        }

        // The current revision, a held (validated) one, and rejected ones (discarded after validation, so with a digest;
        // an interrupted import's discarded revision has none).
        var candidates = await db.Revisions.AsNoTracking()
            .Where(r => r.TextVersionId == textVersion.Id
                && (r.Id == textVersion.CurrentRevisionId || r.Status == TextVersionRevisionStatus.Validated
                    || (r.Status == TextVersionRevisionStatus.Discarded && r.ContentDigest != null)))
            .Join(db.ImportRuns.AsNoTracking(), r => r.ImportRunId, run => run.Id, (r, run) => new { Revision = r, Run = run })
            .ToListAsync(cancellationToken);

        var held = candidates.SingleOrDefault(c => c.Revision.Status == TextVersionRevisionStatus.Validated);
        foreach (var c in candidates.OrderBy(c => c.Revision.Status == TextVersionRevisionStatus.Discarded))
        {
            if (c.Revision.DatasetVersionId == c.Run.DatasetVersionId
                && c.Run.AdapterId == adapter.AdapterId && c.Run.AdapterVersion == profile.AdapterVersion!
                && ImportInput.SameConfiguration(c.Run.Configuration, configuration))
            {
                if (c.Revision.Status == TextVersionRevisionStatus.Discarded)
                {
                    // The owner rejected a revision of exactly this input; importing it again would only hold it again.
                    throw new DomainRuleException(
                        $"Revision {c.Revision.Id} of exactly this input (dataset version {c.Revision.DatasetVersionId}, adapter " +
                        $"{adapter.AdapterId} {profile.AdapterVersion!}) was rejected: {c.Revision.DiscardReason} Nothing was imported; " +
                        "a new dataset version, adapter version or curated profile is a new input.");
                }

                return new SameInput(c.Revision, c.Revision.Status == TextVersionRevisionStatus.Validated);
            }
        }

        if (held is not null)
        {
            throw new DomainRuleException(
                $"Text version '{profile.TextVersionKey}' has held revision {held.Revision.Id} from another input, awaiting the " +
                $"owner's decision. Publish it (import publish {profile.Key} …) or reject it (import reject {profile.Key} …) " +
                "before importing a further input. Nothing was imported.");
        }

        return null;
    }

    private async Task<AttemptResult> CompleteUnchangedAsync(
        ClaimedJob claim, DatasetVersion version, CuratedImportProfile profile, string configuration, SourceFile file, SameInput same,
        CancellationToken cancellationToken)
    {
        var adapter = adapters.For(profile);
        var message = same.Held
            ? $"Revision {same.Revision.Id} from the same dataset version, adapter version and configuration is already validated " +
              "and held for the owner's decision; nothing was imported."
            : $"Revision {same.Revision.Id} is already published from the same dataset version, adapter version and configuration; " +
              "nothing was imported.";
        var run = ImportRun.Start(version.Id, profile.Key, configuration, adapter.AdapterId, profile.AdapterVersion!, clock.GetUtcNow(), claim.JobId, claim.Attempt);
        run.CompleteUnchanged(same.Revision.Id, message, clock.GetUtcNow());
        await InTransactionAsync(claim, async () =>
        {
            db.ImportRuns.Add(run);
            await db.SaveChangesAsync(cancellationToken);
            await leases.CompleteAsync(claim.JobId, claim.LeaseToken, ImportJobOutcome.Unchanged, same.Revision.Id, message, cancellationToken);
        }, cancellationToken);

        var counts = await CountAsync(same.Revision.Id, cancellationToken);
        return new AttemptResult(ImportJobOutcome.Unchanged, run.Id, same.Revision.Id, profile.TextVersionKey, counts.Divisions,
            counts.Segments, same.Revision.ContentDigest!, file.Sha256, message);
    }

    private async Task<AttemptResult> WriteAndPublishAsync(
        ClaimedJob claim, Dataset dataset, DatasetVersion version, ImportRun run, CuratedImportProfile profile, SourceFile file,
        ParsedBook book, CancellationToken cancellationToken)
    {
        var adapter = adapters.For(profile);
        var total = book.Chapters.Sum(c => c.Verses.Count);
        TextVersionRevision revision = null!;

        // Step 1: the work, publication and text version (created when missing) and the importing revision.
        await InTransactionAsync(claim, async () =>
        {
            var textVersion = await EnsureTextVersionAsync(profile, cancellationToken);
            var trackedRun = await db.ImportRuns.SingleAsync(r => r.Id == run.Id, cancellationToken);
            revision = TextVersionRevision.Create(textVersion, version, trackedRun);
            db.Revisions.Add(revision);
            await db.SaveChangesAsync(cancellationToken);
            await leases.CheckpointAsync(claim.JobId, claim.LeaseToken, ImportJobPhase.Writing, 0, total, revision.Id,
                $"Revision {revision.Id} created (importing); writing {book.Chapters.Count} divisions and {total} segments in batches of about {options.BatchSize}.",
                cancellationToken);
        }, cancellationToken);
        db.ChangeTracker.Clear();

        // Step 2: content in batches of whole chapters, each committed with a checkpoint.
        var divisions = new List<Division>(book.Chapters.Count);
        var segments = new List<Segment>(total);
        var pendingDivisions = new List<Division>();
        var pendingSegments = new List<Segment>();
        foreach (var chapter in book.Chapters)
        {
            var division = Division.Create(revision, divisions.Count + 1, chapter.Label, chapter.Title, chapter.Closing);
            divisions.Add(division);
            pendingDivisions.Add(division);
            foreach (var verse in chapter.Verses)
            {
                var segment = Segment.Create(
                    revision, division, segments.Count + 1, $"{profile.SegmentKeyPrefix}.{chapter.Label}.{verse.Label}",
                    verse.Label, verse.Text, verse.SourceLocator, verse.Markup);
                segments.Add(segment);
                pendingSegments.Add(segment);
            }

            if (pendingSegments.Count >= options.BatchSize || ReferenceEquals(chapter, book.Chapters[^1]))
            {
                var batchDivisions = pendingDivisions.ToList();
                var batchSegments = pendingSegments.ToList();
                var done = segments.Count;
                await InTransactionAsync(claim, async () =>
                {
                    db.Divisions.AddRange(batchDivisions);
                    db.Segments.AddRange(batchSegments);
                    await db.SaveChangesAsync(cancellationToken);
                    await leases.CheckpointAsync(claim.JobId, claim.LeaseToken, ImportJobPhase.Writing, done, total, revision.Id, null, cancellationToken);
                }, cancellationToken);
                db.ChangeTracker.Clear();
                pendingDivisions.Clear();
                pendingSegments.Clear();
            }
        }

        var digestMethod = adapter.ContentDigestMethod(profile.AdapterVersion!);
        var expectedDigest = ContentDigest.Compute(digestMethod, divisions, segments);
        await CheckpointAsync(claim, ImportJobPhase.Validating, total, total, revision.Id, cancellationToken);

        // Step 3: one short transaction verifies the stored content and publishes or holds it.
        AttemptResult? result = null;
        await InTransactionAsync(claim, async () =>
        {
            var storedDivisions = await db.Divisions.AsNoTracking().Where(d => d.RevisionId == revision.Id).OrderBy(d => d.Ordinal).ToListAsync(cancellationToken);
            var storedSegments = await db.Segments.AsNoTracking().Include(s => s.Division).Where(s => s.RevisionId == revision.Id)
                .OrderBy(s => s.Sequence).ToListAsync(cancellationToken);
            if (storedDivisions.Count != divisions.Count || storedSegments.Count != segments.Count)
            {
                throw new DomainRuleException(
                    $"Revision {revision.Id} stores {storedDivisions.Count} divisions and {storedSegments.Count} segments instead of " +
                    $"{divisions.Count} and {segments.Count}; nothing was published.");
            }

            var storedDigest = ContentDigest.Compute(digestMethod, storedDivisions, storedSegments);
            if (storedDigest != expectedDigest)
            {
                throw new DomainRuleException(
                    $"The content read back from revision {revision.Id} has digest {storedDigest}, not the parsed {expectedDigest}; nothing was published.");
            }

            // Enforcement point "publication" (I-06): the stored verdict, re-read inside the transaction.
            var storageAllowed = await db.UsageVerdicts.AnyAsync(
                v => v.DatasetId == dataset.Id && v.Use == UsageType.LocalStorage && v.Outcome == UsageVerdictOutcome.Allowed,
                cancellationToken);
            if (!storageAllowed)
            {
                throw new DomainRuleException($"Local storage is no longer allowed for dataset '{dataset.Key}'; nothing was published.");
            }

            var trackedRevision = await db.Revisions.SingleAsync(r => r.Id == revision.Id, cancellationToken);
            var textVersion = await db.TextVersions.SingleAsync(t => t.Id == trackedRevision.TextVersionId, cancellationToken);
            var trackedRun = await db.ImportRuns.SingleAsync(r => r.Id == run.Id, cancellationToken);
            trackedRevision.MarkValidated(storedDigest);

            // D-096/LIB-14: the character count of the stored text's reading layer (base; first hand for a transcription),
            // derived from the content just verified and stored with it.
            db.RevisionCharacterCounts.Add(RevisionCharacterCount.ForLayer(
                trackedRevision, CharacterCounting.LayerOf(textVersion.Kind), storedSegments.Select(s => s.Text).ToList(), clock.GetUtcNow()));

            // M08: a transcription's coverage (source file and imported passage, kept apart) and its attestation evidence,
            // one item per locus of the passage, derived from the content just verified and stored with this revision.
            if (book.Transcription is { } transcription)
            {
                RecordTranscriptionEvidence(profile, transcription, trackedRevision, textVersion, storedSegments, clock.GetUtcNow());
            }

            // A first publication records the segment locators of every curated mapping whose scheme is already the
            // work's canonical scheme, derived and checked here, before the switch, and stored in this transaction.
            var preparedLocators = textVersion.CurrentRevisionId is null
                ? await locators.PrepareAsync(textVersion, trackedRevision.Id, null, cancellationToken)
                : null;
            var at = clock.GetUtcNow();
            ImportJobOutcome outcome;
            if (textVersion.CurrentRevisionId is null)
            {
                textVersion.Publish(trackedRevision, at);
                trackedRun.Succeed(trackedRevision.Id, divisions.Count, segments.Count, at);
                outcome = ImportJobOutcome.Published;
            }
            else
            {
                var publishedDigest = await db.Revisions.AsNoTracking().Where(r => r.Id == textVersion.CurrentRevisionId)
                    .Select(r => r.ContentDigest).SingleAsync(cancellationToken);
                trackedRun.SucceedHeld(trackedRevision.Id, textVersion.CurrentRevisionId.Value, publishedDigest == storedDigest,
                    divisions.Count, segments.Count, at);
                outcome = ImportJobOutcome.Held;
            }

            await db.SaveChangesAsync(cancellationToken);
            var message = preparedLocators is null
                ? trackedRun.Message!
                : $"{trackedRun.Message} {await locators.RecordAsync(preparedLocators, trackedRevision, cancellationToken)}";
            if (book.NotImported is { Count: > 0 } notImported)
            {
                message += $" Not imported, by the rules of adapter {adapter.AdapterId} {profile.AdapterVersion}: {string.Join("; ", notImported)}.";
            }
            await leases.CompleteAsync(claim.JobId, claim.LeaseToken, outcome, trackedRevision.Id, message, cancellationToken);
            result = new AttemptResult(outcome, run.Id, trackedRevision.Id, profile.TextVersionKey, divisions.Count, segments.Count,
                storedDigest, file.Sha256, message);
        }, cancellationToken);

        return result!;
    }

    private void RecordTranscriptionEvidence(
        CuratedImportProfile profile, ParsedTranscription transcription, TextVersionRevision revision, TextVersion textVersion,
        IReadOnlyList<Segment> storedSegments, DateTimeOffset at)
    {
        if (textVersion.WitnessId is not { } witnessId)
        {
            throw new DomainRuleException($"Text version '{textVersion.Key}' is not a transcription; it has no witness.");
        }

        db.RevisionCoverages.Add(RevisionCoverage.Record(
            revision, CoverageKind.SourceFile, transcription.SourceCoverageSummary, transcription.SourceCoverageJson, at));
        var (summary, json) = Transcriptions.ImportedCoverage(profile, transcription);
        db.RevisionCoverages.Add(RevisionCoverage.Record(revision, CoverageKind.Imported, summary, json, at));

        var segmentsByLocator = storedSegments.Where(s => s.SourceLocator is not null).ToDictionary(s => s.SourceLocator!, StringComparer.Ordinal);
        foreach (var locus in transcription.Loci)
        {
            var (status, kind, basis) = Transcriptions.Attest(locus.SourceCode);
            var segment = locus.SourceLocator is null ? null : segmentsByLocator[locus.SourceLocator];
            db.WitnessAttestations.Add(WitnessAttestation.Record(
                revision, witnessId, textVersion.WorkId, $"{profile.SegmentKeyPrefix}.{locus.Chapter}.{locus.Verse}",
                Transcriptions.SortKey(locus.Chapter, locus.Verse), status, kind, Transcriptions.AttestationRule,
                Transcriptions.AttestationRuleVersion, locus.SourceCode, basis, segment?.Id, locus.SourceLocator, at));
        }
    }

    private async Task<TextVersion> EnsureTextVersionAsync(CuratedImportProfile profile, CancellationToken cancellationToken)
    {
        var work = await db.Works.SingleOrDefaultAsync(w => w.Key == profile.WorkKey, cancellationToken);
        if (work is null)
        {
            work = Work.Create(profile.WorkKey, profile.WorkTitles.Select(t => new LocalizedText(LanguageTag.Parse(t.Language), t.Value, t.Origin)));
            db.Works.Add(work);
        }

        // A profile without a publication kind creates a translation edition, as every profile before M08's Dhammapada.
        var kind = profile.PublicationKind ?? PublicationKind.TranslationEdition;
        var versionKind = kind switch
        {
            PublicationKind.TranslationEdition => TextVersionKind.Translation,
            PublicationKind.CanonicalCollectionEdition or PublicationKind.CriticalEdition => TextVersionKind.Edition,
            PublicationKind.TranscriptionSet when profile.Transcription is not null => TextVersionKind.Transcription,
            _ => throw new DomainRuleException($"Profile '{profile.Key}' names the publication kind {kind}, which an import does not create."),
        };
        var publication = await db.Publications.SingleOrDefaultAsync(p => p.Key == profile.PublicationKey, cancellationToken);
        if (publication is null)
        {
            publication = kind == PublicationKind.TranslationEdition
                ? Publication.CreateTranslationEdition(
                    profile.PublicationKey, profile.PublicationTitle, TranslationBasis.Unknown(profile.TranslationBasisEvidence))
                : Publication.Create(profile.PublicationKey, kind, profile.PublicationTitle);
            db.Publications.Add(publication);
        }
        else if (publication.Kind != kind)
        {
            throw new DomainRuleException($"Publication '{publication.Key}' exists with the kind {publication.Kind}, not {kind}.");
        }

        // A transcription's witness (M08): recorded once with its curated identity, which is never rewritten.
        Witness? witness = null;
        if (profile.Transcription?.Witness is { } curated)
        {
            witness = await db.Witnesses.SingleOrDefaultAsync(w => w.Key == curated.Key, cancellationToken);
            if (witness is null)
            {
                witness = Witness.Create(curated.Key, curated.Siglum, curated.SiglumSystem, curated.Designation, curated.IdentityBasis);
                db.Witnesses.Add(witness);
            }
            else if (!witness.HasIdentity(curated.Siglum, curated.SiglumSystem, curated.Designation, curated.IdentityBasis))
            {
                throw new DomainRuleException($"Witness '{curated.Key}' is recorded with another identity than the curated one; it is never rewritten.");
            }
        }

        var language = LanguageTag.Parse(profile.Language);
        var textVersion = await db.TextVersions.SingleOrDefaultAsync(t => t.Key == profile.TextVersionKey, cancellationToken);
        if (textVersion is null)
        {
            textVersion = versionKind switch
            {
                TextVersionKind.Translation => TextVersion.CreateTranslation(profile.TextVersionKey, work, publication, language),
                TextVersionKind.Transcription => TextVersion.CreateTranscription(profile.TextVersionKey, work, publication, language, witness!),
                _ => TextVersion.CreateEdition(profile.TextVersionKey, work, publication, language),
            };
            db.TextVersions.Add(textVersion);
        }
        else if (textVersion.WorkId != work.Id || textVersion.PublicationId != publication.Id
            || textVersion.Language != language || textVersion.Kind != versionKind || textVersion.WitnessId != witness?.Id)
        {
            throw new DomainRuleException($"Text version '{textVersion.Key}' exists with another work, publication, language or kind.");
        }

        await db.SaveChangesAsync(cancellationToken);
        return textVersion;
    }

    private Task CheckpointAsync(ClaimedJob claim, ImportJobPhase phase, int? done, int? total, Guid? revisionId, CancellationToken cancellationToken) =>
        InTransactionAsync(claim, () => leases.CheckpointAsync(claim.JobId, claim.LeaseToken, phase, done, total, revisionId, null, cancellationToken), cancellationToken);

    /// <summary>One write transaction of the attempt, fenced by the lease (the job row stays locked until the commit).</summary>
    private async Task InTransactionAsync(ClaimedJob claim, Func<Task> work, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        await leases.EnsureHeldAsync(claim.JobId, claim.LeaseToken, cancellationToken);
        await work();
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task VerifyStoredFileAsync(SourceFile file, CancellationToken cancellationToken)
    {
        if (!files.Exists(file.StorageKey))
        {
            throw new DomainRuleException($"The stored source file {file.StorageKey} is missing. Nothing was imported.");
        }

        var (sha256, size) = await files.HashAsync(file.StorageKey, cancellationToken);
        if (sha256 != file.Sha256 || size != file.SizeBytes)
        {
            throw new DomainRuleException(
                $"The stored source file {file.StorageKey} does not match its recorded SHA-256 {file.Sha256} " +
                $"({size} bytes, SHA-256 {sha256}). Nothing was imported.");
        }
    }

    private async Task<(int Divisions, int Segments)> CountAsync(Guid revisionId, CancellationToken cancellationToken) => (
        await db.Divisions.CountAsync(d => d.RevisionId == revisionId, cancellationToken),
        await db.Segments.CountAsync(s => s.RevisionId == revisionId, cancellationToken));

    /// <summary>
    /// The import rules for verse-structured books (IMP-05): the source title as curated, chapters and verses numbered
    /// 1, 2, 3, … without gaps, verse locators matching their chapter and verse, no empty verse, and, where curated, the
    /// expected chapter and verse counts. Anything else is reported, never repaired or guessed.
    /// </summary>
    /// <remarks>
    /// With <see cref="VerseNumbering.Continuous"/> numbering (M08, the Dhammapada) the verses are numbered 1, 2, 3, …
    /// across the chapters; a verse label is a number or a range <c>{first}-{last}</c> that continues the numbering
    /// without a gap; source locators are present and unique (their form is the adapter's); and the curated number of
    /// verse numbers, where given, is the last number covered.
    /// </remarks>
    internal static void Validate(ParsedBook book, CuratedImportProfile profile)
    {
        if (profile.Transcription is not null)
        {
            Transcriptions.Validate(book, profile);
            return;
        }

        var findings = new List<string>();
        if (book.Title != profile.SourceBookTitle)
        {
            findings.Add($"The source book title is '{book.Title}', not the curated '{profile.SourceBookTitle}'.");
        }

        if (book.Chapters.Count == 0)
        {
            findings.Add($"Book {book.BookCode} has no chapters.");
        }

        var continuous = profile.VerseNumbering == VerseNumbering.Continuous;
        var nextNumber = 1L;
        var locators = new HashSet<string>(StringComparer.Ordinal);
        for (var c = 0; c < book.Chapters.Count; c++)
        {
            var chapter = book.Chapters[c];
            if (chapter.Label != (c + 1).ToString(CultureInfo.InvariantCulture))
            {
                findings.Add($"Line {chapter.Line}: chapter '{chapter.Label}' is chapter {c + 1} in order; numbering gaps are not supported.");
            }

            if (chapter.Verses.Count == 0)
            {
                findings.Add($"Line {chapter.Line}: chapter '{chapter.Label}' has no verses.");
            }

            for (var v = 0; v < chapter.Verses.Count; v++)
            {
                var verse = chapter.Verses[v];
                if (continuous)
                {
                    if (VerseRange(verse.Label) is not { } range)
                    {
                        findings.Add($"Line {verse.Line}: verse label '{verse.Label}' is not a verse number or a rising range first-last.");
                    }
                    else
                    {
                        if (range.First != nextNumber)
                        {
                            findings.Add($"Line {verse.Line}: verse '{verse.Label}' starts at {range.First}, but verse {nextNumber} is next in order; numbering gaps are not supported.");
                        }

                        nextNumber = range.Last + 1;
                    }

                    if (string.IsNullOrWhiteSpace(verse.SourceLocator) || !locators.Add(verse.SourceLocator))
                    {
                        findings.Add($"Line {verse.Line}: verse '{verse.Label}' has no source locator or repeats one ('{verse.SourceLocator}').");
                    }
                }
                else
                {
                    if (verse.Label != (v + 1).ToString(CultureInfo.InvariantCulture))
                    {
                        findings.Add($"Line {verse.Line}: verse '{verse.Label}' is verse {v + 1} of chapter '{chapter.Label}' in order; numbering gaps are not supported.");
                    }

                    if (verse.SourceLocator != $"{book.BookCode}.{chapter.Label}.{verse.Label}")
                    {
                        findings.Add($"Line {verse.Line}: verse locator '{verse.SourceLocator}' does not match chapter '{chapter.Label}' verse '{verse.Label}'.");
                    }
                }

                if (string.IsNullOrWhiteSpace(verse.Text))
                {
                    findings.Add($"Line {verse.Line}: verse {verse.SourceLocator} has no text.");
                }

                if (verse.Text.Contains('\0'))
                {
                    findings.Add($"Line {verse.Line}: verse {verse.SourceLocator} contains U+0000, which PostgreSQL cannot store.");
                }
            }
        }

        var verses = book.Chapters.Sum(c => c.Verses.Count);
        if (profile.ExpectedCoverage.Chapters is { } chapters && chapters != book.Chapters.Count)
        {
            findings.Add($"The source gives {book.Chapters.Count} chapters; the curated profile expects {chapters}.");
        }

        if (profile.ExpectedCoverage.Verses is { } expected && expected != verses)
        {
            findings.Add($"The source gives {verses} verses; the curated profile expects {expected}.");
        }

        if (profile.ExpectedCoverage.VerseNumbers is { } expectedNumbers && (!continuous || expectedNumbers != nextNumber - 1))
        {
            findings.Add(continuous
                ? $"The source's verses cover the numbers 1–{nextNumber - 1}; the curated profile expects 1–{expectedNumbers}."
                : "The curated profile gives a number of verse numbers, which only continuous verse numbering has.");
        }

        var paragraphs = book.Chapters.SelectMany(c => c.Verses)
            .Sum(v => v.Markup?.Nodes.Count(n => n is MarkupMilestone { Kind: SegmentMarkup.ParagraphKind }) ?? 0);
        if (profile.ExpectedCoverage.Paragraphs is { } expectedParagraphs && expectedParagraphs != paragraphs)
        {
            findings.Add($"The source gives {paragraphs} paragraph starts kept as markup; the curated profile expects {expectedParagraphs}.");
        }

        if (findings.Count > 0)
        {
            throw new SourceFormatException(findings);
        }
    }

    // A verse label of continuous numbering: "n" or "first-last" with whole numbers from 1, no leading zero, first < last.
    private static (long First, long Last)? VerseRange(string label)
    {
        var parts = label.Split('-');
        if (parts.Length is not (1 or 2) || parts.Any(p => p.Length == 0 || p.Length > 6 || p[0] == '0' || !p.All(char.IsAsciiDigit)))
        {
            return null;
        }

        var first = long.Parse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture);
        var last = long.Parse(parts[^1], NumberStyles.None, CultureInfo.InvariantCulture);
        return parts.Length == 2 && last <= first ? null : (first, last);
    }
}
