using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Infrastructure.Persistence.Configurations.Sources;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Library;

/// <summary>
/// <c>dating_hypothesis</c> (M07-E; PERSISTENCE_DESIGN §2, §7): one row per hypothesis, with its date claim and the
/// claim's <see cref="HistoricalDate"/> in explicit columns of the same row (<c>earliest_year</c>, <c>latest_year</c>,
/// <c>date_kind</c>, <c>precision</c>, <c>circa</c>, <c>source_expression</c>; never <c>date</c> or <c>timestamp</c>,
/// DATA-12). The claim's citations are in <c>dating_citation</c> and its status citations in
/// <c>dating_status_citation</c>, each ordered by <c>position</c>. The database repeats each rule that one row can break:
/// enum values, the events a work may date, the shape of each date kind, the year bounds and the span of each precision.
/// The rules that span rows (at least one citation; status citations exactly when the status is not unassessed) are the
/// domain's, applied by the recording command.
/// </summary>
internal sealed class DatingHypothesisConfiguration : IEntityTypeConfiguration<DatingHypothesis>
{
    private const string OwnerKey = "DatingHypothesisId";

    public void Configure(EntityTypeBuilder<DatingHypothesis> builder)
    {
        builder.ToTable("dating_hypothesis", t =>
        {
            t.HasCheckConstraint("ck_dating_hypothesis_event_type", EnumText.Check<DatingEventType>("event_type"));
            t.HasCheckConstraint("ck_dating_hypothesis_work_event",
                $"event_type IN ({Text(DatingEventType.Composition)}, {Text(DatingEventType.TextualFormation)})");
            t.HasCheckConstraint("ck_dating_hypothesis_date_kind", EnumText.Check<HistoricalDateKind>("date_kind"));
            t.HasCheckConstraint("ck_dating_hypothesis_precision", $"precision IS NULL OR {EnumText.Check<DatePrecision>("precision")}");
            t.HasCheckConstraint("ck_dating_hypothesis_claim_type", EnumText.Check<DateClaimType>("claim_type"));
            t.HasCheckConstraint("ck_dating_hypothesis_basis", EnumText.Check<DatingBasis>("basis"));
            t.HasCheckConstraint("ck_dating_hypothesis_status", EnumText.Check<DatingStatus>("status"));
            t.HasCheckConstraint("ck_dating_hypothesis_verification_level", EnumText.Check<VerificationLevel>("verification_level"));
            t.HasCheckConstraint("ck_dating_hypothesis_years",
                $"(earliest_year IS NULL OR earliest_year BETWEEN {HistoricalDate.MinYear} AND {HistoricalDate.MaxYear}) AND " +
                $"(latest_year IS NULL OR latest_year BETWEEN {HistoricalDate.MinYear} AND {HistoricalDate.MaxYear})");
            t.HasCheckConstraint("ck_dating_hypothesis_date_shape", DateShape);
            t.HasCheckConstraint("ck_dating_hypothesis_source_expression", "source_expression <> ''");
        });
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).ValueGeneratedNever();
        builder.Property(h => h.Key).IsRequired();
        builder.HasIndex(h => h.Key).IsUnique();
        builder.HasOne<Work>().WithMany().HasForeignKey(h => h.WorkId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(h => h.DecisionReference).IsRequired();

        builder.OwnsOne(h => h.Claim, claim =>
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
            claim.OwnsCitations(c => c.Citations, "dating_citation", OwnerKey);
            claim.OwnsCitations(c => c.StatusCitations, "dating_status_citation", OwnerKey);
        });
        builder.Navigation(h => h.Claim).IsRequired();
    }

    internal static string Text<TEnum>(TEnum value) where TEnum : struct, Enum => $"'{EnumText.ToText(value)}'";

    // The shape of each date kind (HistoricalDate): which bounds are set, the precision, and the span in years. A point
    // spans exactly one unit of its precision; a range spans at least two years (year precision) or a whole number of
    // units, at least two; a terminus has one bound; an unknown date has no bound, no precision and no circa flag.
    // Shared with publication_date_claim, which stores the same columns.
    internal static string DateShape
    {
        get
        {
            var unit = $"CASE precision WHEN {Text(DatePrecision.Year)} THEN 1 WHEN {Text(DatePrecision.Decade)} THEN 10 " +
                       $"WHEN {Text(DatePrecision.Century)} THEN 100 WHEN {Text(DatePrecision.Millennium)} THEN 1000 END";
            const string span = "(latest_year - earliest_year + 1)";
            return $"CASE date_kind " +
                   $"WHEN {Text(HistoricalDateKind.Point)} THEN earliest_year IS NOT NULL AND latest_year IS NOT NULL AND precision IS NOT NULL " +
                   $"AND {span} = {unit} " +
                   $"WHEN {Text(HistoricalDateKind.Range)} THEN earliest_year IS NOT NULL AND latest_year IS NOT NULL AND precision IS NOT NULL " +
                   $"AND {span} >= 2 AND {span} % {unit} = 0 AND {span} >= 2 * {unit} " +
                   $"WHEN {Text(HistoricalDateKind.TerminusPostQuem)} THEN earliest_year IS NOT NULL AND latest_year IS NULL AND precision IS NOT NULL " +
                   $"WHEN {Text(HistoricalDateKind.TerminusAnteQuem)} THEN earliest_year IS NULL AND latest_year IS NOT NULL AND precision IS NOT NULL " +
                   $"WHEN {Text(HistoricalDateKind.Unknown)} THEN earliest_year IS NULL AND latest_year IS NULL AND precision IS NULL AND NOT circa " +
                   "ELSE false END";
        }
    }
}
