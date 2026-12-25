-- M12.1 M11 analysis transfer: canonical digest of the TARGET (the analysis schemas of the ReligiousTexts database).
-- Version 1. The same canonical rows as source-digest.sql (see its header), built from processing, embeddings,
-- semantics and the canonical public.segment / public.work rows they refer to. One SELECT, no trailing semicolon:
-- load.sh wraps it in CREATE TEMP TABLE ... AS inside the load transaction; verify.sh runs it read-only.

WITH
ec AS (SELECT id, config_sha256 AS sha FROM embeddings.encoding_config),
rt AS (SELECT id, method_sha256 AS sha FROM embeddings.retrieval_method),
cm AS (SELECT id, method_sha256 AS sha FROM semantics.context_method),
cl AS (SELECT id, config_sha256 AS sha FROM semantics.classifier_config),
rm AS (SELECT id, method_sha256 AS sha FROM semantics.relation_method),
u AS (SELECT a.segment_id AS id, a.revision_id::text || ':' || s.segment_key AS nk, s.seq
      FROM processing.analysis_unit a JOIN public.segment s ON s.id = a.segment_id),
sp AS (SELECT id, revision_id::text || ':' || first_sequence || ':' || last_sequence AS nk FROM semantics.context_span),
w AS (SELECT id, key FROM public.work),
r(tbl, x) AS (
  SELECT 'input_revision', jsonb_build_array(revision_id::text, content_digest, segment_count::text, scope_order::text,
         ((extract(epoch FROM admitted_at) * 1000000)::bigint)::text)
  FROM processing.input_revision
  UNION ALL
  SELECT 'analysis_unit', jsonb_build_array(u.nk, u.seq::text)
  FROM u
  UNION ALL
  SELECT 'encoding_config', jsonb_build_array(config_sha256, model_key, model_repository, model_revision, dimension::text, unit_kind,
         input_form, prompt, pooling, normalized::text, precision, max_sequence_length::text, config::text,
         ((extract(epoch FROM created_at) * 1000000)::bigint)::text)
  FROM embeddings.encoding_config
  UNION ALL
  SELECT 'retrieval_method', jsonb_build_array(method_sha256, name, params::text, ((extract(epoch FROM created_at) * 1000000)::bigint)::text)
  FROM embeddings.retrieval_method
  UNION ALL
  SELECT 'context_method', jsonb_build_array(method_sha256, name, params::text, ((extract(epoch FROM created_at) * 1000000)::bigint)::text)
  FROM semantics.context_method
  UNION ALL
  SELECT 'classifier_config', jsonb_build_array(config_sha256, model_key, model_repository, model_revision, license, labels::text,
         precision, max_sequence_length::text, config::text, ((extract(epoch FROM created_at) * 1000000)::bigint)::text)
  FROM semantics.classifier_config
  UNION ALL
  SELECT 'relation_method', jsonb_build_array(m.method_sha256, m.name, cm.sha, cl.sha, m.params::text,
         ((extract(epoch FROM m.created_at) * 1000000)::bigint)::text)
  FROM semantics.relation_method m JOIN cm ON cm.id = m.context_method_id JOIN cl ON cl.id = m.classifier_config_id
  UNION ALL
  SELECT 'analysis_run', jsonb_build_array(a.id::text, a.kind, a.status, ec.sha, rt.sha, rm.sha,
         ((extract(epoch FROM a.started_at) * 1000000)::bigint)::text, ((extract(epoch FROM a.finished_at) * 1000000)::bigint)::text,
         a.rows_planned::text, a.rows_written::text, a.details::text, a.external_reference)
  FROM processing.analysis_run a LEFT JOIN ec ON ec.id = a.encoding_config_id LEFT JOIN rt ON rt.id = a.retrieval_method_id
  LEFT JOIN rm ON rm.id = a.relation_method_id
  UNION ALL
  SELECT 'segment_embedding', jsonb_build_array(ec.sha, u.nk, e.dimension::text, e.input_sha256, md5(array_send(e.embedding)),
         e.run_id::text, ((extract(epoch FROM e.created_at) * 1000000)::bigint)::text)
  FROM embeddings.segment_embedding e JOIN ec ON ec.id = e.encoding_config_id JOIN u ON u.id = e.segment_id
  UNION ALL
  SELECT 'context_span', jsonb_build_array(sp.nk, s.member_count::text, s.input_sha256, f.nk, l.nk)
  FROM semantics.context_span s JOIN sp ON sp.id = s.id
  JOIN semantics.context_span_member fm ON fm.context_span_id = s.id AND fm.ordinal = 1 JOIN u f ON f.id = fm.segment_id
  JOIN semantics.context_span_member lm ON lm.context_span_id = s.id AND lm.ordinal = s.member_count JOIN u l ON l.id = lm.segment_id
  UNION ALL
  SELECT 'context_span_member', jsonb_build_array(sp.nk, m.ordinal::text, u.nk)
  FROM semantics.context_span_member m JOIN sp ON sp.id = m.context_span_id JOIN u ON u.id = m.segment_id
  UNION ALL
  SELECT 'unit_context', jsonb_build_array(cm.sha, u.nk, sp.nk, c.units_before::text, c.units_after::text)
  FROM semantics.unit_context c JOIN cm ON cm.id = c.context_method_id JOIN u ON u.id = c.segment_id JOIN sp ON sp.id = c.context_span_id
  UNION ALL
  SELECT 'context_embedding', jsonb_build_array(ec.sha, sp.nk, e.dimension::text, md5(array_send(e.embedding)), e.run_id::text,
         ((extract(epoch FROM e.created_at) * 1000000)::bigint)::text)
  FROM embeddings.context_embedding e JOIN ec ON ec.id = e.encoding_config_id JOIN sp ON sp.id = e.context_span_id
  UNION ALL
  SELECT 'similarity_candidate', jsonb_build_array(ec.sha, rt.sha, s.nk, t.nk, w.key, c.rank_in_work::text,
         c.overall_rank::text, encode(float8send(c.score), 'hex'), c.run_id::text)
  FROM embeddings.similarity_candidate c JOIN ec ON ec.id = c.encoding_config_id JOIN rt ON rt.id = c.retrieval_method_id
  JOIN u s ON s.id = c.source_segment_id JOIN u t ON t.id = c.target_segment_id JOIN w ON w.id = c.target_work_id
  UNION ALL
  SELECT 'similarity_candidate_source', jsonb_build_array(ec.sha, rt.sha, s.nk, c.candidate_count::text, c.run_id::text)
  FROM embeddings.similarity_candidate_source c JOIN ec ON ec.id = c.encoding_config_id JOIN rt ON rt.id = c.retrieval_method_id
  JOIN u s ON s.id = c.source_segment_id
  UNION ALL
  SELECT 'segment_neighbor', jsonb_build_array(ec.sha, s.nk, w.key, c.rank_in_work::text, t.nk,
         encode(float8send(c.score), 'hex'), c.run_id::text)
  FROM embeddings.segment_neighbor c JOIN ec ON ec.id = c.encoding_config_id JOIN u s ON s.id = c.source_segment_id
  JOIN u t ON t.id = c.target_segment_id JOIN w ON w.id = c.target_work_id
  UNION ALL
  SELECT 'span_neighborhood', jsonb_build_array(ec.sha, cm.sha, sp.nk, c.k::text, encode(float8send(c.mean_score), 'hex'), c.run_id::text)
  FROM embeddings.span_neighborhood c JOIN ec ON ec.id = c.context_encoding_config_id JOIN cm ON cm.id = c.context_method_id
  JOIN sp ON sp.id = c.context_span_id
  UNION ALL
  SELECT 'pair_judgment', jsonb_build_array(cl.sha, cm.sha, p.nk, h.nk, encode(float4send(j.entailment), 'hex'),
         encode(float4send(j.neutral), 'hex'), encode(float4send(j.contradiction), 'hex'), j.run_id::text)
  FROM semantics.pair_judgment j JOIN cl ON cl.id = j.classifier_config_id LEFT JOIN cm ON cm.id = j.premise_context_method_id
  JOIN u p ON p.id = j.premise_segment_id JOIN u h ON h.id = j.hypothesis_segment_id
  UNION ALL
  SELECT 'context_candidate', jsonb_build_array(ec.sha, rm.sha, s.nk, t.nk, w.key, c.pool_rank::text,
         encode(float8send(c.fused_score), 'hex'), encode(float8send(c.verse_score), 'hex'), encode(float8send(c.context_score), 'hex'),
         c.run_id::text)
  FROM semantics.context_candidate c JOIN ec ON ec.id = c.encoding_config_id JOIN rm ON rm.id = c.relation_method_id
  JOIN u s ON s.id = c.source_segment_id JOIN u t ON t.id = c.target_segment_id JOIN w ON w.id = c.target_work_id
  UNION ALL
  SELECT 'passage_relation', jsonb_build_array(ec.sha, rm.sha, s.nk, t.nk, w.key, c.kind, c.rank::text,
         encode(float8send(c.fused_score), 'hex'), encode(float8send(c.verse_score), 'hex'), encode(float8send(c.context_score), 'hex'),
         c.pool_rank::text, c.evidence::text, c.run_id::text)
  FROM semantics.passage_relation c JOIN ec ON ec.id = c.encoding_config_id JOIN rm ON rm.id = c.relation_method_id
  JOIN u s ON s.id = c.source_segment_id JOIN u t ON t.id = c.target_segment_id JOIN w ON w.id = c.target_work_id
  UNION ALL
  SELECT 'relation_source', jsonb_build_array(ec.sha, rm.sha, s.nk, c.similar_count::text, c.opposite_count::text,
         c.similar_examined::text, c.opposite_examined::text, c.run_id::text)
  FROM semantics.relation_source c JOIN ec ON ec.id = c.encoding_config_id JOIN rm ON rm.id = c.relation_method_id
  JOIN u s ON s.id = c.source_segment_id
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
