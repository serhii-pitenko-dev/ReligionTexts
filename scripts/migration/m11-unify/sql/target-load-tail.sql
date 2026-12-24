-- M12.1 M11 analysis transfer: target load, part 2 of 3 (gates, identity mapping, inserts). Version 1.
--
-- Runs after the staging tables are filled, in the transaction opened by target-load-head.sql. Every gate raises an
-- exception "RT-GATE <name>: ..." that aborts the whole transaction: nothing is written unless every gate passes.
-- Messages name keys and counts only, never a text.
--
-- Identity is proven, never assumed:
--   revisions     by UUID, with equal content digest, segment count, text version key, work key, dataset version and
--                 dataset key; status published or superseded (analysis stays attached to its revision, D-127)
--   segments      by (revision UUID, segment_key), with equal seq, equal SHA-256 of the stored text and equal SHA-256 of
--                 its rt-chars v1 model input; the numeric segment ids of the two stores may differ and are mapped
--   works         by key, and every target work must be the work of the target segment's revision
--   authorization by dataset key, use, approved status, basis and decision reference, with an allowed verdict; exactly
--                 one match, never by UUID (an authorization recorded again has a new UUID)
--   NLI results   need an owner-decided use (psql variable nli_use) with an approved authorization and an allowed verdict
--                 for every dataset; without it the transfer stops (owner decision, see the runbook)
--   configs, methods, classifiers by SHA-256; runs keep their UUIDs; spans by (revision, first seq, last seq).

-- ---- G0: schema present, exclusive loader, target empty ------------------------------------------------------------
DO $$
BEGIN
  IF to_regclass('processing.analysis_import') IS NULL THEN
    RAISE EXCEPTION 'RT-GATE schema: the UnifiedAnalysisSchemas migration is not applied to this database';
  END IF;
END $$;

-- One loader at a time; catalogue rows the gates rely on cannot change until commit (reads stay possible).
LOCK TABLE processing.analysis_import IN SHARE ROW EXCLUSIVE MODE;
LOCK TABLE public.text_version_revision, public.text_version, public.segment, public.work,
           public.usage_authorization, public.usage_verdict, public.dataset, public.dataset_version IN SHARE MODE;

DO $$
DECLARE n bigint;
BEGIN
  IF EXISTS (SELECT 1 FROM processing.analysis_import WHERE source_key = current_setting('rt.source_key')) THEN
    RAISE EXCEPTION 'RT-GATE idempotency: source % is already imported (load.sh checks this before streaming)', current_setting('rt.source_key');
  END IF;
  SELECT (SELECT count(*) FROM processing.input_revision) + (SELECT count(*) FROM processing.analysis_unit)
       + (SELECT count(*) FROM processing.analysis_run) + (SELECT count(*) FROM embeddings.encoding_config)
       + (SELECT count(*) FROM embeddings.retrieval_method) + (SELECT count(*) FROM semantics.context_method)
       + (SELECT count(*) FROM semantics.classifier_config) + (SELECT count(*) FROM semantics.relation_method)
       + (SELECT count(*) FROM semantics.context_span) INTO n;
  IF n <> 0 THEN
    RAISE EXCEPTION 'RT-GATE empty-target: the analysis schemas already hold % rows without an import record of this source; stop and investigate', n;
  END IF;
END $$;

-- ---- G1: the export is complete and is the expected source format ---------------------------------------------------
ANALYZE s_analysis_unit; ANALYZE s_embedding; ANALYZE s_candidate; ANALYZE s_pair_judgment; ANALYZE s_context_candidate;
ANALYZE s_relation; ANALYZE s_relation_source; ANALYZE s_unit_context; ANALYZE s_context_span; ANALYZE s_verse_neighbor;

