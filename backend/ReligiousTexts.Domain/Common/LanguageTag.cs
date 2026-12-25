using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace ReligiousTexts.Domain.Common;

/// <summary>
/// A BCP 47 language tag, such as <c>en</c>, <c>uk</c>, <c>ru</c>, <c>grc</c>, <c>cop</c>, <c>pli</c>,
/// <c>lzh-Hant</c>, <c>sa-Deva</c> or <c>pgd-Khar</c> (DOMAIN_MODEL §5.1, L10N-12).
/// </summary>
/// <remarks>
/// <para>
/// <b>Validation checks syntax only.</b> A tag is accepted when it is well-formed according to the RFC 5646 grammar
/// (a language with up to three extended language subtags, then optional script, region, variants, extensions and
/// private use; or a private-use tag such as <c>x-example</c>) and is at most <see cref="MaxLength"/> characters long.
/// Subtags are not checked against the IANA Language Subtag Registry: a well-formed tag with an unregistered subtag is
/// accepted, and deprecated subtags are not replaced by their preferred values. The irregular grandfathered tags, such
/// as <c>i-klingon</c>, are not well-formed in this grammar and are rejected. Acceptance does not depend on .NET
/// <c>CultureInfo</c> data or on the UI languages.
/// </para>
/// <para>
/// <see cref="Value"/> holds the tag in the letter case that RFC 5646 §2.1.1 recommends (<c>LZH-hant</c> becomes
/// <c>lzh-Hant</c>). Tags compare case-insensitively and otherwise exactly, so distinct tags stay distinct:
/// <c>uk</c> ≠ <c>ru</c>, <c>el</c> ≠ <c>grc</c>, <c>lzh</c> ≠ <c>lzh-Hant</c>. Language matching and fallback are
/// not part of this type.
/// </para>
/// </remarks>
public sealed partial class LanguageTag : IEquatable<LanguageTag>
{
    /// <summary>
    /// Upper bound that keeps validation bounded. It is well above the 35 characters that RFC 5646 §4.4.1 asks
    /// implementations to support.
    /// </summary>
    public const int MaxLength = 64;

    private LanguageTag(string value) => Value = value;

    public string Value { get; }

    /// <exception cref="DomainInvariantException">The value is not a well-formed language tag.</exception>
    public static LanguageTag Parse(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        return TryParse(value, out var tag)
            ? tag
            : throw new DomainInvariantException(
                $"'{value}' is not a well-formed BCP 47 language tag of at most {MaxLength} characters.");
    }

    public static bool TryParse([NotNullWhen(true)] string? value, [NotNullWhen(true)] out LanguageTag? tag)
    {
        if (value is null || value.Length > MaxLength || !WellFormed().IsMatch(value))
        {
            tag = null;
            return false;
        }

        tag = new LanguageTag(ToRecommendedCase(value));
        return true;
    }

    public bool Equals(LanguageTag? other) =>
        other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => Equals(obj as LanguageTag);

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Value);

    public override string ToString() => Value;

    public static bool operator ==(LanguageTag? left, LanguageTag? right) => Equals(left, right);

    public static bool operator !=(LanguageTag? left, LanguageTag? right) => !Equals(left, right);

    // RFC 5646 §2.1.1: subtags are lower case, except region subtags (upper case, "US") and script subtags
    // (title case, "Hant"). From the first singleton on (extensions and private use), everything stays lower case.
    // Input is ASCII here, because the grammar admits only ASCII letters and digits.
    private static string ToRecommendedCase(string tag)
    {
        var subtags = tag.ToLowerInvariant().Split('-');
        var isPrivateUseTag = subtags[0].Length == 1;

        for (var i = 1; i < subtags.Length && !isPrivateUseTag; i++)
        {
            var subtag = subtags[i];
            if (subtag.Length == 1)
            {
                break;
            }

            if (subtag.Length == 2)
            {
                subtags[i] = subtag.ToUpperInvariant();
            }
            else if (subtag.Length == 4 && char.IsAsciiLetter(subtag[0]))
            {
                subtags[i] = char.ToUpperInvariant(subtag[0]) + subtag[1..];
            }
        }

        return string.Join('-', subtags);
    }

    // The "langtag" and "privateuse" productions of RFC 5646 §2.1, ASCII only. Every subtag is delimited by '-',
    // so little backtracking is possible, and MaxLength bounds the input. \z (not $) rejects a trailing newline.
    [GeneratedRegex("""
        ^(?:
            (?:[A-Za-z]{2,3}(?:-[A-Za-z]{3}){0,3} | [A-Za-z]{4,8})   # language, with up to three extended language subtags
            (?:-[A-Za-z]{4})?                                        # script
            (?:-(?:[A-Za-z]{2} | [0-9]{3}))?                         # region
            (?:-(?:[A-Za-z0-9]{5,8} | [0-9][A-Za-z0-9]{3}))*         # variants
            (?:-[0-9A-WYZa-wyz](?:-[A-Za-z0-9]{2,8})+)*              # extensions: any singleton except x
            (?:-[Xx](?:-[A-Za-z0-9]{1,8})+)?                         # private use
          | [Xx](?:-[A-Za-z0-9]{1,8})+                               # private-use tag
        )\z
        """, RegexOptions.IgnorePatternWhitespace)]
    private static partial Regex WellFormed();
}
