using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Search;
using ReligiousTexts.Application.Corpus.Queries;
using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Application.Search;

/// <summary>
/// What a search may look at and how its results are ordered (M10): the scope (SRCH-10: the whole library, one tradition or
/// one work), the content languages (SRCH-08: all, or one or several) and the preferred content language used for ranking
/// (SRCH-07, D-015). Scope and languages only ever narrow the versions a search may use; they never widen the rights
/// selection of <see cref="SearchableTextVersions"/> or of the readable versions, and they are applied before anything is
/// counted or paged. The preferred language never excludes anything.
/// </summary>
/// <remarks>
/// <para><b>Languages</b> (RFC 4647 §3.3.1 basic filtering): a requested tag matches a version whose language tag equals it
/// or begins with it followed by <c>-</c>, case ignored: <c>uk</c> matches <c>uk</c> and <c>uk-UA</c>; <c>pi-Latn</c>
/// matches <c>pi-Latn</c> only. No list, or <c>all</c>, means every language.</para>
/// <para><b>Preferred language</b> (D-039, UI_UX_GUIDELINES §20): a version is in the preferred language when the primary
/// language subtags are equal, case ignored, as when a work is opened: <c>uk</c> = <c>uk-UA</c>; <c>uk</c> ≠ <c>ru</c>.</para>
/// </remarks>
internal sealed class SearchConstraints
{
    public const int MaxLanguages = 16;
    public const int MaxKeyLength = 200;

    private SearchConstraints(string scopeKind, string? scopeKey, IReadOnlyList<LanguageTag> languages, LanguageTag? preferred)
    {
        ScopeKind = scopeKind;
        ScopeKey = scopeKey;
        Languages = languages;
        Preferred = preferred;
    }

    /// <summary><c>global</c>, <c>tradition</c> or <c>work</c>.</summary>
    public string ScopeKind { get; }

    public string? ScopeKey { get; }

    /// <summary>The requested content languages in the order given, without repeats; empty for all languages.</summary>
    public IReadOnlyList<LanguageTag> Languages { get; }

    public LanguageTag? Preferred { get; }

    /// <summary>The works of the scope, or null for the whole library; set by <see cref="ResolveScopeAsync"/>.</summary>
    public IReadOnlySet<Guid>? WorkIds { get; private set; }

    /// <summary>The scope as answered: its kind, key and localized name (null when the key is unknown).</summary>
    public SearchScopeDto Scope { get; private set; } = new("global", null, null);

    public bool ScopeKnown { get; private set; } = true;

    public IReadOnlyList<string> LanguageValues => Languages.Select(l => l.Value).ToList();

    /// <summary>
    /// Reads the request's constraints. Throws <see cref="RequestValidationException"/> for a malformed language tag, too
    /// many languages, <c>all</c> mixed with tags, both a tradition and a work, or a key longer than
    /// <see cref="MaxKeyLength"/>. An unknown tradition or work is not malformed: <see cref="ResolveScopeAsync"/> reports it.
    /// </summary>
    public static SearchConstraints Parse(string? languages, string? preferred, string? tradition, string? work)
    {
        tradition = string.IsNullOrWhiteSpace(tradition) ? null : tradition.Trim();
        work = string.IsNullOrWhiteSpace(work) ? null : work.Trim();
        if (tradition is not null && work is not null)
        {
            throw RequestValidationException.For("scope", "A search is scoped to one tradition or one work, not both.");
        }

        if ((tradition ?? work)?.Length > MaxKeyLength)
        {
            throw RequestValidationException.For(tradition is not null ? "tradition" : "work", $"A key has at most {MaxKeyLength} characters.");
        }

        LanguageTag? preferredTag = null;
        if (!string.IsNullOrWhiteSpace(preferred) && !LanguageTag.TryParse(preferred.Trim(), out preferredTag))
        {
            throw RequestValidationException.For("prefer", "The preferred content language is a BCP 47 language tag, such as uk or pi-Latn.");
        }

        var kind = tradition is not null ? "tradition" : work is not null ? "work" : "global";
        return new SearchConstraints(kind, tradition ?? work, ParseLanguages(languages), preferredTag);
    }