DO $$
DECLARE bad text;
BEGIN
  IF coalesce((SELECT v FROM s_meta WHERE k = 'format'), '') <> 'rt-m11-export-1' THEN
    RAISE EXCEPTION 'RT-GATE format: unknown export format';
  END IF;
  IF coalesce((SELECT v FROM s_meta WHERE k = 'schema_version'), '') <> '3' THEN
    RAISE EXCEPTION 'RT-GATE source-schema: source schema version % is not the reviewed version 3', (SELECT v FROM s_meta WHERE k = 'schema_version');
  END IF;
  SELECT string_agg(format('%s staged %s, digest %s', x.tbl, x.staged, d.n), '; ') INTO bad
  FROM (VALUES
      ('input_revision', (SELECT count(*) FROM s_input_revision)),
      ('analysis_unit', (SELECT count(*) FROM s_analysis_unit)),
      ('encoding_config', (SELECT count(*) FROM s_encoding_config)),
      ('retrieval_method', (SELECT count(*) FROM s_retrieval_method)),
      ('context_method', (SELECT count(*) FROM s_context_method)),
      ('classifier_config', (SELECT count(*) FROM s_classifier_config)),
      ('relation_method', (SELECT count(*) FROM s_relation_method)),
      ('analysis_run', (SELECT count(*) FROM s_analysis_run) + (SELECT count(*) FROM s_relation_run)),
      ('segment_embedding', (SELECT count(*) FROM s_embedding)),
      ('context_span', (SELECT count(*) FROM s_context_span)),
      ('unit_context', (SELECT count(*) FROM s_unit_context)),
      ('context_embedding', (SELECT count(*) FROM s_context_embedding)),
      ('similarity_candidate', (SELECT count(*) FROM s_candidate)),
      ('similarity_candidate_source', (SELECT count(*) FROM s_candidate_source)),
      ('segment_neighbor', (SELECT count(*) FROM s_verse_neighbor)),
      ('span_neighborhood', (SELECT count(*) FROM s_span_neighborhood)),
      ('pair_judgment', (SELECT count(*) FROM s_pair_judgment)),
      ('context_candidate', (SELECT count(*) FROM s_context_candidate)),
      ('passage_relation', (SELECT count(*) FROM s_relation)),
      ('relation_source', (SELECT count(*) FROM s_relation_source))) AS x(tbl, staged)
  LEFT JOIN s_digest d ON d.tbl = x.tbl
  WHERE d.n IS DISTINCT FROM x.staged;
  IF bad IS NOT NULL THEN
    RAISE EXCEPTION 'RT-GATE completeness: staged rows differ from the source digest: %', bad;
  END IF;
  IF (SELECT count(*) FROM s_digest) <> 21 THEN
    RAISE EXCEPTION 'RT-GATE completeness: the digest section has % tables, expected 21', (SELECT count(*) FROM s_digest);
  END IF;
END $$;

-- ---- G2: revisions -------------------------------------------------------------------------------------------------
CREATE TEMP TABLE c_revision ON COMMIT DROP AS
SELECT s.revision_id, s.text_version_key, s.work_key,
       r.id IS NOT NULL AS present,
       r.status, r.content_digest = s.content_digest AS digest_equal,
       tv.key = s.text_version_key AS version_equal,
       w.key = s.work_key AS work_equal,
       r.dataset_version_id = s.dataset_version_id AS dataset_version_equal,
       d.key = s.dataset_key AS dataset_equal,
       (SELECT count(*) FROM public.segment g WHERE g.revision_id = s.revision_id) AS target_segments,
       s.segment_count,
       (SELECT count(*) FROM s_analysis_unit a WHERE a.revision_id = s.revision_id) AS staged_units,
       dv.dataset_id
FROM s_input_revision s
LEFT JOIN public.text_version_revision r ON r.id = s.revision_id
LEFT JOIN public.text_version tv ON tv.id = r.text_version_id
LEFT JOIN public.work w ON w.id = tv.work_id
LEFT JOIN public.dataset_version dv ON dv.id = r.dataset_version_id
LEFT JOIN public.dataset d ON d.id = dv.dataset_id;

