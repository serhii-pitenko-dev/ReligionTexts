-- M12.1 M11 analysis transfer: source export. Version 1 (Bridge run 20261224-001).
--
-- Read-only. Run by export.sh as the source's read-only role (rt_m11_reader, default_transaction_read_only on) in ONE
-- repeatable-read read-only transaction, so every section and the digest section describe one snapshot. Writes nothing
-- in the source: no temporary object, no file inside the container; everything goes to standard output.
--
-- Output: a stream of sections. A section starts with a line "--rt-section <name>" followed by COPY text-format rows.
-- No data row can start with "--": every section's first column is a number, a UUID or a lowercase key.
--
-- No text copy: segment texts are exported only as SHA-256 hashes (stored text and rt-chars v1 model input), so the
-- target can prove that its canonical segments are the texts the models read. Vectors are exported as real[] (pgvector
-- vector -> real[] is exact: both are float4) and floats in their shortest exact text form (extra_float_digits = 1).
-- Rows are ordered by their keys, so an unchanged source exports byte-identical files.

\set ON_ERROR_STOP on
SET client_encoding = 'UTF8';
SET DateStyle = 'ISO, YMD';
SET TimeZone = 'UTC';
SET IntervalStyle = 'postgres';
SET extra_float_digits = 1;
BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;

\echo --rt-section meta
COPY (
  SELECT k, v FROM (VALUES
    ('format', 'rt-m11-export-1'),
    ('database', current_database()),
    ('system_identifier', (SELECT system_identifier::text FROM pg_control_system())),
    ('server_version_num', current_setting('server_version_num')),
    ('vector_version', (SELECT extversion FROM pg_extension WHERE extname = 'vector')),
    ('schema_version', (SELECT max(version)::text FROM schema_version))
  ) AS m(k, v) ORDER BY k
) TO STDOUT;

\echo --rt-section usage_authorization_ref
COPY (SELECT authorization_id, dataset_key, use, status, basis, decision_reference, decided_at, verdict_outcome, read_at
      FROM usage_authorization_ref ORDER BY authorization_id) TO STDOUT;

\echo --rt-section input_revision
COPY (SELECT revision_id, text_version_key, work_key, work_order, language, dataset_key, dataset_version_id, content_digest,
             published_at, segment_count, authorization_id, loaded_at
      FROM input_revision ORDER BY revision_id) TO STDOUT;

\echo --rt-section analysis_unit
COPY (SELECT segment_id, revision_id, work_key, segment_key, seq, language,
             encode(sha256(convert_to(stored_text, 'UTF8')), 'hex'), input_sha256
      FROM analysis_unit ORDER BY segment_id) TO STDOUT;

\echo --rt-section encoding_config
COPY (SELECT config_id, config_sha256, model_key, model_repo, model_revision, dimension, unit_strategy, input_form, prompt,
             pooling, normalized, dtype, max_seq_length, config, created_at
      FROM encoding_config ORDER BY config_id) TO STDOUT;

\echo --rt-section retrieval_method
COPY (SELECT method_id, method_sha256, name, params, created_at FROM retrieval_method ORDER BY method_id) TO STDOUT;

\echo --rt-section context_method
COPY (SELECT context_method_id, method_sha256, name, params, created_at FROM context_method ORDER BY context_method_id) TO STDOUT;

\echo --rt-section classifier_config
COPY (SELECT classifier_id, config_sha256, model_key, model_repo, model_revision, license, labels, dtype, max_seq_length,
             config, created_at
      FROM classifier_config ORDER BY classifier_id) TO STDOUT;

\echo --rt-section relation_method
COPY (SELECT relation_method_id, method_sha256, name, context_method_id, classifier_id, params, created_at
      FROM relation_method ORDER BY relation_method_id) TO STDOUT;

\echo --rt-section analysis_run
COPY (SELECT run_id, kind, config_id, method_id, status, started_at, finished_at, bridge_run, rows_planned, rows_written, details
      FROM analysis_run ORDER BY run_id) TO STDOUT;

\echo --rt-section relation_run
COPY (SELECT run_id, kind, config_id, relation_method_id, status, started_at, finished_at, bridge_run, rows_planned,
             rows_written, details
      FROM relation_run ORDER BY run_id) TO STDOUT;

