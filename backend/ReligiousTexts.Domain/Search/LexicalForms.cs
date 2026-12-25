using System.Globalization;
using System.Text;

namespace ReligiousTexts.Domain.Search;

/// <summary>
/// The derived lexical forms of a text that exact and phrase search compare (M10, SRCH-02, SRCH-03, SRCH-09): a folded form
/// that ignores case and diacritics, and a token sequence. They are derived data (TEXT_STORAGE_STRATEGY §2 layer 3): the
/// stored text is never changed, and a query is compared with the same forms of the query.
/// </summary>
/// <remarks>
/// <para><b>Method <c>rt-lexical</c></b>. A version's rules never change once used. Version 1 (M10, Bridge run 20261126-002):
/// the folding and tokens below. Version 2 (M10, Bridge run 20261127-001): the same folding and tokens, plus the full-text
/// input and vector of <see cref="FullTextForms"/> (SRCH-04). Search data of another version is not used and is rebuilt.</para>
/// <para><b>Folding</b> (the option "ignore case and diacritics"), per Unicode code point of the text, in order:</para>
/// <list type="number">
/// <item>Canonical decomposition (Unicode NFD) of the code point. Precomposed Hangul syllables are kept whole.</item>
/// <item>Every non-spacing mark (category Mn) of these blocks is removed: Combining Diacritical Marks (U+0300–U+036F),
/// Cyrillic combining marks (U+0483–U+0487), Hebrew points and cantillation marks (U+0591–U+05C7), Combining Diacritical
/// Marks Extended and Supplement (U+1AB0–U+1AFF, U+1DC0–U+1DFF), Combining Marks for Symbols (U+20D0–U+20FF) and Combining
/// Half Marks (U+FE20–U+FE2F). So accented and unaccented Latin and Greek letters match, pointed and unpointed Hebrew match,
/// <c>ё</c> matches <c>е</c>, <c>й</c> matches <c>и</c> and <c>ї</c> matches <c>і</c>. Marks of other scripts (for example
/// Devanagari or Thai vowel signs) are kept: no normalization is defined for them.</item>
/// <item>Each remaining code point is lowercased by the invariant culture, and Greek final sigma <c>ς</c> becomes <c>σ</c>.</item>
/// </list>
/// <para>Nothing else changes: no compatibility normalization (NFKC), punctuation, spacing or apostrophes are kept as they
/// are. A text and a query are folded the same way, so a precomposed and a decomposed letter fold alike.</para>
/// <para><b>Tokens</b> (phrase search):</para>
/// <list type="bullet">
/// <item>A token is a maximal run of letters (L*), marks (M*) and numbers (N*). Everything else (spaces, punctuation,
/// symbols) separates tokens and is ignored by a phrase.</item>
/// <item>An apostrophe (U+0027, U+2019, U+02BC), a Hebrew geresh or gershayim (U+05F3, U+05F4), a zero-width non-joiner or
/// joiner (U+200C, U+200D) belongs to the token when it stands between a token character and a letter or mark, so
/// <c>м'ята</c>, <c>don't</c> and <c>צה״ל</c> are one token each. A hyphen or a Hebrew maqaf separates tokens.</item>
/// <item>Fallback for scripts written without spaces between words (Han, Hiragana, Katakana, Thai, Lao, Khmer, Myanmar):
/// each character of those scripts, with the marks that follow it, is its own token. No dictionary segmentation is used.</item>
/// <item>A token keeps its text exactly; its folded form is the folding above.</item>
/// </list>
/// </remarks>
public static class LexicalForms
{
    public const string Method = "rt-lexical";

    public const int MethodVersion = 2;

    /// <summary>Separates tokens in a token line; tokens never contain it.</summary>
    public const char TokenSeparator = ' ';

