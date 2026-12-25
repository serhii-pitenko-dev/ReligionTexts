using ReligiousTexts.Domain.Common;

namespace ReligiousTexts.Domain.Corpus;

/// <summary>What a translation is translated from (DOMAIN_MODEL §6.3).</summary>
/// <remarks>
/// DOMAIN_MODEL §6.3 also lists <i>publication or text version</i>, <i>textual tradition</i> and <i>another
/// translation</i>. They are added when a source states such a basis with evidence; only <see cref="Unknown"/> has an
/// implemented path.
/// </remarks>
public enum TranslationBasisKind
{
    /// <summary>The evidence does not identify the basis. It is never guessed.</summary>
    Unknown = 1,
}

/// <summary>
/// The translation basis of a translation edition (DOMAIN_MODEL §6.3): its kind and the evidence statement that
/// supports it, for example which source metadata was checked and found silent.
/// </summary>
public sealed class TranslationBasis
{
    private TranslationBasis(TranslationBasisKind kind, string evidence)
    {
        Kind = kind;
        Evidence = evidence;
    }

    public TranslationBasisKind Kind { get; }

    /// <summary>Why the basis is recorded this way, as written by the curator.</summary>
    public string Evidence { get; }

    /// <summary>The basis is not identified by the evidence; <paramref name="evidence"/> says what was checked.</summary>
    public static TranslationBasis Unknown(string evidence) =>
        new(TranslationBasisKind.Unknown, Guard.NotBlank(evidence, "The evidence of a translation basis"));

    /// <summary>Restores a stored basis (EF Core mapping).</summary>
    public static TranslationBasis FromStored(TranslationBasisKind kind, string evidence) =>
        kind == TranslationBasisKind.Unknown
            ? Unknown(evidence)
            : throw new DomainInvariantException($"Translation basis kind '{kind}' is not implemented.");
}
