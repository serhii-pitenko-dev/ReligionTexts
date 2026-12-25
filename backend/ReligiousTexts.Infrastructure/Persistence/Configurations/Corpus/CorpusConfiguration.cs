using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Ingestion;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;
using ReligiousTexts.Domain.TextualHistory;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Corpus;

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
        builder.ToTable("text_version", t =>
        {
            t.HasCheckConstraint("ck_text_version_kind", EnumText.Check<TextVersionKind>("kind"));
            // I-05 (M08): a transcription has exactly one witness; other kinds have none.
            t.HasCheckConstraint("ck_text_version_witness", "(kind = 'transcription') = (witness_id IS NOT NULL)");
        });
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
        builder.HasOne<Witness>().WithMany().HasForeignKey(t => t.WitnessId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class TextVersionRevisionConfiguration : IEntityTypeConfiguration<TextVersionRevision>
{
    public void Configure(EntityTypeBuilder<TextVersionRevision> builder)
    {
        builder.ToTable("text_version_revision", t =>
        {
            t.HasCheckConstraint("ck_text_version_revision_status", EnumText.Check<TextVersionRevisionStatus>("status"));
            // M08: a superseded revision keeps its publication time; only it has a superseded time.
            t.HasCheckConstraint(
                "ck_text_version_revision_published_at",
                "(status IN ('published', 'superseded')) = (published_at IS NOT NULL) AND (status = 'superseded') = (superseded_at IS NOT NULL)");
            // An importing revision has no digest; a validated, published or superseded one has; a discarded one may have
            // (a rejected held revision keeps it, an interrupted import never had one).
            t.HasCheckConstraint(
                "ck_text_version_revision_content_digest",
                "(status <> 'importing' OR content_digest IS NULL) " +
                "AND (status NOT IN ('validated', 'published', 'superseded') OR content_digest IS NOT NULL) " +
                "AND (content_digest IS NULL OR content_digest ~ '^[0-9a-f]{64}$')");
            // The revision replaced and the owner decision come together, only on a published or superseded revision.
            t.HasCheckConstraint(
                "ck_text_version_revision_supersedes",
                "(supersedes_revision_id IS NULL) = (publication_decision IS NULL) " +
                "AND (supersedes_revision_id IS NULL OR status IN ('published', 'superseded')) " +
                "AND (supersedes_revision_id IS NULL OR supersedes_revision_id <> id)");
            t.HasCheckConstraint("ck_text_version_revision_discard_reason", "(status = 'discarded') = (discard_reason IS NOT NULL)");
        });
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Status).HasEnumText();
        builder.HasOne<TextVersion>().WithMany().HasForeignKey(r => r.TextVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<DatasetVersion>().WithMany().HasForeignKey(r => r.DatasetVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ImportRun>().WithMany().HasForeignKey(r => r.ImportRunId).OnDelete(DeleteBehavior.Restrict);
        // supersedes_revision_id has a composite foreign key (supersedes_revision_id, text_version_id) → (id,
        // text_version_id), added in SQL by the migration ImportJobs, so a revision only replaces one of its own text version.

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
        builder.ToTable("segment", t =>
        {
            t.HasCheckConstraint("ck_segment_seq", "seq >= 1");
            t.HasCheckConstraint("ck_segment_markup", "markup IS NULL OR jsonb_typeof(markup) = 'object'");
        });
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).UseIdentityByDefaultColumn();
        // The alternate key (id, revision_id) that composite foreign keys refer to (M07-C, M10, M12.1). Its existing name is
        // fixed here: a configuration applied before this one (such as the analysis schemas', M12.1) would otherwise create
        // the key while the table still has its default name and give it another name. No schema change.
        builder.HasAlternateKey(s => new { s.Id, s.RevisionId }).HasName("ak_segment_id_revision_id");
        builder.Property(s => s.Sequence).HasColumnName("seq");
        builder.Property(s => s.Key).HasColumnName("segment_key").IsRequired();
        builder.Property(s => s.Text).HasColumnType("text").IsRequired();

        // Structured segments only (M08); plain segments have null. The text stays the authoritative full text.
        builder.Property(s => s.Markup).HasColumnType("jsonb")
            .HasConversion(new SegmentMarkupConverter(), SegmentMarkupConverter.Comparer);
        builder.HasOne<TextVersionRevision>().WithMany().HasForeignKey(s => s.RevisionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(s => s.Division).WithMany().HasForeignKey(s => s.DivisionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(s => new { s.RevisionId, s.Sequence }).IsUnique();
        builder.HasIndex(s => new { s.RevisionId, s.Key }).IsUnique();
        builder.HasIndex(s => new { s.DivisionId, s.Sequence });
    }
}
