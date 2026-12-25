using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Library;

internal sealed class TraditionConfiguration : IEntityTypeConfiguration<Tradition>
{
    public void Configure(EntityTypeBuilder<Tradition> builder)
    {
        builder.ToTable("tradition");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();
        builder.Property(t => t.Key).IsRequired();
        builder.HasIndex(t => t.Key).IsUnique();
        builder.Property(t => t.DecisionReference).IsRequired();

        // As work_title: a name has no identity of its own, and the surrogate key only lets EF Core track the rows. Unlike
        // work titles, a tradition has at most one name per language.
        builder.OwnsMany(t => t.Names, name =>
        {
            name.ToTable("tradition_name", n => n.HasCheckConstraint(
                "ck_tradition_name_origin", EnumText.Check<LocalizedTextOrigin>("origin")));
            name.WithOwner().HasForeignKey("TraditionId");
            name.Property<long>("Id").UseIdentityByDefaultColumn();
            // Named explicitly: the naming convention leaves this key as "PK_tradition_name", apparently because
            // LocalizedText is now owned by two entity types (generated migration reviewed 2026-11-09).
            name.HasKey("Id").HasName("pk_tradition_name");
            name.Property(n => n.Language).HasConversion(new LanguageTagConverter()).HasMaxLength(LanguageTag.MaxLength);
            name.Property(n => n.Value).IsRequired();
            name.Property(n => n.Origin).HasEnumText();
            name.HasIndex("TraditionId", nameof(LocalizedText.Language)).IsUnique();
        });
    }
}

internal sealed class WorkTraditionAssociationConfiguration : IEntityTypeConfiguration<WorkTraditionAssociation>
{
    public void Configure(EntityTypeBuilder<WorkTraditionAssociation> builder)
    {
        builder.ToTable("work_tradition_association", t => t.HasCheckConstraint(
            "ck_work_tradition_association_origin", EnumText.Check<AssociationOrigin>("origin")));
        builder.HasKey(a => new { a.WorkId, a.TraditionId });
        builder.HasOne<Work>().WithMany().HasForeignKey(a => a.WorkId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Tradition>().WithMany().HasForeignKey(a => a.TraditionId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(a => a.Origin).HasEnumText();
        builder.Property(a => a.DecisionReference).IsRequired();
        builder.HasIndex(a => a.TraditionId);
    }
}
