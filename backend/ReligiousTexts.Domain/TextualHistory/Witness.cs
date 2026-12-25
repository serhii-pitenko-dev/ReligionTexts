using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.TextualHistory;

/// <summary>
/// A manuscript witness (DOMAIN_MODEL §5.5, TXH-04): the physical manuscript a transcription transcribes, identified by its
/// siglum in a named siglum system (M08 pilot: Gregory–Aland numbers as the CNTR file names give them).
/// </summary>
/// <remarks>
/// Only identity is recorded. Holding institution, shelfmark, dating hypotheses and extant coverage are separate sourced
/// records (DOMAIN_MODEL §6.5, §6.10); none is recorded for a witness without a cited source, so each stays unknown. The
/// identity basis says where the siglum and designation come from. Immutable once created.
/// </remarks>
public sealed class Witness
{
    // EF Core materializes through this constructor; Create sets every property.
    private Witness()
    {
    }

    public Guid Id { get; private set; }

    /// <summary>Stable public key, for example <c>ga-p66</c>. It cannot be changed.</summary>
    public string Key { get; private set; } = null!;

    /// <summary>The siglum exactly as the source gives it, for example <c>P66</c> or <c>01</c>.</summary>
    public string Siglum { get; private set; } = null!;

    /// <summary>The siglum system, for example <c>Gregory-Aland</c>.</summary>
    public string SiglumSystem { get; private set; } = null!;

    /// <summary>A conventional designation, for example <c>Papyrus Bodmer II</c>.</summary>
    public string Designation { get; private set; } = null!;

    /// <summary>
    /// Where the siglum and the designation come from (a source file name, an owner decision), as written when the witness was
    /// registered. Part of the immutable identity: what it says about other facts describes that moment only, and the read
    /// contracts serve it attributed to the registration (run 20261121-001).
    /// </summary>
    public string IdentityBasis { get; private set; } = null!;

    public static Witness Create(string key, string siglum, string siglumSystem, string designation, string identityBasis) => new()
    {
        Id = Guid.CreateVersion7(),
        Key = Guard.Key(key, "A witness key"),
        Siglum = Guard.NotBlank(siglum, "A siglum"),
        SiglumSystem = Guard.NotBlank(siglumSystem, "A siglum system"),
        Designation = Guard.NotBlank(designation, "A witness designation"),
        IdentityBasis = Guard.NotBlank(identityBasis, "A witness identity basis"),
    };

    /// <summary>Whether this recorded witness has exactly the given identity (a curated record never rewrites it).</summary>
    public bool HasIdentity(string siglum, string siglumSystem, string designation, string identityBasis) =>
        Siglum == siglum && SiglumSystem == siglumSystem && Designation == designation && IdentityBasis == identityBasis;
}
