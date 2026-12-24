-- M12.1 semantic query parity, SOURCE side (pgvector). Version 1. Read-only.
--
-- For every sample unit (psql variable sample_keys: "<revision uuid>:<segment_key>,...") and every segment ("verse")
-- configuration: the exact cosine top 10 in each other work, as M11's retrieval method defines it (1 - pgvector cosine
-- distance; ties by target key here, because numeric ids differ between the stores). Output rows:
--   source | config_sha256 | source key | target work key | rank | target key | score (float8 text)

\set ON_ERROR_STOP on
SET extra_float_digits = 1;
BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;
COPY (
  WITH s AS (
    SELECT a.segment_id, a.revision_id::text || ':' || a.segment_key AS nk, a.work_key
    FROM analysis_unit a WHERE a.revision_id::text || ':' || a.segment_key = ANY (string_to_array(:'sample_keys', ','))),
  e AS (
    SELECT config_id, segment_id, embedding::real[] AS v FROM embedding_1024
    UNION ALL SELECT config_id, segment_id, embedding::real[] FROM embedding_1536
    UNION ALL SELECT config_id, segment_id, embedding::real[] FROM embedding_384),
  scored AS (
    SELECT c.config_sha256, s.nk, t.work_key, t.revision_id::text || ':' || t.segment_key AS tnk,
           1 - (se.v::vector <=> te.v::vector) AS score
    FROM s
    JOIN encoding_config c ON c.unit_strategy = 'verse'
    JOIN e se ON se.config_id = c.config_id AND se.segment_id = s.segment_id
    JOIN e te ON te.config_id = c.config_id
    JOIN analysis_unit t ON t.segment_id = te.segment_id AND t.work_key <> s.work_key),
  ranked AS (
    SELECT *, row_number() OVER (PARTITION BY config_sha256, nk, work_key ORDER BY score DESC, tnk COLLATE "C") AS rank FROM scored)
  SELECT 'source', config_sha256, nk, work_key, rank, tnk, score FROM ranked WHERE rank <= 10
  ORDER BY config_sha256, nk, work_key, rank
) TO STDOUT;
COMMIT;
