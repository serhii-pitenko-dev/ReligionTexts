using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Embeddings;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Processing;
using ReligiousTexts.Domain.Semantics;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Analysis;

/// <summary>
/// An encoding configuration. Its alternate key (id, dimension, unit_kind) is what every vector row refers to, so a
/// vector can only carry its configuration's dimension and unit kind.
/// </summary>
internal sealed class EncodingConfigConfiguration : IEntityTypeConfiguration<EncodingConfig>
{
    public void Configure(EntityTypeBuilder<EncodingConfig> builder)
    {
        builder.ToTable("encoding_config", AnalysisSchemas.Embeddings, t =>
        {
            t.HasCheckConstraint("ck_encoding_config_config_sha256", AnalysisSchemas.Sha256Check("config_sha256"));
            // pgvector's own limit for an indexable vector is 2000 (HNSW) and 16000 for storage; any positive size is stored.
            t.HasCheckConstraint("ck_encoding_config_dimension", "dimension BETWEEN 1 AND 16000");
            t.HasCheckConstraint("ck_encoding_config_unit_kind", EnumText.Check<EmbeddingUnitKind>("unit_kind"));
            t.HasCheckConstraint("ck_encoding_config_max_sequence_length", "max_sequence_length >= 1");
            t.HasCheckConstraint("ck_encoding_config_model_revision", "char_length(model_revision) >= 7");
            t.HasCheckConstraint("ck_encoding_config_config", "jsonb_typeof(config) = 'object'");
        });
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).UseIdentityByDefaultColumn();
        builder.HasAlternateKey(c => new { c.Id, c.Dimension, c.UnitKind }).HasName("ak_encoding_config_id_dimension_unit_kind");
        builder.HasIndex(c => c.ConfigSha256).IsUnique();
        builder.Property(c => c.UnitKind).HasEnumText();
        builder.Property(c => c.ConfigSha256).IsRequired();
        builder.Property(c => c.ModelKey).IsRequired();
        builder.Property(c => c.ModelRepository).IsRequired();
        builder.Property(c => c.ModelRevision).IsRequired();
        builder.Property(c => c.InputForm).IsRequired();
        builder.Property(c => c.Prompt).IsRequired();
        builder.Property(c => c.Pooling).IsRequired();
        builder.Property(c => c.Precision).IsRequired();
        builder.Property(c => c.Config).HasColumnType("jsonb").IsRequired();
    }
}

