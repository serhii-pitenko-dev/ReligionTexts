using System.Buffers;
using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Mediator;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Search;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Search;

namespace ReligiousTexts.Application.Search.Queries;

/// <summary>
/// Text search (M10): <c>exact</c> finds the query as a literal substring of a passage's stored text (SRCH-02);
/// <c>phrase</c> finds the query's words as adjacent tokens, in order, inside one passage (SRCH-03). With
/// <see cref="IgnoreCaseAndDiacritics"/> both compare the folded forms of <see cref="LexicalForms"/>; without it, exact
/// compares UTF-16 code units exactly and phrase compares tokens exactly. <c>fulltext</c> (SRCH-04) finds passages that
/// contain every word of the query in any order, in the language-aware forms of <see cref="FullTextForms"/> (stemming for
/// English and Russian, whole folded words otherwise), ranked by relevance; the folding option does not apply to it.
/// </summary>
/// <remarks>
/// <para>Rights (PROVENANCE_AND_RIGHTS §6.1–§6.2): only the text versions of <see cref="SearchableTextVersions"/> are scanned,
/// and only through their search data, which exists only for them; when there is none, nothing is scanned and the outcome
/// is <c>Unavailable</c>. The selection is taken again before the answer is returned, and passages of a version that is no
/// longer searchable are left out of matches and counts. This holds for every mode.</para>
/// <para>Every character of an exact or phrase query is literal: no wildcards, operators or escapes (<c>%</c>, <c>_</c>,
/// <c>*</c>, <c>?</c>, <c>\</c> are ordinary characters). A full-text query has no operators either: its words are the
/// <see cref="LexicalForms"/> tokens, all required. Exact and phrase results are passages in a stable order: text version
/// key, then position. Full-text results are ordered by relevance (PostgreSQL <c>ts_rank_cd</c>, descending), then text
/// version key, then position, which is stable too.</para>
/// <para>Scope, languages and ranking (M10, SRCH-07, SRCH-08, SRCH-10; <see cref="SearchConstraints"/>): a tradition or work
/// scope and a content-language filter narrow the searchable versions before anything is read, counted or paged, and the
/// coverage is reported inside them. A preferred content language never excludes anything: with exact and phrase search
/// (no relevance) its passages come first, then the others, each group in the stable order above; with full text a
/// passage in it is ordered as if its relevance were <see cref="SearchTextHandler.PreferredBoost"/> times higher, so it
/// comes before other-language passages of comparable relevance (at most that factor higher), and at an equal ordering
/// value before any other-language passage. The UI language (<c>lang</c>) only localizes metadata.</para>
/// </remarks>
public sealed record SearchText(
    string? Query, string? Mode, bool IgnoreCaseAndDiacritics, int? Page, int? Size, string? Lang,
    string? Languages = null, string? Prefer = null, string? Tradition = null, string? Work = null)
    : IQuery<TextSearchResultDto>;

internal sealed class SearchTextHandler(IAppDbContext db, IFullTextSearch fullText) : IRequestHandler<SearchText, TextSearchResultDto>
{
    public const int MaxQueryLength = 200;
    public const int MaxPhraseWords = 32;
    public const int DefaultSize = 20;
    public const int MaxSize = 50;
    public const int SnippetLength = 320;
    private const int SnippetLead = 120;
    private const int MaxSelectionAttempts = 3;

    /// <summary>
    /// The full-text ordering factor of a passage in the preferred content language (SRCH-07): "comparable relevance"
    /// means another-language passage is at most 25% more relevant.
    /// </summary>
    public const double PreferredBoost = 1.25;

    private static readonly SearchMethodDto Method = new(LexicalForms.Method, LexicalForms.MethodVersion);

    // Opening and closing quotation marks a phrase may be wrapped in.
    private static readonly (char Open, char Close)[] Quotes =
        [('"', '"'), ('“', '”'), ('„', '“'), ('„', '”'), ('«', '»'), ('”', '”')];

