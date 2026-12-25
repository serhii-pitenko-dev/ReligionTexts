using System.Security.Cryptography;
using System.Text;

namespace ReligiousTexts.Web.Demonstration;

public sealed record HebrewSampleResult(
    DemoSampleOutcome Outcome,
    ParsedHebrewSpecimen? Specimen = null,
    string? Sha256 = null,
    int? StatusCode = null);

/// <summary>
/// The isolated sample provider of the pointed Hebrew (right-to-left) demonstration (INT-03; M09 removes or disables it,
/// ROADMAP). It reads one static file shipped with the Web app, a byte-identical copy of txt/p89/m954.txt from Project
/// Ben-Yehuda's public-domain dump, release 2026-03, and extracts the heading and the lines only if its SHA-256 is the
/// reviewed one. It never calls the API, and nothing in the catalogue, the database or the reader uses it. Provenance and
/// rights: docs/demo-samples/hebrew/MANIFEST.md.
/// </summary>
public sealed class HebrewDemoSampleProvider(HttpClient http)
{
    public const string AssetPath = "demo/hebrew/benyehuda-public_domain_dump-2026-03-txt-p89-m954.txt";
    public const string ExpectedSha256 = "92dbfdaf904a4f0d2117b23b1bf01920b4ccfac9d2aa8229678ae22003258a34";

    // Provenance recorded in the manifest (§1, §2); the page shows it beside what the record itself says.
    public const string Release = "2026-03";
    public const string Commit = "5e4277fead7b565f32cc4b352abd3565023a77d8";
    public const string RecordPath = "txt/p89/m954.txt";
    public const string ReleaseUrl = "https://github.com/projectbenyehuda/public_domain_dump/releases/tag/2026-03";
    public const string RawUrl = "https://raw.githubusercontent.com/projectbenyehuda/public_domain_dump/2026-03/txt/p89/m954.txt";
    public const string LicenceUrl = "https://raw.githubusercontent.com/projectbenyehuda/public_domain_dump/2026-03/LICENSE";
    public const string WorkUrl = "https://benyehuda.org/read/954";
    public const string SiteUrl = "https://benyehuda.org";
    public const string AuthorUrl = "https://www.wikidata.org/wiki/Q359705";
    public static readonly DateOnly RetrievedOn = new(2026, 10, 30);

    // The author's name as Project Ben-Yehuda's catalogue row for the poem gives it (Wikidata's Hebrew label is the same
    // string), and Wikidata's labels in the interface languages (Q359705, revision 2557836005). Bibliographic metadata,
    // not interface text.
    public const string AuthorHebrew = "\u05D7\u05D9\u05D9\u05DD \u05E0\u05D7\u05DE\u05DF \u05D1\u05D9\u05D0\u05DC\u05D9\u05E7";
    private static readonly Dictionary<string, string> AuthorLabels = new()
    {
        ["en"] = "Hayim Nahman Bialik",
        ["uk"] = "Хаїм-Нахман Бялик",
        ["ru"] = "Хаим Нахман Бялик",
    };

    // The publisher's public-domain statement and its request for credit, verbatim from the release's LICENSE file
    // (stored unmodified in docs/demo-samples/hebrew/source/). English quotations, not interface text.
    public const string PublisherStatement = "The data files in this repository are in the public domain, so you are free to make any use of them, and do not need to ask for permission.";
    public const string CreditRequest = "If you would like to give credit, please credit \"Project Ben-Yehuda volunteers\", and include a link to the site.";
    public const string CreditName = "Project Ben-Yehuda volunteers";

    // The language tag this project gives the text (manifest §4); the source's HTML version of the poem declares the same.
    public const string LanguageTag = "he";

    public static string AuthorLabel(string uiLanguage) => AuthorLabels.GetValueOrDefault(uiLanguage, AuthorLabels["en"]);

    public async Task<HebrewSampleResult> LoadAsync(CancellationToken cancellationToken)
    {
        byte[] bytes;
        try
        {
            using var response = await http.GetAsync(AssetPath, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return new HebrewSampleResult(DemoSampleOutcome.Failed, StatusCode: (int)response.StatusCode);
            }

            bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }
        catch (HttpRequestException)
        {
            return new HebrewSampleResult(DemoSampleOutcome.Unreachable);
        }

        // Integrity before extraction: a missing file falls back to index.html, and any edit changes the bytes.
        var sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes));
        if (sha256 != ExpectedSha256)
        {
            return new HebrewSampleResult(DemoSampleOutcome.IntegrityMismatch, Sha256: sha256);
        }

        var raw = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(bytes);
        var specimen = HebrewSpecimen.Parse(raw);
        return specimen.Poem is null
            ? new HebrewSampleResult(DemoSampleOutcome.UnsupportedMarkup, specimen, sha256)
            : new HebrewSampleResult(DemoSampleOutcome.Ok, specimen, sha256);
    }
}
