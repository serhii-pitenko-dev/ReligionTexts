using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Library;

internal sealed class CollectionConfiguration : IEntityTypeConfiguration<Collection>
{
    public void Configure(EntityTypeBuilder<Collection> builder)
    {
        builder.ToTable("collection", t => t.HasCheckConstraint("ck_collection_contents", EnumText.Check<CollectionContents>("contents")));
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Key).IsRequired();
        builder.HasIndex(c => c.Key).IsUnique();
        builder.Property(c => c.Contents).HasEnumText();
        builder.Property(c => c.DecisionReference).IsRequired();

        // As tradition_name: at most one name per language.
        builder.OwnsMany(c => c.Names, name =>
        {
            name.ToTable("collection_name", n => n.HasCheckConstraint(
                "ck_collection_name_origin", EnumText.Check<LocalizedTextOrigin>("origin")));
            name.WithOwner().HasForeignKey("CollectionId");
            name.Property<long>("Id").UseIdentityByDefaultColumn();
            name.HasKey("Id").HasName("pk_collection_name");
            name.Property(n => n.Language).HasConversion(new LanguageTagConverter()).HasMaxLength(LanguageTag.MaxLength);
            name.Property(n => n.Value).IsRequired();
            name.Property(n => n.Origin).HasEnumText();
            name.HasIndex("CollectionId", nameof(LocalizedText.Language)).IsUnique();
        });
    }
}

/// <summary>
/// The membership rows are the only representation of the collection tree. The database enforces each rule that one
/// row can break (exactly one target, a positive position, no self-membership) and the rules across rows that an index
/// can hold (one position per collection, a work once per collection, one parent per collection). Cycles are refused by
/// the trigger <c>trg_collection_member_no_cycle</c>, added in SQL by the migration.
/// </summary>
internal sealed class CollectionMemberConfiguration : IEntityTypeConfiguration<CollectionMember>
{
    public void Configure(EntityTypeBuilder<CollectionMember> builder)
    {
        builder.ToTable("collection_member", t =>
        {
            t.HasCheckConstraint("ck_collection_member_origin", EnumText.Check<AssociationOrigin>("origin"));
            t.HasCheckConstraint("ck_collection_member_position", "position >= 1");
            t.HasCheckConstraint("ck_collection_member_one_target", "num_nonnulls(work_id, child_collection_id) = 1");
            t.HasCheckConstraint("ck_collection_member_not_self", "child_collection_id IS DISTINCT FROM collection_id");
        });
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedNever();
        builder.HasOne<Collection>().WithMany().HasForeignKey(m => m.CollectionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Work>().WithMany().HasForeignKey(m => m.WorkId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Collection>().WithMany().HasForeignKey(m => m.ChildCollectionId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(m => m.Origin).HasEnumText();
        builder.Property(m => m.DecisionReference).IsRequired();

        builder.HasIndex(m => new { m.CollectionId, m.Position }).IsUnique();
        builder.HasIndex(m => new { m.CollectionId, m.WorkId }).IsUnique().HasFilter("work_id IS NOT NULL");
        builder.HasIndex(m => m.ChildCollectionId).IsUnique().HasFilter("child_collection_id IS NOT NULL");
        builder.HasIndex(m => m.WorkId);
    }
}