/// <summary>
/// A segment vector: one per (configuration, unit). <c>real[]</c> with the vector check; composite foreign key to the
/// configuration's (id, dimension, unit_kind); the unit must be admitted (and so its revision).
/// </summary>
internal sealed class SegmentEmbeddingConfiguration : IEntityTypeConfiguration<SegmentEmbedding>
{
    public void Configure(EntityTypeBuilder<SegmentEmbedding> builder)
    {
        builder.ToTable("segment_embedding", AnalysisSchemas.Embeddings, t =>
        {
            t.HasCheckConstraint("ck_segment_embedding_unit_kind", "unit_kind = 'segment'");
            t.HasCheckConstraint("ck_segment_embedding_vector", AnalysisSchemas.VectorCheck("embedding"));
            t.HasCheckConstraint("ck_segment_embedding_input_sha256", AnalysisSchemas.Sha256Check("input_sha256"));
        });
        builder.HasKey(e => new { e.EncodingConfigId, e.SegmentId });
        builder.Property(e => e.UnitKind).HasEnumText().HasDefaultValueSql("'segment'");
        builder.Property(e => e.Embedding).HasColumnType("real[]").IsRequired();
        builder.Property(e => e.InputSha256).IsRequired();
        builder.HasOne<EncodingConfig>().WithMany()
            .HasForeignKey(e => new { e.EncodingConfigId, e.Dimension, e.UnitKind })
            .HasPrincipalKey(c => new { c.Id, c.Dimension, c.UnitKind })
            .HasConstraintName("fk_segment_embedding_encoding_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(e => e.SegmentId)
            .HasConstraintName("fk_segment_embedding_analysis_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisRun>().WithMany().HasForeignKey(e => e.RunId)
            .HasConstraintName("fk_segment_embedding_analysis_run").OnDelete(DeleteBehavior.Restrict);
    }
}

/// <summary>A context-span vector: one per (context configuration, span); constraints as for segment vectors.</summary>
internal sealed class ContextEmbeddingConfiguration : IEntityTypeConfiguration<ContextEmbedding>
{
    public void Configure(EntityTypeBuilder<ContextEmbedding> builder)
    {
        builder.ToTable("context_embedding", AnalysisSchemas.Embeddings, t =>
        {
            t.HasCheckConstraint("ck_context_embedding_unit_kind", "unit_kind = 'context_span'");
            t.HasCheckConstraint("ck_context_embedding_vector", AnalysisSchemas.VectorCheck("embedding"));
        });
        builder.HasKey(e => new { e.EncodingConfigId, e.ContextSpanId });
        builder.Property(e => e.UnitKind).HasEnumText().HasDefaultValueSql("'context_span'");
        builder.Property(e => e.Embedding).HasColumnType("real[]").IsRequired();
        builder.HasOne<EncodingConfig>().WithMany()
            .HasForeignKey(e => new { e.EncodingConfigId, e.Dimension, e.UnitKind })
            .HasPrincipalKey(c => new { c.Id, c.Dimension, c.UnitKind })
            .HasConstraintName("fk_context_embedding_encoding_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ContextSpan>().WithMany().HasForeignKey(e => e.ContextSpanId)
            .HasConstraintName("fk_context_embedding_context_span").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisRun>().WithMany().HasForeignKey(e => e.RunId)
            .HasConstraintName("fk_context_embedding_analysis_run").OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class RetrievalMethodConfiguration : IEntityTypeConfiguration<RetrievalMethod>
{
    public void Configure(EntityTypeBuilder<RetrievalMethod> builder)
    {
        builder.ToTable("retrieval_method", AnalysisSchemas.Embeddings, t =>
        {
            t.HasCheckConstraint("ck_retrieval_method_method_sha256", AnalysisSchemas.Sha256Check("method_sha256"));
            t.HasCheckConstraint("ck_retrieval_method_params", "jsonb_typeof(params) = 'object'");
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

/// <summary>A retrieval candidate: unique per rank in the target work, and per overall rank where one is set.</summary>
internal sealed class SimilarityCandidateConfiguration : IEntityTypeConfiguration<SimilarityCandidate>
{
    public void Configure(EntityTypeBuilder<SimilarityCandidate> builder)
    {
        builder.ToTable("similarity_candidate", AnalysisSchemas.Embeddings, t =>
        {
            t.HasCheckConstraint("ck_similarity_candidate_pair", "source_segment_id <> target_segment_id");
            t.HasCheckConstraint("ck_similarity_candidate_ranks", "rank_in_work >= 1 AND (overall_rank IS NULL OR overall_rank >= 1)");
        });
        builder.HasKey(c => new { c.EncodingConfigId, c.RetrievalMethodId, c.SourceSegmentId, c.TargetSegmentId });
        builder.HasIndex(c => new { c.EncodingConfigId, c.RetrievalMethodId, c.SourceSegmentId, c.TargetWorkId, c.RankInWork })
            .IsUnique().HasDatabaseName("ux_similarity_candidate_rank_in_work");
        builder.HasIndex(c => new { c.EncodingConfigId, c.RetrievalMethodId, c.SourceSegmentId, c.OverallRank })
            .IsUnique().HasFilter("overall_rank IS NOT NULL").HasDatabaseName("ux_similarity_candidate_overall_rank");
        builder.HasOne<EncodingConfig>().WithMany().HasForeignKey(c => c.EncodingConfigId)
            .HasConstraintName("fk_similarity_candidate_encoding_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RetrievalMethod>().WithMany().HasForeignKey(c => c.RetrievalMethodId)
            .HasConstraintName("fk_similarity_candidate_retrieval_method").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(c => c.SourceSegmentId)
            .HasConstraintName("fk_similarity_candidate_source_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(c => c.TargetSegmentId)
            .HasConstraintName("fk_similarity_candidate_target_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Work>().WithMany().HasForeignKey(c => c.TargetWorkId)
            .HasConstraintName("fk_similarity_candidate_work").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisRun>().WithMany().HasForeignKey(c => c.RunId)
            .HasConstraintName("fk_similarity_candidate_analysis_run").OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class SimilarityCandidateSourceConfiguration : IEntityTypeConfiguration<SimilarityCandidateSource>
{
    public void Configure(EntityTypeBuilder<SimilarityCandidateSource> builder)
    {
        builder.ToTable("similarity_candidate_source", AnalysisSchemas.Embeddings,
            t => t.HasCheckConstraint("ck_similarity_candidate_source_count", "candidate_count >= 0"));
        builder.HasKey(s => new { s.EncodingConfigId, s.RetrievalMethodId, s.SourceSegmentId });
        builder.HasOne<EncodingConfig>().WithMany().HasForeignKey(s => s.EncodingConfigId)
            .HasConstraintName("fk_similarity_candidate_source_encoding_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RetrievalMethod>().WithMany().HasForeignKey(s => s.RetrievalMethodId)
            .HasConstraintName("fk_similarity_candidate_source_retrieval_method").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(s => s.SourceSegmentId)
            .HasConstraintName("fk_similarity_candidate_source_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisRun>().WithMany().HasForeignKey(s => s.RunId)
            .HasConstraintName("fk_similarity_candidate_source_analysis_run").OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class SegmentNeighborConfiguration : IEntityTypeConfiguration<SegmentNeighbor>
{
    public void Configure(EntityTypeBuilder<SegmentNeighbor> builder)
    {
        builder.ToTable("segment_neighbor", AnalysisSchemas.Embeddings,
            t => t.HasCheckConstraint("ck_segment_neighbor_rank_in_work", "rank_in_work BETWEEN 1 AND 3"));
        builder.HasKey(n => new { n.EncodingConfigId, n.SourceSegmentId, n.TargetWorkId, n.RankInWork });
        builder.HasIndex(n => new { n.EncodingConfigId, n.SourceSegmentId, n.TargetSegmentId }).IsUnique()
            .HasDatabaseName("ux_segment_neighbor_pair");
        builder.HasOne<EncodingConfig>().WithMany().HasForeignKey(n => n.EncodingConfigId)
            .HasConstraintName("fk_segment_neighbor_encoding_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(n => n.SourceSegmentId)
            .HasConstraintName("fk_segment_neighbor_source_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisUnit>().WithMany().HasForeignKey(n => n.TargetSegmentId)
            .HasConstraintName("fk_segment_neighbor_target_unit").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Work>().WithMany().HasForeignKey(n => n.TargetWorkId)
            .HasConstraintName("fk_segment_neighbor_work").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisRun>().WithMany().HasForeignKey(n => n.RunId)
            .HasConstraintName("fk_segment_neighbor_analysis_run").OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class SpanNeighborhoodConfiguration : IEntityTypeConfiguration<SpanNeighborhood>
{
    public void Configure(EntityTypeBuilder<SpanNeighborhood> builder)
    {
        builder.ToTable("span_neighborhood", AnalysisSchemas.Embeddings,
            t => t.HasCheckConstraint("ck_span_neighborhood_k", "k >= 1"));
        builder.HasKey(n => new { n.ContextEncodingConfigId, n.ContextMethodId, n.ContextSpanId });
        builder.HasOne<EncodingConfig>().WithMany().HasForeignKey(n => n.ContextEncodingConfigId)
            .HasConstraintName("fk_span_neighborhood_encoding_config").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ContextMethod>().WithMany().HasForeignKey(n => n.ContextMethodId)
            .HasConstraintName("fk_span_neighborhood_context_method").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ContextSpan>().WithMany().HasForeignKey(n => n.ContextSpanId)
            .HasConstraintName("fk_span_neighborhood_context_span").OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AnalysisRun>().WithMany().HasForeignKey(n => n.RunId)
            .HasConstraintName("fk_span_neighborhood_analysis_run").OnDelete(DeleteBehavior.Restrict);
    }
}
