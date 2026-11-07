using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligionTexts.Domain.Common;
using ReligionTexts.Domain.Corpus;
using ReligionTexts.Domain.Ingestion;
using ReligionTexts.Domain.Library;
using ReligionTexts.Domain.Sources;

namespace ReligionTexts.Infrastructure.Persistence.Configurations.Corpus;

internal sealed class PublicationConfiguration : IEntityTypeConfiguration<Publication>
{
    public void Configure(EntityTypeBuilder<Publication> builder)
    {
        builder.ToTable("publication", t =>
        {
            t.HasCheckConstraint("ck_publication_kind", EnumText.Check<PublicationKind>("kind"));
            t.HasCheckConstraint(
                "ck_publication_translation_basis_kind",
                EnumText.Check<TranslationBasisKind>("translation_basis_kind"));

            // A translation edition always states its basis, even when the basis is "unknown"; other kinds have none.
            t.HasCheckConstraint(
                "ck_publication_translation_basis",
                "(kind = 'translation_edition') = (translation_basis_kind IS NOT NULL) " +
                "AND (translation_basis_kind IS NULL) = (translation_basis_evidence IS NULL)");
        });
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).ValueGeneratedNever();
        builder.Property(p => p.Key).IsRequired();
        builder.HasIndex(p => p.Key).IsUnique();
        builder.Property(p => p.Kind).HasEnumText();
        builder.Property(p => p.TitleAsPublished).IsRequired();

        // Stored in the publication row; materialized through TranslationBasis's constructor.
        builder.OwnsOne(p => p.TranslationBasis, basis =>
        {
            basis.Property(b => b.Kind).HasColumnName("translation_basis_kind").HasEnumText();
            basis.Property(b => b.Evidence).HasColumnName("translation_basis_evidence");
        });
    }
}

internal sealed class TextVersionConfiguration : IEntityTypeConfiguration<TextVersion>
{
    public void Configure(EntityTypeBuilder<TextVersion> builder)
    {
        // The composite foreign key (current_revision_id, id) → text_version_revision (id, text_version_id) and the
        // deferred check that the current revision is published are added in SQL by the migration.
        builder.ToTable("text_version", t => t.HasCheckConstraint("ck_text_version_kind", EnumText.Check<TextVersionKind>("kind")));
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        builder.Property(t => t.Key).IsRequired();
        builder.HasIndex(t => t.Key).IsUnique();
        builder.Property(t => t.Kind).HasEnumText();
        builder.Property(t => t.Language)
            .HasConversion(new LanguageTagConverter())
            .HasColumnName("language_tag")
            .HasMaxLength(LanguageTag.MaxLength);
        builder.HasIndex(t => new { t.WorkId, t.Language });
        builder.HasOne<Work>().WithMany().HasForeignKey(t => t.WorkId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Publication>().WithMany().HasForeignKey(t => t.PublicationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TextVersionRevision>().WithMany().HasForeignKey(t => t.CurrentRevisionId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class TextVersionRevisionConfiguration : IEntityTypeConfiguration<TextVersionRevision>
{
    public void Configure(EntityTypeBuilder<TextVersionRevision> builder)
    {
        builder.ToTable("text_version_revision", t =>
        {
            t.HasCheckConstraint("ck_text_version_revision_status", EnumText.Check<TextVersionRevisionStatus>("status"));
            t.HasCheckConstraint("ck_text_version_revision_published_at", "(status = 'published') = (published_at IS NOT NULL)");
            t.HasCheckConstraint(
                "ck_text_version_revision_content_digest",
                "(status = 'importing') = (content_digest IS NULL) AND (content_digest IS NULL OR content_digest ~ '^[0-9a-f]{64}$')");
        });
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Status).HasEnumText();
        builder.HasOne<TextVersion>().WithMany().HasForeignKey(r => r.TextVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<DatasetVersion>().WithMany().HasForeignKey(r => r.DatasetVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ImportRun>().WithMany().HasForeignKey(r => r.ImportRunId).OnDelete(DeleteBehavior.Restrict);

        // Target of the composite foreign key from text_version (current revision of the same text version).
        builder.HasIndex(r => new { r.Id, r.TextVersionId }, "ux_text_version_revision_id_text_version").HasDatabaseName("ux_text_version_revision_id_text_version").IsUnique();

        // At most one published revision and at most one revision in progress per text version (PERSISTENCE_DESIGN §8).
        builder.HasIndex(r => r.TextVersionId, "ux_text_version_revision_published").HasDatabaseName("ux_text_version_revision_published").IsUnique().HasFilter("status = 'published'");
        builder.HasIndex(r => r.TextVersionId, "ux_text_version_revision_in_progress").HasDatabaseName("ux_text_version_revision_in_progress")
            .IsUnique()
            .HasFilter("status IN ('importing', 'validated')");
    }
}

internal sealed class DivisionConfiguration : IEntityTypeConfiguration<Division>
{
    public void Configure(EntityTypeBuilder<Division> builder)
    {
        builder.ToTable("division", t => t.HasCheckConstraint("ck_division_ordinal", "ordinal >= 1"));
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).UseIdentityByDefaultColumn();
        builder.HasOne<TextVersionRevision>().WithMany().HasForeignKey(d => d.RevisionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(d => new { d.RevisionId, d.Ordinal }).IsUnique();

        // Target of the composite foreign key from segment (a segment's division is in the segment's revision).
        builder.HasIndex(d => new { d.Id, d.RevisionId }, "ux_division_id_revision").HasDatabaseName("ux_division_id_revision").IsUnique();
    }
}

internal sealed class SegmentConfiguration : IEntityTypeConfiguration<Segment>
{
    public void Configure(EntityTypeBuilder<Segment> builder)
    {
        // The composite foreign key (division_id, revision_id) → division (id, revision_id) is added in SQL by the migration.
        builder.ToTable("segment", t => t.HasCheckConstraint("ck_segment_seq", "seq >= 1"));
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).UseIdentityByDefaultColumn();
        builder.Property(s => s.Sequence).HasColumnName("seq");
        builder.Property(s => s.Key).HasColumnName("segment_key").IsRequired();
        builder.Property(s => s.Text).HasColumnType("text").IsRequired();
        builder.HasOne<TextVersionRevision>().WithMany().HasForeignKey(s => s.RevisionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.Division).WithMany().HasForeignKey(s => s.DivisionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(s => new { s.RevisionId, s.Sequence }).IsUnique();
        builder.HasIndex(s => new { s.RevisionId, s.Key }).IsUnique();
        builder.HasIndex(s => new { s.DivisionId, s.Sequence });
    }
}
