using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Sources;

/// <summary>The assessment of one use within a rights evaluation, with a one-line reason (RIGHTS_EVALUATION_TEMPLATE §D).</summary>
public sealed class UsageDecision
{
    public UsageDecision(UsageType use, UsageAssessment assessment, string reason)
    {
        Use = Guard.Defined(use, "The use");
        Assessment = Guard.Defined(assessment, "The usage assessment");
        Reason = Guard.NotBlank(reason, "The reason of a usage decision");
    }

    // EF Core materializes through this constructor.
    private UsageDecision()
    {
    }

    public UsageType Use { get; private set; }

    public UsageAssessment Assessment { get; private set; }

    public string Reason { get; private set; } = null!;
}
