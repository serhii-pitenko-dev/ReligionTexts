namespace ReligionTexts.Domain.Corpus;

/// <summary>
/// The lifecycle of a text version revision in the first vertical slice:
/// <see cref="Importing"/> → <see cref="Validated"/> → <see cref="Published"/> (DOMAIN_MODEL §5.4).
/// </summary>
/// <remarks>
/// <i>Superseded</i> and <i>Rejected</i> are added with re-imports and validation failures, which the slice does not have.
/// </remarks>
public enum TextVersionRevisionStatus
{
    /// <summary>Content is being written. Divisions and segments can be created only in this status.</summary>
    Importing = 1,

    /// <summary>The content has passed the publication workflow's checks and is immutable.</summary>
    Validated = 2,

    /// <summary>The revision is the text version's current revision.</summary>
    Published = 3,
}
