using System.Text.RegularExpressions;
using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Sources;

/// <summary>
/// A bibliographic reference: a work of secondary scholarship or a catalogue that the library cites as evidence, such as
/// Anālayo, <i>A Comparative Study of the Majjhima-nikāya</i> (2011), or the Anālayo &amp; Bucknell correspondence table
/// (DOMAIN_MODEL §5.2, PERSISTENCE_DESIGN §7.1). It is cited through <see cref="Citation"/> values.
/// </summary>
/// <remarks>
/// <para>
/// <b>What it is not.</b> It is not a <c>Publication</c> (an edition whose text this library holds as text versions), not
/// a <c>Dataset</c> (distributable data with rights evaluations) and not a source repository. Recording a reference
/// acquires nothing, grants no use of any text and changes no rights: a reference to a catalogue that is also a dataset
/// (the Bingenheimer catalogue) says nothing about that dataset's rights.
/// </para>
/// <para>
/// <b>Values are kept exactly as recorded.</b> Authors' names and the title stay in their original form and script, with
/// no Unicode normalization, transliteration or translation. Every optional value that is not recorded stays absent
/// (null); nothing is inferred. In particular an empty author list means that no author is recorded, not that the work
/// is anonymous.
/// </para>
/// <para>
/// <b>Year.</b> <see cref="Year"/> is the bibliographic year as printed with the publication. It is not a historical
/// dating: it has no astronomical year, precision or circa flag, and it is never used as evidence for when a text was
/// composed, written or translated. Those are <c>DateClaim</c> records (M07-E, DOMAIN_MODEL §6.10).
/// </para>
/// <para>
/// <b>Pages.</b> <see cref="PageStart"/> and <see cref="PageEnd"/> are the publication's own page range inside its
/// container (an article's pages in a journal volume). The page that a statement cites is part of the citation's
/// locator, never stored here.
/// </para>
/// <para>
/// <b>Verification.</b> <see cref="VerificationLevel"/>, <see cref="CheckedOn"/> and <see cref="VerificationBasis"/> say
/// how this record's metadata was checked. A verified reference does not verify any statement that cites it.
/// </para>
/// </remarks>
public sealed partial class BibliographicReference
{
    private readonly List<BibliographicAuthor> _authors = [];
    private readonly List<BibliographicLink> _links = [];

    // EF Core materializes through this constructor; Create sets every property.
    private BibliographicReference()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, unique among references, such as <c>analayo-2011-comparative-study-majjhima-nikaya</c>. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The authors in the recorded order and form; empty when none is recorded.</summary>
    public IReadOnlyList<BibliographicAuthor> Authors => _authors.AsReadOnly();

    /// <summary>The title exactly as published, in its original language and script.</summary>
    public string Title { get; private set; } = null!;

    /// <summary>The language of <see cref="Title"/>.</summary>
    public LanguageTag TitleLanguage { get; private set; } = null!;

    /// <summary>The journal, series or website that contains the publication, as recorded, or null.</summary>
    public string? Container { get; private set; }

    /// <summary>The volume of <see cref="Container"/>, as printed (<c>IV</c>, <c>3</c>), or null.</summary>
    public string? Volume { get; private set; }

    /// <summary>The edition or version statement, as printed (<c>Version 3</c>), or null.</summary>
    public string? Edition { get; private set; }

    /// <summary>The bibliographic year as printed (<c>2011</c>), or null when it is not recorded or the evidence conflicts.</summary>
    public string? Year { get; private set; }

    /// <summary>The first page of the publication inside its container, as printed, or null.</summary>
    public string? PageStart { get; private set; }

    /// <summary>The last page of the publication inside its container, as printed, or null. Requires <see cref="PageStart"/>.</summary>
    public string? PageEnd { get; private set; }

    /// <summary>The DOI without a resolver prefix (<c>10.1234/abc</c>), or null.</summary>
    public string? Doi { get; private set; }

    /// <summary>Online copies or pages in the recorded order, each with an optional label (<c>vol. 1</c>). They are never fetched by the library.</summary>
    public IReadOnlyList<BibliographicLink> Links => _links.AsReadOnly();

    public VerificationLevel VerificationLevel { get; private set; }

    /// <summary>The date of the check that gave <see cref="VerificationLevel"/>. It is not later than the recording date.</summary>
    public DateOnly CheckedOn { get; private set; }

    /// <summary>Where the recorded values come from and how they were checked, such as the research record and what it read.</summary>
    public string VerificationBasis { get; private set; } = null!;

    /// <summary>The decision that authorized this record, as written in the curated file.</summary>
    public string DecisionReference { get; private set; } = null!;