DO $$
DECLARE bad text;
BEGIN
  SELECT string_agg(format('%s (%s): %s', revision_id, text_version_key,
           CASE WHEN NOT present THEN 'missing in target'
                WHEN status NOT IN ('published', 'superseded') THEN 'status ' || status
                WHEN NOT digest_equal THEN 'content digest differs'
                WHEN NOT version_equal THEN 'text version key differs'
                WHEN NOT work_equal THEN 'work key differs'
                WHEN NOT dataset_version_equal THEN 'dataset version differs'
                WHEN NOT dataset_equal THEN 'dataset key differs'
                WHEN target_segments <> segment_count THEN format('target has %s segments, source %s', target_segments, segment_count)
                ELSE format('source has %s units for %s segments', staged_units, segment_count) END), '; ') INTO bad
  FROM c_revision
  WHERE NOT present OR status NOT IN ('published', 'superseded') OR NOT digest_equal OR NOT version_equal OR NOT work_equal
     OR NOT dataset_version_equal OR NOT dataset_equal OR target_segments <> segment_count OR staged_units <> segment_count;
  IF bad IS NOT NULL THEN
    RAISE EXCEPTION 'RT-GATE revision-identity: %', bad;
  END IF;
END $$;

-- ---- G3: segments (the canonical texts are exactly the texts the models read) --------------------------------------
CREATE TEMP TABLE m_unit ON COMMIT DROP AS
SELECT s.segment_id AS src_id, g.id AS dst_id, s.revision_id, s.segment_key, s.seq AS src_seq, g.seq AS dst_seq,
       s.stored_sha256, encode(sha256(convert_to(g.text, 'UTF8')), 'hex') AS dst_stored_sha256,
       s.input_sha256,
       encode(sha256(convert_to(btrim(regexp_replace(g.text, '[ \t\n\r\f]+', ' ', 'g'), ' '), 'UTF8')), 'hex') AS dst_input_sha256
FROM s_analysis_unit s
LEFT JOIN public.segment g ON g.revision_id = s.revision_id AND g.segment_key = s.segment_key;
CREATE UNIQUE INDEX ON m_unit (src_id);
ANALYZE m_unit;

DO $$
DECLARE bad text; n bigint;
BEGIN
  SELECT count(*), string_agg(format('%s:%s %s', revision_id, segment_key,
           CASE WHEN dst_id IS NULL THEN 'missing'
                WHEN dst_seq <> src_seq THEN 'seq differs'
                WHEN dst_stored_sha256 <> stored_sha256 THEN 'stored text differs'
                ELSE 'model input differs' END), '; ') FILTER (WHERE rn <= 20)
  INTO n, bad
  FROM (SELECT *, row_number() OVER (ORDER BY revision_id, src_seq) AS rn FROM m_unit
        WHERE dst_id IS NULL OR dst_seq <> src_seq OR dst_stored_sha256 <> stored_sha256 OR dst_input_sha256 <> input_sha256) x;
  IF n > 0 THEN
    RAISE EXCEPTION 'RT-GATE segment-identity: % unit(s) do not match their canonical segment (first 20): %', n, bad;
  END IF;
  IF (SELECT count(DISTINCT dst_id) FROM m_unit) <> (SELECT count(*) FROM m_unit) THEN
    RAISE EXCEPTION 'RT-GATE segment-identity: two source units map to one target segment';
  END IF;
  -- Staged rows that refer to units or spans must refer to staged ones of the same revision; the inserts below join
  -- on them, and a missing reference must stop the load, not drop a row (the digest comparison would also catch it).
  SELECT count(*) INTO n FROM s_embedding e LEFT JOIN m_unit u ON u.src_id = e.segment_id
  WHERE u.src_id IS NULL OR u.revision_id <> e.revision_id;
  IF n > 0 THEN
    RAISE EXCEPTION 'RT-GATE reference: % vector(s) refer to a unit that is not staged or of another revision', n;
  END IF;
  SELECT count(*) INTO n FROM s_context_span s LEFT JOIN s_input_revision r ON r.revision_id = s.revision_id WHERE r.revision_id IS NULL;
  IF n > 0 THEN
    RAISE EXCEPTION 'RT-GATE reference: % context span(s) belong to no staged revision', n;
  END IF;
END $$;

