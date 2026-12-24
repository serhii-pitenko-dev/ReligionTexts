-- M12.1 M11 analysis transfer: canonical digest of the SOURCE (rt_m11_analysis, schema version 3). Version 1.
--
-- One SELECT, no trailing semicolon: export.sh wraps it in COPY ( ... ) TO STDOUT inside the export transaction, and
-- verify.sh runs it in its own read-only transaction. target-digest.sql computes the same rows from the unified
-- schemas; the two must agree table by table (count and SHA-256).
--
-- Canonical row: a JSON array of text values that uses only natural keys, never a numeric id of either store:
--   unit         = "<revision uuid>:<segment_key>"        span   = "<revision uuid>:<first seq>:<last seq>"
--   config/method/classifier = its SHA-256              work   = its key            run = its UUID
--   timestamp    = microseconds since the epoch          double = float8send hex     real = float4send hex
--   vector       = md5(array_send(real[]))               jsonb  = its text form (normalized by jsonb itself)
-- Renamed values are mapped to the target's: unit strategy verse -> segment, context-span -> context_span; run kind
-- retrieve-context -> retrieve_context. Per table: SHA-256 over the sorted (C collation) md5 of every canonical row.

WITH
ec AS (SELECT config_id AS id, config_sha256 AS sha FROM encoding_config),
rt AS (SELECT method_id AS id, method_sha256 AS sha FROM retrieval_method),
cm AS (SELECT context_method_id AS id, method_sha256 AS sha FROM context_method),
cl AS (SELECT classifier_id AS id, config_sha256 AS sha FROM classifier_config),
rm AS (SELECT relation_method_id AS id, method_sha256 AS sha FROM relation_method),
u AS (SELECT segment_id AS id, revision_id::text || ':' || segment_key AS nk, input_sha256 FROM analysis_unit),
sp AS (SELECT span_id AS id, revision_id::text || ':' || first_seq || ':' || last_seq AS nk FROM context_span),
emb AS (
  SELECT config_id, dimension, segment_id, run_id, embedding::real[] AS v, created_at FROM embedding_1024
  UNION ALL SELECT config_id, dimension, segment_id, run_id, embedding::real[], created_at FROM embedding_1536
  UNION ALL SELECT config_id, dimension, segment_id, run_id, embedding::real[], created_at FROM embedding_384),
cemb AS (
  SELECT config_id, dimension, span_id, run_id, embedding::real[] AS v, created_at FROM context_embedding_1024
  UNION ALL SELECT config_id, dimension, span_id, run_id, embedding::real[], created_at FROM context_embedding_1536
  UNION ALL SELECT config_id, dimension, span_id, run_id, embedding::real[], created_at FROM context_embedding_384),
