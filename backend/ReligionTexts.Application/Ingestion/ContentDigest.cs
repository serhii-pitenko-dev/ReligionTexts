using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ReligionTexts.Domain.Corpus;

namespace ReligionTexts.Application.Ingestion;

/// <summary>
/// The SHA-256 over a revision's content (PERSISTENCE_DESIGN §10), method <c>rt-content-v1</c>: every division
/// (ordinal, label) and every segment (sequence, division ordinal, key, label, source locator, text) in sequence
/// order, each field length-prefixed so that no text can be confused with a separator. The text is hashed exactly as
/// stored.
/// </summary>
internal static class ContentDigest
{
    public const string Method = "rt-content-v1";

    public static string Compute(IReadOnlyList<Division> divisions, IReadOnlyList<Segment> segments)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        Append(hash, Method);

        foreach (var division in divisions.OrderBy(d => d.Ordinal))
        {
            Append(hash, "D");
            Append(hash, division.Ordinal.ToString(CultureInfo.InvariantCulture));
            Append(hash, division.Label);
        }

        foreach (var segment in segments.OrderBy(s => s.Sequence))
        {
            Append(hash, "S");
            Append(hash, segment.Sequence.ToString(CultureInfo.InvariantCulture));
            Append(hash, segment.Division!.Ordinal.ToString(CultureInfo.InvariantCulture));
            Append(hash, segment.Key);
            Append(hash, segment.Label);
            Append(hash, segment.SourceLocator);
            Append(hash, segment.Text);
        }

        return Convert.ToHexStringLower(hash.GetHashAndReset());
    }

    private static void Append(IncrementalHash hash, string? value)
    {
        var bytes = value is null ? [] : Encoding.UTF8.GetBytes(value);
        hash.AppendData(Encoding.ASCII.GetBytes(value is null ? "-1:" : $"{bytes.Length}:"));
        hash.AppendData(bytes);
    }
}
