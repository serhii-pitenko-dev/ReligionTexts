using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Corpus;

/// <summary>Which coverage a <see cref="RevisionCoverage"/> describes (DOMAIN_MODEL §6.5).</summary>
public enum CoverageKind
{
    /// <summary>What the acquired source file transcribes: its lines, books and, for the imported work, its verse lines.</summary>
    SourceFile = 1,

    /// <summary>The range of the work this revision imported from the file, and what the file has inside it.</summary>
    Imported = 2,
}

/// <summary>
/// The transcription coverage of a revision (DOMAIN_MODEL §6.5, IMP-11 acceptance 2): what the source file covers and what
/// was imported from it, kept apart. Neither is the witness's extant coverage (what survives of the manuscript) nor its
/// original extent; those are separate sourced records, and without one they are unknown. A locus the file has no line
/// for is not evidence of absence. Recorded with the revision's publication; never edited.
/// </summary>
public sealed class RevisionCoverage
{
    // EF Core materializes through this constructor; Record sets every property.
    private RevisionCoverage()
    {
    }

    public long Id { get; private set; }

    public Guid RevisionId { get; private set; }

    public CoverageKind Kind { get; private set; }

    /// <summary>A one-line summary in words.</summary>
    public string Summary { get; private set; } = null!;

    /// <summary>The structured details as a JSON object (stored as <c>jsonb</c>).</summary>
    public string Details { get; private set; } = null!;

    public DateTimeOffset RecordedAt { get; private set; }

    public static RevisionCoverage Record(TextVersionRevision revision, CoverageKind kind, string summary, string detailsJson, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(revision);
        if (revision.Status != TextVersionRevisionStatus.Validated)
        {
            throw new DomainInvariantException($"Revision {revision.Id} is {revision.Status}; coverage is recorded with a validated revision's publication.");
        }

        var details = Guard.NotBlank(detailsJson, "Coverage details");
        if (!details.TrimStart().StartsWith('{'))
        {
            throw new DomainInvariantException("Coverage details are a JSON object.");
        }

        return new RevisionCoverage
        {
            RevisionId = revision.Id,
            Kind = Guard.Defined(kind, "A coverage kind"),
            Summary = Guard.NotBlank(summary, "A coverage summary"),
            Details = details,
            RecordedAt = Guard.Timestamp(recordedAt, "A recording time"),
        };
    }
}
