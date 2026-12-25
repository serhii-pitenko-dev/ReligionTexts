using System.Security.Cryptography;
using System.Text;

namespace ReligiousTexts.Web.Demonstration;

public enum DemoSampleOutcome
{
    Ok,
    Unreachable,
    Failed,

    /// <summary>The file is not byte-identical to the reviewed record, so it is not shown.</summary>
    IntegrityMismatch,

    /// <summary>The file holds markup the demonstration cannot show faithfully, so it is not shown.</summary>
    UnsupportedMarkup,
}

public sealed record DemoSampleResult(
    DemoSampleOutcome Outcome,
    ParsedTranscription? Transcription = null,
    string? RawXml = null,
    string? Sha256 = null,
    int? StatusCode = null);

/// <summary>
/// The isolated sample provider of the fragmentary-transcription demonstration (INT-03; M09 removes or disables it,
/// ROADMAP). It reads one static file shipped with the Web app, a byte-identical copy of the DDbDP record P.Cair. Zen. 3
/// 59450, and shows it only if its SHA-256 is the reviewed one. It never calls the API, and nothing in the catalogue,
/// the database or the reader uses it. Provenance and rights: docs/demo-samples/fragmentary-greek/MANIFEST.md.
/// </summary>
public sealed class FragmentaryDemoSampleProvider(HttpClient http)
{
    public const string AssetPath = "demo/fragmentary-greek/p.cair.zen.3.59450.xml";
    public const string ExpectedSha256 = "bfd90a90ded062950e43f5b247d68cdd1124af339c5f4eb87bb94d46d3696270";

    // Provenance recorded in the manifest (§1); the page shows it beside what the file itself says.
    public const string RecordPageUrl = "https://papyri.info/editions/p.cair.zen/3/59450";
    public const string PinnedFileUrl = "https://raw.githubusercontent.com/papyri/idp.data/d9387868bbe30de24f4674805b28ae1070029e1b/DDbDP/1/1089.xml";
    public const string HgvRecordUrl = "https://raw.githubusercontent.com/papyri/idp.data/d9387868bbe30de24f4674805b28ae1070029e1b/HGV_meta_EpiDoc/HGV2/1089.xml";
    public const string HgvDescription = "Fragment of letter from Iason to Zenon";
    public const string LicenceUrl = "https://creativecommons.org/licenses/by/3.0/";
    public static readonly DateOnly RetrievedOn = new(2026, 10, 29);

    public async Task<DemoSampleResult> LoadAsync(CancellationToken cancellationToken)
    {
        byte[] bytes;
        try
        {
            using var response = await http.GetAsync(AssetPath, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                return new DemoSampleResult(DemoSampleOutcome.Failed, StatusCode: (int)response.StatusCode);
            }

            bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        }
        catch (HttpRequestException)
        {
            return new DemoSampleResult(DemoSampleOutcome.Unreachable);
        }

        // A missing file falls back to index.html, and any edit changes the bytes: both fail here.
        var sha256 = Convert.ToHexStringLower(SHA256.HashData(bytes));
        if (sha256 != ExpectedSha256)
        {
            return new DemoSampleResult(DemoSampleOutcome.IntegrityMismatch, Sha256: sha256);
        }

        var raw = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(bytes);
        var transcription = FragmentaryTranscription.Parse(raw);
        return transcription.Unsupported.Count > 0 || transcription.Record is null || transcription.Lines.Count == 0
            ? new DemoSampleResult(DemoSampleOutcome.UnsupportedMarkup, transcription, raw, sha256)
            : new DemoSampleResult(DemoSampleOutcome.Ok, transcription, raw, sha256);
    }
}
