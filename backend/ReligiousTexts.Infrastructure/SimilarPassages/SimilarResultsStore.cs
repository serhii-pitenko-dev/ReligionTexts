namespace ReligiousTexts.Infrastructure.SimilarPassages;

/// <summary>
/// Where <see cref="PostgresSimilarPassageResults"/> reads the prepared similarity results: the SQL of one store layout.
/// Both layouts return the same columns in the same order, so one reader materializes either. Parameters: the source
/// query takes ($1 segment, $2 context method), the relations query ($1 segment, $2 relation method, $3 context method),
/// the models query ($1 segment, $2 relation method).
/// </summary>
/// <param name="Name">The store, for the log entry.</param>
/// <param name="EmptyScopeIsNotConfigured">
/// True when a store without admitted revisions means that this copy has no results (the analysis schemas of the
/// application database exist in every copy, D-127); false for a store that exists only where it is configured.
/// </param>
internal sealed record SimilarResultsStore(
    string Name,
    bool EmptyScopeIsNotConfigured,
    string ScopeSql,
    string MethodSql,
    string SourceSql,
    string RelationsSql,
    string ModelsSql)
{
    /// <summary>
    /// The separate M11 analysis database (D-122), read with its read-only role through <c>ConnectionStrings:Analysis</c>.
    /// Kept until the owner retires that database after the approved migration (M12.1): it is the fallback while the
    /// unified store is checked.
    /// </summary>
    public static SimilarResultsStore M11AnalysisDatabase { get; } = new(
        Name: "M11 analysis database",
        EmptyScopeIsNotConfigured: false,
        ScopeSql: "SELECT revision_id FROM input_revision ORDER BY work_order, revision_id",
        // The latest relation method that has results, with its context method and NLI models: those its parameters name
        // as "judges", in that order, or the one it references when they name none.
        MethodSql: """
            SELECT rm.relation_method_id, rm.name, cm.context_method_id, cm.name, (cm.params->>'max_before')::int,
                   (rm.params->'fusion'->>'verse_weight')::float8, (rm.params->'similar'->>'pool')::int, (rm.params->'opposite'->>'pool')::int,
                   (rm.params->>'group_limit')::int, cc.repos, cc.revisions
            FROM relation_method rm
            JOIN context_method cm ON cm.context_method_id = rm.context_method_id
            CROSS JOIN LATERAL (
              SELECT array_agg(c.model_repo ORDER BY j.ord) AS repos, array_agg(c.model_revision ORDER BY j.ord) AS revisions
              FROM classifier_config c
              JOIN jsonb_array_elements_text(coalesce(rm.params->'judges',
                     (SELECT jsonb_build_array(x.model_key) FROM classifier_config x WHERE x.classifier_id = rm.classifier_id))) WITH ORDINALITY AS j(key, ord)
                ON j.key = c.model_key) cc
            WHERE EXISTS (SELECT 1 FROM relation_source rs WHERE rs.relation_method_id = rm.relation_method_id)
            ORDER BY rm.relation_method_id DESC
            LIMIT 1
            """,
        SourceSql: """
            SELECT u.revision_id, s.first_segment_id, s.last_segment_id
            FROM analysis_unit u
            LEFT JOIN unit_context uc ON uc.context_method_id = $2 AND uc.segment_id = u.segment_id
            LEFT JOIN context_span s ON s.span_id = uc.span_id
            WHERE u.segment_id = $1
            """,
        // Both groups of this passage for every model, with each member's context range and checks.
        RelationsSql: """
            SELECT r.config_id, r.kind, r.rank, r.pool_rank, r.fused_score, r.verse_score, r.context_score, r.target_segment_id,
                   s.first_segment_id, s.last_segment_id, (r.evidence->'checks')::text
            FROM relation r
            LEFT JOIN unit_context uc ON uc.context_method_id = $3 AND uc.segment_id = r.target_segment_id
            LEFT JOIN context_span s ON s.span_id = uc.span_id
            WHERE r.source_segment_id = $1 AND r.relation_method_id = $2
            ORDER BY r.config_id, r.kind, r.rank
            """,
        // Every verse configuration with results of the method, and this passage's record (if any) for each.
        ModelsSql: """
            SELECT e.config_id, e.model_key, e.model_repo, e.model_revision, e.dimension, e.prompt, e.pooling, e.dtype, e.max_seq_length,
                   rs.source_segment_id IS NOT NULL, r.finished_at, rs.run_id, coalesce(rs.similar_examined, 0), coalesce(rs.opposite_examined, 0)
            FROM encoding_config e
            LEFT JOIN relation_source rs ON rs.config_id = e.config_id AND rs.relation_method_id = $2 AND rs.source_segment_id = $1
            LEFT JOIN relation_run r ON r.run_id = rs.run_id
            WHERE e.unit_strategy = 'verse'
              AND EXISTS (SELECT 1 FROM relation_source x WHERE x.config_id = e.config_id AND x.relation_method_id = $2)
            ORDER BY e.config_id
            """);

    /// <summary>
    /// The analysis schemas of the application database (D-127, M12.1): the same questions over <c>processing</c>,
    /// <c>embeddings</c> and <c>semantics</c>. A context's first and last segment are its members at ordinal 1 and at its
    /// member count (spans hold references, not copies). The latest method is the highest id, as in the M11 store: the
    /// migration inserts methods in their source order and later methods get higher identity values.
    /// </summary>
    public static SimilarResultsStore AnalysisSchemas { get; } = new(
        Name: "analysis schemas",
        EmptyScopeIsNotConfigured: true,
        ScopeSql: "SELECT revision_id FROM processing.input_revision ORDER BY scope_order, revision_id",
        MethodSql: """
            SELECT rm.id, rm.name, cm.id, cm.name, (cm.params->>'max_before')::int,
                   (rm.params->'fusion'->>'verse_weight')::float8, (rm.params->'similar'->>'pool')::int, (rm.params->'opposite'->>'pool')::int,
                   (rm.params->>'group_limit')::int, cc.repos, cc.revisions
            FROM semantics.relation_method rm
            JOIN semantics.context_method cm ON cm.id = rm.context_method_id
            CROSS JOIN LATERAL (
              SELECT array_agg(c.model_repository ORDER BY j.ord) AS repos, array_agg(c.model_revision ORDER BY j.ord) AS revisions
              FROM semantics.classifier_config c
              JOIN jsonb_array_elements_text(coalesce(rm.params->'judges',
                     (SELECT jsonb_build_array(x.model_key) FROM semantics.classifier_config x WHERE x.id = rm.classifier_config_id))) WITH ORDINALITY AS j(key, ord)
                ON j.key = c.model_key) cc
            WHERE EXISTS (SELECT 1 FROM semantics.relation_source rs WHERE rs.relation_method_id = rm.id)
            ORDER BY rm.id DESC
            LIMIT 1
            """,
        SourceSql: """
            SELECT u.revision_id, f.segment_id, l.segment_id
            FROM processing.analysis_unit u
            LEFT JOIN semantics.unit_context uc ON uc.context_method_id = $2 AND uc.segment_id = u.segment_id
            LEFT JOIN semantics.context_span s ON s.id = uc.context_span_id
            LEFT JOIN semantics.context_span_member f ON f.context_span_id = s.id AND f.ordinal = 1
            LEFT JOIN semantics.context_span_member l ON l.context_span_id = s.id AND l.ordinal = s.member_count
            WHERE u.segment_id = $1
            """,
        RelationsSql: """
            SELECT r.encoding_config_id, r.kind, r.rank, r.pool_rank, r.fused_score, r.verse_score, r.context_score, r.target_segment_id,
                   f.segment_id, l.segment_id, (r.evidence->'checks')::text
            FROM semantics.passage_relation r
            LEFT JOIN semantics.unit_context uc ON uc.context_method_id = $3 AND uc.segment_id = r.target_segment_id
            LEFT JOIN semantics.context_span s ON s.id = uc.context_span_id
            LEFT JOIN semantics.context_span_member f ON f.context_span_id = s.id AND f.ordinal = 1
            LEFT JOIN semantics.context_span_member l ON l.context_span_id = s.id AND l.ordinal = s.member_count
            WHERE r.source_segment_id = $1 AND r.relation_method_id = $2
            ORDER BY r.encoding_config_id, r.kind, r.rank
            """,
        ModelsSql: """
            SELECT e.id, e.model_key, e.model_repository, e.model_revision, e.dimension, e.prompt, e.pooling, e.precision, e.max_sequence_length,
                   rs.source_segment_id IS NOT NULL, r.finished_at, rs.run_id, coalesce(rs.similar_examined, 0), coalesce(rs.opposite_examined, 0)
            FROM embeddings.encoding_config e
            LEFT JOIN semantics.relation_source rs ON rs.encoding_config_id = e.id AND rs.relation_method_id = $2 AND rs.source_segment_id = $1
            LEFT JOIN processing.analysis_run r ON r.id = rs.run_id
            WHERE e.unit_kind = 'segment'
              AND EXISTS (SELECT 1 FROM semantics.relation_source x WHERE x.encoding_config_id = e.id AND x.relation_method_id = $2)
            ORDER BY e.id
            """);
}
