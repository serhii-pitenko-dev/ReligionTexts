-- ReligiousTexts backup scripts, version 1 (M08, Bridge run 20261120-004; first used in run 20261120-003): READ-ONLY
-- extraction of the release-corpus facts of one database. Writes nothing: everything runs in one READ ONLY transaction.
-- Version 1 adds authorization restatements and the manuscript records (holdings and production date claims).
-- usage: psql -X -At -d <db> < release-facts.sql  → one JSON document on stdout.
BEGIN TRANSACTION READ ONLY;
WITH cur AS (
  SELECT tv.id AS tv_id, tv.key AS version_key, tv.kind, tv.language_tag, w.key AS work_key, p.key AS publication_key,
         p.kind AS publication_kind, p.title_as_published, wi.key AS witness_key, wi.siglum, wi.siglum_system,
         wi.designation, r.id AS revision_id, r.status, r.content_digest, r.published_at, r.publication_decision,
         d.key AS dataset_key, d.title AS dataset_title, dv.anchor_kind, dv.anchor_value,
         ir.adapter_id, ir.adapter_version, ir.configuration_key, ir.configuration->>'contentDigestMethod' AS digest_method,
         ir.division_count, ir.segment_count
  FROM text_version tv
  JOIN work w ON w.id = tv.work_id
  JOIN publication p ON p.id = tv.publication_id
  LEFT JOIN witness wi ON wi.id = tv.witness_id
  JOIN text_version_revision r ON r.id = tv.current_revision_id
  JOIN dataset_version dv ON dv.id = r.dataset_version_id
  JOIN dataset d ON d.id = dv.dataset_id
  JOIN import_run ir ON ir.id = r.import_run_id
)
SELECT json_build_object(
  'database', current_database(),
  'migrations', (SELECT json_build_object('count', count(*), 'last', max(migration_id)) FROM "__EFMigrationsHistory"),
  'works', (SELECT json_agg(w.key ORDER BY w.key) FROM work w),
  'versions', (SELECT json_agg(json_build_object(
      'key', c.version_key, 'kind', c.kind, 'language', c.language_tag, 'work', c.work_key,
      'publication', c.publication_key, 'publicationKind', c.publication_kind, 'titleAsPublished', c.title_as_published,
      'witness', c.witness_key, 'siglum', c.siglum, 'siglumSystem', c.siglum_system, 'designation', c.designation,
      'revision', c.revision_id, 'status', c.status, 'contentDigest', c.content_digest, 'publishedAt', c.published_at,
      'publicationDecision', c.publication_decision,
      'dataset', c.dataset_key, 'datasetTitle', c.dataset_title, 'anchor', c.anchor_kind || ':' || c.anchor_value,
      'adapter', c.adapter_id || ' ' || c.adapter_version, 'profile', c.configuration_key, 'digestMethod', c.digest_method,
      'divisions', (SELECT count(*) FROM division dd WHERE dd.revision_id = c.revision_id),
      'segments', (SELECT count(*) FROM segment s WHERE s.revision_id = c.revision_id),
      'characters', (SELECT json_agg(json_build_object('layer', cc.reading_layer, 'method', cc.method || ' v' || cc.method_version, 'count', cc.character_count, 'segments', cc.segment_count)) FROM revision_character_count cc WHERE cc.revision_id = c.revision_id),
      'coverage', (SELECT json_agg(json_build_object('kind', rc.kind, 'summary', rc.summary) ORDER BY rc.kind) FROM revision_coverage rc WHERE rc.revision_id = c.revision_id),
      'attestations', (SELECT json_object_agg(x.status, x.n ORDER BY x.status) FROM (SELECT a.status, count(*) n FROM witness_attestation a WHERE a.revision_id = c.revision_id GROUP BY a.status) x),
      'loci', (SELECT count(DISTINCT a.locus) FROM witness_attestation a WHERE a.revision_id = c.revision_id),
      'revisionsOfVersion', (SELECT json_agg(json_build_object('id', r2.id, 'status', r2.status, 'digest', left(r2.content_digest, 16)) ORDER BY r2.published_at NULLS LAST, r2.id) FROM text_version_revision r2 WHERE r2.text_version_id = c.tv_id),
      'sourceFiles', (SELECT json_agg(json_build_object('sha256', sf.sha256, 'bytes', sf.size_bytes, 'name', sf.original_name, 'url', sf.source_url, 'retrievedAt', sf.retrieved_at)) FROM source_file sf JOIN text_version_revision r3 ON r3.dataset_version_id = sf.dataset_version_id WHERE r3.id = c.revision_id),
      'authorizations', (SELECT json_agg(json_build_object('use', ua.use, 'status', ua.status, 'reference', ua.decision_reference, 'decidedAt', ua.decided_at, 'revokedAt', ua.revoked_at, 'supersededAt', ua.superseded_at, 'restates', ua.restates_id) ORDER BY ua.use, ua.decided_at, ua.id) FROM usage_authorization ua JOIN dataset d2 ON d2.id = ua.dataset_id WHERE d2.key = c.dataset_key),
      'verdictsAllowed', (SELECT json_agg(uv.use ORDER BY uv.use) FROM usage_verdict uv JOIN dataset d3 ON d3.id = uv.dataset_id WHERE d3.key = c.dataset_key AND uv.outcome = 'allowed'),
      'licence', (SELECT re.licence FROM rights_evaluation re JOIN dataset d4 ON d4.id = re.dataset_id WHERE d4.key = c.dataset_key AND re.superseded_at IS NULL ORDER BY re.recorded_at DESC LIMIT 1)
    ) ORDER BY c.kind, c.work_key, c.version_key) FROM cur c),
  'witnessRecords', (SELECT json_agg(json_build_object(
      'witness', wi.key, 'siglum', wi.siglum,
      'holdings', (SELECT json_agg(json_build_object('key', h.key, 'position', h.position, 'extent', h.extent, 'institution', h.institution,
          'place', h.place, 'shelfmark', h.shelfmark, 'contents', h.contents, 'level', h.verification_level, 'checkedOn', h.checked_on,
          'citations', (SELECT json_agg(json_build_object('reference', br.key, 'locator', hc.locator, 'quotation', hc.quotation) ORDER BY hc.position)
                        FROM witness_holding_citation hc JOIN bibliographic_reference br ON br.id = hc.bibliographic_reference_id WHERE hc.witness_holding_id = h.id))
          ORDER BY h.position) FROM witness_holding h WHERE h.witness_id = wi.id),
      'dateClaims', (SELECT json_agg(json_build_object('key', dc.key, 'event', dc.event_type, 'kind', dc.date_kind, 'earliest', dc.earliest_year,
          'latest', dc.latest_year, 'precision', dc.precision, 'circa', dc.circa, 'expression', dc.source_expression, 'claimType', dc.claim_type,
          'basis', dc.basis, 'status', dc.status, 'level', dc.verification_level, 'checkedOn', dc.checked_on,
          'citations', (SELECT json_agg(json_build_object('reference', br.key, 'locator', c2.locator, 'quotation', c2.quotation) ORDER BY c2.position)
                        FROM witness_date_citation c2 JOIN bibliographic_reference br ON br.id = c2.bibliographic_reference_id WHERE c2.witness_date_claim_id = dc.id))
          ORDER BY dc.key) FROM witness_date_claim dc WHERE dc.witness_id = wi.id)
    ) ORDER BY wi.key) FROM witness wi),
  'totals', json_build_object(
    'textVersions', (SELECT count(*) FROM text_version),
    'revisions', (SELECT json_object_agg(s.status, s.n ORDER BY s.status) FROM (SELECT status, count(*) n FROM text_version_revision GROUP BY status) s),
    'segments', (SELECT count(*) FROM segment),
    'attestations', (SELECT count(*) FROM witness_attestation),
    'sourceFiles', (SELECT count(*) FROM source_file),
    'sourceFileBytes', (SELECT sum(size_bytes) FROM source_file),
    'witnessHoldings', (SELECT count(*) FROM witness_holding),
    'witnessDateClaims', (SELECT count(*) FROM witness_date_claim),
    'bibliographicReferences', (SELECT count(*) FROM bibliographic_reference),
    'usageAuthorizations', (SELECT json_object_agg(s.status, s.n ORDER BY s.status) FROM (SELECT status, count(*) n FROM usage_authorization GROUP BY status) s))
);
COMMIT;
