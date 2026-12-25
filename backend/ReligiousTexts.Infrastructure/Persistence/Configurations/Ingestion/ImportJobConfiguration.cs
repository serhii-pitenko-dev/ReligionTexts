using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Ingestion;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Ingestion;

/// <summary>
/// The durable import job table (M08, R-37): claimed with <c>FOR UPDATE SKIP LOCKED</c>, leased with a fencing token,
/// retried a bounded number of times. Changes after creation are made by <c>ImportJobLeases</c> (SQL); the checks below
/// keep every row consistent whatever writes it.
/// </summary>
internal sealed class ImportJobConfiguration : IEntityTypeConfiguration<ImportJob>
{
    public void Configure(EntityTypeBuilder<ImportJob> builder)
    {
        builder.ToTable("import_job", t =>
        {
            t.HasCheckConstraint("ck_import_job_status", EnumText.Check<ImportJobStatus>("status"));
            t.HasCheckConstraint("ck_import_job_outcome", $"outcome IS NULL OR {EnumText.Check<ImportJobOutcome>("outcome")}");
            t.HasCheckConstraint("ck_import_job_phase", EnumText.Check<ImportJobPhase>("phase"));
            t.HasCheckConstraint("ck_import_job_last_error_kind", $"last_error_kind IS NULL OR {EnumText.Check<ImportJobErrorKind>("last_error_kind")}");
            t.HasCheckConstraint("ck_import_job_idempotency_key", "idempotency_key ~ '^[0-9a-f]{64}$'");
            t.HasCheckConstraint("ck_import_job_attempts", "attempts >= 0 AND max_attempts BETWEEN 1 AND 10 AND attempts <= max_attempts");
            // An outcome exactly for a succeeded job; a finish time exactly for a finished one.
            t.HasCheckConstraint("ck_import_job_outcome_status", "(status = 'succeeded') = (outcome IS NOT NULL)");
            t.HasCheckConstraint("ck_import_job_finished_at", "(status IN ('succeeded', 'failed', 'cancelled')) = (finished_at IS NOT NULL)");
            // A lease exactly while running: owner, token and expiry together.
            t.HasCheckConstraint(
                "ck_import_job_lease",
                "(status = 'running') = (lease_token IS NOT NULL) AND (lease_token IS NULL) = (lease_owner IS NULL) " +
                "AND (lease_token IS NULL) = (lease_expires_at IS NULL)");
            t.HasCheckConstraint("ck_import_job_progress", "progress_done IS NULL OR (progress_done >= 0 AND (progress_total IS NULL OR progress_done <= progress_total))");
        });
        builder.HasKey(j => j.Id);
        builder.Property(j => j.Id).ValueGeneratedNever();
        builder.Property(j => j.ProfileKey).IsRequired();
        builder.Property(j => j.IdempotencyKey).IsRequired();
        builder.Property(j => j.Configuration).HasColumnType("jsonb").IsRequired();
        builder.Property(j => j.Status).HasEnumText();
        builder.Property(j => j.Outcome).HasEnumText();
        builder.Property(j => j.Phase).HasEnumText();
        builder.Property(j => j.LastErrorKind).HasEnumText();
        builder.Property(j => j.RequestedBy).IsRequired();
        builder.Ignore(j => j.IsActive);
        builder.HasOne<DatasetVersion>().WithMany().HasForeignKey(j => j.DatasetVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TextVersionRevision>().WithMany().HasForeignKey(j => j.RevisionId).OnDelete(DeleteBehavior.Restrict);

        // One active job per import profile: a second request for the same profile joins the active job instead.
        builder.HasIndex(j => j.ProfileKey, "ux_import_job_active_profile").HasDatabaseName("ux_import_job_active_profile")
            .IsUnique().HasFilter("status IN ('queued', 'running')");
        // The claim query: due queued jobs and running jobs whose lease expired, oldest first.
        builder.HasIndex(j => new { j.Status, j.NextAttemptAt }, "ix_import_job_claim").HasDatabaseName("ix_import_job_claim")
            .HasFilter("status IN ('queued', 'running')");
        builder.HasIndex(j => j.IdempotencyKey);
    }
}

internal sealed class ImportJobEventConfiguration : IEntityTypeConfiguration<ImportJobEvent>
{
    public void Configure(EntityTypeBuilder<ImportJobEvent> builder)
    {
        builder.ToTable("import_job_event", t =>
        {
            t.HasCheckConstraint("ck_import_job_event_kind", EnumText.Check<ImportJobEventKind>("kind"));
            t.HasCheckConstraint("ck_import_job_event_attempt", "attempt IS NULL OR attempt >= 1");
        });
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).UseIdentityByDefaultColumn();
        builder.Property(e => e.Kind).HasEnumText();
        builder.Property(e => e.Detail).IsRequired();
        builder.HasOne<ImportJob>().WithMany().HasForeignKey(e => e.ImportJobId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(e => new { e.ImportJobId, e.Id });
    }
}