r(tbl, x) AS (
  SELECT 'input_revision', jsonb_build_array(revision_id::text, content_digest, segment_count::text, work_order::text,
         ((extract(epoch FROM loaded_at) * 1000000)::bigint)::text)
  FROM input_revision
  UNION ALL
  SELECT 'analysis_unit', jsonb_build_array(revision_id::text || ':' || segment_key, seq::text)
  FROM analysis_unit
  UNION ALL
  SELECT 'encoding_config', jsonb_build_array(config_sha256, model_key, model_repo, model_revision, dimension::text,
         CASE unit_strategy WHEN 'verse' THEN 'segment' WHEN 'context-span' THEN 'context_span' ELSE '?' || unit_strategy END,
         input_form, prompt, pooling, normalized::text, dtype, max_seq_length::text, config::text,
         ((extract(epoch FROM created_at) * 1000000)::bigint)::text)
  FROM encoding_config
  UNION ALL
  SELECT 'retrieval_method', jsonb_build_array(method_sha256, name, params::text, ((extract(epoch FROM created_at) * 1000000)::bigint)::text)
  FROM retrieval_method
  UNION ALL
  SELECT 'context_method', jsonb_build_array(method_sha256, name, params::text, ((extract(epoch FROM created_at) * 1000000)::bigint)::text)
  FROM context_method
  UNION ALL
  SELECT 'classifier_config', jsonb_build_array(config_sha256, model_key, model_repo, model_revision, license, labels::text, dtype,
         max_seq_length::text, config::text, ((extract(epoch FROM created_at) * 1000000)::bigint)::text)
  FROM classifier_config
  UNION ALL
  SELECT 'relation_method', jsonb_build_array(m.method_sha256, m.name, cm.sha, cl.sha, m.params::text,
         ((extract(epoch FROM m.created_at) * 1000000)::bigint)::text)
  FROM relation_method m JOIN cm ON cm.id = m.context_method_id JOIN cl ON cl.id = m.classifier_id
  UNION ALL
  SELECT 'analysis_run', jsonb_build_array(a.run_id::text, a.kind, a.status, ec.sha, rt.sha, NULL::text,
         ((extract(epoch FROM a.started_at) * 1000000)::bigint)::text, ((extract(epoch FROM a.finished_at) * 1000000)::bigint)::text,
         a.rows_planned::text, a.rows_written::text, a.details::text, a.bridge_run)
  FROM analysis_run a JOIN ec ON ec.id = a.config_id LEFT JOIN rt ON rt.id = a.method_id
  UNION ALL
  SELECT 'analysis_run', jsonb_build_array(a.run_id::text, CASE a.kind WHEN 'retrieve-context' THEN 'retrieve_context' ELSE a.kind END,
         a.status, ec.sha, NULL::text, rm.sha,
         ((extract(epoch FROM a.started_at) * 1000000)::bigint)::text, ((extract(epoch FROM a.finished_at) * 1000000)::bigint)::text,
         a.rows_planned::text, a.rows_written::text, a.details::text, a.bridge_run)
  FROM relation_run a LEFT JOIN ec ON ec.id = a.config_id JOIN rm ON rm.id = a.relation_method_id
  UNION ALL
  SELECT 'segment_embedding', jsonb_build_array(ec.sha, u.nk, e.dimension::text, u.input_sha256, md5(array_send(e.v)), e.run_id::text,
         ((extract(epoch FROM e.created_at) * 1000000)::bigint)::text)
  FROM emb e JOIN ec ON ec.id = e.config_id JOIN u ON u.id = e.segment_id
  UNION ALL
  SELECT 'context_span', jsonb_build_array(sp.nk, s.verse_count::text, s.input_sha256, f.nk, l.nk)
  FROM context_span s JOIN sp ON sp.id = s.span_id JOIN u f ON f.id = s.first_segment_id JOIN u l ON l.id = s.last_segment_id
  UNION ALL
  SELECT 'context_span_member', jsonb_build_array(sp.nk, (a.seq - s.first_seq + 1)::text, a.revision_id::text || ':' || a.segment_key)
  FROM context_span s JOIN sp ON sp.id = s.span_id
  JOIN analysis_unit a ON a.revision_id = s.revision_id AND a.seq BETWEEN s.first_seq AND s.last_seq
  UNION ALL
  SELECT 'unit_context', jsonb_build_array(cm.sha, u.nk, sp.nk, c.verses_before::text, c.verses_after::text)
  FROM unit_context c JOIN cm ON cm.id = c.context_method_id JOIN u ON u.id = c.segment_id JOIN sp ON sp.id = c.span_id
  UNION ALL
  SELECT 'context_embedding', jsonb_build_array(ec.sha, sp.nk, e.dimension::text, md5(array_send(e.v)), e.run_id::text,
         ((extract(epoch FROM e.created_at) * 1000000)::bigint)::text)
  FROM cemb e JOIN ec ON ec.id = e.config_id JOIN sp ON sp.id = e.span_id
  UNION ALL
  SELECT 'similarity_candidate', jsonb_build_array(ec.sha, rt.sha, s.nk, t.nk, c.target_work_key, c.rank_in_work::text,
         c.overall_rank::text, encode(float8send(c.score), 'hex'), c.run_id::text)
  FROM candidate c JOIN ec ON ec.id = c.config_id JOIN rt ON rt.id = c.method_id
  JOIN u s ON s.id = c.source_segment_id JOIN u t ON t.id = c.target_segment_id
  UNION ALL
  SELECT 'similarity_candidate_source', jsonb_build_array(ec.sha, rt.sha, s.nk, c.candidate_count::text, c.run_id::text)
  FROM candidate_source c JOIN ec ON ec.id = c.config_id JOIN rt ON rt.id = c.method_id JOIN u s ON s.id = c.source_segment_id
  UNION ALL
  SELECT 'segment_neighbor', jsonb_build_array(ec.sha, s.nk, c.target_work_key, c.gospel_rank::text, t.nk,
         encode(float8send(c.score), 'hex'), c.run_id::text)
  FROM verse_neighbor c JOIN ec ON ec.id = c.config_id JOIN u s ON s.id = c.source_segment_id JOIN u t ON t.id = c.target_segment_id
  UNION ALL
  SELECT 'span_neighborhood', jsonb_build_array(ec.sha, cm.sha, sp.nk, c.k::text, encode(float8send(c.mean_score), 'hex'), c.run_id::text)
  FROM span_neighborhood c JOIN ec ON ec.id = c.context_config_id JOIN cm ON cm.id = c.context_method_id JOIN sp ON sp.id = c.span_id
  UNION ALL
  SELECT 'pair_judgment', jsonb_build_array(cl.sha, cm.sha, p.nk, h.nk, encode(float4send(j.p_entailment), 'hex'),
         encode(float4send(j.p_neutral), 'hex'), encode(float4send(j.p_contradiction), 'hex'), j.run_id::text)
  FROM pair_judgment j JOIN cl ON cl.id = j.classifier_id LEFT JOIN cm ON cm.id = j.premise_context_method_id
  JOIN u p ON p.id = j.premise_segment_id JOIN u h ON h.id = j.hypothesis_segment_id
  UNION ALL
  SELECT 'context_candidate', jsonb_build_array(ec.sha, rm.sha, s.nk, t.nk, c.target_work_key, c.pool_rank::text,
         encode(float8send(c.fused_score), 'hex'), encode(float8send(c.verse_score), 'hex'), encode(float8send(c.context_score), 'hex'),
         c.run_id::text)
  FROM context_candidate c JOIN ec ON ec.id = c.config_id JOIN rm ON rm.id = c.relation_method_id
  JOIN u s ON s.id = c.source_segment_id JOIN u t ON t.id = c.target_segment_id
  UNION ALL
  SELECT 'passage_relation', jsonb_build_array(ec.sha, rm.sha, s.nk, t.nk, c.target_work_key, c.kind, c.rank::text,
         encode(float8send(c.fused_score), 'hex'), encode(float8send(c.verse_score), 'hex'), encode(float8send(c.context_score), 'hex'),
         c.pool_rank::text, c.evidence::text, c.run_id::text)
  FROM relation c JOIN ec ON ec.id = c.config_id JOIN rm ON rm.id = c.relation_method_id
  JOIN u s ON s.id = c.source_segment_id JOIN u t ON t.id = c.target_segment_id
  UNION ALL
  SELECT 'relation_source', jsonb_build_array(ec.sha, rm.sha, s.nk, c.similar_count::text, c.opposite_count::text,
         c.similar_examined::text, c.opposite_examined::text, c.run_id::text)
  FROM relation_source c JOIN ec ON ec.id = c.config_id JOIN rm ON rm.id = c.relation_method_id JOIN u s ON s.id = c.source_segment_id
),
names(tbl) AS (VALUES ('input_revision'), ('analysis_unit'), ('encoding_config'), ('retrieval_method'), ('context_method'),
  ('classifier_config'), ('relation_method'), ('analysis_run'), ('segment_embedding'), ('context_span'), ('context_span_member'),
  ('unit_context'), ('context_embedding'), ('similarity_candidate'), ('similarity_candidate_source'), ('segment_neighbor'),
  ('span_neighborhood'), ('pair_judgment'), ('context_candidate'), ('passage_relation'), ('relation_source')),
d AS (SELECT tbl, count(*) AS n, string_agg(h, E'\n' ORDER BY h COLLATE "C") AS hashes
      FROM (SELECT tbl, md5(x::text) AS h FROM r) z GROUP BY tbl)
SELECT n.tbl, coalesce(d.n, 0) AS n, encode(sha256(convert_to(coalesce(d.hashes, ''), 'UTF8')), 'hex') AS sha
FROM names n LEFT JOIN d ON d.tbl = n.tbl
ORDER BY n.tbl
