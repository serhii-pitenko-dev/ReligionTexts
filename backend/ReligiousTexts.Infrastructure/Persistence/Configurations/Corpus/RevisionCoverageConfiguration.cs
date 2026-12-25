using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Corpus;

/// <summary>Transcription coverage of a revision (M08): source-file coverage and imported scope, one row of each kind.</summary>
internal sealed class RevisionCoverageConfiguration : IEntityTypeConfiguration<RevisionCoverage>
{
    public void Configure(EntityTypeBuilder<RevisionCoverage> builder)
    {
        builder.ToTable("revision_coverage", t =>
        {
            t.HasCheckConstraint("ck_revision_coverage_kind", EnumText.Check<CoverageKind>("kind"));
            t.HasCheckConstraint("ck_revision_coverage_details", "jsonb_typeof(details) = 'object'");
        });
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).UseIdentityByDefaultColumn();
        builder.Property(c => c.Kind).HasEnumText();
        builder.Property(c => c.Summary).IsRequired();
        builder.Property(c => c.Details).HasColumnType("jsonb").IsRequired();
        builder.HasOne<TextVersionRevision>().WithMany().HasForeignKey(c => c.RevisionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(c => new { c.RevisionId, c.Kind }).IsUnique();
    }
}
