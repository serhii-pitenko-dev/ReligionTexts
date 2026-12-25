using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Sources;

/// <summary>
/// A recorded research assessment of a dataset's terms, with one decision for each of the nine uses
/// (PROVENANCE_AND_RIGHTS §4.2). It is an entity of the <see cref="Dataset"/> aggregate, created by
/// <see cref="Dataset.RecordRightsEvaluation"/>. It records an assessment, not a legal determination, and authorizes
/// nothing by itself.
/// </summary>
public sealed class RightsEvaluation
{
    private readonly List<UsageDecision> _decisions = [];

    // EF Core materializes through this constructor; Create sets every property.
    private RightsEvaluation()
    {
    }

    public Guid Id { get; private set; }

    public Guid DatasetId { get; private set; }

    public RightsClassification Classification { get; private set; }

    /// <summary>The licence as the evaluation names it, for example "Public domain (distributor statement)".</summary>
    public string Licence { get; private set; } = null!;

    public string TermsUrl { get; private set; } = null!;

    /// <summary>The terms statement exactly as quoted from the terms page or file.</summary>
    public string TermsVerbatim { get; private set; } = null!;

    public DateOnly EvaluatedOn { get; private set; }

    /// <summary>Who evaluated the terms, as recorded.</summary>
    public string Evaluator { get; private set; } = null!;

    /// <summary>Further evidence and notes, such as conflicting source metadata, or null.</summary>
    public string? Notes { get; private set; }

    public DateTimeOffset RecordedAt { get; private set; }

    /// <summary>When a later evaluation superseded this one, or null while it is the current evaluation.</summary>
    public DateTimeOffset? SupersededAt { get; private set; }

    /// <summary>Exactly one decision per use.</summary>
    public IReadOnlyList<UsageDecision> Decisions => _decisions.AsReadOnly();

    public bool IsCurrent => SupersededAt is null;

    public UsageDecision Decision(UsageType use) => _decisions.Single(d => d.Use == use);

    internal static RightsEvaluation Create(
        Guid datasetId,
        RightsClassification classification,
        string licence,
        string termsUrl,
        string termsVerbatim,
        IEnumerable<UsageDecision> decisions,
        DateOnly evaluatedOn,
        string evaluator,
        string? notes,
        DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(decisions);

        var evaluation = new RightsEvaluation
        {
            Id = Guid.CreateVersion7(),
            DatasetId = datasetId,
            Classification = Guard.Defined(classification, "The rights classification"),
            Licence = Guard.NotBlank(licence, "The licence of a rights evaluation"),
            TermsUrl = Guard.HttpUrl(termsUrl, "The terms URL"),
            TermsVerbatim = Guard.NotBlank(termsVerbatim, "The verbatim terms statement"),
            EvaluatedOn = evaluatedOn == default
                ? throw new DomainInvariantException("The evaluation date is required.")
                : evaluatedOn,
            Evaluator = Guard.NotBlank(evaluator, "The evaluator"),
            Notes = Guard.NullOrNotBlank(notes, "The evaluation notes"),
            RecordedAt = Guard.Timestamp(recordedAt, "The recording time of a rights evaluation"),
        };

        foreach (var decision in decisions)
        {
            evaluation._decisions.Add(decision ?? throw new ArgumentException("A decision must not be null.", nameof(decisions)));
        }

        var missing = Enum.GetValues<UsageType>().Where(use => evaluation._decisions.Count(d => d.Use == use) != 1).ToList();
        return missing.Count == 0 && evaluation._decisions.Count == Enum.GetValues<UsageType>().Length
            ? evaluation
            : throw new DomainInvariantException(
                $"A rights evaluation needs exactly one decision for each of the nine uses; check {string.Join(", ", missing)}.");
    }

    internal void Supersede(DateTimeOffset at) => SupersededAt = Guard.Timestamp(at, "The superseding time");
}
