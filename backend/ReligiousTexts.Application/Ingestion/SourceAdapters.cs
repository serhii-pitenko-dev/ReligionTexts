using ReligiousTexts.Application.Common.Exceptions;
using ReligiousTexts.Application.Sources.Curation;

namespace ReligiousTexts.Application.Ingestion;

/// <summary>
/// The source adapters of this build, by adapter id (M08): <c>ebible-usfx</c> (eBible.org USFX packages), <c>vri-cst</c>
/// (a book of VRI's Chaṭṭha Saṅgāyana Tipiṭaka XML) and <c>gutenberg-text</c> (a Project Gutenberg plain-text eBook). A
/// curated import profile names its adapter; each adapter keeps its own versioned rules.
/// </summary>
internal sealed class SourceAdapters
{
    private readonly IReadOnlyDictionary<string, IUsfxSourceAdapter> _byId;

    public SourceAdapters(IEnumerable<IUsfxSourceAdapter> adapters)
    {
        ArgumentNullException.ThrowIfNull(adapters);
        _byId = adapters.ToDictionary(a => a.AdapterId, StringComparer.Ordinal);
    }

    /// <summary>The adapter with this id, or null when this build has none.</summary>
    public IUsfxSourceAdapter? Find(string adapterId) => _byId.GetValueOrDefault(adapterId);

    /// <summary>A description of the adapters and their versions, for messages.</summary>
    public string Describe() => string.Join("; ", _byId.Values.OrderBy(a => a.AdapterId, StringComparer.Ordinal)
        .Select(a => $"'{a.AdapterId}' version(s) {string.Join(", ", a.Versions)}"));

    /// <summary>The adapter the profile names. Nothing of the source is read.</summary>
    /// <exception cref="DomainRuleException">This build has no adapter with the profile's adapter id.</exception>
    public IUsfxSourceAdapter For(CuratedImportProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return Find(profile.AdapterId) ?? throw new DomainRuleException(
            $"Profile '{profile.Key}' needs adapter '{profile.AdapterId}' version {profile.AdapterVersion}, which is not available " +
            $"(this build has {Describe()}).");
    }
}
