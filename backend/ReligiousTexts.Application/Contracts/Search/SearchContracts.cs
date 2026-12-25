// API contracts (M04 blueprint §6). BCL types and other contract types only: ReligiousTexts.Web compiles this file as a
// linked source file, so any other dependency breaks its build.
using ReligiousTexts.Application.Contracts.Corpus;

namespace ReligiousTexts.Application.Contracts.Search;

/// <summary>
/// The answer of reference search (M10, SRCH-01): how the submitted reference was understood, in the works' own reference
/// schemes and over the existing segment locators of the readable text versions. It reads no text and no search data.
/// </summary>
/// <param name="Query">The query exactly as submitted; it is never translated or rewritten.</param>
/// <param name="Outcome">
/// <c>Resolved</c> (one target), <c>Ambiguous</c> (several candidate targets), <c>NotFound</c> (understood, but no readable
/// version has that passage), <c>Invalid</c> (not a reference this library can read) or <c>Empty</c> (nothing entered).
/// </param>
/// <param name="Problem">
/// Why the outcome is <c>Invalid</c> or <c>NotFound</c>: <c>TooLong</c>, <c>Syntax</c>, <c>UnknownName</c>,
/// <c>NumberTooLarge</c>, <c>ReversedRange</c>, <c>RangeTooLong</c>, <c>FormNotInScheme</c> (for example chapter and verse
/// for a work cited by verse number), <c>NoSuchPassage</c>; added in M10 (SRCH-10): <c>UnknownScope</c> (Invalid: the
/// requested tradition or work does not exist) and <c>NotInScope</c> (NotFound: the name matches only works outside the
/// scope); otherwise null.
/// </param>
/// <param name="Targets">One target when resolved; the candidates, in work key order, when ambiguous; for <c>NotFound</c>, the target that was looked for (without passages); otherwise empty.</param>
/// <param name="Scope">
/// Added in M10 (SRCH-10): the scope searched. Only works in it are candidates; null only from an older server.
/// </param>
/// <param name="Languages">
/// Added in M10 (SRCH-08): the content languages whose versions were considered (RFC 4647 basic filtering), as
/// normalized tags; empty for all languages. Versions in other languages are not listed and do not make a passage found.
/// </param>
public sealed record ReferenceSearchDto(
    string Query,
    string Outcome,
    string? Problem,
    IReadOnlyList<ReferenceTargetDto> Targets,
    SearchScopeDto? Scope = null,
    IReadOnlyList<string>? Languages = null);

/// <summary>The scope a search ran in (M10, SRCH-10).</summary>
/// <param name="Kind"><c>global</c> (the whole library), <c>tradition</c> or <c>work</c>.</param>
/// <param name="Key">The tradition or work key; null for the whole library.</param>
/// <param name="Name">
/// The tradition's name or the work's title in the UI language, otherwise a fallback with its actual language; null for
/// the whole library and for a key that does not exist.
/// </param>
public sealed record SearchScopeDto(string Kind, string? Key, LocalizedValueDto? Name);

/// <summary>How text search results are ordered (M10, SRCH-07, D-015).</summary>
/// <param name="Order">
/// <c>position</c> (exact and phrase: no relevance, every match counts the same) or <c>relevance</c> (full text).
/// </param>
/// <param name="PreferredLanguage">The preferred content language that ranks results, or null when none was given.</param>
/// <param name="PreferredVersions">How many of the searched versions are in the preferred language (equal primary subtags).</param>
/// <param name="PreferredBoost">
/// Full text with a preferred language: a passage in that language is ordered as if its relevance were this many times
/// higher, so it comes before other-language passages of comparable relevance (at most this factor higher) and after
/// clearly more relevant ones. Exact and phrase with a preferred language put every passage in it first. Null otherwise.
/// </param>
public sealed record SearchRankingDto(string Order, string? PreferredLanguage, int PreferredVersions, double? PreferredBoost);

