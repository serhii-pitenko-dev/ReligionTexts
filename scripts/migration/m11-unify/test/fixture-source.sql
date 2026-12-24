-- M12.1 isolated tests: synthetic M11 analysis store. Version 1.
-- Run as the superuser of a disposable pgvector container whose database was created from the M11 schema-only dump
-- (schema version 3, no rows). run-isolated-tests.sh streams fixture-texts.sql before this file. Vectors are
-- deterministic pseudo-random values (setseed); every score that M11 derived from vectors is computed here with
-- pgvector the way M11 did, so the stored candidates and the recomputed similarities must agree. Mirrors M11 traits:
-- non-contiguous config ids (1, 2, 11, 12), two relation methods (1 without "judges", 3 with them), an interrupted
-- encode run and an interrupted judge run whose rows are valid, spans with ids that the target remaps.
\set ON_ERROR_STOP on
BEGIN;
SELECT setseed(0.4242);

INSERT INTO schema_version (version, note) VALUES (1, 'fixture'), (2, 'fixture'), (3, 'fixture');
INSERT INTO usage_authorization_ref (authorization_id, dataset_key, use, status, basis, decision_reference, decided_at,
  verdict_outcome, verdict_computed_at, read_from, read_at)
VALUES ('0193f000-0000-7000-8000-000000000061', 'fixture-dataset', 'embeddings', 'approved', 'owner_decision',
        'FIXTURE-D-121 (synthetic)', '2026-12-08T10:00:00Z', 'allowed', '2026-12-08T10:00:00Z', 'fixture', '2026-12-08T10:05:00Z');

INSERT INTO input_revision (revision_id, text_version_key, work_key, work_order, language, dataset_key, dataset_version_id,
  content_digest, published_at, segment_count, authorization_id, loaded_at)
SELECT ('0193f000-0000-7000-8000-00000000004' || work_order)::uuid, work_key || '-v', work_key, work_order, 'en', 'fixture-dataset',
       '0193f000-0000-7000-8000-000000000003', encode(sha256(convert_to(work_key || '-revision-1', 'UTF8')), 'hex'),
       '2026-12-01T01:00:00Z', 4, '0193f000-0000-7000-8000-000000000061', '2026-12-08T10:06:00Z'
FROM (SELECT DISTINCT work_key, work_order FROM fx_text) w;

INSERT INTO analysis_unit (segment_id, revision_id, work_key, segment_key, chapter, verse, seq, language, stored_text, input_text, input_sha256)
SELECT 1000 + (t.work_order - 1) * 4 + t.seq, ('0193f000-0000-7000-8000-00000000004' || t.work_order)::uuid, t.work_key, t.segment_key,
       t.chapter, t.verse::text, t.seq, 'en', t.text, x.input_text, encode(sha256(convert_to(x.input_text, 'UTF8')), 'hex')
FROM fx_text t CROSS JOIN LATERAL (SELECT btrim(regexp_replace(t.text, '[ \t\n\r\f]+', ' ', 'g'), ' ') AS input_text) x;

INSERT INTO encoding_config (config_id, config_sha256, model_key, model_repo, model_revision, dimension, unit_strategy, input_form,
  prompt, pooling, normalized, dtype, max_seq_length, config, created_at)
OVERRIDING SYSTEM VALUE
SELECT id, encode(sha256(convert_to(cfg::text, 'UTF8')), 'hex'), key, 'fixture/' || key, repeat(substr(md5(key), 1, 8), 5), dim, strategy,
       CASE strategy WHEN 'verse' THEN 'rt-chars v1' ELSE 'rt-chars v1 of the span verses joined by one space' END,
       E'fixture prompt\nline two: ', 'mean', false, 'float32', 512, cfg, '2026-12-08T11:00:00Z'::timestamptz + id * interval '1 minute'
FROM (VALUES (1, 'fx-small', 384, 'verse'), (2, 'fx-large', 1024, 'verse'), (11, 'fx-small', 384, 'context-span'), (12, 'fx-large', 1024, 'context-span'))
  AS c(id, key, dim, strategy)
CROSS JOIN LATERAL (SELECT jsonb_build_object('model_key', key, 'dimension', dim, 'unit_strategy', strategy, 'schema', 1) AS cfg) j;