    public async Task<TextSearchResultDto> Handle(SearchText request, CancellationToken cancellationToken)
    {
        var lang = ReadableTextVersions.ValidateLanguage(request.Lang);
        var mode = request.Mode switch
        {
            "exact" or "phrase" or "fulltext" => request.Mode,
            _ => throw RequestValidationException.For("mode", "The search mode is 'exact', 'phrase' or 'fulltext'."),
        };
        var page = request.Page ?? 1;
        var size = request.Size ?? DefaultSize;
        if (page < 1 || page > 10_000)
        {
            throw RequestValidationException.For("page", "A page is a number from 1 to 10000.");
        }

        if (size < 1 || size > MaxSize)
        {
            throw RequestValidationException.For("size", $"A page size is from 1 to {MaxSize}.");
        }

        var constraints = SearchConstraints.Parse(request.Languages, request.Prefer, request.Tradition, request.Work);
        await constraints.ResolveScopeAsync(db, lang, cancellationToken);
        var query = request.Query ?? "";
        var fold = request.IgnoreCaseAndDiacritics && mode != "fulltext";
        TextSearchResultDto Answer(string outcome, string? problem, IReadOnlyList<string> phrase, SearchCoverageDto coverage) =>
            new(query, mode, fold, outcome, problem, phrase, coverage, Method, 0, page, size, [], null,
                constraints.Scope, constraints.LanguageValues, Ranking(mode, constraints, []));

        var emptyCoverage = new SearchCoverageDto(0, 0, 0);
        if (string.IsNullOrWhiteSpace(query))
        {
            return Answer("Empty", null, [], emptyCoverage);
        }

        if (query.Length > MaxQueryLength)
        {
            return Answer("Invalid", "TooLong", [], emptyCoverage);
        }

        if (!constraints.ScopeKnown)
        {
            return Answer("Invalid", "UnknownScope", [], emptyCoverage);
        }

        if (mode == "fulltext")
        {
            return await FullTextAsync(query, page, size, lang, constraints, cancellationToken);
        }

        IReadOnlyList<LexicalToken> words = [];
        string needle;
        if (mode == "phrase")
        {
            words = LexicalForms.Tokenize(Unquote(query));
            if (words.Count == 0)
            {
                return Answer("Invalid", "NoWords", [], emptyCoverage);
            }

            if (words.Count > MaxPhraseWords)
            {
                return Answer("Invalid", "TooManyWords", [], emptyCoverage);
            }

            needle = LexicalForms.TokenLine(words.Select(w => fold ? LexicalForms.FoldValue(w.Value) : w.Value));
        }
        else
        {
            needle = fold ? LexicalForms.FoldValue(query) : query;
            if (needle.Length == 0)
            {
                return Answer("Empty", null, [], emptyCoverage);
            }
        }

        var phrase = words.Select(w => w.Value).ToList();

        // The searchable versions inside the scope and languages are selected before any passage is read; the selection is
        // taken again afterwards.
        var selection = await SearchableTextVersions.ListAsync(db, constraints, cancellationToken);
        for (var attempt = 1; ; attempt++)
        {
            if (selection.Count == 0)
            {
                var coverage = await SearchableTextVersions.CoverageAsync(db, constraints, [], cancellationToken);
                return Answer("Unavailable", null, phrase, coverage);
            }

            var revisionIds = selection.Select(s => s.RevisionId).ToList();
            var matches = Matches(revisionIds, mode, fold, needle);
            var total = await matches.CountAsync(cancellationToken);

            // SRCH-07: with a preferred content language its passages come first; every group keeps the stable order.
            var preferredIds = selection.Where(s => constraints.IsPreferred(s.Language)).Select(s => s.RevisionId).ToList();
            var ordered = preferredIds.Count == 0
                ? matches.OrderBy(m => m.TextVersionKey).ThenBy(m => m.Sequence)
                : matches.OrderBy(m => preferredIds.Contains(m.RevisionId) ? 0 : 1).ThenBy(m => m.TextVersionKey).ThenBy(m => m.Sequence);
            var rows = await ordered
                .Skip((page - 1) * size).Take(size)
                .ToListAsync(cancellationToken);

            var again = await SearchableTextVersions.ListAsync(db, cancellationToken);
            var stillSearchable = again.Select(s => s.RevisionId).ToHashSet();
            if (revisionIds.All(stillSearchable.Contains))
            {
                var coverage = await SearchableTextVersions.CoverageAsync(db, constraints, selection, cancellationToken);
                var hits = await HitsAsync(rows, row => Highlights(row.Text, mode, fold, query, words), _ => null, constraints, lang, cancellationToken);
                return new TextSearchResultDto(query, mode, fold, "Ok", null, phrase, coverage, Method, total, page, size, hits, null,
                    constraints.Scope, constraints.LanguageValues, Ranking(mode, constraints, selection), await SourcesAsync(rows, cancellationToken));
            }

            // A permission changed while searching: search again over what is still searchable, never over more.
            if (attempt >= MaxSelectionAttempts)
            {
                var coverage = await SearchableTextVersions.CoverageAsync(db, constraints, [], cancellationToken);
                return Answer("Unavailable", null, phrase, coverage);
            }

            selection = selection.Where(s => stillSearchable.Contains(s.RevisionId)).ToList();
        }
    }

