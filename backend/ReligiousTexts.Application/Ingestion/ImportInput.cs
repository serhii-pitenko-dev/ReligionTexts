using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Sources.Curation;
using ReligiousTexts.Domain.Corpus;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Ingestion;

/// <summary>
/// The input of an import (M08): the curated profile, the adapter and its version, and the dataset version with its file.
/// Its canonical JSON is stored on every import run and job; it decides whether a repeat is <c>Unchanged</c>, and its
/// SHA-256 is the job's idempotency key. A changed profile, adapter version, dataset version or file is a different input,
/// never the same one with a known file hash.
/// </summary>
internal static class ImportInput
{
    /// <summary>
    /// The configuration JSON. The fields and their order are those of the M04 import (run 20261026-001), so the
    /// configuration of the published John revision compares equal and a repeat stays <c>Unchanged</c>. Only fields that
    /// decide the content are included; the scope authorization and the expected coverage are checks, not input.
    /// </summary>
    /// <remarks>
    /// The adapter version is the one the profile pins, and the digest method is that version's (M08). For the John
    /// profile they are <c>1</c> and <c>rt-content-v1</c>, as in M04. A profile's publication kind and verse numbering
    /// (M08, the Dhammapada) are added at the end only when the profile gives them, so every earlier configuration is
    /// unchanged. A transcription profile (M08, CNTR) adds its witness, its passage and the attestation rule, which decide
    /// what is imported and recorded.
    /// </remarks>
    public static string Configuration(CuratedImportProfile profile, IUsfxSourceAdapter adapter, DatasetVersion version, SourceFile file)
    {
        EnsureAdapter(profile, adapter);
        if (profile.Transcription is { } transcription)
        {
            return JsonSerializer.Serialize(new
            {
                profile = profile.Key,
                adapter = adapter.AdapterId,
                adapterVersion = profile.AdapterVersion,
                contentDigestMethod = adapter.ContentDigestMethod(profile.AdapterVersion!),
                bookCode = profile.BookCode,
                work = profile.WorkKey,
                publication = profile.PublicationKey,
                textVersion = profile.TextVersionKey,
                language = profile.Language,
                segmentKeyPrefix = profile.SegmentKeyPrefix,
                datasetVersion = version.Id,
                sourceFileSha256 = file.Sha256,
                publicationKind = (profile.PublicationKind ?? PublicationKind.TranslationEdition).ToString(),
                witness = new
                {
                    key = transcription.Witness.Key,
                    siglum = transcription.Witness.Siglum,
                    siglumSystem = transcription.Witness.SiglumSystem,
                    designation = transcription.Witness.Designation,
                    identityBasis = transcription.Witness.IdentityBasis,
                },
                passage = transcription.Passage,
                attestationRule = Transcriptions.AttestationRule,
                attestationRuleVersion = Transcriptions.AttestationRuleVersion,
            });
        }

        if (profile.PublicationKind is not null || profile.VerseNumbering is not null)
        {
            return JsonSerializer.Serialize(new
            {
                profile = profile.Key,
                adapter = adapter.AdapterId,
                adapterVersion = profile.AdapterVersion,
                contentDigestMethod = adapter.ContentDigestMethod(profile.AdapterVersion!),
                bookCode = profile.BookCode,
                sourceBookTitle = profile.SourceBookTitle,
                work = profile.WorkKey,
                publication = profile.PublicationKey,
                textVersion = profile.TextVersionKey,
                language = profile.Language,
                segmentKeyPrefix = profile.SegmentKeyPrefix,
                datasetVersion = version.Id,
                sourceFileSha256 = file.Sha256,
                publicationKind = (profile.PublicationKind ?? PublicationKind.TranslationEdition).ToString(),
                verseNumbering = (profile.VerseNumbering ?? VerseNumbering.PerChapter).ToString(),
            });
        }

        return JsonSerializer.Serialize(new
        {
            profile = profile.Key,
            adapter = adapter.AdapterId,
            adapterVersion = profile.AdapterVersion,
            contentDigestMethod = adapter.ContentDigestMethod(profile.AdapterVersion!),
            bookCode = profile.BookCode,
            sourceBookTitle = profile.SourceBookTitle,
            work = profile.WorkKey,
            publication = profile.PublicationKey,
            textVersion = profile.TextVersionKey,
            language = profile.Language,
            segmentKeyPrefix = profile.SegmentKeyPrefix,
            datasetVersion = version.Id,
            sourceFileSha256 = file.Sha256,
        });
    }

    /// <summary>
    /// Refuses a profile that is not complete (adapter version or source book title not yet established from the acquired
    /// package) or whose adapter or adapter version this build does not have. Nothing of the source is read.
    /// </summary>
    public static void EnsureAdapter(CuratedImportProfile profile, IUsfxSourceAdapter adapter)
    {
        if (Unestablished(profile) is { Count: > 0 } missing)
        {
            throw new DomainRuleException(
                $"Import profile '{profile.Key}' is not complete: not yet established: {string.Join("; ", missing)}. Nothing was read or imported.");
        }

        if (profile.AdapterId != adapter.AdapterId || !adapter.Versions.Contains(profile.AdapterVersion, StringComparer.Ordinal))
        {
            throw new DomainRuleException(
                $"Profile '{profile.Key}' needs adapter '{profile.AdapterId}' version {profile.AdapterVersion}, which is not available " +
                $"(this build has '{adapter.AdapterId}' version(s) {string.Join(", ", adapter.Versions)}).");
        }
    }

    /// <summary>The fields of a profile that are not established yet (they are read from the acquired package).</summary>
    public static IReadOnlyList<string> Unestablished(CuratedImportProfile profile)
    {
        var missing = new List<string>();
        if (profile.AdapterVersion is null)
        {
            missing.Add("the adapter version (from a structure profile of the acquired package)");
        }

        // A witness transcription (M08, CNTR MES) has no book title; its profile checks the passage instead.
        if (profile.SourceBookTitle is null && profile.Transcription is null)
        {
            missing.Add("the source book title (the package's running header of the book)");
        }

        return missing;
    }

    /// <summary>The SHA-256 of the configuration in its canonical (compact, serializer-ordered) form.</summary>
    public static string IdempotencyKey(string configuration) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(JsonNode.Parse(configuration)!.ToJsonString())));

    public static bool SameConfiguration(string a, string b) => JsonNode.DeepEquals(JsonNode.Parse(a), JsonNode.Parse(b));

    /// <summary>Refuses a profile whose import the owner has not authorized; nothing of the source is read.</summary>
    public static void EnsureScopeAuthorized(CuratedImportProfile profile)
    {
        if (profile.Scope.Status != ImportScopeStatus.Authorized)
        {
            throw new DomainRuleException(
                $"Import profile '{profile.Key}' is prepared but not authorized: {profile.Scope.Reference} Nothing was read or imported.");
        }
    }

    /// <summary>The newest recorded version of the dataset (by recording time), which new jobs import.</summary>
    public static DatasetVersion NewestVersion(Dataset dataset) =>
        dataset.Versions.OrderByDescending(v => v.RecordedAt).ThenByDescending(v => v.Id).FirstOrDefault()
        ?? throw new DomainRuleException($"Dataset '{dataset.Key}' has no acquired version. Run 'acquire {dataset.Key}' first.");
}