\echo --rt-section embedding
COPY (SELECT config_id, dimension, segment_id, revision_id, run_id, embedding, created_at FROM (
        SELECT config_id, dimension, segment_id, revision_id, run_id, embedding::real[] AS embedding, created_at FROM embedding_1024
        UNION ALL
        SELECT config_id, dimension, segment_id, revision_id, run_id, embedding::real[], created_at FROM embedding_1536
        UNION ALL
        SELECT config_id, dimension, segment_id, revision_id, run_id, embedding::real[], created_at FROM embedding_384) e
      ORDER BY config_id, segment_id) TO STDOUT;

\echo --rt-section context_span
COPY (SELECT span_id, revision_id, first_seq, last_seq, first_segment_id, last_segment_id, verse_count, input_sha256
      FROM context_span ORDER BY span_id) TO STDOUT;

\echo --rt-section unit_context
COPY (SELECT context_method_id, segment_id, span_id, verses_before, verses_after
      FROM unit_context ORDER BY context_method_id, segment_id) TO STDOUT;

\echo --rt-section context_embedding
COPY (SELECT config_id, dimension, span_id, run_id, embedding, created_at FROM (
        SELECT config_id, dimension, span_id, run_id, embedding::real[] AS embedding, created_at FROM context_embedding_1024
        UNION ALL
        SELECT config_id, dimension, span_id, run_id, embedding::real[], created_at FROM context_embedding_1536
        UNION ALL
        SELECT config_id, dimension, span_id, run_id, embedding::real[], created_at FROM context_embedding_384) e
      ORDER BY config_id, span_id) TO STDOUT;

\echo --rt-section candidate
COPY (SELECT config_id, method_id, source_segment_id, target_segment_id, target_work_key, rank_in_work, overall_rank, score, run_id
      FROM candidate ORDER BY config_id, method_id, source_segment_id, target_segment_id) TO STDOUT;

\echo --rt-section candidate_source
COPY (SELECT config_id, method_id, source_segment_id, candidate_count, run_id
      FROM candidate_source ORDER BY config_id, method_id, source_segment_id) TO STDOUT;

\echo --rt-section verse_neighbor
COPY (SELECT config_id, source_segment_id, target_work_key, gospel_rank, target_segment_id, score, run_id
      FROM verse_neighbor ORDER BY config_id, source_segment_id, target_work_key, gospel_rank) TO STDOUT;

\echo --rt-section span_neighborhood
COPY (SELECT context_config_id, context_method_id, span_id, k, mean_score, run_id
      FROM span_neighborhood ORDER BY context_config_id, context_method_id, span_id) TO STDOUT;

\echo --rt-section pair_judgment
COPY (SELECT judgment_id, classifier_id, premise_context_method_id, premise_segment_id, hypothesis_segment_id,
             p_entailment, p_neutral, p_contradiction, run_id
      FROM pair_judgment ORDER BY judgment_id) TO STDOUT;

\echo --rt-section context_candidate
COPY (SELECT config_id, relation_method_id, source_segment_id, target_segment_id, target_work_key, pool_rank, fused_score,
             verse_score, context_score, run_id
      FROM context_candidate ORDER BY config_id, relation_method_id, source_segment_id, target_segment_id) TO STDOUT;

\echo --rt-section relation
COPY (SELECT config_id, relation_method_id, source_segment_id, target_segment_id, target_work_key, kind, rank, fused_score,
             verse_score, context_score, pool_rank, evidence, run_id
      FROM relation ORDER BY config_id, relation_method_id, source_segment_id, target_segment_id) TO STDOUT;

\echo --rt-section relation_source
COPY (SELECT config_id, relation_method_id, source_segment_id, similar_count, opposite_count, similar_examined,
             opposite_examined, run_id
      FROM relation_source ORDER BY config_id, relation_method_id, source_segment_id) TO STDOUT;

-- The digest section is appended by export.sh from source-digest.sql, inside this transaction:
--   \echo --rt-section digest
--   COPY ( <source-digest.sql> ) TO STDOUT;
--   COMMIT;