    /// <summary>The order of the results and the preferred language that ranked them (SRCH-07).</summary>
    private static SearchRankingDto Ranking(string mode, SearchConstraints constraints, IReadOnlyList<SearchableTextVersion> selection) =>
        new(mode == "fulltext" ? "relevance" : "position",
            constraints.Preferred?.Value,
            selection.Count(s => constraints.IsPreferred(s.Language)),
            mode == "fulltext" && constraints.Preferred is not null ? PreferredBoost : null);

    /// <summary>The query without one pair of surrounding quotation marks, if it has them.</summary>
    internal static string Unquote(string query)
    {
        var trimmed = query.Trim();
        foreach (var (open, close) in Quotes)
        {
            if (trimmed.Length >= 2 && trimmed[0] == open && trimmed[^1] == close)
            {
                return trimmed[1..^1];
            }
        }

        return trimmed;
    }

    /// <summary>
    /// Full-text search (SRCH-04) over the searchable versions only, under the same selection, re-check and
    /// <c>Unavailable</c> rules as exact and phrase search.
    /// </summary>
    private async Task<TextSearchResultDto> FullTextAsync(
        string query, int page, int size, string? lang, SearchConstraints constraints, CancellationToken cancellationToken)
    {
        var words = LexicalForms.Tokenize(query);
        var wordValues = words.Select(w => w.Value).ToList();
        TextSearchResultDto Answer(string outcome, string? problem, SearchCoverageDto coverage, FullTextAnalysisDto? analysis) =>
            new(query, "fulltext", false, outcome, problem, [], coverage, Method, 0, page, size, [], analysis,
                constraints.Scope, constraints.LanguageValues, Ranking("fulltext", constraints, []));

        var emptyCoverage = new SearchCoverageDto(0, 0, 0);
        if (words.Count == 0)
        {
            return Answer("Invalid", "NoWords", emptyCoverage, null);
        }

        if (words.Count > MaxPhraseWords)
        {
            return Answer("Invalid", "TooManyWords", emptyCoverage, null);
        }

        // The searchable versions inside the scope and languages are selected before any search data is read; the selection
        // is taken again afterwards.
        var selection = await SearchableTextVersions.ListAsync(db, constraints, cancellationToken);
        for (var attempt = 1; ; attempt++)
        {
            if (selection.Count == 0)
            {
                var coverage = await SearchableTextVersions.CoverageAsync(db, constraints, [], cancellationToken);
                return Answer("Unavailable", null, coverage, new FullTextAnalysisDto(wordValues, []));
            }

            var revisionIds = selection.Select(s => s.RevisionId).ToList();
            var configurationOf = selection.ToDictionary(s => s.RevisionId, s => FullTextForms.ConfigurationFor(s.Language));
            var analysis = await AnalyseAsync(words, selection, cancellationToken);

            // A configuration whose stop words removed every word searches nothing in its languages.
            var queries = analysis.Configurations.Where(c => c.Terms.Count > 0)
                .Select(c => new FullTextInput(c.Configuration, FullTextForms.Input(c.Configuration, words)))
                .ToList();
            var preferredIds = selection.Where(s => constraints.IsPreferred(s.Language)).Select(s => s.RevisionId).ToList();
            var preference = preferredIds.Count == 0 ? null : new FullTextPreference(preferredIds, PreferredBoost);
            var found = await fullText.SearchAsync(revisionIds, queries, preference, (page - 1) * size, size, cancellationToken);
            var rows = await RowsAsync(found.Matches, revisionIds, cancellationToken);

            var again = await SearchableTextVersions.ListAsync(db, cancellationToken);
            var stillSearchable = again.Select(s => s.RevisionId).ToHashSet();
            if (revisionIds.All(stillSearchable.Contains))
            {
                var coverage = await SearchableTextVersions.CoverageAsync(db, constraints, selection, cancellationToken);
                var terms = analysis.Configurations.ToDictionary(c => c.Configuration, c => c.Terms.ToHashSet(StringComparer.Ordinal));
                var marked = await FullTextHighlightsAsync(rows, configurationOf, terms, cancellationToken);
                var relevance = found.Matches.ToDictionary(m => m.SegmentId, m => m.Relevance);
                var hits = await HitsAsync(rows, row => marked[row.SegmentId], row => relevance[row.SegmentId], constraints, lang, cancellationToken);
                return new TextSearchResultDto(query, "fulltext", false, "Ok", null, [], coverage, Method, found.Total, page, size, hits, analysis,
                    constraints.Scope, constraints.LanguageValues, Ranking("fulltext", constraints, selection), await SourcesAsync(rows, cancellationToken));
            }

            // A permission changed while searching: search again over what is still searchable, never over more.
            if (attempt >= MaxSelectionAttempts)
            {
                var coverage = await SearchableTextVersions.CoverageAsync(db, constraints, [], cancellationToken);
                return Answer("Unavailable", null, coverage, new FullTextAnalysisDto(wordValues, []));
            }

            selection = selection.Where(s => stillSearchable.Contains(s.RevisionId)).ToList();
        }
    }

