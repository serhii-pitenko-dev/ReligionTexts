-- M12.1 isolated tests: synthetic catalogue in a disposable ReligiousTexts test database. Version 1.
-- Run as the database owner after `migrate` applied every migration. psql variable id_offset: added to the segment
-- ids (0 = the same ids as the synthetic source; any other value forces the transfer to map ids).
-- Every key, UUID and text is synthetic; nothing comes from a real store.
-- Negative-test variants (psql variables, default off): tamper_key (that segment's text differs from the source),
-- missing_work (that work's revision gets another UUID), digest_work (that revision's content digest differs),
-- auth_reference (the embeddings authorization's decision reference), duplicate_auth (1 = a second approved
-- embeddings authorization with the same reference: ambiguous), no_nli (1 = no llm_inference authorization).
\set ON_ERROR_STOP on
\if :{?tamper_key}
\else
\set tamper_key ''
\endif
\if :{?missing_work}
\else
\set missing_work ''
\endif
\if :{?digest_work}
\else
\set digest_work ''
\endif
\if :{?auth_reference}
\else
\set auth_reference 'FIXTURE-D-121 (synthetic)'
\endif
\if :{?duplicate_auth}
\else
\set duplicate_auth 0
\endif
\if :{?no_nli}
\else
\set no_nli 0
\endif
-- run-isolated-tests.sh streams fixture-texts.sql before this file (psql reads it from standard input in the container).
BEGIN;
INSERT INTO dataset (id, key, title, kind) VALUES ('0193f000-0000-7000-8000-000000000001', 'fixture-dataset', 'Synthetic fixture dataset', 'source');
INSERT INTO rights_evaluation (id, dataset_id, classification, licence, terms_url, terms_verbatim, evaluated_on, evaluator, recorded_at)
VALUES ('0193f000-0000-7000-8000-000000000002', '0193f000-0000-7000-8000-000000000001', 'verified_suitable', 'synthetic',
        'https://example.invalid/terms', 'synthetic test terms', '2026-12-01', 'fixture', '2026-12-01T00:00:00Z');
INSERT INTO dataset_version (id, dataset_id, anchor_kind, anchor_value, recorded_at, rights_evaluation_id, terms_verified_at)
VALUES ('0193f000-0000-7000-8000-000000000003', '0193f000-0000-7000-8000-000000000001', 'release', 'fixture-1',
        '2026-12-01T00:00:00Z', '0193f000-0000-7000-8000-000000000002', '2026-12-01T00:00:00Z');
-- The original-file record every imported dataset version has (the text endpoint reports it as provenance). No file exists.
INSERT INTO source_file (id, dataset_version_id, storage_key, original_name, source_url, sha256, size_bytes, media_type, retrieved_at)
VALUES ('0193f000-0000-7000-8000-000000000006', '0193f000-0000-7000-8000-000000000003', 'fixture/none', 'fixture.txt',
        'https://example.invalid/fixture.txt', encode(sha256('fixture-file'::bytea), 'hex'), 0, 'text/plain', '2026-12-01T00:00:00Z');
INSERT INTO publication (id, key, kind, title_as_published)
VALUES ('0193f000-0000-7000-8000-000000000004', 'fixture-publication', 'critical_edition', 'Synthetic fixture publication');

CREATE TEMP TABLE fx_work AS
SELECT work_key, work_order, prefix,
       ('0193f000-0000-7000-8000-00000000001' || work_order)::uuid AS work_id,
       ('0193f000-0000-7000-8000-00000000002' || work_order)::uuid AS text_version_id,
       ('0193f000-0000-7000-8000-00000000003' || work_order)::uuid AS import_run_id,
       CASE WHEN work_key = :'missing_work' THEN '0193f000-0000-7000-8000-000000000099'::uuid
            ELSE ('0193f000-0000-7000-8000-00000000004' || work_order)::uuid END AS revision_id
FROM (SELECT DISTINCT work_key, work_order, prefix FROM fx_text) w;

INSERT INTO work (id, key) SELECT work_id, work_key FROM fx_work;
INSERT INTO work_title (language, value, origin, work_id) SELECT 'en', initcap(replace(work_key, '-', ' ')), 'editorial', work_id FROM fx_work;
INSERT INTO text_version (id, key, work_id, publication_id, kind, language_tag)
SELECT text_version_id, work_key || '-v', work_id, '0193f000-0000-7000-8000-000000000004', 'edition', 'en' FROM fx_work;
INSERT INTO import_run (id, dataset_version_id, configuration_key, configuration, adapter_id, adapter_version, status, started_at)
SELECT import_run_id, '0193f000-0000-7000-8000-000000000003', 'fixture-' || work_key, '{}', 'fixture', '1', 'running', '2026-12-01T00:00:00Z' FROM fx_work;
INSERT INTO text_version_revision (id, text_version_id, dataset_version_id, import_run_id, status)
SELECT revision_id, text_version_id, '0193f000-0000-7000-8000-000000000003', import_run_id, 'importing' FROM fx_work;
INSERT INTO division (id, revision_id, ordinal, label)
SELECT 100 * w.work_order + c + :id_offset, w.revision_id, c, c::text FROM fx_work w CROSS JOIN generate_series(1, 2) c;
INSERT INTO segment (id, revision_id, division_id, seq, segment_key, label, text)
SELECT 1000 + (w.work_order - 1) * 4 + t.seq + :id_offset, w.revision_id, 100 * w.work_order + t.chapter + :id_offset, t.seq,
       t.segment_key, t.verse::text, t.text
FROM fx_text t JOIN fx_work w ON w.work_key = t.work_key;
UPDATE segment SET text = text || ' (changed)' WHERE segment_key = :'tamper_key';
UPDATE text_version_revision r SET status = 'published', published_at = '2026-12-01T01:00:00Z',
       content_digest = encode(sha256(convert_to(w.work_key || CASE WHEN w.work_key = :'digest_work' THEN '-revision-X' ELSE '-revision-1' END, 'UTF8')), 'hex')
FROM fx_work w WHERE r.id = w.revision_id;
UPDATE import_run i SET status = 'succeeded', finished_at = '2026-12-01T01:00:00Z', revision_id = w.revision_id,
       division_count = 2, segment_count = 4
FROM fx_work w WHERE i.id = w.import_run_id;
UPDATE text_version v SET current_revision_id = w.revision_id FROM fx_work w WHERE v.id = w.text_version_id;

INSERT INTO usage_verdict (dataset_id, use, outcome, reason, rights_evaluation_id, computed_at)
SELECT '0193f000-0000-7000-8000-000000000001', u, 'allowed', 'synthetic fixture', '0193f000-0000-7000-8000-000000000002', '2026-12-01T00:00:00Z'
FROM unnest(ARRAY['local_storage', 'private_reading', 'embeddings', 'llm_inference']) u;
INSERT INTO usage_authorization (id, dataset_id, rights_evaluation_id, use, status, basis, decision_reference, decided_at) VALUES
  ('0193f000-0000-7000-8000-000000000051', '0193f000-0000-7000-8000-000000000001', '0193f000-0000-7000-8000-000000000002',
   'embeddings', 'approved', 'owner_decision', :'auth_reference', '2026-12-08T10:00:00Z'),
  ('0193f000-0000-7000-8000-000000000052', '0193f000-0000-7000-8000-000000000001', '0193f000-0000-7000-8000-000000000002',
   'llm_inference', 'approved', 'owner_decision', 'FIXTURE-NLI (synthetic)', '2026-12-24T10:00:00Z');
DELETE FROM usage_authorization WHERE use = 'llm_inference' AND :no_nli = 1;
-- One current evaluation per dataset: the first is superseded before the second is recorded.
UPDATE rights_evaluation SET superseded_at = '2026-12-02T00:00:00Z' WHERE id = '0193f000-0000-7000-8000-000000000002' AND :duplicate_auth = 1;
INSERT INTO rights_evaluation (id, dataset_id, classification, licence, terms_url, terms_verbatim, evaluated_on, evaluator, recorded_at)
SELECT '0193f000-0000-7000-8000-000000000005', '0193f000-0000-7000-8000-000000000001', 'verified_suitable', 'synthetic',
       'https://example.invalid/terms-2', 'synthetic test terms 2', '2026-12-02', 'fixture', '2026-12-02T00:00:00Z' WHERE :duplicate_auth = 1;
INSERT INTO usage_authorization (id, dataset_id, rights_evaluation_id, use, status, basis, decision_reference, decided_at)
SELECT '0193f000-0000-7000-8000-000000000053', '0193f000-0000-7000-8000-000000000001', '0193f000-0000-7000-8000-000000000005',
       'embeddings', 'approved', 'owner_decision', :'auth_reference', '2026-12-09T10:00:00Z' WHERE :duplicate_auth = 1;
COMMIT;