    /// <summary>The folded form of a text with, for each UTF-16 unit of it, the UTF-16 range of the original it came from.</summary>
    public static FoldedText Fold(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var folded = new StringBuilder(text.Length);
        var starts = new List<int>(text.Length);
        var ends = new List<int>(text.Length);
        Span<char> buffer = stackalloc char[2];
        var index = 0;
        while (index < text.Length)
        {
            var status = Rune.DecodeFromUtf16(text.AsSpan(index), out var rune, out var consumed);
            if (status != System.Buffers.OperationStatus.Done)
            {
                // A lone surrogate is kept as it is: it cannot be decomposed or lowercased.
                rune = Rune.ReplacementChar;
                folded.Append(text[index]);
                starts.Add(index);
                ends.Add(index + 1);
                index += 1;
                continue;
            }

            foreach (var part in Decompose(rune))
            {
                if (IsFoldedMark(part))
                {
                    continue;
                }

                var lower = Rune.ToLowerInvariant(part);
                if (lower.Value == 0x03C2)
                {
                    lower = new Rune(0x03C3);
                }

                var written = lower.EncodeToUtf16(buffer);
                for (var i = 0; i < written; i++)
                {
                    folded.Append(buffer[i]);
                    starts.Add(index);
                    ends.Add(index + consumed);
                }
            }

            index += consumed;
        }

        return new FoldedText(folded.ToString(), [.. starts], [.. ends]);
    }

    /// <summary>The folded form only.</summary>
    public static string FoldValue(string text) => Fold(text).Value;

    /// <summary>The tokens of a text in order, each with its UTF-16 position in the text.</summary>
    public static IReadOnlyList<LexicalToken> Tokenize(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var runes = new List<(Rune Rune, int Start, int Length)>(text.Length);
        var index = 0;
        while (index < text.Length)
        {
            if (Rune.DecodeFromUtf16(text.AsSpan(index), out var rune, out var consumed) != System.Buffers.OperationStatus.Done)
            {
                rune = Rune.ReplacementChar;
                consumed = 1;
            }

            runes.Add((rune, index, consumed));
            index += consumed;
        }

        var tokens = new List<LexicalToken>();
        var start = -1;
        var unspacedToken = false;
        for (var i = 0; i < runes.Count; i++)
        {
            var (rune, position, _) = runes[i];
            var kind = Classify(rune);
            var next = i + 1 < runes.Count ? Classify(runes[i + 1].Rune) : CharKind.Other;

            if (kind == CharKind.Joiner && start >= 0 && next is CharKind.Letter or CharKind.Mark or CharKind.Unspaced)
            {
                continue;
            }

            if (kind is CharKind.Letter or CharKind.Number or CharKind.Unspaced
                || (kind == CharKind.Mark && start >= 0))
            {
                // An unspaced-script character starts its own token; a letter after one starts a new token too.
                var startsNew = start < 0 || kind == CharKind.Unspaced || (unspacedToken && kind != CharKind.Mark);
                if (startsNew)
                {
                    if (start >= 0)
                    {
                        tokens.Add(Token(text, start, position));
                    }

                    start = position;
                    unspacedToken = kind == CharKind.Unspaced;
                }

                continue;
            }

            if (kind == CharKind.Mark)
            {
                // A mark with nothing before it (for example after a space) starts a token of its own.
                start = position;
                unspacedToken = false;
                continue;
            }

            if (start >= 0)
            {
                tokens.Add(Token(text, start, position));
                start = -1;
                unspacedToken = false;
            }
        }

        if (start >= 0)
        {
            tokens.Add(Token(text, start, text.Length));
        }

        return tokens;
    }

    /// <summary>
    /// A token line: the tokens joined by <see cref="TokenSeparator"/>, with one separator before the first and after the
    /// last, so that a phrase is a substring of it exactly when its tokens are adjacent tokens of the text.
    /// </summary>
    public static string TokenLine(IEnumerable<string> tokens)
    {
        var line = new StringBuilder();
        line.Append(TokenSeparator);
        foreach (var token in tokens)
        {
            if (token.Length == 0)
            {
                continue;
            }

            line.Append(token).Append(TokenSeparator);
        }

        return line.ToString();
    }