    /// <summary>
    /// The query's terms in each configuration used by the searched versions (english, russian, simple order), each word
    /// read on its own so that the terms keep the query's order. Reads no table.
    /// </summary>
    private async Task<FullTextAnalysisDto> AnalyseAsync(
        IReadOnlyList<LexicalToken> words, IReadOnlyList<SearchableTextVersion> selection, CancellationToken cancellationToken)
    {
        var languages = selection
            .GroupBy(s => FullTextForms.ConfigurationFor(s.Language))
            .ToDictionary(g => g.Key, g => g.Select(s => s.Language.Value).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList());
        var configurations = FullTextForms.Configurations.Where(languages.ContainsKey).ToList();
        var inputs = configurations
            .SelectMany(c => words.Select(w => new FullTextInput(c, LexicalForms.TokenLine([FullTextForms.InputToken(c, w.Value)]))))
            .ToList();
        var terms = await fullText.TermsAsync(inputs, cancellationToken);

        var result = new List<FullTextConfigurationDto>();
        for (var i = 0; i < configurations.Count; i++)
        {
            var configuration = configurations[i];
            var ofConfiguration = terms.Skip(i * words.Count).Take(words.Count).SelectMany(t => t).Distinct(StringComparer.Ordinal).ToList();
            result.Add(new FullTextConfigurationDto(configuration, FullTextForms.Stems(configuration), languages[configuration], ofConfiguration));
        }

        return new FullTextAnalysisDto(words.Select(w => w.Value).ToList(), result);
    }

