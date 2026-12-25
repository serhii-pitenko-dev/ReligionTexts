using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Sources;

namespace ReligiousTexts.Domain.Library;

/// <summary>The review state of an editorial text (LIB-19 acceptance 1).</summary>
public enum EditorialTextState
{
    /// <summary>Not reviewed. Never served or shown as approved content (I-17).</summary>
    Draft = 1,

    /// <summary>Reviewed and approved for display, with the reviewer, the date and the approval recorded.</summary>
    Reviewed = 2,
}

/// <summary>
/// The evidence that an editorial text was reviewed and approved: who reviewed it, when, and the reference of the
/// approval decision. All three are required, so that no text becomes reviewed without them.
/// </summary>
public sealed record EditorialReview
{
    private EditorialReview(string reviewer, DateOnly reviewedOn, string approvalReference)
    {
        Reviewer = reviewer;
        ReviewedOn = reviewedOn;
        ApprovalReference = approvalReference;
    }

    /// <summary>Who reviewed and approved the wording, exactly as recorded.</summary>
    public string Reviewer { get; }

    /// <summary>The date of the review.</summary>
    public DateOnly ReviewedOn { get; }

    /// <summary>The reference of the decision that approved this wording, exactly as recorded.</summary>
    public string ApprovalReference { get; }

    /// <exception cref="DomainInvariantException">A value is missing or breaks the verbatim rule.</exception>
    public static EditorialReview Create(string reviewer, DateOnly reviewedOn, string approvalReference) =>
        reviewedOn == default
            ? throw new DomainInvariantException("The review date of an editorial text is required.")
            : new EditorialReview(
                EditorialText.Verbatim(reviewer, "The reviewer of an editorial text"),
                reviewedOn,
                EditorialText.Verbatim(approvalReference, "The approval reference of an editorial text"));
}

/// <summary>
/// An editorial text about a tradition: one revision of its description in one language (DOMAIN_MODEL §5.3
/// <c>EditorialText</c>; D-051; LIB-19; I-17). It is project-authored text, never a primary religious text, and always
/// carries the editorial marker.
/// </summary>
/// <remarks>
/// <para>
/// <b>Subject.</b> In M07-F the only subject is a <see cref="Tradition"/>. Collections and works are the model's other
/// subjects; they get their own subject columns when a feature needs them, not before.
/// </para>
/// <para>
/// <b>Identity and revisions.</b> <see cref="Key"/> identifies one revision. A tradition has at most one text per
/// language and revision number. A recorded text is never rewritten: a new wording is a new record with a higher
/// <see cref="Revision"/>, and the earlier revision stays as it was.
/// </para>
/// <para>
/// <b>Review.</b> A text is recorded as a <see cref="EditorialTextState.Draft"/> or, with complete review evidence, as
/// <see cref="EditorialTextState.Reviewed"/>. The only change of a recorded text is <see cref="MarkReviewed"/>: a draft
/// becomes reviewed when the evidence is supplied, its wording unchanged. A reviewed text never returns to draft and is
/// never changed. The approval reference must differ from <see cref="CurationReference"/>: the authorization to record
/// a text is not an approval of its wording.
/// </para>
/// <para>
/// <b>Sources.</b> <see cref="Citations"/> (ordered, possibly empty) cite secondary literature for factual claims;
/// <see cref="Basis"/> states what else the text rests on, for example an approved project decision. Whether every
/// factual claim is covered is the reviewer's judgment; the model cannot check it.
/// </para>
/// </remarks>
public sealed class EditorialText
{
    /// <summary>The longest body, in Unicode scalar values.</summary>
    public const int MaxBodyLength = 4000;

    private readonly List<Citation> _citations = [];

    // EF Core materializes through this constructor; Create sets every property.
    private EditorialText()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key of this revision, unique among editorial texts. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The described tradition.</summary>
    public Guid TraditionId { get; private set; }

    /// <summary>The language of <see cref="Body"/>.</summary>
    public LanguageTag Language { get; private set; } = null!;

    /// <summary>The revision number, from 1, unique per tradition and language.</summary>
    public int Revision { get; private set; }

    /// <summary>
    /// The text exactly as written: no trimming, no Unicode normalization. Paragraphs are separated by line feeds; no
    /// other control character is allowed.
    /// </summary>
    public string Body { get; private set; } = null!;

    /// <summary>What the text rests on besides its citations, for example an approved project decision.</summary>
    public string Basis { get; private set; } = null!;

    /// <summary>Whether the text was drafted with AI assistance (LIB-19 acceptance 1).</summary>
    public bool AiAssisted { get; private set; }

    /// <summary>The editorial marker: always <see cref="LocalizedTextOrigin.Editorial"/> (ROADMAP M07 acceptance 4).</summary>
    public LocalizedTextOrigin Origin { get; private set; }

    /// <summary>Citations for the text's factual claims, in their given order (stored as positions).</summary>
    public IReadOnlyList<Citation> Citations => _citations.AsReadOnly();

    public EditorialTextState State { get; private set; }

    /// <summary>The reviewer, for a reviewed text; null for a draft.</summary>
    public string? Reviewer { get; private set; }

    /// <summary>The review date, for a reviewed text; null for a draft.</summary>
    public DateOnly? ReviewedOn { get; private set; }

    /// <summary>The approval decision's reference, for a reviewed text; null for a draft.</summary>
    public string? ApprovalReference { get; private set; }