    private static LexicalToken Token(string text, int start, int end) => new(start, end - start, text[start..end]);

    private static IEnumerable<Rune> Decompose(Rune rune)
    {
        // Precomposed Hangul syllables decompose to conjoining jamo; they are kept whole (see the remarks).
        if (rune.Value is >= 0xAC00 and <= 0xD7A3 || rune.IsAscii)
        {
            return [rune];
        }

        var decomposed = rune.ToString().Normalize(NormalizationForm.FormD);
        return decomposed.EnumerateRunes().ToList();
    }

    private static bool IsFoldedMark(Rune rune)
    {
        if (Rune.GetUnicodeCategory(rune) != UnicodeCategory.NonSpacingMark)
        {
            return false;
        }

        var value = rune.Value;
        return value is >= 0x0300 and <= 0x036F
            or >= 0x0483 and <= 0x0487
            or >= 0x0591 and <= 0x05C7
            or >= 0x1AB0 and <= 0x1AFF
            or >= 0x1DC0 and <= 0x1DFF
            or >= 0x20D0 and <= 0x20FF
            or >= 0xFE20 and <= 0xFE2F;
    }

    private enum CharKind
    {
        Other,
        Letter,
        Mark,
        Number,
        Joiner,
        Unspaced,
    }

    private static CharKind Classify(Rune rune)
    {
        var value = rune.Value;
        if (value is 0x0027 or 0x2019 or 0x02BC or 0x05F3 or 0x05F4 or 0x200C or 0x200D)
        {
            return CharKind.Joiner;
        }

        var category = Rune.GetUnicodeCategory(rune);
        if (IsUnspacedScript(value) && category is >= UnicodeCategory.UppercaseLetter and <= UnicodeCategory.OtherLetter)
        {
            return CharKind.Unspaced;
        }

        return category switch
        {
            >= UnicodeCategory.UppercaseLetter and <= UnicodeCategory.OtherLetter => CharKind.Letter,
            UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark or UnicodeCategory.EnclosingMark => CharKind.Mark,
            UnicodeCategory.DecimalDigitNumber or UnicodeCategory.LetterNumber or UnicodeCategory.OtherNumber => CharKind.Number,
            _ => CharKind.Other,
        };
    }

    // Scripts written without spaces between words, tokenized per character (the fallback in the remarks).
    private static bool IsUnspacedScript(int value) => value is
        >= 0x3400 and <= 0x4DBF or >= 0x4E00 and <= 0x9FFF or >= 0xF900 and <= 0xFAFF or >= 0x20000 and <= 0x323AF // Han
        or >= 0x3040 and <= 0x309F or >= 0x30A0 and <= 0x30FF or >= 0x31F0 and <= 0x31FF // Hiragana, Katakana
        or >= 0x0E00 and <= 0x0E7F or >= 0x0E80 and <= 0x0EFF // Thai, Lao
        or >= 0x1780 and <= 0x17FF or >= 0x1000 and <= 0x109F; // Khmer, Myanmar
}

/// <summary>A token: its UTF-16 position and length in the text, and its text exactly as there.</summary>
public sealed record LexicalToken(int Start, int Length, string Value)
{
    public int End => Start + Length;
}

/// <summary>
/// A folded text. <see cref="SourceStart"/> and <see cref="SourceEnd"/> give, for each UTF-16 unit of <see cref="Value"/>,
/// the UTF-16 range of the original code point it came from, so a match in the folded form maps back to the original.
/// </summary>
public sealed class FoldedText(string value, int[] sourceStart, int[] sourceEnd)
{
    public string Value { get; } = value;

    public IReadOnlyList<int> SourceStart { get; } = sourceStart;

    public IReadOnlyList<int> SourceEnd { get; } = sourceEnd;
}
