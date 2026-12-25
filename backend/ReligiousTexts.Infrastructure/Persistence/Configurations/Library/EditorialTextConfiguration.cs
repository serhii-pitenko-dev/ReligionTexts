using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Infrastructure.Persistence.Configurations.Sources;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Library;

/// <summary>
/// <c>editorial_text</c> (M07-F; PERSISTENCE_DESIGN §7.2): one row per revision of a tradition's description in one
/// language, with its citations in <c>editorial_text_citation</c>, ordered by <c>position</c>. The database repeats the
/// rules one row can break: the state, the editorial marker, the revision, a non-empty body of bounded length, and the
/// review evidence, which a reviewed row must have in full and a draft must not have at all, with an approval reference
/// that is not the curation reference. A tradition with an editorial text cannot be deleted.
/// </summary>
internal sealed class EditorialTextConfiguration : IEntityTypeConfiguration<EditorialText>
{
    public void Configure(EntityTypeBuilder<EditorialText> builder)
    {
        builder.ToTable("editorial_text", t =>
        {
            t.HasCheckConstraint("ck_editorial_text_state", EnumText.Check<EditorialTextState>("state"));
            t.HasCheckConstraint("ck_editorial_text_origin", $"origin = '{EnumText.ToText(LocalizedTextOrigin.Editorial)}'");
            t.HasCheckConstraint("ck_editorial_text_revision", "revision >= 1");
            t.HasCheckConstraint("ck_editorial_text_body", $"body <> '' AND char_length(body) <= {EditorialText.MaxBodyLength}");
            t.HasCheckConstraint("ck_editorial_text_basis", "basis <> ''");
            t.HasCheckConstraint("ck_editorial_text_curation_reference", "curation_reference <> ''");
            t.HasCheckConstraint("ck_editorial_text_review",
                $"CASE state " +
                $"WHEN '{EnumText.ToText(EditorialTextState.Draft)}' THEN reviewer IS NULL AND reviewed_on IS NULL " +
                "AND approval_reference IS NULL AND review_recorded_at IS NULL " +
                $"WHEN '{EnumText.ToText(EditorialTextState.Reviewed)}' THEN reviewer IS NOT NULL AND reviewer <> '' " +
                "AND reviewed_on IS NOT NULL AND approval_reference IS NOT NULL AND approval_reference <> '' " +
                "AND approval_reference <> curation_reference AND review_recorded_at IS NOT NULL " +
                "ELSE false END");
        });
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        builder.Property(t => t.Key).IsRequired();
        builder.HasIndex(t => t.Key).IsUnique();
        builder.HasOne<Tradition>().WithMany().HasForeignKey(t => t.TraditionId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(t => t.Language).HasConversion(new LanguageTagConverter()).HasMaxLength(LanguageTag.MaxLength);
        builder.HasIndex(t => new { t.TraditionId, t.Language, t.Revision }).IsUnique();
        builder.Property(t => t.Body).IsRequired();
        builder.Property(t => t.Basis).IsRequired();
        builder.Property(t => t.Origin).HasEnumText();
        builder.Property(t => t.State).HasEnumText();
        builder.Property(t => t.CurationReference).IsRequired();
        builder.Ignore(t => t.Review);
        builder.OwnsCitations(t => t.Citations, "editorial_text_citation");
    }
}
