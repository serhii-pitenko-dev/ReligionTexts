namespace ReligiousTexts.Domain.Sources;

/// <summary>What identifies a dataset version (DOMAIN_MODEL §5.2).</summary>
public enum DatasetVersionAnchorKind
{
    /// <summary>A commit SHA of the source repository.</summary>
    CommitSha = 1,

    /// <summary>A release or version label as published, for example <c>2026R2</c>.</summary>
    Release = 2,

    /// <summary>An HTTP <c>Last-Modified</c> value.</summary>
    LastModified = 3,

    /// <summary>The date of a downloadable package.</summary>
    PackageDate = 4,
}
