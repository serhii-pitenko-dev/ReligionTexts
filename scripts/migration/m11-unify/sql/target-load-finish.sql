-- M12.1 M11 analysis transfer: target load, part 3 of 3 (exact-preservation proof, import record, commit). Version 1.
--
-- t_digest holds target-digest.sql computed inside this transaction; s_digest is the source's, computed in the
-- export snapshot. Every table must agree in count and SHA-256 of its canonical rows: that proves every vector
-- (float4 bit pattern), score (float8 bit pattern), probability (float4), JSON document, timestamp and run lineage
-- arrived unchanged under its natural keys. Only then the import record is written and the transaction commits.

DO $$
DECLARE bad text;
BEGIN
  SELECT string_agg(format('%s: source %s rows %s, target %s rows %s', coalesce(s.tbl, t.tbl), s.n, left(s.sha, 12), t.n, left(t.sha, 12)),
                    '; ' ORDER BY coalesce(s.tbl, t.tbl)) INTO bad
  FROM s_digest s FULL JOIN t_digest t ON t.tbl = s.tbl
  WHERE s.n IS DISTINCT FROM t.n OR s.sha IS DISTINCT FROM t.sha;
  IF bad IS NOT NULL THEN
    RAISE EXCEPTION 'RT-GATE preservation: the target differs from the source: %', bad;
  END IF;
END $$;

INSERT INTO processing.analysis_import (id, source_key, source_system_identifier, source_schema_version, manifest_sha256,
  row_counts, details, imported_at)
SELECT uuidv7(), current_setting('rt.source_key'),
       (SELECT v FROM s_meta WHERE k = 'system_identifier'),
       (SELECT v FROM s_meta WHERE k = 'schema_version')::int,
       current_setting('rt.manifest_sha256'),
       (SELECT jsonb_object_agg(tbl, n ORDER BY tbl) FROM t_digest),
       jsonb_build_object(
         'format', (SELECT v FROM s_meta WHERE k = 'format'),
         'source_database', (SELECT v FROM s_meta WHERE k = 'database'),
         'source_server_version_num', (SELECT v FROM s_meta WHERE k = 'server_version_num'),
         'source_vector_version', (SELECT v FROM s_meta WHERE k = 'vector_version'),
         'digests', (SELECT jsonb_object_agg(tbl, sha ORDER BY tbl) FROM t_digest),
         'embeddings_authorizations', (SELECT jsonb_agg(jsonb_build_object('source_id', src_id, 'target_id', dst_id,
                                         'dataset_key', dataset_key, 'decision_reference', decision_reference) ORDER BY src_id)
                                       FROM m_authorization),
         'nli_use', current_setting('rt.nli_use'),
         'nli_authorizations', (SELECT jsonb_agg(jsonb_build_object('dataset_id', dataset_id, 'authorization_id', dst_id) ORDER BY dataset_id)
                                FROM m_nli_authorization),
         'id_maps', jsonb_build_object(
           'encoding_config', (SELECT jsonb_object_agg(src_id::text, dst_id ORDER BY src_id) FROM m_config),
           'retrieval_method', (SELECT jsonb_object_agg(src_id::text, dst_id ORDER BY src_id) FROM m_retrieval),
           'context_method', (SELECT jsonb_object_agg(src_id::text, dst_id ORDER BY src_id) FROM m_context_method),
           'classifier_config', (SELECT jsonb_object_agg(src_id::text, dst_id ORDER BY src_id) FROM m_classifier),
           'relation_method', (SELECT jsonb_object_agg(src_id::text, dst_id ORDER BY src_id) FROM m_relation_method),
           'segments_remapped', (SELECT count(*) FROM m_unit WHERE src_id <> dst_id),
           'context_spans_remapped', (SELECT count(*) FROM m_span WHERE src_id <> dst_id)),
         'not_transferred', jsonb_build_array(
           'analysis_unit.stored_text, input_text and context_span.input_text: text copies; only their SHA-256 are kept, the canonical segments are the text',
           'pair_judgment.judgment_id: replaced by a new identity; judgments are identified by classifier, premise form, premise and hypothesis',
           'numeric ids of configurations, methods, segments and spans: mapped by natural keys (id_maps)')),
       transaction_timestamp();

SELECT 'RT-LOAD verified' AS status, count(*) AS tables, sum(n) AS rows FROM t_digest;

SELECT pg_sleep(:pause_seconds);

\if :commit
COMMIT;
\echo RT-LOAD committed
\else
ROLLBACK;
\echo RT-LOAD rehearsal rolled back
\endif
