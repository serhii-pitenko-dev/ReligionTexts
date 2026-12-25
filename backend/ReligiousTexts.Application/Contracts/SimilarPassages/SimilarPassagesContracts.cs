using ReligiousTexts.Application.Contracts.Corpus;

namespace ReligiousTexts.Application.Contracts.SimilarPassages;

/// <summary>
/// The prepared text-similarity results of one passage (M11, D-122, D-123; ROADMAP M11 "Text similarity"): per embedding
/// model, two separately ranked groups of passages in the other works of the analyzed set, similar meaning first, then
/// opposite meaning. They are model suggestions, not source-attested parallels and not a claim about how the texts are
/// related. Reading them needs no model or inference.
/// </summary>
/// <param name="State">
/// <c>Analyzed</c> (at least one model has results for this passage; a group may be empty), <c>NotAnalyzed</c> (the passage
/// is not part of the analysis) or <c>Unavailable</c> (the results cannot be read here; see <paramref name="Reason"/>).
/// </param>
/// <param name="Reason">
/// Only for <c>Unavailable</c>: <c>NotConfigured</c> (this copy has no analysis results), <c>Unreachable</c> (the analysis
/// database did not answer), <c>Failed</c> (it answered with an error) or <c>NotAuthorized</c> (the dataset's Embeddings use
/// is not allowed).
/// </param>
/// <param name="DefaultModel">The key of the model the reader selects first (D-123), or null without models.</param>
/// <param name="Method">How the groups were built, shared by every model; null without results.</param>
/// <param name="SourceContext">The selected passage's context as the analysis read it, with the passage itself marked; null when not analyzed.</param>
/// <param name="Models">The models with results in the analysis, in configuration order.</param>
/// <param name="Scope">The readable versions of the analyzed set: where the models searched (the passage's own work excluded).</param>
public sealed record SimilarPassagesDto(
    string TextVersionKey,
    string SegmentKey,
    string State,
    string? Reason,
    string? DefaultModel,
    SimilarMethodDto? Method,
    SimilarContextDto? SourceContext,
    IReadOnlyList<SimilarModelDto> Models,
    IReadOnlyList<SimilarScopeDto> Scope);

/// <summary>The relation method: contexts, the fused similarity, the pools and the checks with the NLI models.</summary>
/// <param name="Name">The method's name in the analysis, such as <c>ctx-bnd-fused-nli-v1</c>.</param>
/// <param name="ContextMethod">The context method's name, such as <c>bnd-tiling-v1</c>.</param>
/// <param name="ContextMaxSide">At most this many verses before and after the passage form its context.</param>
/// <param name="VerseWeight">Weight of the verse-to-verse cosine in the fused similarity; the context cosine gets 1 minus it.</param>
/// <param name="SimilarPool">How many of the most similar passages (fused similarity) are examined for the similar-meaning group.</param>
/// <param name="OppositePool">How many are examined for the opposite-meaning group.</param>
/// <param name="GroupLimit">The most passages a group shows (3).</param>
/// <param name="Classifiers">The NLI models (judges) that check agreement and opposition, in the method's order.</param>
public sealed record SimilarMethodDto(
    string Name,
    string ContextMethod,
    int ContextMaxSide,
    double VerseWeight,
    int SimilarPool,
    int OppositePool,
    int GroupLimit,
    IReadOnlyList<SimilarClassifierDto> Classifiers);

/// <summary>An NLI model of the relation method: its repository and exact revision.</summary>
public sealed record SimilarClassifierDto(string Repository, string Revision);

/// <summary>One embedding model (its verse and context encodings) with its two groups for this passage.</summary>
/// <param name="Key">The model key of the analysis, such as <c>frida</c>.</param>
/// <param name="Name">A short display name, such as <c>FRIDA</c>.</param>
/// <param name="Repository">The model repository, such as <c>ai-forever/FRIDA</c>.</param>
/// <param name="Revision">The exact model revision (commit) that encoded the texts.</param>
/// <param name="Prompt">The text put before every input; empty when none.</param>
/// <param name="Precision">The numeric type of the model weights during encoding, such as <c>float32</c>.</param>
/// <param name="MaxTokens">The longest input the model read, in tokens.</param>
/// <param name="State"><c>Analyzed</c> or <c>NotAnalyzed</c> for this passage.</param>
/// <param name="AnalyzedAt">When the run that built this passage's groups finished.</param>
/// <param name="RunId">That run.</param>
/// <param name="Withheld">Passages not served because their text cannot be shown here (not readable or not authorized).</param>
public sealed record SimilarModelDto(
    string Key,
    string Name,
    string Repository,
    string Revision,
    int Dimension,
    string Prompt,
    string Pooling,
    string Precision,
    int MaxTokens,
    string State,
    DateTimeOffset? AnalyzedAt,
    string? RunId,
    int Withheld,
    SimilarGroupDto Similar,
    SimilarGroupDto Opposite);

/// <summary>One group of one model: best first, at most <paramref name="Limit"/>; fewer when fewer passed the checks.</summary>
/// <param name="Kind"><c>Similar</c> or <c>Opposite</c>.</param>
/// <param name="Examined">How many candidates of the model's pool were examined for this group.</param>
public sealed record SimilarGroupDto(string Kind, int Limit, int Examined, IReadOnlyList<SimilarCandidateDto> Items);

/// <summary>A passage of a group: where it stands, its exact stored text and context, and how it was chosen.</summary>
/// <param name="Rank">The rank within its group, from 1. A withheld passage leaves a gap.</param>
/// <param name="PoolRank">Its place among the model's most similar passages (fused similarity), from 1.</param>
/// <param name="Score">The fused similarity of this model (verse weight times the verse cosine plus the rest times the context cosine).</param>
/// <param name="VerseScore">Cosine of the two verse vectors of this model.</param>
/// <param name="ContextScore">Cosine of the two context vectors of this model.</param>
/// <param name="WorkTitle">The work title in the requested UI language when one exists, otherwise a fallback with its own language.</param>
/// <param name="DatasetKey">The source dataset of the version, for its text layout (the reader's PassageLayout).</param>
/// <param name="Division">The division (chapter) that holds the verse, for its reference and its reader address.</param>
/// <param name="Segment">The verse exactly as stored.</param>
/// <param name="Context">The verse's context as the analysis read it, the verse marked; null when its range cannot be read.</param>
/// <param name="Checks">The checks the pair passed, as codes (see the API documentation), in the order they were applied.</param>
public sealed record SimilarCandidateDto(
    int Rank,
    int PoolRank,
    double Score,
    double VerseScore,
    double ContextScore,
    string TextVersionKey,
    string WorkKey,
    LocalizedValueDto WorkTitle,
    string PublicationTitle,
    string Language,
    string DatasetKey,
    DivisionDto Division,
    SegmentDto Segment,
    SimilarContextDto? Context,
    IReadOnlyList<string> Checks);

/// <summary>A context: consecutive verses of one division, as stored, with the focal verse named.</summary>
/// <param name="FocalKey">The key of the verse the context belongs to.</param>
public sealed record SimilarContextDto(string FocalKey, IReadOnlyList<SegmentDto> Segments);

/// <summary>A readable version of the analyzed set.</summary>
public sealed record SimilarScopeDto(string TextVersionKey, string WorkKey, LocalizedValueDto WorkTitle, string PublicationTitle, string Language);
