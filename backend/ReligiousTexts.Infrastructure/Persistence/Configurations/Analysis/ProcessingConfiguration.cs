using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Embeddings;
using ReligiousTexts.Domain.Processing;
using ReligiousTexts.Domain.Semantics;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Analysis;

/// <summary>
/// A revision admitted to analysis (M12.1): it must be a revision of the catalogue, and nothing may delete it while
/// analysis refers to it (D-127: source deletion with dependent analysis is denied by default).
/// </summary>
internal sealed class AnalysisInputRevisionConfiguration : IEntityTypeConfiguration<AnalysisInputRevision>
{
    public void Configure(EntityTypeBuilder<AnalysisInputRevision> builder)
    {
        builder.ToTable("input_revision", AnalysisSchemas.Processing, t =>
        {
            t.HasCheckConstraint("ck_input_revision_content_digest", AnalysisSchemas.Sha256Check("content_digest"));
            t.HasCheckConstraint("ck_input_revision_segment_count", "segment_count >= 1");
            t.HasCheckConstraint("ck_input_revision_scope_order", "scope_order >= 1");
        });
        builder.HasKey(r => r.RevisionId);
        builder.Property(r => r.RevisionId).ValueGeneratedNever();
        builder.HasOne<TextVersionRevision>().WithOne().HasForeignKey<AnalysisInputRevision>(r => r.RevisionId)
            .HasConstraintName("fk_input_revision_text_version_revision").OnDelete(DeleteBehavior.Restrict);
        builder.Property(r => r.ContentDigest).IsRequired();
    }
}

/// <summary>The owner authorization a revision was analyzed under, one per use (D-094, D-121, D-131).</summary>
internal sealed class AnalysisInputAuthorizationConfiguration : IEntityTypeConfiguration<AnalysisInputAuthorization>
{
    public void Configure(EntityTypeBuilder<AnalysisInputAuthorization> builder)
    {
        builder.ToTable("input_authorization", AnalysisSchemas.Processing,
            t => t.HasCheckConstraint("ck_input_authorization_use", EnumText.Check<UsageType>("use")));
        builder.HasKey(a => new { a.RevisionId, a.Use });
        builder.Property(a => a.Use).HasEnumText();
        builder.HasOne<AnalysisInputRevision>().WithMany().HasForeignKey(a => a.RevisionId)
            .HasConstraintName("fk_input_authorization_input_revision").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<UsageAuthorization>().WithMany().HasForeignKey(a => a.AuthorizationId)
            .HasConstraintName("fk_input_authorization_usage_authorization").OnDelete(DeleteBehavior.Restrict);
    }
}

/// <summary>
/// A canonical segment admitted to analysis. The composite foreign key (segment_id, revision_id) → segment (id,
/// revision_id) makes the unit's revision the segment's own; the second one requires that revision to be admitted.
/// </summary>
internal sealed class AnalysisUnitConfiguration : IEntityTypeConfiguration<AnalysisUnit>
{
    public void Configure(EntityTypeBuilder<AnalysisUnit> builder)
    {
        builder.ToTable("analysis_unit", AnalysisSchemas.Processing);
        builder.HasKey(u => u.SegmentId);
        builder.Property(u => u.SegmentId).ValueGeneratedNever();
        builder.HasAlternateKey(u => new { u.SegmentId, u.RevisionId }).HasName("ak_analysis_unit_segment_revision");
        builder.HasOne<Segment>().WithOne()
            .HasForeignKey<AnalysisUnit>(u => new { u.SegmentId, u.RevisionId })
            .HasPrincipalKey<Segment>(s => new { s.Id, s.RevisionId })
            .HasConstraintName("fk_analysis_unit_segment").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisInputRevision>().WithMany().HasForeignKey(u => u.RevisionId)
            .HasConstraintName("fk_analysis_unit_input_revision").OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(u => u.RevisionId);
    }
}