-- ---- G4: works ------------------------------------------------------------------------------------------------------
CREATE TEMP TABLE m_work ON COMMIT DROP AS
SELECT k.key, w.id FROM (
  SELECT target_work_key AS key FROM s_candidate UNION SELECT target_work_key FROM s_verse_neighbor
  UNION SELECT target_work_key FROM s_context_candidate UNION SELECT target_work_key FROM s_relation
  UNION SELECT work_key FROM s_input_revision) k
LEFT JOIN public.work w ON w.key = k.key;

DO $$
DECLARE bad text;
BEGIN
  SELECT string_agg(key, ', ') INTO bad FROM m_work WHERE id IS NULL;
  IF bad IS NOT NULL THEN
    RAISE EXCEPTION 'RT-GATE work-identity: no target work with key %', bad;
  END IF;
  -- Each result's target work must be the work of its target unit (true in the source; checked, not assumed).
  SELECT string_agg(DISTINCT t, ', ') INTO bad FROM (
    SELECT 'candidate' AS t FROM s_candidate c JOIN s_analysis_unit a ON a.segment_id = c.target_segment_id WHERE a.work_key <> c.target_work_key
    UNION ALL SELECT 'verse_neighbor' FROM s_verse_neighbor c JOIN s_analysis_unit a ON a.segment_id = c.target_segment_id WHERE a.work_key <> c.target_work_key
    UNION ALL SELECT 'context_candidate' FROM s_context_candidate c JOIN s_analysis_unit a ON a.segment_id = c.target_segment_id WHERE a.work_key <> c.target_work_key
    UNION ALL SELECT 'relation' FROM s_relation c JOIN s_analysis_unit a ON a.segment_id = c.target_segment_id WHERE a.work_key <> c.target_work_key) x;
  IF bad IS NOT NULL THEN
    RAISE EXCEPTION 'RT-GATE work-identity: a target work key differs from the target unit''s work in: %', bad;
  END IF;
END $$;

-- ---- G5: rights (D-094, D-121, D-131): the embeddings authorization, found again by its natural key ----------------
CREATE TEMP TABLE m_authorization ON COMMIT DROP AS
SELECT s.authorization_id AS src_id, s.dataset_key, s.use, s.decision_reference,
       (SELECT count(*) FROM public.usage_authorization ua JOIN public.dataset d ON d.id = ua.dataset_id
        WHERE d.key = s.dataset_key AND ua.use = s.use AND ua.status = 'approved' AND ua.basis = s.basis
          AND ua.decision_reference = s.decision_reference) AS matches,
       (SELECT ua.id FROM public.usage_authorization ua JOIN public.dataset d ON d.id = ua.dataset_id
        WHERE d.key = s.dataset_key AND ua.use = s.use AND ua.status = 'approved' AND ua.basis = s.basis
          AND ua.decision_reference = s.decision_reference LIMIT 1) AS dst_id,
       EXISTS (SELECT 1 FROM public.usage_verdict v JOIN public.dataset d ON d.id = v.dataset_id
               WHERE d.key = s.dataset_key AND v.use = s.use AND v.outcome = 'allowed') AS verdict_allowed
FROM s_usage_authorization_ref s;

DO $$
DECLARE bad text;
BEGIN
  IF EXISTS (SELECT 1 FROM s_input_revision r LEFT JOIN s_usage_authorization_ref a ON a.authorization_id = r.authorization_id
             WHERE a.authorization_id IS NULL OR a.use <> 'embeddings' OR a.dataset_key <> r.dataset_key) THEN
    RAISE EXCEPTION 'RT-GATE authorization: a source revision has no embeddings authorization of its own dataset';
  END IF;
  SELECT string_agg(format('%s %s "%s": %s', dataset_key, use, decision_reference,
           CASE WHEN matches = 0 THEN 'no approved authorization in the target'
                WHEN matches > 1 THEN matches || ' approved authorizations match (ambiguous)'
                ELSE 'the target verdict is not allowed' END), '; ') INTO bad
  FROM m_authorization WHERE matches <> 1 OR NOT verdict_allowed;
  IF bad IS NOT NULL THEN
    RAISE EXCEPTION 'RT-GATE authorization: %', bad;
  END IF;
END $$;

