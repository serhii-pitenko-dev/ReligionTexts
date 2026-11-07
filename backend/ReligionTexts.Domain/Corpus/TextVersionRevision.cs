using ReligionTexts.Domain.Common;
using ReligionTexts.Domain.Ingestion;
using ReligionTexts.Domain.Sources;

namespace ReligionTexts.Domain.Corpus;

/// <summary>
/// One acquired state of a text version, from one dataset version, created by one import run
/// (DOMAIN_MODEL §5.4, §6.3; PROVENANCE_AND_RIGHTS §2).
/// </summary>
/// <remarks>
/// Its divisions and segments are attached to it but are not part of this object (DOMAIN_MODEL §6.2): they are
/// separate rows, created with <see cref="Division.Create"/> and <see cref="Segment.Create"/> while the revision is
/// <see cref="TextVersionRevisionStatus.Importing"/>, and never loaded as a collection of the revision.
/// </remarks>
public sealed class TextVersionRevision
{
    // EF Core materializes through this constructor (step 4); Create sets every property.
    private TextVersionRevision()
    {
    }

    public Guid Id { get; private set; }

    public Guid TextVersionId { get; private set; }

    public Guid DatasetVersionId { get; private set; }

    /// <summary>The import run that created the revision.</summary>
    public Guid ImportRunId { get; private set; }

    public TextVersionRevisionStatus Status { get; private set; }

    /// <summary>
    /// SHA-256 over the revision's content in sequence order, set when the content is validated
    /// (PERSISTENCE_DESIGN §10). Null while importing.
    /// </summary>
    public string? ContentDigest { get; private set; }

    /// <summary>When the revision was published, in UTC. Set exactly when <see cref="Status"/> becomes Published.</summary>
    public DateTimeOffset? PublishedAt { get; private set; }

    /// <summary>
    /// Starts a new revision of <paramref name="textVersion"/> from <paramref name="datasetVersion"/>, created by
    /// <paramref name="importRun"/>, which must be running for that dataset version.
    /// </summary>
    public static TextVersionRevision Create(TextVersion textVersion, DatasetVersion datasetVersion, ImportRun importRun)
    {
        ArgumentNullException.ThrowIfNull(textVersion);
        ArgumentNullException.ThrowIfNull(datasetVersion);
        ArgumentNullException.ThrowIfNull(importRun);

        if (importRun.Status != ImportRunStatus.Running || importRun.DatasetVersionId != datasetVersion.Id)
        {
            throw new DomainInvariantException(
                $"Import run {importRun.Id} is not a running import of dataset version {datasetVersion.Id}.");
        }

        return new TextVersionRevision
        {
            Id = Guid.CreateVersion7(),
            TextVersionId = textVersion.Id,
            DatasetVersionId = datasetVersion.Id,
            ImportRunId = importRun.Id,
            Status = TextVersionRevisionStatus.Importing,
        };
    }

    /// <summary>Marks the content as validated and records its digest. Afterwards no content can be added.</summary>
    /// <remarks>
    /// The revision does not load its content, so it cannot check it. The caller, the import workflow, checks the
    /// content first: unique segment keys, a contiguous sequence and consistent division membership.
    /// </remarks>
    public void MarkValidated(string contentDigest)
    {
        if (Status != TextVersionRevisionStatus.Importing)
        {
            throw new DomainInvariantException(
                $"Revision {Id} is {Status}; only a revision that is being imported can be validated.");
        }

        ContentDigest = Guard.Sha256(contentDigest, "A content digest");
        Status = TextVersionRevisionStatus.Validated;
    }

    // Only TextVersion.Publish calls this, so the text version's current revision always changes with it.
    internal void MarkPublished(DateTimeOffset publishedAt)
    {
        if (Status != TextVersionRevisionStatus.Validated)
        {
            throw new DomainInvariantException(
                $"Revision {Id} is {Status}; only a validated revision can be published.");
        }

        PublishedAt = Guard.Timestamp(publishedAt, "The publication time");
        Status = TextVersionRevisionStatus.Published;
    }

    internal void EnsureImporting()
    {
        if (Status != TextVersionRevisionStatus.Importing)
        {
            throw new DomainInvariantException(
                $"Revision {Id} is {Status}; content can be added only while the revision is being imported.");
        }
    }
}
