using System.Security.Cryptography;
using System.Text;

namespace ReligiousTexts.Web.Demonstration;

public sealed record CopticSampleResult(
    DemoSampleOutcome Outcome,
    ParsedCopticSpecimen? Specimen = null,
    string? Sha256 = null,
    int? StatusCode = null);

/// <summary>
/// The isolated sample provider of the Coptic script demonstration (INT-03; M09 removes or disables it, ROADMAP). It
/// reads one static file shipped with the Web app, a byte-identical copy of the Coptic SCRIPTORIUM record cpr.4.16, and
/// extracts lines 8–10 only if its SHA-256 is the reviewed one. It never calls the API, and nothing in the catalogue, the
/// database or the reader uses it. Provenance and rights: docs/demo-samples/coptic/MANIFEST.md.
/// </summary>
public sealed class CopticDemoSampleProvider(HttpClient http)
{
    public const string AssetPath = "demo/coptic/cpr.4.16.xml";
    public const string ExpectedSha256 = "67c70fe61f0d619e0eb371b5d4ccf2c8c645534ec4b049dee68aeba73eeee534";

    // Provenance recorded in the manifest (§1, §2); the page shows it beside what the file itself says.
    public const string Corpus = "doc.papyri";
    public const string Document = "cpr.4.16";
    public const string Commit = "6fb51458e7156dd5387c2b2dca207aac1692e4d0";
    public const string ReleaseTag = "v6.3.1";
    public const string RecordPageUrl = "https://github.com/CopticScriptorium/corpora/blob/" + Commit + "/doc-papyri/doc.papyri_TEI/cpr.4.16.xml";
    public const string PinnedFileUrl = "https://raw.githubusercontent.com/CopticScriptorium/corpora/" + Commit + "/doc-papyri/doc.papyri_TEI/cpr.4.16.xml";
    public const string LicenceUrl = "https://creativecommons.org/licenses/by/4.0/";

    // The transcription the record names as its source, and that transcription's own notice, quoted from the DDbDP
    // record (idp.data DDbDP/82/82149.xml at dee8701) and its papyri.info page, not from this file.
    public const string UnderlyingName = "Duke Databank of Documentary Papyri";
    public const string UnderlyingNotice = "© Duke Databank of Documentary Papyri. This work is licensed under a Creative Commons Attribution 3.0 License.";
    public const string UnderlyingLicenceUrl = "https://creativecommons.org/licenses/by/3.0/";
    public static readonly DateOnly RetrievedOn = new(2026, 10, 29);

    public async Task<CopticSampleResult> LoadAsync(CancellationToken cancellationToken)
    {
        byte[] bytes;
        try
        {
            using var response = await http.GetAsync(AssetPath, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return new CopticSampleResult(DemoSampleOutcome.Failed, StatusCode: (int)response.StatusCode);
            }

            bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }
        catch (HttpRequestException)
        {
            return new CopticSampleResult(DemoSampleOutcome.Unreachable);
        }

        // Integrity before extraction: a missing file falls back to index.html, and any edit changes the bytes.
        var sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes));
        if (sha256 != ExpectedSha256)
        {
            return new CopticSampleResult(DemoSampleOutcome.IntegrityMismatch, Sha256: sha256);
        }

        var raw = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(bytes);
        var specimen = CopticSpecimen.Parse(raw);
        return specimen.Unsupported.Count > 0 || specimen.Record is null || specimen.Lines.Count == 0
            ? new CopticSampleResult(DemoSampleOutcome.UnsupportedMarkup, specimen, sha256)
            : new CopticSampleResult(DemoSampleOutcome.Ok, specimen, sha256);
    }
}
