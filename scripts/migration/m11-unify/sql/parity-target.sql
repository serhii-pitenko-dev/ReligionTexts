-- M12.1 semantic query parity, TARGET side (plain PostgreSQL, no pgvector). Version 1. Read-only.
--
-- The same question as parity-source.sql over embeddings.segment_embedding (real[]): true cosine in double precision
-- (the vectors are float4 and not all of unit length, so no dot-product shortcut), top 10 in each other work; and the
-- stored M11 candidates of the same sample units. Output rows:
--   computed | stored, config_sha256, source key, target work key, rank, target key, score (float8 text)
-- This proves that the unified store answers the M11 similarity question without the extension and without a model.

\set ON_ERROR_STOP on
SET extra_float_digits = 1;
BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;
COPY (
  WITH u AS (
    SELECT a.segment_id, a.revision_id::text || ':' || g.segment_key AS nk, tv.work_id
    FROM processing.analysis_unit a JOIN public.segment g ON g.id = a.segment_id
    JOIN public.text_version_revision r ON r.id = a.revision_id JOIN public.text_version tv ON tv.id = r.text_version_id),
  s AS (SELECT * FROM u WHERE nk = ANY (string_to_array(:'sample_keys', ','))),
  e AS (
    SELECT e.encoding_config_id, e.segment_id, e.embedding AS v,
           sqrt((SELECT sum(x::float8 * x::float8) FROM unnest(e.embedding) AS z(x))) AS norm
    FROM embeddings.segment_embedding e),
  scored AS (
    SELECT c.config_sha256, s.nk, w.key AS work_key, t.nk AS tnk,
           (SELECT sum(a::float8 * b::float8) FROM unnest(se.v, te.v) AS z(a, b)) / (se.norm * te.norm) AS score
    FROM s
    JOIN embeddings.encoding_config c ON c.unit_kind = 'segment'
    JOIN e se ON se.encoding_config_id = c.id AND se.segment_id = s.segment_id
    JOIN e te ON te.encoding_config_id = c.id
    JOIN u t ON t.segment_id = te.segment_id AND t.work_id <> s.work_id
    JOIN public.work w ON w.id = t.work_id),
  ranked AS (
    SELECT *, row_number() OVER (PARTITION BY config_sha256, nk, work_key ORDER BY score DESC, tnk COLLATE "C") AS rank FROM scored)
  SELECT 'computed', config_sha256, nk, work_key, rank, tnk, score FROM ranked WHERE rank <= 10
  UNION ALL
  SELECT 'stored', c.config_sha256, s.nk, w.key, x.rank_in_work, t.nk, x.score
  FROM embeddings.similarity_candidate x JOIN embeddings.encoding_config c ON c.id = x.encoding_config_id
  JOIN s ON s.segment_id = x.source_segment_id JOIN u t ON t.segment_id = x.target_segment_id JOIN public.work w ON w.id = x.target_work_id
  ORDER BY 1, 2, 3, 4, 5
) TO STDOUT;
COMMIT;