    /// <summary>When this database recorded the review (UTC); null for a draft.</summary>
    public DateTimeOffset? ReviewRecordedAt { get; private set; }

    /// <summary>
    /// The decision that authorized recording this text, as written in the curated file. It authorizes the record, not
    /// its wording.
    /// </summary>
    public string CurationReference { get; private set; } = null!;

    /// <summary>When this database recorded the text (UTC).</summary>
    public DateTimeOffset RecordedAt { get; private set; }

    /// <summary>The review evidence of a reviewed text, or null for a draft.</summary>
    public EditorialReview? Review =>
        State == EditorialTextState.Reviewed ? EditorialReview.Create(Reviewer!, ReviewedOn!.Value, ApprovalReference!) : null;

    /// <summary>
    /// Records a revision of a tradition's description: a draft when <paramref name="review"/> is null, otherwise a
    /// reviewed text.
    /// </summary>
    /// <exception cref="DomainInvariantException">A value breaks a rule of this type.</exception>
    public static EditorialText Create(
        string key,
        Tradition tradition,
        LanguageTag language,
        int revision,
        string body,
        string basis,
        bool aiAssisted,
        IEnumerable<Citation> citations,
        string curationReference,
        EditorialReview? review,
        DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(tradition);
        ArgumentNullException.ThrowIfNull(language);

        var validKey = Guard.Key(key, "An editorial text key");
        var text = new EditorialText
        {
            Id = Guid.CreateVersion7(),
            Key = validKey,
            TraditionId = tradition.Id,
            Language = language,
            Revision = Guard.Positive(revision, $"The revision of editorial text '{validKey}'"),
            Body = ValidBody(body, validKey),
            Basis = Verbatim(basis, $"The basis of editorial text '{validKey}'"),
            AiAssisted = aiAssisted,
            Origin = LocalizedTextOrigin.Editorial,
            State = EditorialTextState.Draft,
            CurationReference = Verbatim(curationReference, $"The curation reference of editorial text '{validKey}'"),
            RecordedAt = Guard.Timestamp(recordedAt, "The time an editorial text is recorded"),
        };
        text._citations.AddRange(Citation.InOrder(citations, $"The citations of editorial text '{validKey}'"));

        if (review is not null)
        {
            text.MarkReviewed(review, text.RecordedAt);
        }

        return text;
    }

    /// <summary>
    /// Records the review of a draft: its wording, sources and references stay as they are, and only the state and the
    /// review evidence are set.
    /// </summary>
    /// <exception cref="DomainInvariantException">The text is already reviewed, or the evidence breaks a rule.</exception>
    public void MarkReviewed(EditorialReview review, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(review);

        if (State != EditorialTextState.Draft)
        {
            throw new DomainInvariantException($"Editorial text '{Key}' is already reviewed; a reviewed text is never changed.");
        }

        if (string.Equals(review.ApprovalReference, CurationReference, StringComparison.Ordinal))
        {
            throw new DomainInvariantException(
                $"The approval reference of editorial text '{Key}' is its curation reference; the authorization to record a " +
                "text is not an approval of its wording.");
        }

        var at = Guard.Timestamp(recordedAt, "The time a review is recorded");
        if (review.ReviewedOn > DateOnly.FromDateTime(at.UtcDateTime))
        {
            throw new DomainInvariantException($"The review date of editorial text '{Key}' cannot be later than the recording date.");
        }

        State = EditorialTextState.Reviewed;
        Reviewer = review.Reviewer;
        ReviewedOn = review.ReviewedOn;
        ApprovalReference = review.ApprovalReference;
        ReviewRecordedAt = at;
    }

    /// <summary>Same subject, language, revision, wording, basis, AI flag, citations (with positions) and curation reference; ordinal, no normalization.</summary>
    public bool SameContentAs(EditorialText other)
    {
        ArgumentNullException.ThrowIfNull(other);

        var mine = _citations.OrderBy(c => c.Position).ToList();
        var theirs = other._citations.OrderBy(c => c.Position).ToList();
        return TraditionId == other.TraditionId
            && Language.Equals(other.Language) && string.Equals(Language.Value, other.Language.Value, StringComparison.Ordinal)
            && Revision == other.Revision
            && string.Equals(Body, other.Body, StringComparison.Ordinal)
            && string.Equals(Basis, other.Basis, StringComparison.Ordinal)
            && AiAssisted == other.AiAssisted
            && string.Equals(CurationReference, other.CurationReference, StringComparison.Ordinal)
            && mine.Count == theirs.Count && mine.Zip(theirs).All(pair => pair.First.SameAs(pair.Second));
    }

    /// <summary>A value exactly as written: not empty, no surrounding whitespace, no control character.</summary>
    internal static string Verbatim(string value, string description) => BibliographicReference.Verbatim(value, description);

    private static string ValidBody(string body, string key)
    {
        ArgumentNullException.ThrowIfNull(body);

        var description = $"The body of editorial text '{key}'";
        if (body.Length == 0 || char.IsWhiteSpace(body[0]) || char.IsWhiteSpace(body[^1]) || body.Any(c => char.IsControl(c) && c != '\n'))
        {
            throw new DomainInvariantException(
                $"{description} must not be empty, must not start or end with whitespace and must not contain control " +
                "characters other than line feeds.");
        }

        var length = body.EnumerateRunes().Count();
        return length > MaxBodyLength
            ? throw new DomainInvariantException($"{description} has {length} characters; at most {MaxBodyLength} are allowed.")
            : body;
    }
}