/// <summary>A reference in one work's scheme, from one locus to another (equal for a single passage).</summary>
/// <param name="WorkTitle">The work's title in the requested UI language, otherwise English, otherwise the first by language tag, with its actual language.</param>
/// <param name="Syntax"><c>BookChapterVerse</c> or <c>Number</c> (see <c>ReferenceSchemeDto</c>).</param>
/// <param name="From">The first locus, such as <c>John.3.16</c> or <c>183</c>.</param>
/// <param name="To">The last locus; equal to <paramref name="From"/> for a single passage.</param>
/// <param name="Name">How the name part of the query was read, or null when the query had none.</param>
/// <param name="Found">Whether at least one readable version has a passage in the range. When false, <paramref name="Missing"/> names the loci looked for.</param>
/// <param name="LocusCount">The distinct loci of the range that at least one readable version has.</param>
/// <param name="Missing">The requested endpoint loci that no readable version has.</param>
/// <param name="Versions">The readable versions of the work with a passage in the range, in version key order.</param>
/// <param name="Witnesses">
/// M10 (Bridge run 20261129-001, D-118): the readable manuscript witness transcriptions of the work in the requested content
/// languages, with the recorded attestation of each locus of the range (or <c>OutsideImportedScope</c>), in witness order.
/// Empty when the work has none; null only from a copy without this field. A witness with recorded evidence at a locus makes
/// the passage found even when no edition or translation in the filter has it.
/// </param>
public sealed record ReferenceTargetDto(
    string WorkKey,
    LocalizedValueDto WorkTitle,
    string SchemeKey,
    string Syntax,
    string From,
    string To,
    bool IsRange,
    ReferenceNameMatchDto? Name,
    bool Found,
    int LocusCount,
    IReadOnlyList<string> Missing,
    IReadOnlyList<ReferenceVersionDto> Versions,
    IReadOnlyList<ReferenceWitnessDto>? Witnesses = null);

/// <summary>A manuscript witness transcription of a reference result (M10, D-118). Never carries the witness's text.</summary>
/// <param name="WitnessKey">The witness's public key, for <c>/witnesses/{key}</c>.</param>
/// <param name="Siglum">The siglum exactly as recorded, for example <c>P66</c>.</param>
/// <param name="Loci">Each locus of the range in order, with the recorded attestation status (<c>PresentInSurvivingText</c>,
/// <c>AbsentWhereCorrespondingTextSurvives</c>, <c>PhysicallyMissingOrDamaged</c>, <c>OutsideManuscriptCoverage</c>,
/// <c>InsufficientEvidence</c>) or <c>OutsideImportedScope</c> when the transcription records nothing there.</param>
public sealed record ReferenceWitnessDto(
    string WitnessKey,
    string Siglum,
    string SiglumSystem,
    string Designation,
    string TextVersionKey,
    string Language,
    string PublicationTitle,
    IReadOnlyList<ReferenceWitnessLocusDto> Loci);

public sealed record ReferenceWitnessLocusDto(string Locus, string Status);

/// <summary>How the name part of a reference matched a work.</summary>
/// <param name="Input">The name part as entered.</param>
/// <param name="Matched">The work's name it matched, exactly as recorded (a title, the locus prefix or a curated name).</param>
/// <param name="Source"><c>Title</c>, <c>LocusPrefix</c> or <c>ReferenceName</c>.</param>
/// <param name="Language">The matched name's language, or null for the locus prefix.</param>
/// <param name="Exact">True when the input is the whole name; false when it is the beginning of a name (a prefix).</param>
public sealed record ReferenceNameMatchDto(string Input, string Matched, string Source, string? Language, bool Exact);

/// <summary>A readable text version's passages in the range, and the loci of the range it lacks.</summary>
/// <param name="MissingLoci">Loci of the range that another readable version has and this one does not (at most 50).</param>
public sealed record ReferenceVersionDto(
    string TextVersionKey,
    string Kind,
    string Language,
    string PublicationTitle,
    IReadOnlyList<ReferencePassageDto> Passages,
    IReadOnlyList<string> MissingLoci);

/// <summary>A passage (segment) at the reference, identified as in the reader.</summary>
/// <param name="Loci">Every locus this passage stands at, in order; a passage that covers several verses has several, also outside the range.</param>
public sealed record ReferencePassageDto(
    string SegmentKey, string? Label, int Division, string? DivisionLabel, int Sequence, IReadOnlyList<string> Loci);

