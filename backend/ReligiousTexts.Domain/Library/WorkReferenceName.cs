using ReligiousTexts.Domain.Common;
using ReligiousTexts.Domain.Search;

namespace ReligiousTexts.Domain.Library;

/// <summary>Whether a reference name is a full name of the work or an abbreviation of it.</summary>
public enum ReferenceNameKind
{
    Name = 1,

    Abbreviation = 2,
}

/// <summary>
/// A name or abbreviation that reference search accepts for a work (M10, SRCH-01), such as <c>Иоанна</c> or <c>Ин</c> for
/// the Gospel of John. Each comes from the curated record with the basis it rests on (a source package's book names, or an
/// owner's example); none is invented. The work's titles and its locus prefix are accepted without a record of their own.
/// </summary>
/// <remarks>
/// A name is matched after folding (<see cref="LexicalForms.Fold"/>: case and diacritics ignored), so the folded form is
/// stored with it. A record is never changed or deleted by the curation command.
/// </remarks>
public sealed class WorkReferenceName
{
    public const int MaxValueLength = 100;

    // EF Core materializes through this constructor; Create sets every property.
    private WorkReferenceName()
    {
    }

    public long Id { get; private set; }

    public Guid WorkId { get; private set; }

    /// <summary>The language the name belongs to.</summary>
    public LanguageTag Language { get; private set; } = null!;

    /// <summary>The name exactly as recorded.</summary>
    public string Value { get; private set; } = null!;

    /// <summary>The folded name (<see cref="LexicalForms"/> version 1) that input is compared with.</summary>
    public string FoldedValue { get; private set; } = null!;

    public ReferenceNameKind Kind { get; private set; }

    /// <summary>Where the name comes from, such as a source package's book names file and field.</summary>
    public string Basis { get; private set; } = null!;

    /// <summary>The decision that authorized recording it, as written in the curated file.</summary>
    public string DecisionReference { get; private set; } = null!;

    public DateTimeOffset RecordedAt { get; private set; }

    public static WorkReferenceName Create(
        Work work, LanguageTag language, string value, ReferenceNameKind kind, string basis, string decisionReference, DateTimeOffset recordedAt)
    {
        ArgumentNullException.ThrowIfNull(work);
        ArgumentNullException.ThrowIfNull(language);
        Guard.NotBlank(value, "A reference name");
        if (value.Length > MaxValueLength || value != value.Trim() || value.Any(char.IsControl) || value.Any(char.IsDigit))
        {
            throw new DomainInvariantException(
                $"A reference name of work '{work.Key}' has at most {MaxValueLength} characters, no surrounding spaces, no control characters and no digits.");
        }

        var folded = Normalize(value);
        if (folded.Length == 0)
        {
            throw new DomainInvariantException($"A reference name of work '{work.Key}' is empty once folded.");
        }

        return new WorkReferenceName
        {
            WorkId = work.Id,
            Language = language,
            Value = value,
            FoldedValue = folded,
            Kind = Guard.Defined(kind, "A reference name kind"),
            Basis = Guard.NotBlank(basis, "The basis of a reference name"),
            DecisionReference = Guard.NotBlank(decisionReference, "A decision reference"),
            RecordedAt = Guard.Timestamp(recordedAt, "A recording time"),
        };
    }

    /// <summary>
    /// The form a name and the name part of a reference are compared in: folded (<see cref="LexicalForms.Fold"/>), runs of
    /// white space as one space, and a final full stop removed (<c>Ин.</c> is <c>Ин</c>).
    /// </summary>
    public static string Normalize(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var folded = LexicalForms.FoldValue(name);
        var collapsed = string.Join(' ', folded.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
        return collapsed.TrimEnd('.').TrimEnd();
    }
}
