namespace ReligiousTexts.Domain.Corpus;

/// <summary>
/// The lifecycle of a text version revision (DOMAIN_MODEL §5.4): <see cref="Importing"/> → <see cref="Validated"/> →
/// <see cref="Published"/> → <see cref="Superseded"/>, or <see cref="Discarded"/> before publication.
/// </summary>
/// <remarks>
/// M08 (Bridge run 20261116-001) added <see cref="Superseded"/> (a published revision replaced by an explicit owner
/// decision; kept, with its content, because references and later results point to it) and <see cref="Discarded"/>
/// (an unfinished or held revision that will never be published; kept as a record of the attempt).
/// </remarks>
public enum TextVersionRevisionStatus
{
    /// <summary>Content is being written. Divisions and segments can be created only in this status.</summary>
    Importing = 1,

    /// <summary>The content has passed the publication workflow's checks and is immutable.</summary>
    Validated = 2,

    /// <summary>The revision is the text version's current revision.</summary>
    Published = 3,

    /// <summary>Was published, then replaced by a later revision through an owner decision. Content unchanged.</summary>
    Superseded = 4,

    /// <summary>Never published: an interrupted import whose partial content was removed, or a held revision rejected.</summary>
    Discarded = 5,
}
