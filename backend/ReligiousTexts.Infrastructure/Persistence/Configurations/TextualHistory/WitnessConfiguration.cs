using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Library;
using ReligiousTexts.Domain.TextualHistory;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.TextualHistory;

/// <summary>Manuscript witnesses (M08): identity only; one row per siglum in a siglum system.</summary>
internal sealed class WitnessConfiguration : IEntityTypeConfiguration<Witness>
{
    public void Configure(EntityTypeBuilder<Witness> builder)
    {
        builder.ToTable("witness");
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).ValueGeneratedNever();
        builder.Property(w => w.Key).IsRequired();
        builder.HasIndex(w => w.Key).IsUnique();
        builder.Property(w => w.Siglum).IsRequired();
        builder.Property(w => w.SiglumSystem).IsRequired();
        builder.Property(w => w.Designation).IsRequired();
        builder.Property(w => w.IdentityBasis).IsRequired();
        builder.HasIndex(w => new { w.SiglumSystem, w.Siglum }).IsUnique();
    }
}

/// <summary>
/// Attestation evidence items (D-063, DOMAIN_MODEL §6.6): one row per transcription revision and locus inside its imported
/// range. The five statuses and the two evidence kinds are checked; an inferred item has a review state, an observation none.
/// </summary>
internal sealed class WitnessAttestationConfiguration : IEntityTypeConfiguration<WitnessAttestation>
{
    public void Configure(EntityTypeBuilder<WitnessAttestation> builder)
    {
        builder.ToTable("witness_attestation", t =>
        {
            t.HasCheckConstraint("ck_witness_attestation_status", EnumText.Check<AttestationStatus>("status"));
            t.HasCheckConstraint("ck_witness_attestation_evidence_kind", EnumText.Check<EvidenceKind>("evidence_kind"));
            t.HasCheckConstraint(
                "ck_witness_attestation_review_state",
                "(evidence_kind = 'inferred') = (review_state IS NOT NULL)");
            t.HasCheckConstraint("ck_witness_attestation_rule", "rule ~ '^[a-z][a-z0-9-]{0,63}$' AND rule_version >= 1");
            t.HasCheckConstraint("ck_witness_attestation_sort_key", "sort_key >= 0");
        });
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).UseIdentityByDefaultColumn();
        builder.Property(a => a.Status).HasEnumText();
        builder.Property(a => a.EvidenceKind).HasEnumText();
        builder.Property(a => a.Locus).IsRequired();
        builder.Property(a => a.Rule).IsRequired();
        builder.Property(a => a.SourceCode).IsRequired();
        builder.Property(a => a.Basis).IsRequired();
        builder.HasOne<Witness>().WithMany().HasForeignKey(a => a.WitnessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Work>().WithMany().HasForeignKey(a => a.WorkId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<TextVersionRevision>().WithMany().HasForeignKey(a => a.RevisionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Segment>().WithMany().HasForeignKey(a => a.SegmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(a => new { a.RevisionId, a.Locus }).IsUnique();
        builder.HasIndex(a => new { a.WorkId, a.SortKey });
    }
}
