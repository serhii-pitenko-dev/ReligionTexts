using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.Sources;
using ReligiousTexts.Infrastructure.Persistence.Configurations.Library;
using ReligiousTexts.Infrastructure.Persistence.Configurations.Sources;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Corpus;

/// <summary>
/// <c>publication_date_claim</c> (M07, Bridge run 20261115-001; PERSISTENCE_DESIGN §7.3): one row per claim, with the
/// date claim and its <see cref="HistoricalDate"/> in the same explicit columns as <c>dating_hypothesis</c> (never
/// <c>date</c> or <c>timestamp</c>, DATA-12), the publication event and the dated publication (<c>ON DELETE RESTRICT</c>).
/// Citations are in <c>publication_date_citation</c> and <c>publication_date_status_citation</c>, source metadata
/// evidence in <c>publication_date_source_evidence</c> (its dataset <c>ON DELETE RESTRICT</c>), each ordered by
/// <c>position</c>. The database repeats each rule that one row can break: enum values, the events a publication may
/// date and their event types, the shape of each date kind, the year bounds and the span of each precision, and the
/// formats of the evidence values. The rules that span rows or tables (at least one item of evidence; a translation date
/// only for a translation edition; evidence only from a dataset the publication's text comes from) are the domain's and
/// the recording command's.
/// </summary>
internal sealed class PublicationDateClaimConfiguration : IEntityTypeConfiguration<PublicationDateClaim>
{
    private const string OwnerKey = "PublicationDateClaimId";

    public void Configure(EntityTypeBuilder<PublicationDateClaim> builder)
    {
        builder.ToTable("publication_date_claim", t =>
        {
            t.HasCheckConstraint("ck_publication_date_claim_event", EnumText.Check<PublicationDateEvent>("\"event\""));
            t.HasCheckConstraint("ck_publication_date_claim_event_type",
                $"(\"event\" = {T(PublicationDateEvent.Translation)} AND event_type = {T(DatingEventType.Translation)}) OR " +
                $"(\"event\" IN ({T(PublicationDateEvent.Publication)}, {T(PublicationDateEvent.Revision)}) " +
                $"AND event_type = {T(DatingEventType.EditionOrDigitalInput)})");
            t.HasCheckConstraint("ck_publication_date_claim_date_kind", EnumText.Check<HistoricalDateKind>("date_kind"));
            t.HasCheckConstraint("ck_publication_date_claim_precision", $"precision IS NULL OR {EnumText.Check<DatePrecision>("precision")}");
            t.HasCheckConstraint("ck_publication_date_claim_claim_type", EnumText.Check<DateClaimType>("claim_type"));
            t.HasCheckConstraint("ck_publication_date_claim_basis", EnumText.Check<DatingBasis>("basis"));
            t.HasCheckConstraint("ck_publication_date_claim_status", EnumText.Check<DatingStatus>("status"));
            t.HasCheckConstraint("ck_publication_date_claim_verification_level", EnumText.Check<VerificationLevel>("verification_level"));
            t.HasCheckConstraint("ck_publication_date_claim_years",
                $"(earliest_year IS NULL OR earliest_year BETWEEN {HistoricalDate.MinYear} AND {HistoricalDate.MaxYear}) AND " +
                $"(latest_year IS NULL OR latest_year BETWEEN {HistoricalDate.MinYear} AND {HistoricalDate.MaxYear})");
            t.HasCheckConstraint("ck_publication_date_claim_date_shape", DatingHypothesisConfiguration.DateShape);
            t.HasCheckConstraint("ck_publication_date_claim_source_expression", "source_expression <> ''");
        });
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Key).IsRequired();
        builder.HasIndex(c => c.Key).IsUnique();
        builder.HasOne<Publication>().WithMany().HasForeignKey(c => c.PublicationId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(c => c.Event).HasEnumText();
        builder.Property(c => c.DecisionReference).IsRequired();

        builder.OwnsOne(c => c.Claim, claim =>
        {
            claim.WithOwner().HasForeignKey(OwnerKey);
            claim.Property(c => c.EventType).HasEnumText().HasColumnName("event_type");
            claim.OwnsOne(c => c.Date, date =>
            {
                date.WithOwner().HasForeignKey(OwnerKey);
                date.Property(d => d.Kind).HasEnumText().HasColumnName("date_kind");
                date.Property(d => d.EarliestYear).HasColumnName("earliest_year");
                date.Property(d => d.LatestYear).HasColumnName("latest_year");
                date.Property(d => d.Precision).HasEnumText().HasColumnName("precision");
                date.Property(d => d.Circa).HasColumnName("circa");
                date.Property(d => d.SourceExpression).IsRequired().HasColumnName("source_expression");
            });
            claim.Navigation(c => c.Date).IsRequired();
            claim.Property(c => c.ClaimType).HasEnumText().HasColumnName("claim_type");
            claim.Property(c => c.Basis).HasEnumText().HasColumnName("basis");
            claim.Property(c => c.Status).HasEnumText().HasColumnName("status");
            claim.Property(c => c.VerificationLevel).HasEnumText().HasColumnName("verification_level");
            claim.Property(c => c.CheckedOn).HasColumnName("checked_on");
            claim.Property(c => c.VerificationBasis).IsRequired().HasColumnName("verification_basis");
            // DateClaim is owned by two entity types (here and dating_hypothesis), so EF Core rebuilds these owned types as
            // shared types when the second owner is configured. The rebuild keeps a shadow key only with an explicit type.
            claim.OwnsCitations(c => c.Citations, "publication_date_citation", OwnerKey).Property<Guid>(OwnerKey);
            claim.OwnsCitations(c => c.StatusCitations, "publication_date_status_citation", OwnerKey).Property<Guid>(OwnerKey);
        });
        builder.Navigation(c => c.Claim).IsRequired();

        builder.OwnsMany(c => c.SourceEvidence, evidence =>
        {
            const string table = "publication_date_source_evidence";
            evidence.ToTable(table, t =>
            {
                t.HasCheckConstraint($"ck_{table}_position", "position >= 1");
                t.HasCheckConstraint($"ck_{table}_source_url", "source_url ~ '^https?://'");
                t.HasCheckConstraint($"ck_{table}_locator", "locator <> ''");
                t.HasCheckConstraint($"ck_{table}_value", $"char_length(\"value\") BETWEEN 1 AND {SourceMetadataEvidence.MaxValueLength}");
                t.HasCheckConstraint($"ck_{table}_sha256", "sha256 IS NULL OR sha256 ~ '^[0-9a-f]{64}$'");
            });
            evidence.WithOwner().HasForeignKey(OwnerKey);
            evidence.Property<long>("Id").UseIdentityByDefaultColumn();
            evidence.HasKey("Id").HasName($"pk_{table}");
            evidence.Property(e => e.SourceUrl).IsRequired();
            evidence.Property(e => e.Locator).IsRequired();
            evidence.Property(e => e.Value).IsRequired();
            evidence.HasOne<Dataset>().WithMany().HasForeignKey(e => e.DatasetId).OnDelete(DeleteBehavior.Restrict);
            evidence.HasIndex(e => e.DatasetId);
            evidence.HasIndex(OwnerKey, nameof(SourceMetadataEvidence.Position)).IsUnique();
        });
    }

    private static string T<TEnum>(TEnum value) where TEnum : struct, Enum => DatingHypothesisConfiguration.Text(value);
}