-- ---- G6: rights for the NLI results (owner decision; no authorization of NLI exists in M11) -------------------------
CREATE TEMP TABLE m_nli_authorization ON COMMIT DROP AS
SELECT c.dataset_id, current_setting('rt.nli_use') AS use,
       (SELECT count(*) FROM public.usage_authorization ua WHERE ua.dataset_id = c.dataset_id
          AND ua.use = current_setting('rt.nli_use') AND ua.status = 'approved') AS matches,
       (SELECT ua.id FROM public.usage_authorization ua WHERE ua.dataset_id = c.dataset_id
          AND ua.use = current_setting('rt.nli_use') AND ua.status = 'approved' ORDER BY ua.decided_at DESC, ua.id LIMIT 1) AS dst_id,
       EXISTS (SELECT 1 FROM public.usage_verdict v WHERE v.dataset_id = c.dataset_id
               AND v.use = current_setting('rt.nli_use') AND v.outcome = 'allowed') AS verdict_allowed
FROM (SELECT DISTINCT dataset_id FROM c_revision) c;

DO $$
DECLARE bad text;
BEGIN
  IF current_setting('rt.nli_use') = '' THEN
    RAISE EXCEPTION 'RT-GATE nli-authorization: the NLI judgments and relations need an owner decision on which use authorizes them (NLI_USE in the configuration); none was given';
  END IF;
  IF current_setting('rt.nli_use') NOT IN ('embeddings', 'llm_inference') THEN
    RAISE EXCEPTION 'RT-GATE nli-authorization: use % cannot authorize local model inference', current_setting('rt.nli_use');
  END IF;
  SELECT string_agg(format('dataset %s: %s', dataset_id,
           CASE WHEN matches = 0 THEN 'no approved ' || use || ' authorization'
                WHEN matches > 1 THEN matches || ' approved ' || use || ' authorizations (ambiguous)'
                ELSE 'the ' || use || ' verdict is not allowed' END), '; ') INTO bad
  FROM m_nli_authorization WHERE matches <> 1 OR NOT verdict_allowed;
  IF bad IS NOT NULL THEN
    RAISE EXCEPTION 'RT-GATE nli-authorization: %', bad;
  END IF;
END $$;

-- ---- Inserts (mapped ids; catalogue first, then results in dependency order) ----------------------------------------
INSERT INTO processing.input_revision (revision_id, content_digest, segment_count, scope_order, admitted_at)
SELECT revision_id, content_digest, segment_count, work_order, loaded_at FROM s_input_revision ORDER BY work_order, revision_id;

INSERT INTO processing.input_authorization (revision_id, use, authorization_id, recorded_at)
SELECT r.revision_id, 'embeddings', m.dst_id, a.read_at
FROM s_input_revision r JOIN s_usage_authorization_ref a ON a.authorization_id = r.authorization_id
JOIN m_authorization m ON m.src_id = a.authorization_id
UNION ALL
SELECT r.revision_id, n.use, n.dst_id, transaction_timestamp()
FROM c_revision r JOIN m_nli_authorization n ON n.dataset_id = r.dataset_id
WHERE n.use <> 'embeddings';

INSERT INTO processing.analysis_unit (segment_id, revision_id)
SELECT dst_id, revision_id FROM m_unit ORDER BY dst_id;

INSERT INTO embeddings.encoding_config (config_sha256, model_key, model_repository, model_revision, dimension, unit_kind, input_form,
  prompt, pooling, normalized, precision, max_sequence_length, config, created_at)
SELECT config_sha256, model_key, model_repo, model_revision, dimension,
       CASE unit_strategy WHEN 'verse' THEN 'segment' WHEN 'context-span' THEN 'context_span' END,
       input_form, prompt, pooling, normalized, dtype, max_seq_length, config, created_at
FROM s_encoding_config ORDER BY config_id;
CREATE TEMP TABLE m_config ON COMMIT DROP AS
SELECT s.config_id AS src_id, t.id AS dst_id FROM s_encoding_config s JOIN embeddings.encoding_config t ON t.config_sha256 = s.config_sha256;

