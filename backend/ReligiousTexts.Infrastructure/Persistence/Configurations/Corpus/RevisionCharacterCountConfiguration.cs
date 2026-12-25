using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Corpus;

/// <summary>Derived character counts (D-096, LIB-14): one row per revision, reading layer, method and method version.</summary>
internal sealed class RevisionCharacterCountConfiguration : IEntityTypeConfiguration<RevisionCharacterCount>
{
    public void Configure(EntityTypeBuilder<RevisionCharacterCount> builder)
    {
        builder.ToTable("revision_character_count", t =>
        {
            t.HasCheckConstraint("ck_revision_character_count_layer", "reading_layer ~ '^[a-z][a-z0-9:_-]{0,63}$'");
            t.HasCheckConstraint("ck_revision_character_count_method", "method ~ '^[a-z][a-z0-9-]{0,31}$'");
            t.HasCheckConstraint("ck_revision_character_count_method_version", "method_version >= 1");
            t.HasCheckConstraint("ck_revision_character_count_counts", "character_count >= 0 AND segment_count >= 1");
        });
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.HasOne<TextVersionRevision>().WithMany().HasForeignKey(c => c.RevisionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(c => new { c.RevisionId, c.ReadingLayer, c.Method, c.MethodVersion }).IsUnique();
        builder.Property(c => c.ReadingLayer).IsRequired();
        builder.Property(c => c.Method).IsRequired();
    }
}
