using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.TextualHistory;
using ReligiousTexts.Infrastructure.Persistence.Configurations.Library;
using ReligiousTexts.Infrastructure.Persistence.Configurations.Sources;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.TextualHistory;

/// <summary>
/// <c>witness_holding</c> (M08, Bridge run 20261120-004; PERSISTENCE_DESIGN §2 <c>witness_holding</c>): one row per held
/// part of a witness, with its witness (<c>ON DELETE RESTRICT</c>), its position among the witness's holdings (unique), its
/// extent, institution, place, optional shelfmark and contents, its own verification and decision. Citations are in
/// <c>witness_holding_citation</c>, ordered by <c>position</c>. The database repeats the rules one row can break (enum
/// values, positions from 1, no empty text); the rules that span rows (at least one citation; a whole holding stands alone)
/// are the domain's and the recording command's.
/// </summary>
internal sealed class WitnessHoldingConfiguration : IEntityTypeConfiguration<WitnessHolding>
{
    public void Configure(EntityTypeBuilder<WitnessHolding> builder)
    {
        builder.ToTable("witness_holding", t =>
        {
            t.HasCheckConstraint("ck_witness_holding_extent", EnumText.Check<WitnessHoldingExtent>("extent"));
            t.HasCheckConstraint("ck_witness_holding_verification_level", EnumText.Check<VerificationLevel>("verification_level"));
            t.HasCheckConstraint("ck_witness_holding_position", "position >= 1");
            t.HasCheckConstraint("ck_witness_holding_text",
                "institution <> '' AND place <> '' AND (shelfmark IS NULL OR shelfmark <> '') AND (contents IS NULL OR contents <> '')");
        });
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).ValueGeneratedNever();
        builder.Property(h => h.Key).IsRequired();
        builder.HasIndex(h => h.Key).IsUnique();
        builder.HasOne<Witness>().WithMany().HasForeignKey(h => h.WitnessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(h => new { h.WitnessId, h.Position }).IsUnique();
        builder.Property(h => h.Extent).HasEnumText();
        builder.Property(h => h.Institution).IsRequired();
        builder.Property(h => h.Place).IsRequired();
        builder.Property(h => h.VerificationLevel).HasEnumText();
        builder.Property(h => h.VerificationBasis).IsRequired();
        builder.Property(h => h.DecisionReference).IsRequired();
        builder.OwnsCitations(h => h.Citations, "witness_holding_citation");
    }
}

/// <summary>
/// <c>witness_date_claim</c> (M08, Bridge run 20261120-004): one row per production date claim of a witness, with the
/// date claim and its <see cref="HistoricalDate"/> in the same explicit columns as <c>dating_hypothesis</c> and
/// <c>publication_date_claim</c> (never <c>date</c> or <c>timestamp</c>, DATA-12) and the dated witness
/// (<c>ON DELETE RESTRICT</c>). The event type is always <c>witness_production</c>, so a manuscript date can never be
/// stored as the date of a work. Citations are in <c>witness_date_citation</c> and <c>witness_date_status_citation</c>.
/// </summary>
internal sealed class WitnessDateClaimConfiguration : IEntityTypeConfiguration<WitnessDateClaim>
{
    private const string OwnerKey = "WitnessDateClaimId";

    public void Configure(EntityTypeBuilder<WitnessDateClaim> builder)
    {
        builder.ToTable("witness_date_claim", t =>
        {
            t.HasCheckConstraint("ck_witness_date_claim_event_type",
                $"event_type = {DatingHypothesisConfiguration.Text(DatingEventType.WitnessProduction)}");
            t.HasCheckConstraint("ck_witness_date_claim_date_kind", EnumText.Check<HistoricalDateKind>("date_kind"));
            t.HasCheckConstraint("ck_witness_date_claim_precision", $"precision IS NULL OR {EnumText.Check<DatePrecision>("precision")}");
            t.HasCheckConstraint("ck_witness_date_claim_claim_type", EnumText.Check<DateClaimType>("claim_type"));
            t.HasCheckConstraint("ck_witness_date_claim_basis", EnumText.Check<DatingBasis>("basis"));
            t.HasCheckConstraint("ck_witness_date_claim_status", EnumText.Check<DatingStatus>("status"));
            t.HasCheckConstraint("ck_witness_date_claim_verification_level", EnumText.Check<VerificationLevel>("verification_level"));
            t.HasCheckConstraint("ck_witness_date_claim_years",
                $"(earliest_year IS NULL OR earliest_year BETWEEN {HistoricalDate.MinYear} AND {HistoricalDate.MaxYear}) AND " +
                $"(latest_year IS NULL OR latest_year BETWEEN {HistoricalDate.MinYear} AND {HistoricalDate.MaxYear})");
            t.HasCheckConstraint("ck_witness_date_claim_date_shape", DatingHypothesisConfiguration.DateShape);
            t.HasCheckConstraint("ck_witness_date_claim_source_expression", "source_expression <> ''");
        });
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        builder.Property(c => c.Key).IsRequired();
        builder.HasIndex(c => c.Key).IsUnique();
        builder.HasOne<Witness>().WithMany().HasForeignKey(c => c.WitnessId).OnDelete(DeleteBehavior.Restrict);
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
            // DateClaim is owned by three entity types (dating_hypothesis, publication_date_claim and here), so EF Core
            // rebuilds these owned types as shared types; the rebuild keeps a shadow key only with an explicit type.
            claim.OwnsCitations(c => c.Citations, "witness_date_citation", OwnerKey).Property<Guid>(OwnerKey);
            claim.OwnsCitations(c => c.StatusCitations, "witness_date_status_citation", OwnerKey).Property<Guid>(OwnerKey);
        });
        builder.Navigation(c => c.Claim).IsRequired();
    }
}
