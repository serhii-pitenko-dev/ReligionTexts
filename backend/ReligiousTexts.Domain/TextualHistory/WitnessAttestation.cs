using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Corpus;

namespace ReligiousTexts.Domain.TextualHistory;

/// <summary>The five attestation statuses of D-063 (TXH-02). No other status exists.</summary>
public enum AttestationStatus
{
    PresentInSurvivingText = 1,
    AbsentWhereCorrespondingTextSurvives = 2,
    PhysicallyMissingOrDamaged = 3,
    OutsideManuscriptCoverage = 4,
    InsufficientEvidence = 5,
}

/// <summary>
/// What an evidence item is (DOMAIN_MODEL §6.6, R-38): a direct statement of the source (an observation, never
/// provisional) or a finding derived by a rule from indirect evidence (inferred, provisional until reviewed, D-095).
/// </summary>
public enum EvidenceKind
{
    Observation = 1,
    Inferred = 2,
}

/// <summary>
/// One evidence item of an attestation (DOMAIN_MODEL §6.6, TXH-02): what one transcription revision shows about one
/// witness at one locus of a work, by a named and versioned rule, with the source code it rests on and a pointer to the
/// stored segment and the source's own locator. Recorded with the revision's publication; never edited.
/// </summary>
/// <remarks>
/// The status says what the source shows, nothing more: an absence is never a removal, a presence never an addition,
/// and age never originality (TXH-03). The review state is separate from the status (D-095): an observation has none, an
/// inferred item is provisional until a reviewer decides. Loci outside the imported range of a revision have no item.
/// </remarks>
public sealed class WitnessAttestation
{
    // EF Core materializes through this constructor; Record sets every property.
    private WitnessAttestation()
    {
    }

    public const string ProvisionalReviewState = "provisional";

    public long Id { get; private set; }

    public Guid WitnessId { get; private set; }

    public Guid WorkId { get; private set; }

    /// <summary>The transcription revision whose content is the evidence.</summary>
    public Guid RevisionId { get; private set; }

    /// <summary>The locus in the work's canonical scheme, for example <c>John.7.53</c>.</summary>
    public string Locus { get; private set; } = null!;

    public long SortKey { get; private set; }

    public AttestationStatus Status { get; private set; }

    public EvidenceKind EvidenceKind { get; private set; }

    /// <summary>Null for an observation; <c>provisional</c> for an inferred item until reviewed.</summary>
    public string? ReviewState { get; private set; }

    /// <summary>The derivation rule, for example <c>cntr-mes-verse</c>, and its version.</summary>
    public string Rule { get; private set; } = null!;

    public int RuleVersion { get; private set; }

    /// <summary>What the source has at the locus, for example <c>-</c> (CNTR: verse absent), <c>text</c> or <c>no-line</c>.</summary>
    public string SourceCode { get; private set; } = null!;

    /// <summary>The basis in words, with the source documentation it relies on.</summary>
    public string Basis { get; private set; } = null!;

    /// <summary>The segment at the locus, or null when the source has no line for it.</summary>
    public long? SegmentId { get; private set; }

    /// <summary>The source's own locator, verbatim, for example <c>43007053</c>.</summary>
    public string? SourceLocator { get; private set; }

    public DateTimeOffset RecordedAt { get; private set; }

    public static WitnessAttestation Record(
        TextVersionRevision revision, Guid witnessId, Guid workId, string locus, long sortKey, AttestationStatus status,
        EvidenceKind evidenceKind, string rule, int ruleVersion, string sourceCode, string basis, long? segmentId,
        string? sourceLocator, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(revision);
        if (revision.Status != TextVersionRevisionStatus.Validated)
        {
            throw new DomainInvariantException($"Revision {revision.Id} is {revision.Status}; attestations are recorded with a validated revision's publication.");
        }

        if (witnessId == Guid.Empty || workId == Guid.Empty)
        {
            throw new DomainInvariantException("An attestation needs its witness and work.");
        }

        return new WitnessAttestation
        {
            WitnessId = witnessId,
            WorkId = workId,
            RevisionId = revision.Id,
            Locus = Guard.NotBlank(locus, "A locus"),
            SortKey = Guard.NotNegative(sortKey, "A sort key"),
            Status = Guard.Defined(status, "An attestation status"),
            EvidenceKind = Guard.Defined(evidenceKind, "An evidence kind"),
            ReviewState = evidenceKind == EvidenceKind.Inferred ? ProvisionalReviewState : null,
            Rule = Guard.Key(rule, "An attestation rule"),
            RuleVersion = Guard.Positive(ruleVersion, "A rule version"),
            SourceCode = Guard.NotBlank(sourceCode, "A source code"),
            Basis = Guard.NotBlank(basis, "An attestation basis"),
            SegmentId = segmentId,
            SourceLocator = Guard.NullOrNotBlank(sourceLocator, "A source locator"),
            RecordedAt = Guard.Timestamp(recordedAt, "A recording time"),
        };
    }
}