/// <summary>A run of a local analysis step; the configuration it names is fixed by its kind (check constraint).</summary>
internal sealed class AnalysisRunConfiguration : IEntityTypeConfiguration<AnalysisRun>
{
    public void Configure(EntityTypeBuilder<AnalysisRun> builder)
    {
        builder.ToTable("analysis_run", AnalysisSchemas.Processing, t =>
        {
            t.HasCheckConstraint("ck_analysis_run_kind", EnumText.Check<AnalysisRunKind>("kind"));
            t.HasCheckConstraint("ck_analysis_run_status", EnumText.Check<AnalysisRunStatus>("status"));
            t.HasCheckConstraint("ck_analysis_run_finished_at",
                "(status <> 'running' OR finished_at IS NULL) AND (status NOT IN ('completed', 'failed') OR finished_at IS NOT NULL) " +
                "AND (finished_at IS NULL OR finished_at >= started_at)");
            t.HasCheckConstraint("ck_analysis_run_rows", "rows_written >= 0 AND (rows_planned IS NULL OR rows_planned >= 0)");
            t.HasCheckConstraint("ck_analysis_run_subject",
                "CASE kind " +
                "WHEN 'encode' THEN encoding_config_id IS NOT NULL AND retrieval_method_id IS NULL AND relation_method_id IS NULL " +
                "WHEN 'retrieve' THEN encoding_config_id IS NOT NULL AND retrieval_method_id IS NOT NULL AND relation_method_id IS NULL " +
                "WHEN 'judge' THEN encoding_config_id IS NULL AND retrieval_method_id IS NULL AND relation_method_id IS NOT NULL " +
                "ELSE encoding_config_id IS NOT NULL AND retrieval_method_id IS NULL AND relation_method_id IS NOT NULL END");
            t.HasCheckConstraint("ck_analysis_run_details", "jsonb_typeof(details) = 'object'");
        });
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Kind).HasEnumText();
        builder.Property(r => r.Status).HasEnumText();
        builder.Property(r => r.Details).HasColumnType("jsonb").IsRequired();
        builder.HasOne<EncodingConfig>().WithMany().HasForeignKey(r => r.EncodingConfigId)
            .HasConstraintName("fk_analysis_run_encoding_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RetrievalMethod>().WithMany().HasForeignKey(r => r.RetrievalMethodId)
            .HasConstraintName("fk_analysis_run_retrieval_method").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RelationMethod>().WithMany().HasForeignKey(r => r.RelationMethodId)
            .HasConstraintName("fk_analysis_run_relation_method").OnDelete(DeleteBehavior.Restrict);
    }
}

/// <summary>A completed transfer of an analysis store (M12.1 migration tooling): one per source, with its lineage.</summary>
internal sealed class AnalysisImportConfiguration : IEntityTypeConfiguration<AnalysisImport>
{
    public void Configure(EntityTypeBuilder<AnalysisImport> builder)
    {
        builder.ToTable("analysis_import", AnalysisSchemas.Processing, t =>
        {
            t.HasCheckConstraint("ck_analysis_import_manifest_sha256", AnalysisSchemas.Sha256Check("manifest_sha256"));
            t.HasCheckConstraint("ck_analysis_import_source_key", "source_key ~ '^[a-z][a-z0-9_-]{0,62}$'");
            t.HasCheckConstraint("ck_analysis_import_json", "jsonb_typeof(row_counts) = 'object' AND jsonb_typeof(details) = 'object'");
        });
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).ValueGeneratedNever();
        builder.HasIndex(i => i.SourceKey).IsUnique();
        builder.Property(i => i.SourceKey).IsRequired();
        builder.Property(i => i.SourceSystemIdentifier).IsRequired();
        builder.Property(i => i.ManifestSha256).IsRequired();
        builder.Property(i => i.RowCounts).HasColumnType("jsonb").IsRequired();
        builder.Property(i => i.Details).HasColumnType("jsonb").IsRequired();
    }
}