INSERT INTO embeddings.retrieval_method (method_sha256, name, params, created_at)
SELECT method_sha256, name, params, created_at FROM s_retrieval_method ORDER BY method_id;
CREATE TEMP TABLE m_retrieval ON COMMIT DROP AS
SELECT s.method_id AS src_id, t.id AS dst_id FROM s_retrieval_method s JOIN embeddings.retrieval_method t ON t.method_sha256 = s.method_sha256;

INSERT INTO semantics.context_method (method_sha256, name, params, created_at)
SELECT method_sha256, name, params, created_at FROM s_context_method ORDER BY context_method_id;
CREATE TEMP TABLE m_context_method ON COMMIT DROP AS
SELECT s.context_method_id AS src_id, t.id AS dst_id FROM s_context_method s JOIN semantics.context_method t ON t.method_sha256 = s.method_sha256;

INSERT INTO semantics.classifier_config (config_sha256, model_key, model_repository, model_revision, license, labels, precision,
  max_sequence_length, config, created_at)
SELECT config_sha256, model_key, model_repo, model_revision, license, labels, dtype, max_seq_length, config, created_at
FROM s_classifier_config ORDER BY classifier_id;
CREATE TEMP TABLE m_classifier ON COMMIT DROP AS
SELECT s.classifier_id AS src_id, t.id AS dst_id FROM s_classifier_config s JOIN semantics.classifier_config t ON t.config_sha256 = s.config_sha256;

INSERT INTO semantics.relation_method (method_sha256, name, context_method_id, classifier_config_id, params, created_at)
SELECT s.method_sha256, s.name, cm.dst_id, cl.dst_id, s.params, s.created_at
FROM s_relation_method s JOIN m_context_method cm ON cm.src_id = s.context_method_id JOIN m_classifier cl ON cl.src_id = s.classifier_id
ORDER BY s.relation_method_id;
CREATE TEMP TABLE m_relation_method ON COMMIT DROP AS
SELECT s.relation_method_id AS src_id, t.id AS dst_id FROM s_relation_method s JOIN semantics.relation_method t ON t.method_sha256 = s.method_sha256;

INSERT INTO processing.analysis_run (id, kind, status, encoding_config_id, retrieval_method_id, relation_method_id, started_at,
  finished_at, rows_planned, rows_written, details, external_reference)
SELECT a.run_id, a.kind, a.status, c.dst_id, CASE WHEN a.kind = 'retrieve' THEN rt.dst_id END, NULL, a.started_at, a.finished_at,
       a.rows_planned, a.rows_written, a.details, a.bridge_run
FROM s_analysis_run a JOIN m_config c ON c.src_id = a.config_id LEFT JOIN m_retrieval rt ON rt.src_id = a.method_id
UNION ALL
SELECT a.run_id, CASE a.kind WHEN 'retrieve-context' THEN 'retrieve_context' ELSE a.kind END, a.status, c.dst_id, NULL, rm.dst_id,
       a.started_at, a.finished_at, a.rows_planned, a.rows_written, a.details, a.bridge_run
FROM s_relation_run a LEFT JOIN m_config c ON c.src_id = a.config_id JOIN m_relation_method rm ON rm.src_id = a.relation_method_id;

-- Contexts: spans become ordered references to the canonical segments of their range (no text copy).
INSERT INTO semantics.context_span (revision_id, first_sequence, last_sequence, member_count, input_sha256)
SELECT revision_id, first_seq, last_seq, verse_count, input_sha256 FROM s_context_span ORDER BY span_id;
CREATE TEMP TABLE m_span ON COMMIT DROP AS
SELECT s.span_id AS src_id, t.id AS dst_id, s.revision_id, s.first_seq, s.last_seq, s.first_segment_id, s.last_segment_id,
       s.verse_count, s.input_sha256
FROM s_context_span s JOIN semantics.context_span t
  ON t.revision_id = s.revision_id AND t.first_sequence = s.first_seq AND t.last_sequence = s.last_seq;
CREATE UNIQUE INDEX ON m_span (src_id);
ANALYZE m_span;