/// <summary>
/// The answer of text search (M10, SRCH-02 exact text, SRCH-03 phrase, SRCH-04 full text). Only text versions whose
/// dataset currently allows both reading and <c>LexicalIndexing</c>, and whose search data was built under that permission,
/// are searched.
/// </summary>
/// <param name="Query">The query exactly as submitted; it is never translated or rewritten.</param>
/// <param name="Mode"><c>exact</c>, <c>phrase</c> or <c>fulltext</c>.</param>
/// <param name="IgnoreCaseAndDiacritics">
/// Whether the folding option of <paramref name="Method"/> was applied to text and query (exact and phrase). Always false
/// for <c>fulltext</c>, which applies its own documented normalization per language (<paramref name="FullText"/>).
/// </param>
/// <param name="Outcome">
/// <c>Ok</c> (searched; <paramref name="Total"/> may be 0), <c>Empty</c> (nothing to search for), <c>Invalid</c> (see
/// <paramref name="Problem"/>), or <c>Unavailable</c> (no text version may be searched: nothing was searched).
/// </param>
/// <param name="Problem">
/// <c>TooLong</c>, <c>NoWords</c> (a phrase or full-text query without a word), <c>TooManyWords</c>, or, added in M10
/// (SRCH-10), <c>UnknownScope</c> (the requested tradition or work does not exist); otherwise null.
/// </param>
/// <param name="Phrase">For a phrase: the words searched for, exactly as in the query; otherwise empty.</param>
/// <param name="Total">The number of matching passages (segments) over all pages.</param>
/// <param name="Coverage">
/// What could be searched: over the whole library, or, when a scope or language filter is given (added in M10), over the
/// versions inside them.
/// </param>
/// <param name="Hits">
/// This page's matches. Exact and phrase: ordered by text version key, then position in the text. Full text: by relevance
/// (descending), then text version key, then position. Both orders are stable. With a preferred language
/// (<paramref name="Ranking"/>, added in M10), passages in it come first (exact, phrase) or are boosted (full text); ties
/// keep the same stable keys.
/// </param>
/// <param name="FullText">For <c>fulltext</c> (added in M10, SRCH-04): how the query was read in each language; otherwise null.</param>
/// <param name="Scope">Added in M10 (SRCH-10): the scope searched; only versions of its works were searched and counted.</param>
/// <param name="Languages">
/// Added in M10 (SRCH-08): the content languages searched (RFC 4647 basic filtering), as normalized tags; empty for all
/// languages. Only versions in them were searched and counted.
/// </param>
/// <param name="Ranking">Added in M10 (SRCH-07): the order of the results and the preferred language that ranked them.</param>
/// <param name="Sources">Added in M10 (Bridge run 20261129-001): the sources of the hits on this page, with their licence and terms, in dataset key order.</param>
public sealed record TextSearchResultDto(
    string Query,
    string Mode,
    bool IgnoreCaseAndDiacritics,
    string Outcome,
    string? Problem,
    IReadOnlyList<string> Phrase,
    SearchCoverageDto Coverage,
    SearchMethodDto Method,
    int Total,
    int Page,
    int Size,
    IReadOnlyList<TextSearchHitDto> Hits,
    FullTextAnalysisDto? FullText = null,
    SearchScopeDto? Scope = null,
    IReadOnlyList<string>? Languages = null,
    SearchRankingDto? Ranking = null,
    IReadOnlyList<SearchSourceDto>? Sources = null);

/// <summary>
/// The source of texts shown on a result page (M10, Bridge run 20261129-001): the dataset with the licence and terms of the
/// evaluation its version was acquired under, so that attribution conditions (VRI, CNTR, eBible, Project Gutenberg) are
/// shown wherever their text is.
/// </summary>
public sealed record SearchSourceDto(string DatasetKey, string Title, string? Distributor, string Licence, string TermsUrl);

/// <summary>
/// How a full-text query was read (SRCH-04, SRCH-09): its words as entered, and for each text search configuration of the
/// searched versions' languages, the terms that configuration searches for. Nothing is translated.
/// </summary>
/// <param name="Words">The query's words exactly as entered (rt-lexical tokens); every one must occur in a passage.</param>
/// <param name="Configurations">One entry per configuration in use: <c>english</c>, <c>russian</c>, then <c>simple</c>.</param>
public sealed record FullTextAnalysisDto(IReadOnlyList<string> Words, IReadOnlyList<FullTextConfigurationDto> Configurations);

