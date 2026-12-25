using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Embeddings;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Processing;
using ReligiousTexts.Domain.Semantics;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Analysis;

internal sealed class ContextMethodConfiguration : IEntityTypeConfiguration<ContextMethod>
{
    public void Configure(EntityTypeBuilder<ContextMethod> builder)
    {
        builder.ToTable("context_method", AnalysisSchemas.Semantics, t =>
        {
            t.HasCheckConstraint("ck_context_method_method_sha256", AnalysisSchemas.Sha256Check("method_sha256"));
            t.HasCheckConstraint("ck_context_method_params", "jsonb_typeof(params) = 'object'");
        });
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).UseIdentityByDefaultColumn();
        builder.HasIndex(m => m.MethodSha256).IsUnique();
        builder.HasIndex(m => m.Name).IsUnique();
        builder.Property(m => m.MethodSha256).IsRequired();
        builder.Property(m => m.Name).IsRequired();
        builder.Property(m => m.Params).HasColumnType("jsonb").IsRequired();
    }
}

/// <summary>
/// A context span of one admitted revision, unique by its sequence range. The alternate key (id, revision_id) lets
/// members and unit contexts require the span's own revision.
/// </summary>
internal sealed class ContextSpanConfiguration : IEntityTypeConfiguration<ContextSpan>
{
    public void Configure(EntityTypeBuilder<ContextSpan> builder)
    {
        builder.ToTable("context_span", AnalysisSchemas.Semantics, t =>
        {
            t.HasCheckConstraint("ck_context_span_range", "first_sequence >= 1 AND last_sequence >= first_sequence");
            t.HasCheckConstraint("ck_context_span_member_count", "member_count = last_sequence - first_sequence + 1");
            t.HasCheckConstraint("ck_context_span_input_sha256", AnalysisSchemas.Sha256Check("input_sha256"));
        });
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).UseIdentityByDefaultColumn();
        builder.HasAlternateKey(s => new { s.Id, s.RevisionId }).HasName("ak_context_span_id_revision");
        builder.HasIndex(s => new { s.RevisionId, s.FirstSequence, s.LastSequence }).IsUnique().HasDatabaseName("ux_context_span_range");
        builder.HasOne<AnalysisInputRevision>().WithMany().HasForeignKey(s => s.RevisionId)
            .HasConstraintName("fk_context_span_input_revision").OnDelete(DeleteBehavior.Restrict);
        builder.Property(s => s.InputSha256).IsRequired();
    }
}

/// <summary>
/// An ordered reference from a span to a canonical segment of the same revision (both composite foreign keys share
/// revision_id). Each position and each segment occur once per span.
/// </summary>
internal sealed class ContextSpanMemberConfiguration : IEntityTypeConfiguration<ContextSpanMember>
{
    public void Configure(EntityTypeBuilder<ContextSpanMember> builder)
    {
        builder.ToTable("context_span_member", AnalysisSchemas.Semantics,
            t => t.HasCheckConstraint("ck_context_span_member_ordinal", "ordinal >= 1"));
        builder.HasKey(m => new { m.ContextSpanId, m.Ordinal });
        builder.HasIndex(m => new { m.ContextSpanId, m.SegmentId }).IsUnique().HasDatabaseName("ux_context_span_member_segment");
        builder.HasOne<ContextSpan>().WithMany()
            .HasForeignKey(m => new { m.ContextSpanId, m.RevisionId })
            .HasPrincipalKey(s => new { s.Id, s.RevisionId })
            .HasConstraintName("fk_context_span_member_context_span").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany()
            .HasForeignKey(m => new { m.SegmentId, m.RevisionId })
            .HasPrincipalKey(u => new { u.SegmentId, u.RevisionId })
            .HasConstraintName("fk_context_span_member_analysis_unit").OnDelete(DeleteBehavior.Restrict);
    }
}

