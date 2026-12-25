using System.Runtime.CompilerServices;

namespace ReligiousTexts.Domain.Common;

/// <summary>
/// Checks shared by the domain types. A failed check throws <see cref="DomainInvariantException"/>; a null argument
/// throws <see cref="ArgumentNullException"/>. Checked values are returned unchanged, except timestamps (converted to UTC).
/// </summary>
internal static class Guard
{
    /// <summary>
    /// A stable key identifies a record in URLs and citations (DOMAIN_MODEL §6.11). It must not be empty and must not
    /// contain whitespace or control characters. No other format is imposed; keys compare ordinally.
    /// </summary>
    public static string Key(
        string value, string description, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        ArgumentNullException.ThrowIfNull(value, parameterName);

        if (value.Length == 0 || value.Any(c => char.IsWhiteSpace(c) || char.IsControl(c)))
        {
            throw new DomainInvariantException(
                $"{description} must not be empty and must not contain whitespace or control characters.");
        }

        return value;
    }

    /// <summary>Required text, such as a title: not empty and not whitespace only.</summary>
    public static string NotBlank(
        string value, string description, [CallerArgumentExpression(nameof(value))] string? parameterName = null)
    {
        ArgumentNullException.ThrowIfNull(value, parameterName);

        return string.IsNullOrWhiteSpace(value)
            ? throw new DomainInvariantException($"{description} must not be empty or whitespace only.")
            : value;
    }

    /// <summary>Optional text, such as a label: either absent (null) or not empty and not whitespace only.</summary>
    public static string? NullOrNotBlank(string? value, string description) =>
        value is not null && string.IsNullOrWhiteSpace(value)
            ? throw new DomainInvariantException($"{description} must be absent (null) or not empty and not whitespace only.")
            : value;

    /// <summary>
    /// The value must be a declared member of its enum. Domain enums start at 1, so an unset (default) value is
    /// rejected as well.
    /// </summary>
    public static TEnum Defined<TEnum>(TEnum value, string description)
        where TEnum : struct, Enum =>
        Enum.IsDefined(value)
            ? value
            : throw new DomainInvariantException($"{description} '{value}' is not a defined {typeof(TEnum).Name} value.");

    public static int Positive(int value, string description) =>
        value > 0 ? value : throw new DomainInvariantException($"{description} must be 1 or greater; it is {value}.");

    /// <summary>
    /// A required point in time. It is returned in UTC, as stored in <c>timestamptz</c> columns
    /// (PERSISTENCE_DESIGN §5); the instant is unchanged.
    /// </summary>
    public static DateTimeOffset Timestamp(DateTimeOffset value, string description) =>
        value == default
            ? throw new DomainInvariantException($"{description} is required.")
            : value.ToUniversalTime();

    public static long NotNegative(long value, string description) =>
        value >= 0 ? value : throw new DomainInvariantException($"{description} must not be negative; it is {value}.");

    /// <summary>A SHA-256 digest as 64 lower-case hexadecimal characters, the form stored and compared everywhere.</summary>
    public static string Sha256(string value, string description)
    {
        ArgumentNullException.ThrowIfNull(value);

        return value.Length == 64 && value.All(c => char.IsAsciiDigit(c) || c is >= 'a' and <= 'f')
            ? value
            : throw new DomainInvariantException($"{description} must be a SHA-256 digest of 64 lower-case hexadecimal characters.");
    }

    /// <summary>An absolute http or https URL, kept exactly as given.</summary>
    public static string HttpUrl(string value, string description)
    {
        ArgumentNullException.ThrowIfNull(value);

        return Uri.TryCreate(value, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? value
            : throw new DomainInvariantException($"{description} must be an absolute http or https URL.");
    }
}
