namespace ReligiousTexts.Infrastructure.Persistence.Configurations.Analysis;

/// <summary>
/// The functional schemas of the one ReligiousTexts database (D-127, M12.1). <c>public</c> keeps the canonical catalogue,
/// texts and rights and is unchanged. The analysis schemas hold derived data only and refer to the canonical segments of
/// immutable published revisions; they never copy authentic text. Planned, not created: <c>verification</c> (speaker
/// verification, review and reconciliation, D-128, D-132) — see docs/architecture/UNIFIED_DATABASE_SCHEMA.md.
/// </summary>
internal static class AnalysisSchemas
{
    /// <summary>Admitted revisions and units, their authorizations, runs and transfers (provenance of all processing).</summary>
    public const string Processing = "processing";

    /// <summary>Encoding configurations, vectors and the vector-derived retrieval results.</summary>
    public const string Embeddings = "embeddings";

    /// <summary>Contexts, NLI judgments and the relation methods with their pools and proposed relations.</summary>
    public const string Semantics = "semantics";

    /// <summary>A lowercase hexadecimal SHA-256.</summary>
    public static string Sha256Check(string column) => $"{column} ~ '^[0-9a-f]{{64}}$'";

    /// <summary>
    /// A float4 vector of exactly <c>dimension</c> elements: one-dimensional, no NULL element, no NaN or infinity (the
    /// values pgvector accepts). PostgreSQL's float equality treats NaN as equal to NaN, so the overlap test finds NaN.
    /// </summary>
    public static string VectorCheck(string column) =>
        $"array_ndims({column}) = 1 AND cardinality({column}) = dimension AND array_position({column}, NULL) IS NULL " +
        $"AND NOT ({column} && ARRAY['NaN', 'Infinity', '-Infinity']::real[])";
}