INSERT INTO semantics.context_span_member (context_span_id, ordinal, segment_id, revision_id)
SELECT m.dst_id, (g.seq - m.first_seq + 1)::smallint, g.id, g.revision_id
FROM m_span m JOIN public.segment g ON g.revision_id = m.revision_id AND g.seq BETWEEN m.first_seq AND m.last_seq;

DO $$
DECLARE n bigint;
BEGIN
  -- Every span: its members are the units of its range, its ends are the source's ends, and the joined rt-chars v1
  -- inputs of its members hash to the stored span input (proof that the span input needs no stored copy).
  SELECT count(*) INTO n FROM m_span m
  LEFT JOIN m_unit f ON f.src_id = m.first_segment_id LEFT JOIN m_unit l ON l.src_id = m.last_segment_id
  WHERE (SELECT count(*) FROM semantics.context_span_member x WHERE x.context_span_id = m.dst_id) <> m.verse_count
     OR f.dst_id IS DISTINCT FROM (SELECT x.segment_id FROM semantics.context_span_member x WHERE x.context_span_id = m.dst_id AND x.ordinal = 1)
     OR l.dst_id IS DISTINCT FROM (SELECT x.segment_id FROM semantics.context_span_member x WHERE x.context_span_id = m.dst_id AND x.ordinal = m.verse_count)
     OR m.input_sha256 <> (SELECT encode(sha256(convert_to(string_agg(btrim(regexp_replace(g.text, '[ \t\n\r\f]+', ' ', 'g'), ' '), ' ' ORDER BY x.ordinal), 'UTF8')), 'hex')
                           FROM semantics.context_span_member x JOIN public.segment g ON g.id = x.segment_id WHERE x.context_span_id = m.dst_id);
  IF n > 0 THEN
    RAISE EXCEPTION 'RT-GATE context-identity: % context span(s) do not match their canonical segments', n;
  END IF;
END $$;

INSERT INTO semantics.unit_context (context_method_id, segment_id, revision_id, context_span_id, units_before, units_after)
SELECT cm.dst_id, u.dst_id, u.revision_id, sp.dst_id, c.verses_before, c.verses_after
FROM s_unit_context c JOIN m_context_method cm ON cm.src_id = c.context_method_id JOIN m_unit u ON u.src_id = c.segment_id
JOIN m_span sp ON sp.src_id = c.span_id;

-- Vectors: exact float4 copies; the embedding row carries the hash of its model input.
INSERT INTO embeddings.segment_embedding (encoding_config_id, segment_id, dimension, unit_kind, input_sha256, embedding, run_id, created_at)
SELECT c.dst_id, u.dst_id, e.dimension, 'segment', u.input_sha256, e.embedding, e.run_id, e.created_at
FROM s_embedding e JOIN m_config c ON c.src_id = e.config_id JOIN m_unit u ON u.src_id = e.segment_id;

INSERT INTO embeddings.context_embedding (encoding_config_id, context_span_id, dimension, unit_kind, embedding, run_id, created_at)
SELECT c.dst_id, sp.dst_id, e.dimension, 'context_span', e.embedding, e.run_id, e.created_at
FROM s_context_embedding e JOIN m_config c ON c.src_id = e.config_id JOIN m_span sp ON sp.src_id = e.span_id;

INSERT INTO embeddings.similarity_candidate (encoding_config_id, retrieval_method_id, source_segment_id, target_segment_id, target_work_id,
  rank_in_work, overall_rank, score, run_id)
SELECT c.dst_id, rt.dst_id, s.dst_id, t.dst_id, w.id, x.rank_in_work, x.overall_rank, x.score, x.run_id
FROM s_candidate x JOIN m_config c ON c.src_id = x.config_id JOIN m_retrieval rt ON rt.src_id = x.method_id
JOIN m_unit s ON s.src_id = x.source_segment_id JOIN m_unit t ON t.src_id = x.target_segment_id JOIN m_work w ON w.key = x.target_work_key;

INSERT INTO embeddings.similarity_candidate_source (encoding_config_id, retrieval_method_id, source_segment_id, candidate_count, run_id)
SELECT c.dst_id, rt.dst_id, s.dst_id, x.candidate_count, x.run_id
FROM s_candidate_source x JOIN m_config c ON c.src_id = x.config_id JOIN m_retrieval rt ON rt.src_id = x.method_id
JOIN m_unit s ON s.src_id = x.source_segment_id;

