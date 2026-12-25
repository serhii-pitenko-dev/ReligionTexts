using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Sources;

/// <summary>
/// <c>bibliographic_reference</c> with its ordered authors and links in their own tables (PERSISTENCE_DESIGN §2: owned
/// collections in their own tables). The database repeats each rule that one row can break; text values are stored
/// exactly as given (<c>text</c>, no normalization).
/// </summary>
internal sealed class BibliographicReferenceConfiguration : IEntityTypeConfiguration<BibliographicReference>
{
    public void Configure(EntityTypeBuilder<BibliographicReference> builder)
    {
        builder.ToTable("bibliographic_reference", t =>
        {
            t.HasCheckConstraint("ck_bibliographic_reference_verification_level", EnumText.Check<VerificationLevel>("verification_level"));
            t.HasCheckConstraint("ck_bibliographic_reference_page_end_needs_start", "page_end IS NULL OR page_start IS NOT NULL");
            t.HasCheckConstraint("ck_bibliographic_reference_doi", @"doi IS NULL OR doi ~ '^10\.[0-9]{4,9}(\.[0-9]+)*/\S+$'");
        });
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).ValueGeneratedNever();
        builder.Property(r => r.Key).IsRequired();
        builder.HasIndex(r => r.Key).IsUnique();
        builder.Property(r => r.Title).IsRequired();
        builder.Property(r => r.TitleLanguage).HasConversion(new LanguageTagConverter()).HasMaxLength(LanguageTag.MaxLength);
        builder.Property(r => r.VerificationLevel).HasEnumText();
        builder.Property(r => r.VerificationBasis).IsRequired();
        builder.Property(r => r.DecisionReference).IsRequired();

        builder.OwnsMany(r => r.Authors, author =>
        {
            author.ToTable("bibliographic_reference_author", a => a.HasCheckConstraint(
                "ck_bibliographic_reference_author_position", "position >= 1"));
            author.WithOwner().HasForeignKey("BibliographicReferenceId");
            author.Property<long>("Id").UseIdentityByDefaultColumn();
            author.HasKey("Id").HasName("pk_bibliographic_reference_author");
            author.Property(a => a.Name).IsRequired();
            author.HasIndex("BibliographicReferenceId", nameof(BibliographicAuthor.Position)).IsUnique();
        });

        builder.OwnsMany(r => r.Links, link =>
        {
            link.ToTable("bibliographic_reference_link", l => l.HasCheckConstraint(
                "ck_bibliographic_reference_link_position", "position >= 1"));
            link.WithOwner().HasForeignKey("BibliographicReferenceId");
            link.Property<long>("Id").UseIdentityByDefaultColumn();
            link.HasKey("Id").HasName("pk_bibliographic_reference_link");
            link.Property(l => l.Url).IsRequired();
            link.HasIndex("BibliographicReferenceId", nameof(BibliographicLink.Position)).IsUnique();
            link.HasIndex("BibliographicReferenceId", nameof(BibliographicLink.Url)).IsUnique();
        });
    }
}

/// <summary>
/// The reusable mapping of <see cref="Citation"/> values for the records that own them (M07-E dating hypotheses:
/// <c>dating_citation</c> and <c>dating_status_citation</c>; later M07-F editorial texts and other owners,
/// PERSISTENCE_DESIGN §7). Each owner keeps its citations in its own table, as an owned collection; there is no shared
/// citation table and no polymorphic owner.
/// </summary>
/// <remarks>
/// M07-E changed this M07-D mapping in two compatible ways: every citation table now stores the citation's
/// <see cref="Citation.Position"/> (checked to be 1 or greater, unique per owner), and an owner can be an owned type as
/// well as an entity (the date claim of a dating hypothesis). M07-D mapped no production citation table, so no existing
/// table changes; M07-D's verification-only owner predates the position column.
/// </remarks>
public static class CitationMapping
{
    /// <summary>
    /// Maps <paramref name="navigation"/> of an entity to <paramref name="table"/>: an identity key, the owner's foreign
    /// key <paramref name="ownerKey"/> (by default <c>{owner type}Id</c>; deleted with the owner), the
    /// <c>position</c> (from 1, unique per owner: the stored order), <c>bibliographic_reference_id</c> (restricted: a
    /// cited reference cannot be deleted, and a citation of a missing reference is refused), the verbatim <c>locator</c>
    /// and the optional <c>quotation</c>, with checks for the position, a non-empty locator and the quotation length.
    /// </summary>
    public static OwnedNavigationBuilder<TOwner, Citation> OwnsCitations<TOwner>(
        this EntityTypeBuilder<TOwner> owner, Expression<Func<TOwner, IEnumerable<Citation>?>> navigation, string table,
        string? ownerKey = null)
        where TOwner : class
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentException.ThrowIfNullOrWhiteSpace(table);

        OwnedNavigationBuilder<TOwner, Citation>? mapped = null;
        owner.OwnsMany(navigation, citation => mapped = Configure(citation, table, ownerKey ?? $"{typeof(TOwner).Name}Id"));
        return mapped!;
    }

    /// <summary>
    /// The same mapping for an owner that is itself an owned type stored in its owner's table (the date claim of a
    /// dating hypothesis). <paramref name="ownerKey"/> names the foreign key, which references the shared table's key.
    /// </summary>
    public static OwnedNavigationBuilder<TOwner, Citation> OwnsCitations<TOwnerOwner, TOwner>(
        this OwnedNavigationBuilder<TOwnerOwner, TOwner> owner, Expression<Func<TOwner, IEnumerable<Citation>?>> navigation,
        string table, string ownerKey)
        where TOwnerOwner : class
        where TOwner : class
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentException.ThrowIfNullOrWhiteSpace(table);
        ArgumentException.ThrowIfNullOrWhiteSpace(ownerKey);

        OwnedNavigationBuilder<TOwner, Citation>? mapped = null;
        owner.OwnsMany(navigation, citation => mapped = Configure(citation, table, ownerKey));
        return mapped!;
    }

    private static OwnedNavigationBuilder<TOwner, Citation> Configure<TOwner>(
        OwnedNavigationBuilder<TOwner, Citation> citation, string table, string ownerKey)
        where TOwner : class
    {
        citation.ToTable(table, t =>
        {
            t.HasCheckConstraint($"ck_{table}_position", "position >= 1");
            t.HasCheckConstraint($"ck_{table}_locator", "locator <> ''");
            t.HasCheckConstraint($"ck_{table}_quotation", $"quotation IS NULL OR char_length(quotation) BETWEEN 1 AND {Citation.MaxQuotationLength}");
        });
        citation.WithOwner().HasForeignKey(ownerKey);
        citation.Property<long>("Id").UseIdentityByDefaultColumn();
        citation.HasKey("Id").HasName($"pk_{table}");
        citation.Property(c => c.Locator).IsRequired();
        citation.HasOne<BibliographicReference>().WithMany().HasForeignKey(c => c.BibliographicReferenceId)
            .OnDelete(DeleteBehavior.Restrict);
        citation.HasIndex(c => c.BibliographicReferenceId);
        citation.HasIndex(ownerKey, nameof(Citation.Position)).IsUnique();
        return citation;
    }
}
