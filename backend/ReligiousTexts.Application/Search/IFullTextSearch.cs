namespace ReligiousTexts.Application.Search;

/// <summary>
/// The full-text strategy of text search (M10, SRCH-04, SRCH-12): PostgreSQL's built-in text search over the vectors of the
/// lexical search data (<c>segment_search_data.full_text</c>). The caller decides which revisions may be searched; this
/// port never widens that set and reads no other revision's data.
/// </summary>
public interface IFullTextSearch
{
    /// <summary>
    /// The terms (lexemes) PostgreSQL derives from each input line under its configuration (<c>to_tsvector</c>), in input
    /// order; a stop word gives none. No table is read.
    /// </summary>
    Task<IReadOnlyList<IReadOnlyList<string>>> TermsAsync(IReadOnlyList<FullTextInput> inputs, CancellationToken cancellationToken);

    /// <summary>
    /// The passages of <paramref name="revisionIds"/> whose vector matches the query of their configuration (all of its
    /// terms, <c>plainto_tsquery</c>), with the number of them, ordered by relevance (<c>ts_rank_cd</c>, descending), then
    /// text version key, then position. Only the search data of <paramref name="revisionIds"/> is read.
    /// </summary>
    /// <param name="preferred">
    /// Added in M10 (SRCH-07): the revisions in the preferred content language (a subset of <paramref name="revisionIds"/>)
    /// and the factor their relevance is multiplied by for ordering only; at an equal ordering value they come first. Null
    /// or empty keeps the order above. It never adds or removes a passage and never changes the reported relevance.
    /// </param>
    Task<FullTextPage> SearchAsync(
        IReadOnlyList<Guid> revisionIds, IReadOnlyList<FullTextInput> queries, FullTextPreference? preferred, int skip, int take,
        CancellationToken cancellationToken);
}

/// <summary>The revisions in the preferred content language and their ordering factor (SRCH-07).</summary>
public sealed record FullTextPreference(IReadOnlyList<Guid> RevisionIds, double Boost);

/// <summary>An input line (<c>FullTextForms.Input</c>) and the configuration that reads it.</summary>
public sealed record FullTextInput(string Configuration, string Line);

/// <param name="Total">All matching passages over every page.</param>
/// <param name="Matches">This page's passages, in order.</param>
public sealed record FullTextPage(int Total, IReadOnlyList<FullTextMatch> Matches);

/// <param name="Relevance">PostgreSQL <c>ts_rank_cd</c> of the passage's vector and the query, without length normalization.</param>
public sealed record FullTextMatch(long SegmentId, Guid RevisionId, float Relevance);