/// <param name="Configuration">The PostgreSQL text search configuration: <c>english</c>, <c>russian</c> or <c>simple</c>.</param>
/// <param name="Stemming">True when words are reduced to stems (english, russian); false for whole-word matching (simple).</param>
/// <param name="Languages">The language tags of the searched versions that use it, in order.</param>
/// <param name="Terms">
/// The normalized terms searched for, in query order (stems for a stemming configuration; folded words for simple). Empty
/// when every word is a stop word of that configuration: then nothing in those languages matches.
/// </param>
public sealed record FullTextConfigurationDto(string Configuration, bool Stemming, IReadOnlyList<string> Languages, IReadOnlyList<string> Terms);

/// <summary>What text search covers in this copy (within the scope and language filter, when given).</summary>
/// <param name="ReadableVersions">The readable text versions: editions and translations, and (M10, Bridge run 20261129-001,
/// D-118) the manuscript witness transcriptions readable through the witness passage.</param>
/// <param name="LexicalIndexingAllowed">Of those, the ones whose dataset allows <c>LexicalIndexing</c>.</param>
/// <param name="SearchableVersions">Of those, the ones with search data of the current method, which are the ones searched.</param>
/// <param name="ReadableTranscriptions">Of <paramref name="ReadableVersions"/>, the witness transcriptions.</param>
/// <param name="SearchableTranscriptions">Of <paramref name="SearchableVersions"/>, the witness transcriptions.</param>
public sealed record SearchCoverageDto(
    int ReadableVersions, int LexicalIndexingAllowed, int SearchableVersions, int? ReadableTranscriptions = null, int? SearchableTranscriptions = null);

/// <summary>The lexical method of the search data and the query (folding, tokens and full-text forms), such as <c>rt-lexical</c> 2.</summary>
public sealed record SearchMethodDto(string Method, int MethodVersion);

/// <summary>One matching passage with the metadata of SRCH-06 and a snippet of its stored text.</summary>
/// <param name="Traditions">The traditions the catalogue lists the work under (none, one or several), with names in the UI language.</param>
/// <param name="Locus">The passage's first locus in the work's canonical scheme, such as <c>John.3.16</c>, or null without locators.</param>
/// <param name="Witness">The witness of a transcription (siglum), or null for an edition or translation.</param>
/// <param name="Relevance">For <c>fulltext</c> (added in M10): PostgreSQL <c>ts_rank_cd</c>, higher first; otherwise null.</param>
/// <param name="InPreferredLanguage">
/// Added in M10 (SRCH-07): whether the version is in the preferred content language; null when no preference was given.
/// </param>
public sealed record TextSearchHitDto(
    string TextVersionKey,
    string Kind,
    string Language,
    string PublicationTitle,
    string WorkKey,
    LocalizedValueDto WorkTitle,
    IReadOnlyList<SearchTraditionDto> Traditions,
    string SegmentKey,
    string? SegmentLabel,
    int Division,
    string? DivisionLabel,
    int Sequence,
    string? Locus,
    SearchWitnessDto? Witness,
    SearchSnippetDto Snippet,
    float? Relevance = null,
    bool? InPreferredLanguage = null);

public sealed record SearchTraditionDto(string Key, LocalizedValueDto Name);

public sealed record SearchWitnessDto(string Key, string Siglum, string? SiglumSystem = null, string? Designation = null);

/// <summary>
/// A part of the passage's stored text, exactly as stored, with the matches marked. Offsets count UTF-16 code units of
/// <paramref name="Text"/> and never split a character.
/// </summary>
/// <param name="StartsWithin">The snippet starts after the passage's start (text was left out before it).</param>
/// <param name="EndsWithin">The snippet ends before the passage's end (text was left out after it).</param>
public sealed record SearchSnippetDto(string Text, bool StartsWithin, bool EndsWithin, IReadOnlyList<SearchHighlightDto> Highlights);

public sealed record SearchHighlightDto(int Start, int Length);