    /// <summary>
    /// The page's passages in the order of <paramref name="matches"/>, read only through the search data of the searched
    /// revisions (as exact and phrase search read them).
    /// </summary>
    private async Task<List<MatchRow>> RowsAsync(IReadOnlyList<FullTextMatch> matches, List<Guid> revisionIds, CancellationToken cancellationToken)
    {
        if (matches.Count == 0)
        {
            return [];
        }

        var segmentIds = matches.Select(m => m.SegmentId).ToList();
        var loaded = await (
                from data in db.SegmentSearchData.AsNoTracking()
                where revisionIds.Contains(data.RevisionId) && segmentIds.Contains(data.SegmentId)
                join segment in db.Segments.AsNoTracking() on data.SegmentId equals segment.Id
                join textVersion in db.TextVersions.AsNoTracking() on data.RevisionId equals textVersion.CurrentRevisionId
                select new MatchRow
                {
                    RevisionId = data.RevisionId,
                    SegmentId = segment.Id,
                    SegmentKey = segment.Key,
                    SegmentLabel = segment.Label,
                    Sequence = segment.Sequence,
                    DivisionId = segment.DivisionId,
                    Text = segment.Text,
                    TextVersionKey = textVersion.Key,
                })
            .ToDictionaryAsync(r => r.SegmentId, cancellationToken);
        return matches.Where(m => loaded.ContainsKey(m.SegmentId)).Select(m => loaded[m.SegmentId]).ToList();
    }

    /// <summary>
    /// The words of each passage whose terms, in the passage's configuration, include a term of the query: each such token
    /// is marked whole, in the stored text. The tokens of the page's passages are read by PostgreSQL in one statement.
    /// </summary>
    private async Task<Dictionary<long, List<(int Start, int Length)>>> FullTextHighlightsAsync(
        List<MatchRow> rows, Dictionary<Guid, string> configurationOf, Dictionary<string, HashSet<string>> queryTerms,
        CancellationToken cancellationToken)
    {
        var tokensOf = rows.ToDictionary(r => r.SegmentId, r => LexicalForms.Tokenize(r.Text));
        var index = new Dictionary<(string Configuration, string Input), int>();
        var inputs = new List<FullTextInput>();
        foreach (var row in rows)
        {
            var configuration = configurationOf[row.RevisionId];
            foreach (var token in tokensOf[row.SegmentId])
            {
                var key = (configuration, FullTextForms.InputToken(configuration, token.Value));
                if (!index.ContainsKey(key))
                {
                    index[key] = inputs.Count;
                    inputs.Add(new FullTextInput(configuration, LexicalForms.TokenLine([key.Item2])));
                }
            }
        }

        var terms = await fullText.TermsAsync(inputs, cancellationToken);
        var result = new Dictionary<long, List<(int Start, int Length)>>();
        foreach (var row in rows)
        {
            var configuration = configurationOf[row.RevisionId];
            var wanted = queryTerms.GetValueOrDefault(configuration) ?? [];
            var ranges = tokensOf[row.SegmentId]
                .Where(t => terms[index[(configuration, FullTextForms.InputToken(configuration, t.Value))]].Any(wanted.Contains))
                .Select(t => (t.Start, t.Length));
            result[row.SegmentId] = Whole(row.Text, ranges);
        }

        return result;
    }

    private IQueryable<MatchRow> Matches(List<Guid> revisionIds, string mode, bool fold, string needle)
    {
        // Search data exists only for revisions built under an allowed LexicalIndexing verdict; it is joined for every
        // mode, so no other revision's text is ever compared.
        var rows =
            from data in db.SegmentSearchData.AsNoTracking()
            where revisionIds.Contains(data.RevisionId)
            join segment in db.Segments.AsNoTracking() on data.SegmentId equals segment.Id
            join textVersion in db.TextVersions.AsNoTracking() on data.RevisionId equals textVersion.CurrentRevisionId
            select new { data, segment, textVersion };

        rows = (mode, fold) switch
        {
            ("exact", false) => rows.Where(r => r.segment.Text.Contains(needle)),
            ("exact", true) => rows.Where(r => r.data.Folded.Contains(needle)),
            (_, false) => rows.Where(r => r.data.Tokens.Contains(needle)),
            _ => rows.Where(r => r.data.FoldedTokens.Contains(needle)),
        };

        return rows.Select(r => new MatchRow
        {
            RevisionId = r.data.RevisionId,
            SegmentId = r.segment.Id,
            SegmentKey = r.segment.Key,
            SegmentLabel = r.segment.Label,
            Sequence = r.segment.Sequence,
            DivisionId = r.segment.DivisionId,
            Text = r.segment.Text,
            TextVersionKey = r.textVersion.Key,
        });
    }