/// <summary>The span a context method assigns to a unit; unit and span share revision_id.</summary>
internal sealed class UnitContextConfiguration : IEntityTypeConfiguration<UnitContext>
{
    public void Configure(EntityTypeBuilder<UnitContext> builder)
    {
        builder.ToTable("unit_context", AnalysisSchemas.Semantics,
            t => t.HasCheckConstraint("ck_unit_context_sides", "units_before >= 0 AND units_after >= 0"));
        builder.HasKey(c => new { c.ContextMethodId, c.SegmentId });
        builder.HasOne<ContextMethod>().WithMany().HasForeignKey(c => c.ContextMethodId)
            .HasConstraintName("fk_unit_context_context_method").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany()
            .HasForeignKey(c => new { c.SegmentId, c.RevisionId })
            .HasPrincipalKey(u => new { u.SegmentId, u.RevisionId })
            .HasConstraintName("fk_unit_context_analysis_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ContextSpan>().WithMany()
            .HasForeignKey(c => new { c.ContextSpanId, c.RevisionId })
            .HasPrincipalKey(s => new { s.Id, s.RevisionId })
            .HasConstraintName("fk_unit_context_context_span").OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ClassifierConfigConfiguration : IEntityTypeConfiguration<ClassifierConfig>
{
    public void Configure(EntityTypeBuilder<ClassifierConfig> builder)
    {
        builder.ToTable("classifier_config", AnalysisSchemas.Semantics, t =>
        {
            t.HasCheckConstraint("ck_classifier_config_config_sha256", AnalysisSchemas.Sha256Check("config_sha256"));
            t.HasCheckConstraint("ck_classifier_config_max_sequence_length", "max_sequence_length >= 1");
            t.HasCheckConstraint("ck_classifier_config_labels", "cardinality(labels) >= 2");
            t.HasCheckConstraint("ck_classifier_config_model_revision", "char_length(model_revision) >= 7");
            t.HasCheckConstraint("ck_classifier_config_config", "jsonb_typeof(config) = 'object'");
        });
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).UseIdentityByDefaultColumn();
        builder.HasIndex(c => c.ConfigSha256).IsUnique();
        builder.HasIndex(c => c.ModelKey).IsUnique();
        builder.Property(c => c.ConfigSha256).IsRequired();
        builder.Property(c => c.ModelKey).IsRequired();
        builder.Property(c => c.ModelRepository).IsRequired();
        builder.Property(c => c.ModelRevision).IsRequired();
        builder.Property(c => c.License).IsRequired();
        builder.Property(c => c.Labels).HasColumnType("text[]").IsRequired();
        builder.Property(c => c.Precision).IsRequired();
        builder.Property(c => c.Config).HasColumnType("jsonb").IsRequired();
    }
}

/// <summary>
/// An NLI judgment, unique per classifier, premise form, premise and hypothesis; a premise without context has a NULL
/// method, and NULLS NOT DISTINCT keeps that case unique too (as in M11).
/// </summary>
internal sealed class PairJudgmentConfiguration : IEntityTypeConfiguration<PairJudgment>
{
    public void Configure(EntityTypeBuilder<PairJudgment> builder)
    {
        builder.ToTable("pair_judgment", AnalysisSchemas.Semantics, t =>
        {
            t.HasCheckConstraint("ck_pair_judgment_pair", "premise_segment_id <> hypothesis_segment_id");
            t.HasCheckConstraint("ck_pair_judgment_probabilities",
                "entailment BETWEEN 0 AND 1 AND neutral BETWEEN 0 AND 1 AND contradiction BETWEEN 0 AND 1");
        });
        builder.HasKey(j => j.Id);
        builder.Property(j => j.Id).UseIdentityByDefaultColumn();
        builder.HasIndex(j => new { j.ClassifierConfigId, j.PremiseContextMethodId, j.PremiseSegmentId, j.HypothesisSegmentId })
            .IsUnique().AreNullsDistinct(false).HasDatabaseName("ux_pair_judgment_pair");
        builder.HasOne<ClassifierConfig>().WithMany().HasForeignKey(j => j.ClassifierConfigId)
            .HasConstraintName("fk_pair_judgment_classifier_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ContextMethod>().WithMany().HasForeignKey(j => j.PremiseContextMethodId)
            .HasConstraintName("fk_pair_judgment_context_method").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(j => j.PremiseSegmentId)
            .HasConstraintName("fk_pair_judgment_premise_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(j => j.HypothesisSegmentId)
            .HasConstraintName("fk_pair_judgment_hypothesis_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisRun>().WithMany().HasForeignKey(j => j.RunId)
            .HasConstraintName("fk_pair_judgment_analysis_run").OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class RelationMethodConfiguration : IEntityTypeConfiguration<RelationMethod>
{
    public void Configure(EntityTypeBuilder<RelationMethod> builder)
    {
        builder.ToTable("relation_method", AnalysisSchemas.Semantics, t =>
        {
            t.HasCheckConstraint("ck_relation_method_method_sha256", AnalysisSchemas.Sha256Check("method_sha256"));
            t.HasCheckConstraint("ck_relation_method_params", "jsonb_typeof(params) = 'object'");
        });
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).UseIdentityByDefaultColumn();
        builder.HasIndex(m => m.MethodSha256).IsUnique();
        builder.HasIndex(m => m.Name).IsUnique();
        builder.Property(m => m.MethodSha256).IsRequired();
        builder.Property(m => m.Name).IsRequired();
        builder.Property(m => m.Params).HasColumnType("jsonb").IsRequired();
        builder.HasOne<ContextMethod>().WithMany().HasForeignKey(m => m.ContextMethodId)
            .HasConstraintName("fk_relation_method_context_method").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ClassifierConfig>().WithMany().HasForeignKey(m => m.ClassifierConfigId)
            .HasConstraintName("fk_relation_method_classifier_config").OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ContextCandidateConfiguration : IEntityTypeConfiguration<ContextCandidate>
{
    public void Configure(EntityTypeBuilder<ContextCandidate> builder)
    {
        builder.ToTable("context_candidate", AnalysisSchemas.Semantics, t =>
        {
            t.HasCheckConstraint("ck_context_candidate_pair", "source_segment_id <> target_segment_id");
            t.HasCheckConstraint("ck_context_candidate_pool_rank", "pool_rank >= 1");
        });
        builder.HasKey(c => new { c.EncodingConfigId, c.RelationMethodId, c.SourceSegmentId, c.TargetSegmentId });
        builder.HasIndex(c => new { c.EncodingConfigId, c.RelationMethodId, c.SourceSegmentId, c.PoolRank }).IsUnique()
            .HasDatabaseName("ux_context_candidate_pool_rank");
        builder.HasOne<EncodingConfig>().WithMany().HasForeignKey(c => c.EncodingConfigId)
            .HasConstraintName("fk_context_candidate_encoding_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RelationMethod>().WithMany().HasForeignKey(c => c.RelationMethodId)
            .HasConstraintName("fk_context_candidate_relation_method").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(c => c.SourceSegmentId)
            .HasConstraintName("fk_context_candidate_source_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(c => c.TargetSegmentId)
            .HasConstraintName("fk_context_candidate_target_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Work>().WithMany().HasForeignKey(c => c.TargetWorkId)
            .HasConstraintName("fk_context_candidate_work").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisRun>().WithMany().HasForeignKey(c => c.RunId)
            .HasConstraintName("fk_context_candidate_analysis_run").OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class PassageRelationConfiguration : IEntityTypeConfiguration<PassageRelation>
{
    public void Configure(EntityTypeBuilder<PassageRelation> builder)
    {
        builder.ToTable("passage_relation", AnalysisSchemas.Semantics, t =>
        {
            t.HasCheckConstraint("ck_passage_relation_kind", EnumText.Check<PassageRelationKind>("kind"));
            t.HasCheckConstraint("ck_passage_relation_rank", "rank BETWEEN 1 AND 3");
            t.HasCheckConstraint("ck_passage_relation_pool_rank", "pool_rank >= 1");
            t.HasCheckConstraint("ck_passage_relation_pair", "source_segment_id <> target_segment_id");
            t.HasCheckConstraint("ck_passage_relation_evidence", "jsonb_typeof(evidence) = 'object'");
        });
        builder.HasKey(r => new { r.EncodingConfigId, r.RelationMethodId, r.SourceSegmentId, r.TargetSegmentId });
        builder.HasIndex(r => new { r.EncodingConfigId, r.RelationMethodId, r.SourceSegmentId, r.Kind, r.Rank }).IsUnique()
            .HasDatabaseName("ux_passage_relation_rank");
        builder.Property(r => r.Kind).HasEnumText();
        builder.Property(r => r.Evidence).HasColumnType("jsonb").IsRequired();
        builder.HasOne<EncodingConfig>().WithMany().HasForeignKey(r => r.EncodingConfigId)
            .HasConstraintName("fk_passage_relation_encoding_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RelationMethod>().WithMany().HasForeignKey(r => r.RelationMethodId)
            .HasConstraintName("fk_passage_relation_relation_method").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(r => r.SourceSegmentId)
            .HasConstraintName("fk_passage_relation_source_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(r => r.TargetSegmentId)
            .HasConstraintName("fk_passage_relation_target_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Work>().WithMany().HasForeignKey(r => r.TargetWorkId)
            .HasConstraintName("fk_passage_relation_work").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisRun>().WithMany().HasForeignKey(r => r.RunId)
            .HasConstraintName("fk_passage_relation_analysis_run").OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class RelationSourceConfiguration : IEntityTypeConfiguration<RelationSource>
{
    public void Configure(EntityTypeBuilder<RelationSource> builder)
    {
        builder.ToTable("relation_source", AnalysisSchemas.Semantics, t =>
        {
            t.HasCheckConstraint("ck_relation_source_counts", "similar_count BETWEEN 0 AND 3 AND opposite_count BETWEEN 0 AND 3");
            t.HasCheckConstraint("ck_relation_source_examined", "similar_examined >= 0 AND opposite_examined >= 0");
        });
        builder.HasKey(s => new { s.EncodingConfigId, s.RelationMethodId, s.SourceSegmentId });
        builder.HasOne<EncodingConfig>().WithMany().HasForeignKey(s => s.EncodingConfigId)
            .HasConstraintName("fk_relation_source_encoding_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RelationMethod>().WithMany().HasForeignKey(s => s.RelationMethodId)
            .HasConstraintName("fk_relation_source_relation_method").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(s => s.SourceSegmentId)
            .HasConstraintName("fk_relation_source_source_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisRun>().WithMany().HasForeignKey(s => s.RunId)
            .HasConstraintName("fk_relation_source_analysis_run").OnDelete(DeleteBehavior.Restrict);
    }
}
