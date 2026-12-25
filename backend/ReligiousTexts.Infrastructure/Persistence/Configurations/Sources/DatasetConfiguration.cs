using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Sources;

internal sealed class DatasetConfiguration : IEntityTypeConfiguration<Dataset>
{
    public void Configure(EntityTypeBuilder<Dataset> builder)
    {
        builder.ToTable("dataset", t => t.HasCheckConstraint("ck_dataset_kind", EnumText.Check<DatasetKind>("kind")));
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).ValueGeneratedNever();
        builder.Property(d => d.Key).IsRequired();
        builder.HasIndex(d => d.Key).IsUnique();
        builder.Property(d => d.Title).IsRequired();
        builder.Property(d => d.Kind).HasEnumText();

        // The collections are read through their backing fields (_versions, _rightsEvaluations, …).
        builder.HasMany(d => d.Versions).WithOne().HasForeignKey(v => v.DatasetId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(d => d.RightsEvaluations).WithOne().HasForeignKey(e => e.DatasetId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(d => d.Authorizations).WithOne().HasForeignKey(a => a.DatasetId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(d => d.Verdicts).WithOne().HasForeignKey(v => v.DatasetId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class DatasetVersionConfiguration : IEntityTypeConfiguration<DatasetVersion>
{
    public void Configure(EntityTypeBuilder<DatasetVersion> builder)
    {
        builder.ToTable("dataset_version", t => t.HasCheckConstraint(
            "ck_dataset_version_anchor_kind", EnumText.Check<DatasetVersionAnchorKind>("anchor_kind")));
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).ValueGeneratedNever();
        builder.Property(v => v.AnchorKind).HasEnumText();
        builder.Property(v => v.AnchorValue).IsRequired();
        builder.HasIndex(v => new { v.DatasetId, v.AnchorKind, v.AnchorValue }).IsUnique();
        builder.HasOne<RightsEvaluation>().WithMany().HasForeignKey(v => v.RightsEvaluationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(v => v.Files).WithOne().HasForeignKey(f => f.DatasetVersionId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class SourceFileConfiguration : IEntityTypeConfiguration<SourceFile>
{
    public void Configure(EntityTypeBuilder<SourceFile> builder)
    {
        builder.ToTable("source_file", t =>
        {
            t.HasCheckConstraint("ck_source_file_sha256", "sha256 ~ '^[0-9a-f]{64}$'");
            t.HasCheckConstraint("ck_source_file_size_bytes", "size_bytes >= 0");
        });
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Id).ValueGeneratedNever();
        builder.Property(f => f.StorageKey).IsRequired();
        builder.Property(f => f.OriginalName).IsRequired();
        builder.Property(f => f.SourceUrl).IsRequired();
        builder.Property(f => f.Sha256).IsRequired();
        builder.Property(f => f.MediaType).IsRequired();
        builder.HasIndex(f => new { f.DatasetVersionId, f.Sha256 }).IsUnique();
    }
}

internal sealed class RightsEvaluationConfiguration : IEntityTypeConfiguration<RightsEvaluation>
{
    public void Configure(EntityTypeBuilder<RightsEvaluation> builder)
    {
        builder.ToTable("rights_evaluation", t => t.HasCheckConstraint(
            "ck_rights_evaluation_classification", EnumText.Check<RightsClassification>("classification")));
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        builder.Property(e => e.Classification).HasEnumText();
        builder.Property(e => e.Licence).IsRequired();
        builder.Property(e => e.TermsUrl).IsRequired();
        builder.Property(e => e.TermsVerbatim).IsRequired();
        builder.Property(e => e.Evaluator).IsRequired();

        // At most one current evaluation per dataset.
        builder.HasIndex(e => e.DatasetId, "ux_rights_evaluation_current").HasDatabaseName("ux_rights_evaluation_current").IsUnique().HasFilter("superseded_at IS NULL");

        builder.OwnsMany(e => e.Decisions, decision =>
        {
            decision.ToTable("usage_decision", t =>
            {
                t.HasCheckConstraint("ck_usage_decision_use", EnumText.Check<UsageType>("use"));
                t.HasCheckConstraint("ck_usage_decision_assessment", EnumText.Check<UsageAssessment>("assessment"));
            });
            decision.WithOwner().HasForeignKey("RightsEvaluationId");
            decision.HasKey("RightsEvaluationId", nameof(UsageDecision.Use));
            decision.Property(d => d.Use).HasEnumText();
            decision.Property(d => d.Assessment).HasEnumText();
            decision.Property(d => d.Reason).IsRequired();
        });
    }
}

internal sealed class UsageAuthorizationConfiguration : IEntityTypeConfiguration<UsageAuthorization>
{
    public void Configure(EntityTypeBuilder<UsageAuthorization> builder)
    {
        builder.ToTable("usage_authorization", t =>
        {
            t.HasCheckConstraint("ck_usage_authorization_use", EnumText.Check<UsageType>("use"));
            t.HasCheckConstraint("ck_usage_authorization_status", EnumText.Check<UsageAuthorizationStatus>("status"));
            t.HasCheckConstraint("ck_usage_authorization_basis", EnumText.Check<AuthorizationBasis>("basis"));
            t.HasCheckConstraint(
                "ck_usage_authorization_revocation",
                "(status = 'revoked') = (revoked_at IS NOT NULL AND revocation_reason IS NOT NULL)");
            t.HasCheckConstraint("ck_usage_authorization_superseded", "(status = 'superseded') = (superseded_at IS NOT NULL)");
        });
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).ValueGeneratedNever();
        builder.Property(a => a.Use).HasEnumText();
        builder.Property(a => a.Status).HasEnumText();
        builder.Property(a => a.Basis).HasEnumText();
        builder.Property(a => a.DecisionReference).IsRequired();
        builder.HasOne<RightsEvaluation>().WithMany().HasForeignKey(a => a.RightsEvaluationId).OnDelete(DeleteBehavior.Restrict);

        // A restatement names the approval it restates (M08, run 20261120-004); an approval is restated at most once.
        builder.HasOne<UsageAuthorization>().WithOne().HasForeignKey<UsageAuthorization>(a => a.RestatesId).OnDelete(DeleteBehavior.Restrict);

        // At most one approval in force per use and evaluation.
        builder.HasIndex(a => new { a.DatasetId, a.RightsEvaluationId, a.Use }, "ux_usage_authorization_approved").HasDatabaseName("ux_usage_authorization_approved")
            .IsUnique()
            .HasFilter("status = 'approved'");
    }
}

internal sealed class UsageVerdictConfiguration : IEntityTypeConfiguration<UsageVerdict>
{
    public void Configure(EntityTypeBuilder<UsageVerdict> builder)
    {
        builder.ToTable("usage_verdict", t =>
        {
            t.HasCheckConstraint("ck_usage_verdict_use", EnumText.Check<UsageType>("use"));
            t.HasCheckConstraint("ck_usage_verdict_outcome", EnumText.Check<UsageVerdictOutcome>("outcome"));
        });
        builder.HasKey(v => new { v.DatasetId, v.Use });
        builder.Property(v => v.Use).HasEnumText();
        builder.Property(v => v.Outcome).HasEnumText();
        builder.Property(v => v.Reason).IsRequired();
        builder.HasOne<RightsEvaluation>().WithMany().HasForeignKey(v => v.RightsEvaluationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(v => new { v.Use, v.DatasetId }, "ix_usage_verdict_allowed").HasDatabaseName("ix_usage_verdict_allowed").HasFilter("outcome = 'allowed'");
    }
}
