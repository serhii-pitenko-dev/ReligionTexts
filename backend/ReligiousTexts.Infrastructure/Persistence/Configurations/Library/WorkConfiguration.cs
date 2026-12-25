using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Library;

internal sealed class WorkConfiguration : IEntityTypeConfiguration<Work>
{
    public void Configure(EntityTypeBuilder<Work> builder)
    {
        builder.ToTable("work");
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).ValueGeneratedNever();
        builder.Property(w => w.Key).IsRequired();
        builder.HasIndex(w => w.Key).IsUnique();

        // Read through the backing field _titles. A title has no identity of its own; the surrogate key only lets
        // EF Core track the rows, and the order of titles is not stored (M04 blueprint §12.1).
        builder.OwnsMany(w => w.Titles, title =>
        {
            title.ToTable("work_title", t => t.HasCheckConstraint(
                "ck_work_title_origin", EnumText.Check<LocalizedTextOrigin>("origin")));
            title.WithOwner().HasForeignKey("WorkId");
            title.Property<long>("Id").UseIdentityByDefaultColumn();
            title.HasKey("Id");
            title.Property(t => t.Language).HasConversion(new LanguageTagConverter()).HasMaxLength(LanguageTag.MaxLength);
            title.Property(t => t.Value).IsRequired();
            title.Property(t => t.Origin).HasEnumText();
            title.HasIndex("WorkId", nameof(LocalizedText.Language), nameof(LocalizedText.Value)).IsUnique();
        });
    }
}
