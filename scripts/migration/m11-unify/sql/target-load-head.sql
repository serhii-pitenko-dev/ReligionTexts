-- M12.1 M11 analysis transfer: target load, part 1 of 3 (session, transaction, staging tables). Version 1.
--
-- load.sh streams: this file; "COPY s_<section> FROM STDIN;" + the export section + "\." for every section;
-- target-load-tail.sql; "CREATE TEMP TABLE t_digest AS" + target-digest.sql; target-load-finish.sql. One psql session,
-- ON_ERROR_STOP, ONE transaction: any failure, interruption or lost connection rolls everything back, and nothing is
-- written until the final COMMIT. Staging tables are temporary (not WAL-logged) and dropped at commit.
--
-- psql variables (set by load.sh with -v): source_key, manifest_sha256, nli_use, commit ('true' or 'false' = rehearsal
-- that rolls back), pause_seconds (test hook: sleep before the commit decision; 0 normally).

\set ON_ERROR_STOP on
SET client_encoding = 'UTF8';
SET DateStyle = 'ISO, YMD';
SET TimeZone = 'UTC';
SET IntervalStyle = 'postgres';
SET extra_float_digits = 1;
SET lock_timeout = '10s';
SET work_mem = '256MB';
SET maintenance_work_mem = '256MB';
SET application_name = 'rt-m11-unify-load';

BEGIN ISOLATION LEVEL READ COMMITTED;

SELECT set_config('rt.source_key', :'source_key', true),
       set_config('rt.manifest_sha256', :'manifest_sha256', true),
       set_config('rt.nli_use', :'nli_use', true);

CREATE TEMP TABLE s_meta (k text PRIMARY KEY, v text) ON COMMIT DROP;
CREATE TEMP TABLE s_usage_authorization_ref (authorization_id uuid, dataset_key text, use text, status text, basis text,
  decision_reference text, decided_at timestamptz, verdict_outcome text, read_at timestamptz) ON COMMIT DROP;
CREATE TEMP TABLE s_input_revision (revision_id uuid, text_version_key text, work_key text, work_order smallint, language text,
  dataset_key text, dataset_version_id uuid, content_digest text, published_at timestamptz, segment_count int,
  authorization_id uuid, loaded_at timestamptz) ON COMMIT DROP;
CREATE TEMP TABLE s_analysis_unit (segment_id bigint, revision_id uuid, work_key text, segment_key text, seq int, language text,
  stored_sha256 text, input_sha256 text) ON COMMIT DROP;
CREATE TEMP TABLE s_encoding_config (config_id smallint, config_sha256 text, model_key text, model_repo text, model_revision text,
  dimension int, unit_strategy text, input_form text, prompt text, pooling text, normalized boolean, dtype text,
  max_seq_length int, config jsonb, created_at timestamptz) ON COMMIT DROP;
CREATE TEMP TABLE s_retrieval_method (method_id smallint, method_sha256 text, name text, params jsonb, created_at timestamptz) ON COMMIT DROP;
CREATE TEMP TABLE s_context_method (context_method_id smallint, method_sha256 text, name text, params jsonb, created_at timestamptz) ON COMMIT DROP;
CREATE TEMP TABLE s_classifier_config (classifier_id smallint, config_sha256 text, model_key text, model_repo text,
  model_revision text, license text, labels text[], dtype text, max_seq_length int, config jsonb, created_at timestamptz) ON COMMIT DROP;
CREATE TEMP TABLE s_relation_method (relation_method_id smallint, method_sha256 text, name text, context_method_id smallint,
  classifier_id smallint, params jsonb, created_at timestamptz) ON COMMIT DROP;
CREATE TEMP TABLE s_analysis_run (run_id uuid, kind text, config_id smallint, method_id smallint, status text,
  started_at timestamptz, finished_at timestamptz, bridge_run text, rows_planned int, rows_written int, details jsonb) ON COMMIT DROP;
CREATE TEMP TABLE s_relation_run (run_id uuid, kind text, config_id smallint, relation_method_id smallint, status text,
  started_at timestamptz, finished_at timestamptz, bridge_run text, rows_planned int, rows_written int, details jsonb) ON COMMIT DROP;
CREATE TEMP TABLE s_embedding (config_id smallint, dimension int, segment_id bigint, revision_id uuid, run_id uuid,
  embedding real[], created_at timestamptz) ON COMMIT DROP;
CREATE TEMP TABLE s_context_span (span_id bigint, revision_id uuid, first_seq int, last_seq int, first_segment_id bigint,
  last_segment_id bigint, verse_count int, input_sha256 text) ON COMMIT DROP;
CREATE TEMP TABLE s_unit_context (context_method_id smallint, segment_id bigint, span_id bigint, verses_before int,
  verses_after int) ON COMMIT DROP;
CREATE TEMP TABLE s_context_embedding (config_id smallint, dimension int, span_id bigint, run_id uuid, embedding real[],
  created_at timestamptz) ON COMMIT DROP;
CREATE TEMP TABLE s_candidate (config_id smallint, method_id smallint, source_segment_id bigint, target_segment_id bigint,
  target_work_key text, rank_in_work smallint, overall_rank smallint, score double precision, run_id uuid) ON COMMIT DROP;
CREATE TEMP TABLE s_candidate_source (config_id smallint, method_id smallint, source_segment_id bigint, candidate_count int,
  run_id uuid) ON COMMIT DROP;
CREATE TEMP TABLE s_verse_neighbor (config_id smallint, source_segment_id bigint, target_work_key text, gospel_rank smallint,
  target_segment_id bigint, score double precision, run_id uuid) ON COMMIT DROP;
CREATE TEMP TABLE s_span_neighborhood (context_config_id smallint, context_method_id smallint, span_id bigint, k smallint,
  mean_score double precision, run_id uuid) ON COMMIT DROP;
CREATE TEMP TABLE s_pair_judgment (judgment_id bigint, classifier_id smallint, premise_context_method_id smallint,
  premise_segment_id bigint, hypothesis_segment_id bigint, p_entailment real, p_neutral real, p_contradiction real,
  run_id uuid) ON COMMIT DROP;
CREATE TEMP TABLE s_context_candidate (config_id smallint, relation_method_id smallint, source_segment_id bigint,
  target_segment_id bigint, target_work_key text, pool_rank smallint, fused_score double precision, verse_score double precision,
  context_score double precision, run_id uuid) ON COMMIT DROP;
CREATE TEMP TABLE s_relation (config_id smallint, relation_method_id smallint, source_segment_id bigint, target_segment_id bigint,
  target_work_key text, kind text, rank smallint, fused_score double precision, verse_score double precision,
  context_score double precision, pool_rank smallint, evidence jsonb, run_id uuid) ON COMMIT DROP;
CREATE TEMP TABLE s_relation_source (config_id smallint, relation_method_id smallint, source_segment_id bigint,
  similar_count int, opposite_count int, similar_examined int, opposite_examined int, run_id uuid) ON COMMIT DROP;
CREATE TEMP TABLE s_digest (tbl text PRIMARY KEY, n bigint, sha text) ON COMMIT DROP;