    /// <summary>
    /// The sources of the passages on the page (M10, Bridge run 20261129-001): each dataset with the licence and terms of the
    /// evaluation its version was acquired under, as the reader's provenance and the witness passage show them, so that the
    /// attribution the terms ask for (VRI, CNTR) is shown with the text. In dataset key order.
    /// </summary>
    private async Task<IReadOnlyList<SearchSourceDto>> SourcesAsync(List<MatchRow> rows, CancellationToken cancellationToken)
    {
        var revisionIds = rows.Select(r => r.RevisionId).Distinct().ToList();
        if (revisionIds.Count == 0)
        {
            return [];
        }

        return await (
                from revision in db.Revisions.AsNoTracking().Where(r => revisionIds.Contains(r.Id))
                join datasetVersion in db.DatasetVersions.AsNoTracking() on revision.DatasetVersionId equals datasetVersion.Id
                join dataset in db.Datasets.AsNoTracking() on datasetVersion.DatasetId equals dataset.Id
                join rights in db.RightsEvaluations.AsNoTracking() on datasetVersion.RightsEvaluationId equals rights.Id
                select new { dataset.Key, dataset.Title, dataset.Distributor, rights.Licence, rights.TermsUrl })
            .Distinct()
            .OrderBy(s => s.Key)
            .Select(s => new SearchSourceDto(s.Key, s.Title, s.Distributor, s.Licence, s.TermsUrl))
            .ToListAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<TextSearchHitDto>> HitsAsync(
        List<MatchRow> rows, Func<MatchRow, List<(int Start, int Length)>> highlightsOf, Func<MatchRow, float?> relevanceOf,
        SearchConstraints constraints, string? lang, CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var versionKeys = rows.Select(r => r.TextVersionKey).Distinct().ToList();
        var versions = await db.TextVersions.AsNoTracking().Where(t => versionKeys.Contains(t.Key))
            .Select(t => new { t.Key, t.Kind, t.Language, t.WorkId, t.PublicationId, t.WitnessId })
            .ToDictionaryAsync(t => t.Key, StringComparer.Ordinal, cancellationToken);
        var workIds = versions.Values.Select(v => v.WorkId).Distinct().ToList();
        var works = await db.Works.AsNoTracking().Where(w => workIds.Contains(w.Id)).ToDictionaryAsync(w => w.Id, cancellationToken);
        var publicationIds = versions.Values.Select(v => v.PublicationId).Distinct().ToList();
        var publications = await db.Publications.AsNoTracking().Where(p => publicationIds.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => p.TitleAsPublished, cancellationToken);
        var associations = await (
                from association in db.WorkTraditionAssociations.AsNoTracking().Where(a => workIds.Contains(a.WorkId))
                join tradition in db.Traditions.AsNoTracking() on association.TraditionId equals tradition.Id
                select new { association.WorkId, tradition })
            .ToListAsync(cancellationToken);
        var witnessIds = versions.Values.Where(v => v.WitnessId != null).Select(v => v.WitnessId!.Value).Distinct().ToList();
        var witnesses = await db.Witnesses.AsNoTracking().Where(w => witnessIds.Contains(w.Id))
            .ToDictionaryAsync(w => w.Id, w => new SearchWitnessDto(w.Key, w.Siglum, w.SiglumSystem, w.Designation), cancellationToken);
        var divisionIds = rows.Select(r => r.DivisionId).Distinct().ToList();
        var divisions = await db.Divisions.AsNoTracking().Where(d => divisionIds.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, d => new { d.Ordinal, d.Label }, cancellationToken);

        // The passage's first locus in its work's canonical scheme, when locators are recorded.
        var segmentIds = rows.Select(r => r.SegmentId).ToList();
        var revisionIds = rows.Select(r => r.RevisionId).Distinct().ToList();
        var loci = await (
                from locator in db.SegmentLocators.AsNoTracking().Where(l => segmentIds.Contains(l.SegmentId))
                join set in db.SegmentLocatorSets.AsNoTracking().Where(s => revisionIds.Contains(s.RevisionId)) on locator.SetId equals set.Id
                join textVersion in db.TextVersions.AsNoTracking() on set.RevisionId equals textVersion.CurrentRevisionId
                join assignment in db.WorkCanonicalSchemes.AsNoTracking() on textVersion.WorkId equals assignment.WorkId
                where assignment.SchemeId == set.SchemeId
                select new { locator.SegmentId, locator.LocusPath, locator.SortKey })
            .ToListAsync(cancellationToken);
        var firstLocus = loci.GroupBy(l => l.SegmentId).ToDictionary(g => g.Key, g => g.OrderBy(l => l.SortKey).First().LocusPath);

        return rows.Select(row =>
        {
            var version = versions[row.TextVersionKey];
            var work = works[version.WorkId];
            var division = divisions[row.DivisionId];
            var traditions = associations.Where(a => a.WorkId == work.Id)
                .Select(a => new SearchTraditionDto(a.tradition.Key, LocalizedValues.Choose(a.tradition.Names, lang)))
                .OrderBy(t => t.Key, StringComparer.Ordinal)
                .ToList();
            var highlights = highlightsOf(row);
            return new TextSearchHitDto(
                row.TextVersionKey,
                version.Kind.ToString(),
                version.Language.Value,
                publications[version.PublicationId],
                work.Key,
                ReadableTextVersions.ChooseTitle(work, lang),
                traditions,
                row.SegmentKey,
                row.SegmentLabel,
                division.Ordinal,
                division.Label,
                row.Sequence,
                firstLocus.GetValueOrDefault(row.SegmentId),
                version.WitnessId is { } witnessId ? witnesses.GetValueOrDefault(witnessId) : null,
                Snippet(row.Text, highlights),
                relevanceOf(row),
                constraints.Preferred is null ? null : constraints.IsPreferred(version.Language));
        }).ToList();
    }

    /// <summary>
    /// Every match in the stored text, as UTF-16 ranges of it that do not overlap. A range never separates a letter from
    /// the combining marks around it (a match in decomposed text such as "e" + U+0301 covers the mark too), so a marked
    /// span always shows whole characters.
    /// </summary>
    internal static List<(int Start, int Length)> Highlights(string text, string mode, bool fold, string query, IReadOnlyList<LexicalToken> words) =>
        Whole(text, Matched(text, mode, fold, query, words));

    /// <summary>
    /// Ranges of the stored text, in order, widened over the combining marks around them and merged where they overlap, so
    /// a marked span never separates a letter from its marks.
    /// </summary>
    private static List<(int Start, int Length)> Whole(string text, IEnumerable<(int Start, int Length)> ranges)
    {
        var whole = new List<(int Start, int Length)>();
        foreach (var (start, length) in ranges)
        {
            var from = start;
            while (from > 0 && Rune.DecodeLastFromUtf16(text.AsSpan(0, from), out var before, out var size) == OperationStatus.Done
                   && IsCombining(before))
            {
                from -= size;
            }

            var to = start + length;
            while (to < text.Length && Rune.DecodeFromUtf16(text.AsSpan(to), out var after, out var size) == OperationStatus.Done
                   && IsCombining(after))
            {
                to += size;
            }

            if (whole.Count > 0 && from < whole[^1].Start + whole[^1].Length)
            {
                var last = whole[^1];
                whole[^1] = (last.Start, Math.Max(to, last.Start + last.Length) - last.Start);
            }
            else
            {
                whole.Add((from, to - from));
            }
        }

        return whole;
    }

    private static bool IsCombining(Rune rune) => Rune.GetUnicodeCategory(rune) is
        UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark or UnicodeCategory.EnclosingMark;

    private static List<(int Start, int Length)> Matched(string text, string mode, bool fold, string query, IReadOnlyList<LexicalToken> words)
    {
        var found = new List<(int, int)>();
        if (mode == "exact")
        {
            if (!fold)
            {
                for (var at = text.IndexOf(query, StringComparison.Ordinal); at >= 0; at = text.IndexOf(query, at + query.Length, StringComparison.Ordinal))
                {
                    found.Add((at, query.Length));
                }

                return found;
            }

            var folded = LexicalForms.Fold(text);
            var needle = LexicalForms.FoldValue(query);
            for (var at = folded.Value.IndexOf(needle, StringComparison.Ordinal); at >= 0;
                 at = folded.Value.IndexOf(needle, at + needle.Length, StringComparison.Ordinal))
            {
                var start = folded.SourceStart[at];
                var end = folded.SourceEnd[at + needle.Length - 1];
                if (found.Count == 0 || start >= found[^1].Item1 + found[^1].Item2)
                {
                    found.Add((start, end - start));
                }
            }

            return found;
        }

        var tokens = LexicalForms.Tokenize(text);
        string Form(string value) => fold ? LexicalForms.FoldValue(value) : value;
        var wanted = words.Select(w => Form(w.Value)).ToList();
        for (var i = 0; i + wanted.Count <= tokens.Count; i++)
        {
            var all = true;
            for (var j = 0; j < wanted.Count && all; j++)
            {
                all = string.Equals(Form(tokens[i + j].Value), wanted[j], StringComparison.Ordinal);
            }

            if (all)
            {
                var start = tokens[i].Start;
                found.Add((start, tokens[i + wanted.Count - 1].End - start));
                i += wanted.Count - 1;
            }
        }

        return found;
    }

    /// <summary>
    /// The whole stored text when it is short; otherwise a part of it around the first match, cut at spaces where
    /// possible and never inside a character. The text itself is never changed.
    /// </summary>
    internal static SearchSnippetDto Snippet(string text, List<(int Start, int Length)> highlights)
    {
        if (text.Length <= SnippetLength)
        {
            return new SearchSnippetDto(text, false, false, highlights.Select(h => new SearchHighlightDto(h.Start, h.Length)).ToList());
        }

        var anchor = highlights.Count > 0 ? highlights[0].Start : 0;
        var start = Math.Max(0, anchor - SnippetLead);
        if (start > 0)
        {
            var space = text.IndexOf(' ', start);
            start = space >= 0 && space < anchor ? space + 1 : start;
        }

        var end = Math.Min(text.Length, start + SnippetLength);
        if (highlights.Count > 0)
        {
            end = Math.Max(end, Math.Min(text.Length, highlights[0].Start + highlights[0].Length));
        }

        if (end < text.Length)
        {
            var space = text.LastIndexOf(' ', end - 1, end - start);
            end = space > anchor + (highlights.Count > 0 ? highlights[0].Length : 0) ? space : end;
        }

        if (start > 0 && char.IsLowSurrogate(text[start]))
        {
            start--;
        }

        if (end < text.Length && char.IsLowSurrogate(text[end]))
        {
            end++;
        }

        var shown = highlights
            .Where(h => h.Start >= start && h.Start + h.Length <= end)
            .Select(h => new SearchHighlightDto(h.Start - start, h.Length))
            .ToList();
        return new SearchSnippetDto(text[start..end], start > 0, end < text.Length, shown);
    }

    private sealed class MatchRow
    {
        public Guid RevisionId { get; init; }

        public long SegmentId { get; init; }

        public string SegmentKey { get; init; } = null!;

        public string? SegmentLabel { get; init; }

        public int Sequence { get; init; }

        public long DivisionId { get; init; }

        public string Text { get; init; } = null!;

        public string TextVersionKey { get; init; } = null!;
    }
}
