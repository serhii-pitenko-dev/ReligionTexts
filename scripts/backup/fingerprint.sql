-- ReligiousTexts backup scripts, version 1 (M08, Bridge run 20261120-004; first used in run 20261120-003): READ-ONLY
-- stable fingerprint of a whole ReligiousTexts database, for comparing a backup source with its restore. Writes nothing
-- (one READ ONLY transaction).
-- Every table of schema public, found dynamically (none is left out): its row count and the MD5 of its rows as text,
-- sorted by that text under collation "C". Then the schema itself: columns, constraints, indexes, triggers, functions,
-- and every sequence's state. Output lines: kind|name|count|md5 (stable for the same PostgreSQL version and settings).
-- usage: psql -X -q -At -d <db> -f fingerprint.sql   (or < fingerprint.sql)
\pset tuples_only on
\pset format unaligned
\pset fieldsep '|'
SET TimeZone = 'UTC';
SET DateStyle = 'ISO, YMD';
SET IntervalStyle = 'postgres';
SET extra_float_digits = 1;
BEGIN TRANSACTION ISOLATION LEVEL REPEATABLE READ READ ONLY;
SELECT format($q$SELECT 'table', %L, count(*), md5(coalesce(string_agg(t::text, E'\n' ORDER BY t::text COLLATE "C"), '')) FROM %I.%I t;$q$,
              c.relname, n.nspname, c.relname)
FROM pg_class c JOIN pg_namespace n ON n.oid = c.relnamespace
WHERE n.nspname = 'public' AND c.relkind IN ('r', 'p')
ORDER BY c.relname COLLATE "C" \gexec
SELECT 'schema', 'columns', count(*), md5(string_agg(x, E'\n' ORDER BY x COLLATE "C")) FROM (
  SELECT table_name || '.' || column_name || ':' || data_type || ':' || is_nullable || ':' || coalesce(column_default, '') || ':' || coalesce(character_maximum_length::text, '') AS x
  FROM information_schema.columns WHERE table_schema = 'public') s;
SELECT 'schema', 'constraints', count(*), md5(string_agg(x, E'\n' ORDER BY x COLLATE "C")) FROM (
  SELECT cl.relname || '.' || co.conname || ':' || pg_get_constraintdef(co.oid) AS x
  FROM pg_constraint co JOIN pg_class cl ON cl.oid = co.conrelid JOIN pg_namespace n ON n.oid = cl.relnamespace WHERE n.nspname = 'public') s;
SELECT 'schema', 'indexes', count(*), md5(string_agg(indexdef, E'\n' ORDER BY indexdef COLLATE "C")) FROM pg_indexes WHERE schemaname = 'public';
SELECT 'schema', 'triggers', count(*), md5(coalesce(string_agg(x, E'\n' ORDER BY x COLLATE "C"), '')) FROM (
  SELECT pg_get_triggerdef(t.oid) AS x FROM pg_trigger t JOIN pg_class cl ON cl.oid = t.tgrelid JOIN pg_namespace n ON n.oid = cl.relnamespace
  WHERE n.nspname = 'public' AND NOT t.tgisinternal) s;
SELECT 'schema', 'functions', count(*), md5(coalesce(string_agg(x, E'\n' ORDER BY x COLLATE "C"), '')) FROM (
  SELECT pg_get_functiondef(p.oid) AS x FROM pg_proc p JOIN pg_namespace n ON n.oid = p.pronamespace WHERE n.nspname = 'public') s;
SELECT 'schema', 'extensions', count(*), string_agg(extname || ' ' || extversion, ', ' ORDER BY extname) FROM pg_extension;
SELECT 'sequence', sequencename, coalesce(last_value, 0), 'last_value' FROM pg_sequences WHERE schemaname = 'public' ORDER BY sequencename COLLATE "C";
COMMIT;
