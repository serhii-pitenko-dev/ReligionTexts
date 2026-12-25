namespace ReligiousTexts.Application.Ingestion.Batch;

public enum BatchEntryStatus
{
    /// <summary>The owner authorized importing this entry; its curated profile's scope must say Authorized too.</summary>
    Authorized = 1,

    /// <summary>Prepared or researched; needs the owner's authorization before anything is imported.</summary>
    Pending = 2,

    /// <summary>Needs an owner decision on terms (for example non-commercial or AI processing) before preparation.</summary>
    Deferred = 3,

    /// <summary>Blocked by an open question (OQ-40, OQ-41, OQ-43).</summary>
    Blocked = 4,

    /// <summary>Excluded by a decision (D-076).</summary>
    Excluded = 5,
}

/// <summary>One candidate of a corpus batch: which dataset and work, its status and what decides it.</summary>
/// <param name="Profile">The curated import profile, or null where none is prepared.</param>
/// <param name="Readiness">What is prepared and what is missing, as found when the batch was curated.</param>
public sealed record CuratedBatchEntry(
    string Key,
    string Candidate,
    string Dataset,
    string? Profile,
    string? Work,
    string? Language,
    BatchEntryStatus Status,
    string Reference,
    string Readiness,
    string Notes);

/// <summary>A version-controlled corpus batch manifest (M08, <c>Curation/Corpus/first-batch.json</c>).</summary>
/// <param name="Release">The entries that make up the milestone's release candidate, or null when none is curated.</param>
public sealed record CuratedBatch(
    string Key, string Title, string Basis, IReadOnlyList<CuratedBatchEntry> Entries, CuratedBatchRelease? Release = null);

/// <summary>
/// The agreed release scope of a batch (M08, Bridge run 20261120-004): the keys of the entries that the milestone delivers.
/// It is the one executable list of the release corpus; <c>batch readiness</c> checks it against the entries and the
/// database. It states no authorization: every listed entry still needs status Authorized and an authorized profile scope.
/// </summary>
public sealed record CuratedBatchRelease(string Key, string Basis, IReadOnlyList<string> Entries);

/// <summary>Reads the curated batch manifest (Infrastructure, strict JSON).</summary>
public interface ICuratedBatchManifest
{
    CuratedBatch Load();
}
