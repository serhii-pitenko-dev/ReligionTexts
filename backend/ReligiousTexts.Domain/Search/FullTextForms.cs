using System.Globalization;
using System.Text;
using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Search;

/// <summary>
/// The language-aware full-text forms (M10, SRCH-04, SRCH-09): which PostgreSQL text search configuration a text version's
/// language uses, and the input line that configuration receives, for a passage and for a query alike. They are part of
/// method <see cref="LexicalForms.Method"/> version 2. The stored text is never changed; the PostgreSQL vector is derived
/// from the input line (<c>segment_search_data.full_text</c>) and is built only where the search data itself may exist.
/// </summary>
/// <remarks>
/// <para><b>Configurations.</b> Only PostgreSQL's built-in configurations are used, with their own parser, stop words
/// and Snowball stemmers; no extension and no custom dictionary:</para>
/// <list type="bullet">
/// <item><c>english</c> for language tags whose primary subtag is <c>en</c>. Input: each token folded as in
/// <see cref="LexicalForms"/> (case and diacritics ignored), so <c>café</c> = <c>cafe</c>. PostgreSQL then drops English
/// stop words and stems (<c>walks</c>, <c>walked</c>, <c>walking</c> → <c>walk</c>).</item>
/// <item><c>russian</c> for <c>ru</c>. Input: each token in Unicode NFC with the combining marks of U+0300–U+036F that
/// remain after composition removed (stress marks such as U+0301), so <c>й</c> and <c>ё</c> stay letters of their own.
/// PostgreSQL lowercases, treats <c>ё</c> as <c>е</c>, drops Russian stop words and stems (<c>река</c>, <c>реки</c>,
/// <c>рекой</c> → <c>рек</c>). Latin words in Russian text get the English stemmer (PostgreSQL's mapping).</item>
/// <item><c>simple</c> for every other language, including Ukrainian, Greek, Hebrew, Pali and Chinese: the documented
/// fallback. Input: each token folded as in <see cref="LexicalForms"/>; PostgreSQL only lowercases. Whole words match,
/// ignoring case and diacritics; there is no stemming and there are no stop words, so <c>річка</c> does not find
/// <c>річки</c>. Scripts written without spaces keep one token per character (the <see cref="LexicalForms"/> fallback).
/// PostgreSQL's <c>greek</c> stemmer is for Modern Greek and is not applied.</item>
/// </list>
/// <para><b>Tokens.</b> The input line is the <see cref="LexicalForms.TokenLine"/> of the <see cref="LexicalForms.Tokenize"/>
/// tokens, each in the form above. PostgreSQL's parser reads that line, so an apostrophe inside a token splits it again
/// there (<c>don't</c> → <c>don</c>, <c>t</c>), for passages and queries alike.</para>
/// <para><b>Query.</b> Every word of the query must occur in the passage, in any order (PostgreSQL
/// <c>plainto_tsquery</c>: the words joined by AND; no operators, prefixes or phrases). A configuration whose stop words
/// remove every word of the query finds nothing in that configuration's languages.</para>
/// </remarks>
public static class FullTextForms
{
    public const string English = "english";

    public const string Russian = "russian";

    public const string Simple = "simple";

    /// <summary>Every configuration, in a fixed order.</summary>
    public static IReadOnlyList<string> Configurations { get; } = [English, Russian, Simple];

    /// <summary>The configuration of a text version's language (by its primary subtag).</summary>
    public static string ConfigurationFor(LanguageTag language)
    {
        ArgumentNullException.ThrowIfNull(language);
        var primary = language.Value.Split('-')[0];
        return primary.ToLowerInvariant() switch
        {
            "en" => English,
            "ru" => Russian,
            _ => Simple,
        };
    }

    /// <summary>Whether the configuration stems words (english, russian) or only matches whole words (simple).</summary>
    public static bool Stems(string configuration) => configuration is English or Russian;

    /// <summary>The input line of a text (a passage or a query) for the configuration.</summary>
    public static string Input(string configuration, IEnumerable<LexicalToken> tokens) =>
        LexicalForms.TokenLine(tokens.Select(t => InputToken(configuration, t.Value)));

    /// <summary>One token in the form the configuration receives.</summary>
    public static string InputToken(string configuration, string token)
    {
        ArgumentNullException.ThrowIfNull(token);
        return configuration switch
        {
            Russian => WithoutStressMarks(token),
            English or Simple => LexicalForms.FoldValue(token),
            _ => throw new DomainInvariantException($"'{configuration}' is not a full-text configuration."),
        };
    }

    // NFC, then the combining marks of U+0300–U+036F that composition left (such as a stress mark) are removed.
    private static string WithoutStressMarks(string token)
    {
        var composed = token.Normalize(NormalizationForm.FormC);
        var result = new StringBuilder(composed.Length);
        foreach (var c in composed)
        {
            if (c is >= '̀' and <= 'ͯ' && CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            result.Append(c);
        }

        return result.ToString();
    }
}