INSERT INTO embeddings.segment_neighbor (encoding_config_id, source_segment_id, target_work_id, rank_in_work, target_segment_id, score, run_id)
SELECT c.dst_id, s.dst_id, w.id, x.gospel_rank, t.dst_id, x.score, x.run_id
FROM s_verse_neighbor x JOIN m_config c ON c.src_id = x.config_id JOIN m_unit s ON s.src_id = x.source_segment_id
JOIN m_unit t ON t.src_id = x.target_segment_id JOIN m_work w ON w.key = x.target_work_key;

INSERT INTO embeddings.span_neighborhood (context_encoding_config_id, context_method_id, context_span_id, k, mean_score, run_id)
SELECT c.dst_id, cm.dst_id, sp.dst_id, x.k, x.mean_score, x.run_id
FROM s_span_neighborhood x JOIN m_config c ON c.src_id = x.context_config_id JOIN m_context_method cm ON cm.src_id = x.context_method_id
JOIN m_span sp ON sp.src_id = x.span_id;

INSERT INTO semantics.pair_judgment (classifier_config_id, premise_context_method_id, premise_segment_id, hypothesis_segment_id,
  entailment, neutral, contradiction, run_id)
SELECT cl.dst_id, cm.dst_id, p.dst_id, h.dst_id, x.p_entailment, x.p_neutral, x.p_contradiction, x.run_id
FROM s_pair_judgment x JOIN m_classifier cl ON cl.src_id = x.classifier_id LEFT JOIN m_context_method cm ON cm.src_id = x.premise_context_method_id
JOIN m_unit p ON p.src_id = x.premise_segment_id JOIN m_unit h ON h.src_id = x.hypothesis_segment_id
ORDER BY x.judgment_id;

INSERT INTO semantics.context_candidate (encoding_config_id, relation_method_id, source_segment_id, target_segment_id, target_work_id,
  pool_rank, fused_score, verse_score, context_score, run_id)
SELECT c.dst_id, rm.dst_id, s.dst_id, t.dst_id, w.id, x.pool_rank, x.fused_score, x.verse_score, x.context_score, x.run_id
FROM s_context_candidate x JOIN m_config c ON c.src_id = x.config_id JOIN m_relation_method rm ON rm.src_id = x.relation_method_id
JOIN m_unit s ON s.src_id = x.source_segment_id JOIN m_unit t ON t.src_id = x.target_segment_id JOIN m_work w ON w.key = x.target_work_key;

INSERT INTO semantics.passage_relation (encoding_config_id, relation_method_id, source_segment_id, target_segment_id, target_work_id,
  kind, rank, fused_score, verse_score, context_score, pool_rank, evidence, run_id)
SELECT c.dst_id, rm.dst_id, s.dst_id, t.dst_id, w.id, x.kind, x.rank, x.fused_score, x.verse_score, x.context_score, x.pool_rank,
       x.evidence, x.run_id
FROM s_relation x JOIN m_config c ON c.src_id = x.config_id JOIN m_relation_method rm ON rm.src_id = x.relation_method_id
JOIN m_unit s ON s.src_id = x.source_segment_id JOIN m_unit t ON t.src_id = x.target_segment_id JOIN m_work w ON w.key = x.target_work_key;

INSERT INTO semantics.relation_source (encoding_config_id, relation_method_id, source_segment_id, similar_count, opposite_count,
  similar_examined, opposite_examined, run_id)
SELECT c.dst_id, rm.dst_id, s.dst_id, x.similar_count, x.opposite_count, x.similar_examined, x.opposite_examined, x.run_id
FROM s_relation_source x JOIN m_config c ON c.src_id = x.config_id JOIN m_relation_method rm ON rm.src_id = x.relation_method_id
JOIN m_unit s ON s.src_id = x.source_segment_id;

-- load.sh appends: CREATE TEMP TABLE t_digest ON COMMIT DROP AS <target-digest.sql>; then target-load-finish.sql.