INSERT INTO retrieval_method (method_id, method_sha256, name, params, created_at) OVERRIDING SYSTEM VALUE
VALUES (1, encode(sha256('fx-cosine-exact'::bytea), 'hex'), 'fx-cosine-exact-other-works', '{"k_per_target_work": 10, "schema": 1}', '2026-12-08T11:30:00Z');
INSERT INTO context_method (context_method_id, method_sha256, name, params, created_at) OVERRIDING SYSTEM VALUE
VALUES (1, encode(sha256('fx-tiling'::bytea), 'hex'), 'fx-tiling-v1', '{"max_before": 5, "max_after": 5, "schema": 1}', '2026-12-08T11:31:00Z');
INSERT INTO classifier_config (classifier_id, config_sha256, model_key, model_repo, model_revision, license, labels, dtype, max_seq_length, config, created_at)
OVERRIDING SYSTEM VALUE VALUES
  (1, encode(sha256('fx-nli-a'::bytea), 'hex'), 'fx-nli-a', 'fixture/fx-nli-a', 'aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa', 'mit',
   ARRAY['entailment', 'neutral', 'contradiction'], 'float32', 512, '{"model_key": "fx-nli-a"}', '2026-12-08T11:32:00Z'),
  (6, encode(sha256('fx-nli-b'::bytea), 'hex'), 'fx-nli-b', 'fixture/fx-nli-b', 'bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb', 'mit',
   ARRAY['entailment', 'neutral', 'contradiction'], 'float16', 512, '{"model_key": "fx-nli-b"}', '2026-12-08T11:33:00Z');
INSERT INTO relation_method (relation_method_id, method_sha256, name, context_method_id, classifier_id, params, created_at) OVERRIDING SYSTEM VALUE VALUES
  (1, encode(sha256('fx-relate-1'::bytea), 'hex'), 'fx-relate-v1', 1, 1,
   '{"fusion": {"verse_weight": 0.5}, "similar": {"pool": 10}, "opposite": {"pool": 10}, "group_limit": 3, "schema": 1}', '2026-12-08T12:00:00Z'),
  (3, encode(sha256('fx-relate-3'::bytea), 'hex'), 'fx-relate-v3', 1, 1,
   '{"fusion": {"verse_weight": 0.75}, "similar": {"pool": 10}, "opposite": {"pool": 30}, "group_limit": 3, "judges": ["fx-nli-b", "fx-nli-a"], "schema": 2}',
   '2026-12-08T13:00:00Z');

