using Microsoft.EntityFrameworkCore;
using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Common.Persistence;
using ReligiousTexts.Application.Contracts.Sources;
using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Application.Sources.Citations;

/// <summary>
/// A citation as the owners' curated files will write it (M07-E onward): the cited reference's key, the locator exactly as
/// given, and an optional short quotation exactly as given.
/// </summary>
public sealed record CuratedCitation(string Reference, string Locator, string? Quotation = null);

/// <summary>
/// The shared steps for records that own citations (M07-E dating hypotheses, M07-F editorial texts and later owners).
/// No owner exists in M07-D, so only its isolated checks call these methods; each owner's command and query will.
/// </summary>
public static class CitationValues
{
    /// <summary>
    /// Builds <see cref="Citation"/> values from curated citations. Every cited key must name a recorded reference: when
    /// any does not, nothing is built and a <see cref="DomainRuleException"/> lists the missing keys, so the owner's
    /// command can refuse before it writes anything. A reference is never created here.
    /// </summary>
    /// <exception cref="DomainInvariantException">A citation is null, or its key, locator or quotation breaks a rule.</exception>
    /// <exception cref="DomainRuleException">A cited reference is not recorded.</exception>
    public static async Task<IReadOnlyList<Citation>> ResolveAsync(
        IAppDbContext db, IReadOnlyList<CuratedCitation> citations, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(citations);
        if (citations.Any(c => c is null || string.IsNullOrWhiteSpace(c.Reference)))
        {
            throw new DomainInvariantException("Every citation names a bibliographic reference by its key. Nothing was changed.");
        }

        var keys = citations.Select(c => c.Reference).Distinct(StringComparer.Ordinal).ToList();
        var references = await db.BibliographicReferences.AsNoTracking().Where(r => keys.Contains(r.Key))
            .ToDictionaryAsync(r => r.Key, StringComparer.Ordinal, cancellationToken);
        var missing = keys.Where(k => !references.ContainsKey(k)).ToList();
        if (missing.Count > 0)
        {
            throw new DomainRuleException(
                $"The citations name bibliographic reference(s) {string.Join(", ", missing.Select(k => $"'{k}'"))} that are not recorded " +
                "(record them with 'bibliography record' first; a citation never creates a reference). Nothing was changed.");
        }

        return citations.Select(c => Citation.Create(references[c.Reference], c.Locator, c.Quotation)).ToList();
    }

    /// <summary>The read contract of citations: each with its reference's identifying values, in the given order.</summary>
    public static async Task<IReadOnlyList<CitationDto>> ToDtosAsync(
        IAppDbContext db, IReadOnlyList<Citation> citations, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentNullException.ThrowIfNull(citations);

        var ids = citations.Select(c => c.BibliographicReferenceId).Distinct().ToList();
        var references = await db.BibliographicReferences.AsNoTracking().Where(r => ids.Contains(r.Id))
            .ToDictionaryAsync(r => r.Id, cancellationToken);
        return citations.Select(c =>
            {
                var reference = references[c.BibliographicReferenceId];
                return new CitationDto(
                    new BibliographicReferenceRefDto(
                        reference.Key,
                        reference.Authors.OrderBy(a => a.Position).Select(a => a.Name).ToList(),
                        reference.Title,
                        reference.TitleLanguage.Value,
                        reference.Year,
                        VerificationLevels.Code(reference.VerificationLevel)),
                    c.Locator,
                    c.Quotation);
            })
            .ToList();
    }
}