    /// <summary>When this database recorded the reference (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <exception cref="DomainInvariantException">A value breaks a rule of this type.</exception>
    public static BibliographicReference Create(
        string key,
        IEnumerable<string> authors,
        string title,
        LanguageTag titleLanguage,
        string? container,
        string? volume,
        string? edition,
        string? year,
        string? pageStart,
        string? pageEnd,
        string? doi,
        IEnumerable<(string Url, string? Label)> links,
        VerificationLevel verificationLevel,
        DateOnly checkedOn,
        string verificationBasis,
        string decisionReference,
        DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(authors);
        ArgumentNullException.ThrowIfNull(titleLanguage);
        ArgumentNullException.ThrowIfNull(links);

        var validKey = Guard.Key(key, "A bibliographic reference key");
        var reference = new BibliographicReference
        {
            Id = Guid.CreateVersion7(),
            Key = validKey,
            Title = Verbatim(title, $"The title of bibliographic reference '{validKey}'"),
            TitleLanguage = titleLanguage,
            Container = OptionalVerbatim(container, $"The container of bibliographic reference '{validKey}'"),
            Volume = OptionalVerbatim(volume, $"The volume of bibliographic reference '{validKey}'"),
            Edition = OptionalVerbatim(edition, $"The edition of bibliographic reference '{validKey}'"),
            Year = OptionalVerbatim(year, $"The year of bibliographic reference '{validKey}'"),
            PageStart = OptionalVerbatim(pageStart, $"The first page of bibliographic reference '{validKey}'"),
            PageEnd = OptionalVerbatim(pageEnd, $"The last page of bibliographic reference '{validKey}'"),
            Doi = doi is null ? null : DoiValue(doi, validKey),
            VerificationLevel = Guard.Defined(verificationLevel, "The verification level"),
            VerificationBasis = Guard.NotBlank(verificationBasis, $"The verification basis of bibliographic reference '{validKey}'"),
            DecisionReference = Guard.NotBlank(decisionReference, $"The decision reference of bibliographic reference '{validKey}'"),
            RecordedAt = Guard.Timestamp(recordedAt, "The time a bibliographic reference is recorded"),
        };

        if (reference.Year is not null && !reference.Year.Any(char.IsAsciiDigit))
        {
            throw new DomainInvariantException(
                $"The year of bibliographic reference '{validKey}' has no digit; leave the year out when none is recorded.");
        }

        if (reference.PageEnd is not null && reference.PageStart is null)
        {
            throw new DomainInvariantException(
                $"Bibliographic reference '{validKey}' has a last page without a first page.");
        }

        if (checkedOn == default || checkedOn > DateOnly.FromDateTime(reference.RecordedAt.UtcDateTime))
        {
            throw new DomainInvariantException(
                $"The check date of bibliographic reference '{validKey}' is required and cannot be later than the recording date.");
        }

        reference.CheckedOn = checkedOn;

        var position = 0;
        foreach (var author in authors)
        {
            reference._authors.Add(new BibliographicAuthor(
                ++position, Verbatim(author, $"Author {position} of bibliographic reference '{validKey}'")));
        }

        position = 0;
        foreach (var (url, label) in links)
        {
            position++;
            var validUrl = Guard.HttpUrl(url, $"Link {position} of bibliographic reference '{validKey}'");
            if (reference._links.Any(l => string.Equals(l.Url, validUrl, StringComparison.Ordinal)))
            {
                throw new DomainInvariantException($"Bibliographic reference '{validKey}' lists the same link more than once.");
            }

            reference._links.Add(new BibliographicLink(
                position, validUrl, OptionalVerbatim(label, $"The label of link {position} of bibliographic reference '{validKey}'")));
        }

        return reference;
    }

    /// <summary>
    /// A recorded text value: not empty, without leading or trailing whitespace and without control characters (line
    /// breaks included). It is returned unchanged; in particular it is not Unicode-normalized.
    /// </summary>
    internal static string Verbatim(string value, string description)
    {
        ArgumentNullException.ThrowIfNull(value);

        return value.Length == 0 || char.IsWhiteSpace(value[0]) || char.IsWhiteSpace(value[^1]) || value.Any(char.IsControl)
            ? throw new DomainInvariantException(
                $"{description} must not be empty, must not start or end with whitespace and must not contain control characters.")
            : value;
    }

    private static string? OptionalVerbatim(string? value, string description) =>
        value is null ? null : Verbatim(value, description);

    private static string DoiValue(string doi, string key) =>
        DoiSyntax().IsMatch(doi)
            ? doi
            : throw new DomainInvariantException(
                $"The DOI of bibliographic reference '{key}' must have the form 10.<registrant>/<suffix>, without a resolver URL.");

    // A DOI name: the "10." directory prefix, a registrant code of digits (and dot-separated subdivisions), a slash and a
    // non-empty suffix without whitespace (ISO 26324). Resolver URLs (https://doi.org/...) belong in the links.
    [GeneratedRegex(@"^10\.[0-9]{4,9}(?:\.[0-9]+)*/\S+\z")]
    private static partial Regex DoiSyntax();
}

/// <summary>One author of a bibliographic reference: the name exactly as recorded and its position in the author list, from 1.</summary>
public sealed class BibliographicAuthor
{
    internal BibliographicAuthor(int position, string name)
    {
        Position = position;
        Name = name;
    }

    // EF Core materializes through this constructor.
    private BibliographicAuthor()
    {
    }

    public int Position { get; private set; }

    public string Name { get; private set; } = null!;
}

/// <summary>An online copy or page of a bibliographic reference, with its position from 1 and an optional label.</summary>
public sealed class BibliographicLink
{
    internal BibliographicLink(int position, string url, string? label)
    {
        Position = position;
        Url = url;
        Label = label;
    }

    // EF Core materializes through this constructor.
    private BibliographicLink()
    {
    }

    public int Position { get; private set; }

    /// <summary>An absolute http or https URL, exactly as recorded.</summary>
    public string Url { get; private set; } = null!;

    /// <summary>What the link points to, such as <c>vol. 1</c>, or null.</summary>
    public string? Label { get; private set; }
}
