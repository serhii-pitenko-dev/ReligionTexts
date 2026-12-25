using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.UnitTests.Sources;

/// <summary>A use of a dataset is denied until its terms permit it and the owner has approved exactly this use.</summary>
[TestClass]
public sealed class UsageRightsTests
{
    private static readonly DateTimeOffset Start = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    public static IEnumerable<object[]> Uses => Enum.GetValues<UsageType>().Select(use => new object[] { use });

    [TestMethod]
    [DynamicData(nameof(Uses))]
    public void NothingIsAllowedWithoutAnEvaluation(UsageType use)
    {
        var dataset = NewDataset();

        AssertDenied(dataset, use);
        Assert.ThrowsExactly<DomainInvariantException>(() => Approve(dataset, use, Start));
    }

    [TestMethod]
    [DynamicData(nameof(Uses))]
    public void PermittedUseStillNeedsTheOwner(UsageType use)
    {
        AssertDenied(Evaluated(UsageAssessment.Allowed), use);
    }

    [TestMethod]
    [DataRow(UsageAssessment.Unknown)]
    [DataRow(UsageAssessment.NotAllowed)]
    [DataRow(UsageAssessment.Excluded)]
    public void ApprovalCannotReplaceAMissingPermission(UsageAssessment assessment)
    {
        var dataset = Evaluated(assessment);
        Approve(dataset, UsageType.LocalStorage, Start);

        AssertDenied(dataset, UsageType.LocalStorage);
    }

    [TestMethod]
    [DataRow(UsageAssessment.Allowed)]
    [DataRow(UsageAssessment.AllowedNonCommercial)]
    [DataRow(UsageAssessment.AllowedShareAlike)]
    [DataRow(UsageAssessment.AllowedNonCommercialShareAlike)]
    [DataRow(UsageAssessment.AllowedVerbatimOnly)]
    public void PermittedAndApprovedUseIsAllowed(UsageAssessment assessment)
    {
        var dataset = Evaluated(assessment);
        Approve(dataset, UsageType.LocalStorage, Start);

        AssertAllowed(dataset, UsageType.LocalStorage);
    }

    [TestMethod]
    public void ApprovalOfOneUseAllowsNoOther()
    {
        var dataset = Evaluated(UsageAssessment.Allowed);
        Approve(dataset, UsageType.LocalStorage, Start);

        foreach (var use in Enum.GetValues<UsageType>().Where(use => use != UsageType.LocalStorage))
        {
            AssertDenied(dataset, use);
        }
    }

    [TestMethod]
    [DataRow(UsageType.PrivateReading)]
    [DataRow(UsageType.PublicDisplay)]
    public void ReadingNeedsLocalStorage(UsageType reading)
    {
        var dataset = Evaluated(UsageAssessment.Allowed);
        Approve(dataset, reading, Start);
        AssertDenied(dataset, reading);

        Approve(dataset, UsageType.LocalStorage, Start);
        AssertAllowed(dataset, reading);

        dataset.Revoke(UsageType.LocalStorage, "test", Start.AddDays(1));
        AssertDenied(dataset, reading);
    }

    [TestMethod]
    public void RevokedUseIsDeniedUntilApprovedAgain()
    {
        var dataset = Evaluated(UsageAssessment.Allowed);
        Approve(dataset, UsageType.LocalStorage, Start);

        dataset.Revoke(UsageType.LocalStorage, "test", Start.AddDays(1));
        AssertDenied(dataset, UsageType.LocalStorage);

        Approve(dataset, UsageType.LocalStorage, Start.AddDays(2));
        AssertAllowed(dataset, UsageType.LocalStorage);
    }

    [TestMethod]
    public void NewEvaluationEndsEarlierApprovals()
    {
        var dataset = Evaluated(UsageAssessment.Allowed);
        Approve(dataset, UsageType.LocalStorage, Start);

        Evaluate(dataset, UsageAssessment.Allowed, Start.AddDays(1));

        AssertDenied(dataset, UsageType.LocalStorage);
    }

    [TestMethod]
    public void RestatementKeepsTheUseAllowedAndTheOldRecord()
    {
        var dataset = Evaluated(UsageAssessment.Allowed);
        var first = Approve(dataset, UsageType.LocalStorage, Start);

        var second = dataset.Restate(
            UsageType.LocalStorage, Start, AuthorizationBasis.OwnerDecision, "TEST-RESTATED", Start.AddDays(1));

        AssertAllowed(dataset, UsageType.LocalStorage);
        Assert.AreEqual(UsageAuthorizationStatus.Superseded, first.Status);
        Assert.AreEqual(first.Id, second.RestatesId);
    }

