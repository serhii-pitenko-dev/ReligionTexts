using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Sources;

/// <summary>
/// One recorded state of a dataset, identified by its version anchor (DOMAIN_MODEL §5.2), with the files acquired for
/// it. It belongs to the <see cref="Dataset"/> aggregate and is created through <see cref="Dataset.RecordAcquiredVersion"/>.
/// </summary>
/// <remarks>
/// Its key is a UUIDv7 assigned here, like the aggregate roots' keys, because a text version revision of another
/// aggregate refers to it. <c>bigint</c> keys are kept for high-volume rows (PERSISTENCE_DESIGN §5).
/// </remarks>
public sealed class DatasetVersion
{
    private readonly List<SourceFile> _files = [];

    // EF Core materializes through this constructor (step 4); Create sets every property.
    private DatasetVersion()
    {
    }

    public Guid Id { get; private set; }

    public Guid DatasetId { get; private set; }

    public DatasetVersionAnchorKind AnchorKind { get; private set; }

    /// <summary>The anchor exactly as the source gives it.</summary>
    public string AnchorValue { get; private set; } = null!;

    /// <summary>When this version was recorded, in UTC.</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <summary>The rights evaluation in force when the version was acquired.</summary>
    public Guid RightsEvaluationId { get; private set; }

    /// <summary>When the published terms were re-checked before this acquisition, in UTC (PROVENANCE_AND_RIGHTS §3).</summary>
    public DateTimeOffset TermsVerifiedAt { get; private set; }

    /// <summary>The acquired files. A stored version has them only when the query includes them.</summary>
    public IReadOnlyList<SourceFile> Files => _files.AsReadOnly();

    internal static DatasetVersion Create(
        Guid datasetId, DatasetVersionAnchorKind anchorKind, string anchorValue, DateTimeOffset recordedAt,
        Guid rightsEvaluationId, DateTimeOffset termsVerifiedAt) => new()
    {
        Id = Guid.CreateVersion7(),
        DatasetId = datasetId,
        AnchorKind = Guard.Defined(anchorKind, "The dataset version anchor kind"),
        AnchorValue = Guard.NotBlank(anchorValue, "A dataset version anchor value"),
        RecordedAt = Guard.Timestamp(recordedAt, "The dataset version recording time"),
        RightsEvaluationId = rightsEvaluationId,
        TermsVerifiedAt = Guard.Timestamp(termsVerifiedAt, "The terms verification time"),
    };

    internal SourceFile AddFile(
        string storageKey, string originalName, string sourceUrl, string sha256, long sizeBytes, string mediaType,
        DateTimeOffset retrievedAt)
    {
        if (_files.Any(f => f.Sha256 == sha256))
        {
            throw new DomainInvariantException($"Dataset version {Id} already has a file with SHA-256 {sha256}.");
        }

        var file = SourceFile.Create(Id, storageKey, originalName, sourceUrl, sha256, sizeBytes, mediaType, retrievedAt);
        _files.Add(file);
        return file;
    }
}
