namespace ReligiousTexts.Domain.Common;

/// <summary>Where a localized metadata value comes from (DOMAIN_MODEL §5.1, L10N-09).</summary>
/// <remarks>
/// DOMAIN_MODEL §5.1 also lists <i>machine-translated</i>. It is not offered, because whether machine-translated
/// metadata is allowed at all is still open (OQ-16).
/// </remarks>
public enum LocalizedTextOrigin
{
    /// <summary>Given by the source or the publication.</summary>
    SourceProvided = 1,

    /// <summary>Written by the project, for example the placeholder titles of demonstration data.</summary>
    Editorial = 2,
}