    private static List<LanguageTag> ParseLanguages(string? languages)
    {
        var tags = new List<LanguageTag>();
        if (string.IsNullOrWhiteSpace(languages) || string.Equals(languages.Trim(), "all", StringComparison.OrdinalIgnoreCase))
        {
            return tags;
        }

        var parts = languages.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length > MaxLanguages)
        {
            throw RequestValidationException.For("languages", $"At most {MaxLanguages} content languages can be chosen.");
        }

        foreach (var part in parts)
        {
            if (string.Equals(part, "all", StringComparison.OrdinalIgnoreCase))
            {
                throw RequestValidationException.For("languages", "'all' is chosen alone: it means every language.");
            }

            if (!LanguageTag.TryParse(part, out var tag))
            {
                throw RequestValidationException.For("languages", "Content languages are BCP 47 language tags separated by commas, such as uk,ru.");
            }

            if (!tags.Contains(tag))
            {
                tags.Add(tag);
            }
        }

        return tags;
    }

    /// <summary>
    /// Finds the scope's works and its name in the UI language. Returns false, with <see cref="ScopeKnown"/> false and no
    /// work admitted, when the tradition or work does not exist.
    /// </summary>
    public async Task<bool> ResolveScopeAsync(IAppDbContext db, string? lang, CancellationToken cancellationToken)
    {
        switch (ScopeKind)
        {
            case "tradition":
            {
                var tradition = await db.Traditions.AsNoTracking().SingleOrDefaultAsync(t => t.Key == ScopeKey, cancellationToken);
                if (tradition is null)
                {
                    return Unknown();
                }

                var works = await db.WorkTraditionAssociations.AsNoTracking().Where(a => a.TraditionId == tradition.Id)
                    .Select(a => a.WorkId).ToListAsync(cancellationToken);
                WorkIds = works.ToHashSet();
                Scope = new SearchScopeDto("tradition", tradition.Key, LocalizedValues.Choose(tradition.Names, lang));
                return true;
            }

            case "work":
            {
                var work = await db.Works.AsNoTracking().SingleOrDefaultAsync(w => w.Key == ScopeKey, cancellationToken);
                if (work is null)
                {
                    return Unknown();
                }

                WorkIds = new HashSet<Guid> { work.Id };
                Scope = new SearchScopeDto("work", work.Key, ReadableTextVersions.ChooseTitle(work, lang));
                return true;
            }

            default:
                return true;
        }
    }

    private bool Unknown()
    {
        ScopeKnown = false;
        WorkIds = new HashSet<Guid>();
        Scope = new SearchScopeDto(ScopeKind, ScopeKey, null);
        return false;
    }

    /// <summary>Whether a version of this work in this language is inside the scope and the language filter.</summary>
    public bool Admits(Guid workId, LanguageTag language) =>
        (WorkIds is null || WorkIds.Contains(workId)) && (Languages.Count == 0 || Languages.Any(range => Matches(range, language)));

    /// <summary>Whether the scope (alone, languages aside) admits a work.</summary>
    public bool InScope(Guid workId) => WorkIds is null || WorkIds.Contains(workId);

    /// <summary>Whether a version's language is the preferred content language (equal primary subtags).</summary>
    public bool IsPreferred(LanguageTag language) =>
        Preferred is { } preferred && string.Equals(Primary(preferred.Value), Primary(language.Value), StringComparison.OrdinalIgnoreCase);

    /// <summary>RFC 4647 basic filtering of one language tag by one requested range (a tag, no wildcard).</summary>
    public static bool Matches(LanguageTag range, LanguageTag language) =>
        string.Equals(language.Value, range.Value, StringComparison.OrdinalIgnoreCase)
        || language.Value.StartsWith(range.Value + "-", StringComparison.OrdinalIgnoreCase);

    private static string Primary(string tag) => tag.Split('-')[0];
}
