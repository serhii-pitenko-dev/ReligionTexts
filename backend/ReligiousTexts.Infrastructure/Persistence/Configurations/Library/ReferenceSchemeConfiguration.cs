using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Library;

internal sealed class ReferenceSchemeConfiguration : IEntityTypeConfiguration<ReferenceScheme>
{
    public void Configure(EntityTypeBuilder<ReferenceScheme> builder)
    {
        builder.ToTable("reference_scheme", t => t.HasCheckConstraint("ck_reference_scheme_syntax", EnumText.Check<LocusSyntax>("syntax")));
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.Property(s => s.Key).IsRequired();
        builder.HasIndex(s => s.Key).IsUnique();
        builder.Property(s => s.Syntax).HasEnumText();
        builder.Property(s => s.DecisionReference).IsRequired();
        builder.HasMany(s => s.Levels).WithOne().HasForeignKey(l => l.SchemeId).OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(s => s.Levels).HasField("_levels").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class ReferenceSchemeLevelConfiguration : IEntityTypeConfiguration<ReferenceSchemeLevel>
{
    public void Configure(EntityTypeBuilder<ReferenceSchemeLevel> builder)
    {
        builder.ToTable("reference_scheme_level", t => t.HasCheckConstraint("ck_reference_scheme_level_depth", "depth >= 1"));
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedNever();
        builder.Property(l => l.Key).IsRequired();
        builder.HasIndex(l => new { l.SchemeId, l.Depth }).IsUnique();
        builder.HasIndex(l => new { l.SchemeId, l.Key }).IsUnique();

        // As tradition_name: at most one name per language.
        builder.OwnsMany(l => l.Names, name =>
        {
            name.ToTable("reference_scheme_level_name", n => n.HasCheckConstraint(
                "ck_reference_scheme_level_name_origin", EnumText.Check<LocalizedTextOrigin>("origin")));
            name.WithOwner().HasForeignKey("LevelId");
            name.Property<long>("Id").UseIdentityByDefaultColumn();
            name.HasKey("Id").HasName("pk_reference_scheme_level_name");
            name.Property(n => n.Language).HasConversion(new LanguageTagConverter()).HasMaxLength(LanguageTag.MaxLength);
            name.Property(n => n.Value).IsRequired();
            name.Property(n => n.Origin).HasEnumText();
            name.HasIndex("LevelId", nameof(LocalizedText.Language)).IsUnique();
        });
    }
}

/// <summary>One row per work at most: the work is the key. The work's own row is never changed.</summary>
internal sealed class WorkCanonicalSchemeConfiguration : IEntityTypeConfiguration<WorkCanonicalScheme>
{
    public void Configure(EntityTypeBuilder<WorkCanonicalScheme> builder)
    {
        builder.ToTable("work_canonical_scheme", t => t.HasCheckConstraint("ck_work_canonical_scheme_origin", EnumText.Check<AssociationOrigin>("origin")));
        builder.HasKey(a => a.WorkId);
        builder.HasOne<Work>().WithOne().HasForeignKey<WorkCanonicalScheme>(a => a.WorkId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ReferenceScheme>().WithMany().HasForeignKey(a => a.SchemeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(a => a.SchemeId);
        builder.Property(a => a.Origin).HasEnumText();
        builder.Property(a => a.DecisionReference).IsRequired();
    }
}

/// <summary>
/// One set per revision and scheme. Its (id, revision) pair is an alternate key, so each locator's foreign key carries the
/// set's revision, and a second foreign key ties the locator's segment to that same revision: a locator can never point
/// at a segment of another revision.
/// </summary>
internal sealed class SegmentLocatorSetConfiguration : IEntityTypeConfiguration<SegmentLocatorSet>
{
    public void Configure(EntityTypeBuilder<SegmentLocatorSet> builder)
    {
        builder.ToTable("segment_locator_set", t =>
        {
            t.HasCheckConstraint("ck_segment_locator_set_method", EnumText.Check<LocatorMethod>("method"));
            t.HasCheckConstraint("ck_segment_locator_set_method_version", "method_version >= 1");
            t.HasCheckConstraint("ck_segment_locator_set_locator_count", "locator_count >= 1");
            t.HasCheckConstraint("ck_segment_locator_set_digest", "digest ~ '^[0-9a-f]{64}$'");
        });
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();
        builder.HasAlternateKey(s => new { s.Id, s.RevisionId });
        builder.HasOne<TextVersionRevision>().WithMany().HasForeignKey(s => s.RevisionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<ReferenceScheme>().WithMany().HasForeignKey(s => s.SchemeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(s => new { s.RevisionId, s.SchemeId }).IsUnique();
        builder.HasIndex(s => s.SchemeId);
        builder.Property(s => s.Method).HasEnumText();
        builder.Property(s => s.Digest).IsRequired();
        builder.Property(s => s.DecisionReference).IsRequired();
        builder.HasMany(s => s.Locators).WithOne()
            .HasForeignKey(l => new { l.SetId, l.RevisionId })
            .HasPrincipalKey(s => new { s.Id, s.RevisionId })
            .OnDelete(DeleteBehavior.Restrict);
        builder.Navigation(s => s.Locators).HasField("_locators").UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}

internal sealed class SegmentLocatorConfiguration : IEntityTypeConfiguration<SegmentLocator>
{
    public void Configure(EntityTypeBuilder<SegmentLocator> builder)
    {
        builder.ToTable("segment_locator", t => t.HasCheckConstraint("ck_segment_locator_sort_key", "sort_key >= 1"));
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).UseIdentityByDefaultColumn();
        builder.Property(l => l.SourceLabel).IsRequired();
        builder.Property(l => l.LocatorVerbatim).IsRequired();
        builder.Property(l => l.LocusPath).IsRequired();
        // The segment must belong to the set's revision: (segment_id, revision_id) → segment (id, revision_id).
        builder.HasOne<Segment>().WithMany()
            .HasForeignKey(l => new { l.SegmentId, l.RevisionId })
            .HasPrincipalKey(s => new { s.Id, s.RevisionId })
            .OnDelete(DeleteBehavior.Restrict);
        // A segment may stand at several loci of one set (VerseNumber, M08: a passage the source numbers with several
        // verses); a locus never has two segments of a set.
        builder.HasIndex(l => new { l.SetId, l.SegmentId });
        builder.HasIndex(l => new { l.SetId, l.LocusPath }).IsUnique();
        builder.HasIndex(l => new { l.SetId, l.SortKey }).IsUnique();
    }
}