-- Runs. Encode of config 2 was interrupted after writing every row (like M11's e5 run); judge of method 1 too.
CREATE TEMP TABLE fx_run (run_id uuid, kind text, config_id smallint, method_id smallint, status text, started_at timestamptz, finished_at timestamptz);
INSERT INTO fx_run VALUES
  ('0193f000-0000-7000-8000-0000000000a1', 'encode', 1, NULL, 'completed', '2026-12-08T11:10:00Z', '2026-12-08T11:11:00Z'),
  ('0193f000-0000-7000-8000-0000000000a2', 'encode', 2, NULL, 'interrupted', '2026-12-08T11:12:00Z', NULL),
  ('0193f000-0000-7000-8000-0000000000a3', 'encode', 11, NULL, 'completed', '2026-12-08T11:14:00Z', '2026-12-08T11:15:00Z'),
  ('0193f000-0000-7000-8000-0000000000a4', 'encode', 12, NULL, 'completed', '2026-12-08T11:16:00Z', '2026-12-08T11:17:00.123456Z'),
  ('0193f000-0000-7000-8000-0000000000b1', 'retrieve', 1, 1, 'completed', '2026-12-08T11:40:00Z', '2026-12-08T11:41:00Z'),
  ('0193f000-0000-7000-8000-0000000000b2', 'retrieve', 2, 1, 'completed', '2026-12-08T11:42:00Z', '2026-12-08T11:43:00Z');
INSERT INTO analysis_run (run_id, kind, config_id, method_id, status, started_at, finished_at, bridge_run, rows_planned, rows_written, details)
SELECT run_id, kind, config_id, method_id, status, started_at, finished_at, 'fixture-20261208', 12, 12,
       jsonb_build_object('fixture', true, 'kind', kind)
FROM fx_run;

CREATE TEMP TABLE fx_rrun (run_id uuid, kind text, config_id smallint, rm smallint, status text, started_at timestamptz, finished_at timestamptz);
INSERT INTO fx_rrun
SELECT ('0193f000-0000-7000-8000-0000000' || lpad(to_hex(row_number() OVER (ORDER BY rm, kind, config_id NULLS FIRST) + 3072), 5, '0'))::uuid,
       kind, config_id, rm, CASE WHEN kind = 'judge' AND rm = 1 THEN 'interrupted' ELSE 'completed' END,
       '2026-12-08T12:00:00Z'::timestamptz + rm * interval '1 hour' + row_number() OVER (ORDER BY rm, kind, config_id NULLS FIRST) * interval '1 minute',
       CASE WHEN kind = 'judge' AND rm = 1 THEN NULL
            ELSE '2026-12-08T12:00:30Z'::timestamptz + rm * interval '1 hour' + row_number() OVER (ORDER BY rm, kind, config_id NULLS FIRST) * interval '1 minute' END
FROM (VALUES ('retrieve-context', 1::smallint), ('retrieve-context', 2::smallint), ('judge', NULL), ('relate', 1::smallint), ('relate', 2::smallint),
             ('neighbors', 1::smallint), ('neighbors', 2::smallint)) AS k(kind, config_id)
CROSS JOIN (VALUES (1::smallint), (3::smallint)) AS m(rm)
WHERE NOT (k.kind = 'neighbors' AND m.rm = 1);
INSERT INTO relation_run (run_id, kind, config_id, relation_method_id, status, started_at, finished_at, bridge_run, rows_planned, rows_written, details)
SELECT run_id, kind, config_id, rm, status, started_at, finished_at, 'fixture-20261210', NULL, 0, jsonb_build_object('fixture', true)
FROM fx_rrun;

-- Vectors (deterministic pseudo-random; not unit length).
INSERT INTO embedding_384 (config_id, dimension, segment_id, revision_id, language, run_id, embedding, created_at)
SELECT 1, 384, u.segment_id, u.revision_id, 'en', '0193f000-0000-7000-8000-0000000000a1',
       (SELECT array_agg((random() * 2 - 1)::real ORDER BY g) FROM generate_series(1, 384) g WHERE u.segment_id > 0)::vector,
       '2026-12-08T11:10:30Z'::timestamptz + u.seq * interval '1 second'
FROM analysis_unit u ORDER BY u.segment_id;
INSERT INTO embedding_1024 (config_id, dimension, segment_id, revision_id, language, run_id, embedding, created_at)
SELECT 2, 1024, u.segment_id, u.revision_id, 'en', '0193f000-0000-7000-8000-0000000000a2',
       (SELECT array_agg((random() * 3 - 1.5)::real ORDER BY g) FROM generate_series(1, 1024) g WHERE u.segment_id > 0)::vector,
       '2026-12-08T11:12:30.654321Z'::timestamptz + u.seq * interval '1 second'
FROM analysis_unit u ORDER BY u.segment_id;

-- Contexts: per revision the spans (1-2) and (3-4); ids 101.. (the target assigns its own).
INSERT INTO context_span (span_id, revision_id, first_seq, last_seq, first_segment_id, last_segment_id, verse_count, input_text, input_sha256)
OVERRIDING SYSTEM VALUE
SELECT 100 + row_number() OVER (ORDER BY r.work_order, s.first_seq), r.revision_id, s.first_seq, s.first_seq + 1,
       f.segment_id, l.segment_id, 2, f.input_text || ' ' || l.input_text,
       encode(sha256(convert_to(f.input_text || ' ' || l.input_text, 'UTF8')), 'hex')
FROM input_revision r CROSS JOIN (VALUES (1), (3)) AS s(first_seq)
JOIN analysis_unit f ON f.revision_id = r.revision_id AND f.seq = s.first_seq
JOIN analysis_unit l ON l.revision_id = r.revision_id AND l.seq = s.first_seq + 1;
INSERT INTO unit_context (context_method_id, segment_id, span_id, verses_before, verses_after)
SELECT 1, u.segment_id, s.span_id, u.seq - s.first_seq, s.last_seq - u.seq
FROM analysis_unit u JOIN context_span s ON s.revision_id = u.revision_id AND u.seq BETWEEN s.first_seq AND s.last_seq;
INSERT INTO context_embedding_384 (config_id, dimension, span_id, run_id, embedding, created_at)
SELECT 11, 384, s.span_id, '0193f000-0000-7000-8000-0000000000a3',
       (SELECT array_agg((random() * 2 - 1)::real ORDER BY g) FROM generate_series(1, 384) g WHERE s.span_id > 0)::vector, '2026-12-08T11:14:30Z'
FROM context_span s ORDER BY s.span_id;
INSERT INTO context_embedding_1024 (config_id, dimension, span_id, run_id, embedding, created_at)
SELECT 12, 1024, s.span_id, '0193f000-0000-7000-8000-0000000000a4',
       (SELECT array_agg((random() * 2 - 1)::real ORDER BY g) FROM generate_series(1, 1024) g WHERE s.span_id > 0)::vector, '2026-12-08T11:16:30Z'
FROM context_span s ORDER BY s.span_id;

-- Retrieval as M11: exact cosine (pgvector) to every unit of the other works; rank in work by distance, then id.
CREATE TEMP TABLE fx_vec AS
SELECT config_id, segment_id, embedding::real[] AS v FROM embedding_384 UNION ALL SELECT config_id, segment_id, embedding::real[] FROM embedding_1024;
CREATE TEMP TABLE fx_ctx AS
SELECT c.config_id, uc.segment_id, c.embedding::real[] AS v
FROM (SELECT config_id, span_id, embedding::real[]::vector AS embedding FROM context_embedding_384
      UNION ALL SELECT config_id, span_id, embedding::real[]::vector FROM context_embedding_1024) c
JOIN unit_context uc ON uc.span_id = c.span_id;
CREATE TEMP TABLE fx_pair AS
SELECT a.config_id, a.segment_id AS source_id, b.segment_id AS target_id, tu.work_key AS target_work_key,
       1 - (a.v::vector <=> b.v::vector) AS verse_score,
       1 - (ca.v::vector <=> cb.v::vector) AS context_score
FROM fx_vec a JOIN fx_vec b ON b.config_id = a.config_id
JOIN analysis_unit su ON su.segment_id = a.segment_id JOIN analysis_unit tu ON tu.segment_id = b.segment_id AND tu.work_key <> su.work_key
JOIN fx_ctx ca ON ca.config_id = a.config_id + 10 AND ca.segment_id = a.segment_id
JOIN fx_ctx cb ON cb.config_id = a.config_id + 10 AND cb.segment_id = b.segment_id;

INSERT INTO candidate (config_id, method_id, source_segment_id, target_segment_id, target_work_key, rank_in_work, overall_rank, score, run_id)
SELECT config_id, 1, source_id, target_id, target_work_key,
       row_number() OVER (PARTITION BY config_id, source_id, target_work_key ORDER BY verse_score DESC, target_id),
       CASE WHEN row_number() OVER (PARTITION BY config_id, source_id ORDER BY verse_score DESC, target_id) <= 3
            THEN row_number() OVER (PARTITION BY config_id, source_id ORDER BY verse_score DESC, target_id) END,
       verse_score, CASE config_id WHEN 1 THEN '0193f000-0000-7000-8000-0000000000b1'::uuid ELSE '0193f000-0000-7000-8000-0000000000b2'::uuid END
FROM fx_pair;
INSERT INTO candidate_source (config_id, method_id, source_segment_id, candidate_count, run_id)
SELECT config_id, 1, source_id, count(*), CASE config_id WHEN 1 THEN '0193f000-0000-7000-8000-0000000000b1'::uuid ELSE '0193f000-0000-7000-8000-0000000000b2'::uuid END
FROM fx_pair GROUP BY config_id, source_id;

-- Relation methods: pools by fused score, NLI judgments, groups.
CREATE TEMP TABLE fx_pool AS
SELECT m.rm, p.*, (m.w * p.verse_score + (1 - m.w) * p.context_score) AS fused,
       row_number() OVER (PARTITION BY m.rm, p.config_id, p.source_id ORDER BY (m.w * p.verse_score + (1 - m.w) * p.context_score) DESC, p.target_id) AS pool_rank
FROM fx_pair p CROSS JOIN (VALUES (1::smallint, 0.5::float8), (3::smallint, 0.75::float8)) AS m(rm, w);
INSERT INTO context_candidate (config_id, relation_method_id, source_segment_id, target_segment_id, target_work_key, pool_rank, fused_score,
  verse_score, context_score, run_id)
SELECT p.config_id, p.rm, p.source_id, p.target_id, p.target_work_key, p.pool_rank, p.fused, p.verse_score, p.context_score, r.run_id
FROM fx_pool p JOIN fx_rrun r ON r.kind = 'retrieve-context' AND r.rm = p.rm AND r.config_id = p.config_id;

CREATE TEMP TABLE fx_judge AS
SELECT DISTINCT p.rm, p.source_id, p.target_id FROM fx_pool p;
INSERT INTO pair_judgment (classifier_id, premise_context_method_id, premise_segment_id, hypothesis_segment_id, p_entailment, p_neutral, p_contradiction, run_id)
SELECT cl, pm, j.source_id, j.target_id, (x.e / x.s)::real, (x.n / x.s)::real, (x.c / x.s)::real, r.run_id
FROM fx_judge j
JOIN (VALUES (1::smallint, 1::smallint, NULL::smallint), (3::smallint, 6::smallint, NULL::smallint), (3::smallint, 6::smallint, 1::smallint)) AS k(rm, cl, pm) ON k.rm = j.rm
JOIN fx_rrun r ON r.kind = 'judge' AND r.rm = j.rm
CROSS JOIN LATERAL (SELECT a AS e, b AS n, c, a + b + c AS s FROM (SELECT random() + 0.001 AS a, random() + 0.001 AS b, random() + 0.001 AS c
                                                                   WHERE j.source_id > 0) q) x
ORDER BY j.rm, cl, pm NULLS FIRST, j.source_id, j.target_id;

INSERT INTO relation (config_id, relation_method_id, source_segment_id, target_segment_id, target_work_key, kind, rank, fused_score,
  verse_score, context_score, pool_rank, evidence, run_id)
SELECT p.config_id, p.rm, p.source_id, p.target_id, p.target_work_key, g.kind, 1, p.fused, p.verse_score, p.context_score, p.pool_rank,
       jsonb_build_object('checks', CASE g.kind WHEN 'similar' THEN jsonb_build_array('topic-pool', 'agreement-verse') ELSE jsonb_build_array('contradiction-verse') END,
                          'nli', jsonb_build_object('verse_ab', jsonb_build_array(0.5, 0.25))),
       r.run_id
FROM fx_pool p
JOIN (VALUES ('similar', 1), ('opposite', 8)) AS g(kind, pool_rank) ON g.pool_rank = p.pool_rank
JOIN analysis_unit su ON su.segment_id = p.source_id
JOIN fx_rrun r ON r.kind = 'relate' AND r.rm = p.rm AND r.config_id = p.config_id
WHERE g.kind = 'similar' OR su.seq = 1;
INSERT INTO relation_source (config_id, relation_method_id, source_segment_id, similar_count, opposite_count, similar_examined, opposite_examined, run_id)
SELECT p.config_id, p.rm, p.source_id, count(*) FILTER (WHERE x.kind = 'similar'), count(*) FILTER (WHERE x.kind = 'opposite'),
       max(p.pool_rank), CASE WHEN p.rm = 3 THEN max(p.pool_rank) ELSE 0 END, r.run_id
FROM fx_pool p JOIN fx_rrun r ON r.kind = 'relate' AND r.rm = p.rm AND r.config_id = p.config_id
LEFT JOIN relation x ON x.config_id = p.config_id AND x.relation_method_id = p.rm AND x.source_segment_id = p.source_id AND x.target_segment_id = p.target_id
GROUP BY p.config_id, p.rm, p.source_id, r.run_id;

INSERT INTO verse_neighbor (config_id, source_segment_id, target_work_key, gospel_rank, target_segment_id, score, run_id)
SELECT p.config_id, p.source_id, p.target_work_key, p.rk, p.target_id, p.verse_score, r.run_id
FROM (SELECT *, row_number() OVER (PARTITION BY config_id, source_id, target_work_key ORDER BY verse_score DESC, target_id) AS rk FROM fx_pair) p
JOIN fx_rrun r ON r.kind = 'neighbors' AND r.rm = 3 AND r.config_id = p.config_id
WHERE p.rk <= 3;
INSERT INTO span_neighborhood (context_config_id, context_method_id, span_id, k, mean_score, run_id)
SELECT c.cfg + 10, 1, s.span_id, 2, (random() - 0.5) * 0.1 + 0.5, r.run_id
FROM context_span s CROSS JOIN (VALUES (1::smallint), (2::smallint)) AS c(cfg)
JOIN fx_rrun r ON r.kind = 'neighbors' AND r.rm = 3 AND r.config_id = c.cfg
WHERE s.span_id > 0
ORDER BY c.cfg, s.span_id;
COMMIT;
