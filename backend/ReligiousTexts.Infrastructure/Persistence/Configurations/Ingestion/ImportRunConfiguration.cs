using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Ingestion;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Ingestion;

internal sealed class ImportRunConfiguration : IEntityTypeConfiguration<ImportRun>
{
    public void Configure(EntityTypeBuilder<ImportRun> builder)
    {
        builder.ToTable("import_run", t =>
        {
            t.HasCheckConstraint("ck_import_run_status", EnumText.Check<ImportRunStatus>("status"));
            t.HasCheckConstraint("ck_import_run_finished_at", "(status = 'running') = (finished_at IS NULL)");
            t.HasCheckConstraint(
                "ck_import_run_result",
                "(status IN ('succeeded', 'unchanged')) = (revision_id IS NOT NULL) " +
                "AND (status = 'succeeded') = (division_count IS NOT NULL AND segment_count IS NOT NULL)");
            // M08: an attempt of a job has its job and attempt number together.
            t.HasCheckConstraint("ck_import_run_job_attempt", "(import_job_id IS NULL) = (attempt IS NULL) AND (attempt IS NULL OR attempt >= 1)");
        });
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.ConfigurationKey).IsRequired();
        builder.Property(r => r.Configuration).HasColumnType("jsonb").IsRequired();
        builder.Property(r => r.AdapterId).IsRequired();
        builder.Property(r => r.AdapterVersion).IsRequired();
        // A status change applies only to the status that was read (UPDATE … WHERE status = <read value>). A failure
        // recorded after an uncertain commit therefore cannot overwrite the success that the commit stored; it waits for
        // that transaction and then matches no row. No schema change: the column and its constraints are unchanged.
        builder.Property(r => r.Status).HasEnumText().IsConcurrencyToken();
        builder.HasOne<DatasetVersion>().WithMany().HasForeignKey(r => r.DatasetVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TextVersionRevision>().WithMany().HasForeignKey(r => r.RevisionId).OnDelete(DeleteBehavior.Restrict);

        // One running import per import profile; the advisory lock is the first line, this index the last.
        builder.HasIndex(r => r.ConfigurationKey, "ux_import_run_running").HasDatabaseName("ux_import_run_running").IsUnique().HasFilter("status = 'running'");

        // M08: each attempt of a job once.
        builder.HasOne<ImportJob>().WithMany().HasForeignKey(r => r.ImportJobId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(r => new { r.ImportJobId, r.Attempt }, "ux_import_run_job_attempt").HasDatabaseName("ux_import_run_job_attempt")
            .IsUnique().HasFilter("import_job_id IS NOT NULL");
    }
}