    [TestMethod]
    public void RestatementCannotReviveARevokedUse()
    {
        var dataset = Evaluated(UsageAssessment.Allowed);
        Approve(dataset, UsageType.LocalStorage, Start);
        dataset.Revoke(UsageType.LocalStorage, "test", Start.AddDays(1));

        Assert.ThrowsExactly<DomainInvariantException>(() => dataset.Restate(
            UsageType.LocalStorage, Start, AuthorizationBasis.OwnerDecision, "TEST-RESTATED", Start.AddDays(2)));
        AssertDenied(dataset, UsageType.LocalStorage);
    }

    /// <summary>An unknown permission may be approved and stays denied; a restatement must not turn it into an allowed one.</summary>
    [TestMethod]
    public void RestatementCannotGrantAnUnknownPermission()
    {
        var dataset = Evaluated(UsageAssessment.Unknown);
        Approve(dataset, UsageType.LocalStorage, Start);

        Assert.ThrowsExactly<DomainInvariantException>(() => dataset.Restate(
            UsageType.LocalStorage, Start, AuthorizationBasis.OwnerDecision, "TEST-RESTATED", Start.AddDays(1)));
        AssertDenied(dataset, UsageType.LocalStorage);
    }

    [TestMethod]
    public void EvaluationMustDecideEveryUseExactlyOnce()
    {
        var all = Decisions(UsageAssessment.Allowed);

        Assert.ThrowsExactly<DomainInvariantException>(() => Evaluate(NewDataset(), all[1..], Start));
        Assert.ThrowsExactly<DomainInvariantException>(() => Evaluate(NewDataset(), [.. all, all[0]], Start));
    }

    [TestMethod]
    public void FileOfASourceIsRecordedOnlyWhenStorageIsAllowed()
    {
        var dataset = Evaluated(UsageAssessment.Allowed);
        Assert.ThrowsExactly<DomainInvariantException>(() => RecordFile(dataset));
        Assert.IsEmpty(dataset.Versions);

        Approve(dataset, UsageType.LocalStorage, Start);
        RecordFile(dataset);
        Assert.HasCount(1, dataset.Versions);
    }

    /// <summary>The rule, the stored verdict that queries read, and the guard that commands call must agree.</summary>
    private static void AssertAllowed(Dataset dataset, UsageType use)
    {
        Assert.AreEqual(UsageVerdictOutcome.Allowed, UsagePolicy.Evaluate(dataset, use).Outcome);
        Assert.AreEqual(UsageVerdictOutcome.Allowed, dataset.Verdicts.Single(v => v.Use == use).Outcome);
        dataset.EnsureAllowed(use);
    }

    private static void AssertDenied(Dataset dataset, UsageType use)
    {
        Assert.AreEqual(UsageVerdictOutcome.Denied, UsagePolicy.Evaluate(dataset, use).Outcome);
        Assert.AreNotEqual(UsageVerdictOutcome.Allowed, dataset.Verdicts.SingleOrDefault(v => v.Use == use)?.Outcome);
        Assert.ThrowsExactly<DomainInvariantException>(() => dataset.EnsureAllowed(use));
    }

    private static Dataset NewDataset() => Dataset.Create("test-dataset", "Test dataset", DatasetKind.Source);

    private static Dataset Evaluated(UsageAssessment assessment)
    {
        var dataset = NewDataset();
        Evaluate(dataset, assessment, Start);
        return dataset;
    }

    private static void Evaluate(Dataset dataset, UsageAssessment assessment, DateTimeOffset at) =>
        Evaluate(dataset, Decisions(assessment), at);

    private static void Evaluate(Dataset dataset, UsageDecision[] decisions, DateTimeOffset at) =>
        dataset.RecordRightsEvaluation(
            RightsClassification.VerifiedSuitable, "Test licence", "https://example.invalid/terms", "Test terms", decisions,
            DateOnly.FromDateTime(at.UtcDateTime), "Test evaluator", null, at);

    private static UsageDecision[] Decisions(UsageAssessment assessment) =>
        [.. Enum.GetValues<UsageType>().Select(use => new UsageDecision(use, assessment, "Test reason"))];

    private static UsageAuthorization Approve(Dataset dataset, UsageType use, DateTimeOffset at) =>
        dataset.Authorize(use, AuthorizationBasis.OwnerDecision, "TEST-DECISION", at);

    private static void RecordFile(Dataset dataset) => dataset.RecordAcquiredVersion(
        DatasetVersionAnchorKind.Release, "test-1", Start, Start, "test/file", "file.txt", "https://example.invalid/file.txt",
        new string('0', 64), 1, "text/plain", Start);
}
