using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NpgsqlTypes;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Search;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Search;

/// <summary>
/// The lexical search data of a revision (M10): derived data, one row per revision. It is removed by <c>search index</c>
/// when its dataset no longer allows it; the revision and its text are never changed by it.
/// </summary>
internal sealed class RevisionSearchDataConfiguration : IEntityTypeConfiguration<RevisionSearchData>
{
    public void Configure(EntityTypeBuilder<RevisionSearchData> builder)
    {
        builder.ToTable("revision_search_data", t =>
        {
            t.HasCheckConstraint("ck_revision_search_data_method", "method ~ '^[a-z][a-z0-9-]{0,31}$'");
            t.HasCheckConstraint("ck_revision_search_data_method_version", "method_version >= 1");
            t.HasCheckConstraint("ck_revision_search_data_segment_count", "segment_count >= 1");
        });
        builder.HasKey(d => d.RevisionId);
        builder.HasOne<TextVersionRevision>().WithOne().HasForeignKey<RevisionSearchData>(d => d.RevisionId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(d => d.Method).IsRequired();
        builder.Property(d => d.VerdictReason).IsRequired();
    }
}

/// <summary>
/// One segment's lexical forms. It belongs to the search data of its revision (removed with it) and to its segment; the
/// segment must be of that same revision, which the composite foreign key to the segment's (id, revision) enforces.
/// </summary>
/// <remarks>
/// <c>full_text</c> (M10, SRCH-04) is a stored generated column: PostgreSQL computes the vector from the row's own
/// configuration and input line when the row is written, with its built-in configurations only (<see cref="FullTextForms"/>).
/// It exists only while the row does, so it is built and removed exactly like the rest of the search data. The GIN index
/// serves <c>@@</c> queries; every query also restricts <c>revision_id</c> to the searchable revisions.
/// </remarks>
internal sealed class SegmentSearchDataConfiguration : IEntityTypeConfiguration<SegmentSearchData>
{
    public const string FullTextColumn = "full_text";

    // CASE over constant configurations keeps the expression immutable, as a generated column requires.
    private const string FullTextSql =
        "CASE text_search_config WHEN 'english' THEN to_tsvector('english'::regconfig, full_text_input) " +
        "WHEN 'russian' THEN to_tsvector('russian'::regconfig, full_text_input) " +
        "ELSE to_tsvector('simple'::regconfig, full_text_input) END";

    public void Configure(EntityTypeBuilder<SegmentSearchData> builder)
    {
        builder.ToTable("segment_search_data", t =>
        {
            t.HasCheckConstraint("ck_segment_search_data_token_lines", "left(tokens, 1) = ' ' AND left(folded_tokens, 1) = ' '");
            t.HasCheckConstraint("ck_segment_search_data_full_text_input", "left(full_text_input, 1) = ' '");
            t.HasCheckConstraint("ck_segment_search_data_text_search_config", "text_search_config IN ('english', 'russian', 'simple')");
        });
        builder.HasKey(s => s.SegmentId);
        // The segment must belong to the search data's revision: (segment_id, revision_id) → segment (id, revision_id).
        builder.HasOne<Segment>().WithOne()
            .HasForeignKey<SegmentSearchData>(s => new { s.SegmentId, s.RevisionId })
            .HasPrincipalKey<Segment>(s => new { s.Id, s.RevisionId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<RevisionSearchData>().WithMany().HasForeignKey(s => s.RevisionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(s => s.RevisionId);
        builder.Property(s => s.Folded).IsRequired();
        builder.Property(s => s.Tokens).IsRequired();
        builder.Property(s => s.FoldedTokens).IsRequired();
        builder.Property(s => s.TextSearchConfig).IsRequired();
        builder.Property(s => s.FullTextInput).IsRequired();
        builder.Property<NpgsqlTsVector>("FullText").HasColumnName(FullTextColumn).HasColumnType("tsvector")
            .HasComputedColumnSql(FullTextSql, stored: true);
        builder.HasIndex("FullText").HasMethod("gin");
    }
}

/// <summary>A curated reference name of a work (M10): unique per work, language and value; never changed by curation.</summary>
internal sealed class WorkReferenceNameConfiguration : IEntityTypeConfiguration<WorkReferenceName>
{
    public void Configure(EntityTypeBuilder<WorkReferenceName> builder)
    {
        builder.ToTable("work_reference_name", t =>
        {
            t.HasCheckConstraint("ck_work_reference_name_kind", EnumText.Check<ReferenceNameKind>("kind"));
            t.HasCheckConstraint("ck_work_reference_name_value", $"char_length(value) BETWEEN 1 AND {WorkReferenceName.MaxValueLength} AND value = btrim(value)");
            t.HasCheckConstraint("ck_work_reference_name_folded", "char_length(folded_value) >= 1");
        });
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Id).UseIdentityByDefaultColumn();
        builder.HasOne<Work>().WithMany().HasForeignKey(n => n.WorkId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(n => n.Language).HasConversion(new LanguageTagConverter()).HasMaxLength(Domain.Common.LanguageTag.MaxLength).IsRequired();
        builder.HasIndex(n => new { n.WorkId, n.Language, n.Value }).IsUnique();
        builder.HasIndex(n => n.FoldedValue);
        builder.Property(n => n.Value).IsRequired();
        builder.Property(n => n.FoldedValue).IsRequired();
        builder.Property(n => n.Kind).HasEnumText();
        builder.Property(n => n.Basis).IsRequired();
        builder.Property(n => n.DecisionReference).IsRequired();
    }
}
