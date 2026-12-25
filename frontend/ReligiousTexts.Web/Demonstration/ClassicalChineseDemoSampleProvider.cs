using System.Security.Cryptography;
using System.Text;

namespace ReligiousTexts.Web.Demonstration;

public sealed record ClassicalChineseSampleResult(
    DemoSampleOutcome Outcome,
    ParsedClassicalChineseSpecimen? Specimen = null,
    string? Sha256 = null,
    int? StatusCode = null);

/// <summary>
/// The isolated sample provider of the Classical Chinese script demonstration (INT-03; M09 removes or disables it,
/// ROADMAP). It reads one static file shipped with the Web app, a byte-identical copy of revision 2125439 of a Chinese
/// Wikisource page, and extracts the heading and the text only if its SHA-256 is the reviewed one. It never calls the
/// API, and nothing in the catalogue, the database or the reader uses it. Provenance and rights:
/// docs/demo-samples/classical-chinese/MANIFEST.md.
/// </summary>
public sealed class ClassicalChineseDemoSampleProvider(HttpClient http)
{
    public const string AssetPath = "demo/classical-chinese/zhwikisource-CADAL01060126-djvu-10-oldid2125439.wikitext";
    public const string ExpectedSha256 = "c9c85ed3298707b95beb7d562d09c6f19d975c047a6fabc2998d7b79e089c435";

    // Provenance recorded in the manifest (§1, §2, §10); the page shows it beside what the record itself says.
    public const string PageTitle = "Page:CADAL01060126 四明叢書·四明人鑑.djvu/10";
    public const string BookTitle = "四明人鑑";
    public const long RevisionId = 2125439;
    public const string ProofreadBy = "Stevenliuyi";
    public const string ValidatedBy = "Ikan";
    public static readonly DateOnly ProofreadOn = new(2021, 6, 8);
    public static readonly DateOnly ValidatedOn = new(2022, 4, 22);
    public static readonly DateOnly RetrievedOn = new(2026, 10, 30);

    private const string EncodedTitle = "Page:CADAL01060126_%E5%9B%9B%E6%98%8E%E5%8F%A2%E6%9B%B8%C2%B7%E5%9B%9B%E6%98%8E%E4%BA%BA%E9%91%91.djvu/10";
    public const string RevisionUrl = "https://zh.wikisource.org/w/index.php?title=" + EncodedTitle + "&oldid=2125439";
    public const string RawUrl = RevisionUrl + "&action=raw";
    public const string HistoryUrl = "https://zh.wikisource.org/w/index.php?title=" + EncodedTitle + "&action=history";
    public const string ScanFile = "File:CADAL01060126 四明叢書·四明人鑑.djvu";
    public const string ScanUrl = "https://commons.wikimedia.org/wiki/File:CADAL01060126_%E5%9B%9B%E6%98%8E%E5%8F%A2%E6%9B%B8%C2%B7%E5%9B%9B%E6%98%8E%E4%BA%BA%E9%91%91.djvu";

    // The licence granted for both revisions under the Wikimedia Terms of Use of 2014–2023 (manifest §2).
    public const string LicenceUrl = "https://creativecommons.org/licenses/by-sa/3.0/";

    // The language tag this project gives the text (manifest §4); the source gives only the book's language, zh-hant.
    public const string LanguageTag = "lzh-Hant";
    public const string SourceLanguage = "zh-hant";

    public async Task<ClassicalChineseSampleResult> LoadAsync(CancellationToken cancellationToken)
    {
        byte[] bytes;
        try
        {
            using var response = await http.GetAsync(AssetPath, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return new ClassicalChineseSampleResult(DemoSampleOutcome.Failed, StatusCode: (int)response.StatusCode);
            }

            bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }
        catch (HttpRequestException)
        {
            return new ClassicalChineseSampleResult(DemoSampleOutcome.Unreachable);
        }

        // Integrity before extraction: a missing file falls back to index.html, and any edit changes the bytes.
        var sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes));
        if (sha256 != ExpectedSha256)
        {
            return new ClassicalChineseSampleResult(DemoSampleOutcome.IntegrityMismatch, Sha256: sha256);
        }

        var raw = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(bytes);
        var specimen = ClassicalChineseSpecimen.Parse(raw);
        return specimen.Page is null
            ? new ClassicalChineseSampleResult(DemoSampleOutcome.UnsupportedMarkup, specimen, sha256)
            : new ClassicalChineseSampleResult(DemoSampleOutcome.Ok, specimen, sha256);
    }
}
