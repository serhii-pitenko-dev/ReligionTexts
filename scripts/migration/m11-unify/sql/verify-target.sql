-- M12.1 M11 analysis transfer: post-load integrity checks of the TARGET. Version 1. Read-only.
--
-- One row per check: name, number of violating rows. Every count must be 0 (verify.sh). Foreign keys and check
-- constraints already enforce references, dimensions, ranges and vector validity; these checks cover what a foreign
-- key cannot express (lineage of runs, work membership, context arithmetic, rights records). Each held in the M11
-- source too (evidence/inventory/run-consistency.txt of run 20261224-001).

SELECT check_name, violations FROM (
  SELECT 'segment_embedding run is an encode run of its configuration' AS check_name, count(*) AS violations
  FROM embeddings.segment_embedding e JOIN processing.analysis_run r ON r.id = e.run_id
  WHERE r.kind <> 'encode' OR r.encoding_config_id <> e.encoding_config_id
  UNION ALL
  SELECT 'context_embedding run is an encode run of its configuration', count(*)
  FROM embeddings.context_embedding e JOIN processing.analysis_run r ON r.id = e.run_id
  WHERE r.kind <> 'encode' OR r.encoding_config_id <> e.encoding_config_id
  UNION ALL
  SELECT 'segment vectors only under segment configurations, context vectors under context configurations', count(*)
  FROM (SELECT encoding_config_id, unit_kind FROM embeddings.segment_embedding
        UNION ALL SELECT encoding_config_id, unit_kind FROM embeddings.context_embedding) e
  JOIN embeddings.encoding_config c ON c.id = e.encoding_config_id WHERE c.unit_kind <> e.unit_kind
  UNION ALL
  SELECT 'similarity_candidate run is a retrieve run of its configuration and method', count(*)
  FROM embeddings.similarity_candidate x JOIN processing.analysis_run r ON r.id = x.run_id
  WHERE r.kind <> 'retrieve' OR r.encoding_config_id <> x.encoding_config_id OR r.retrieval_method_id <> x.retrieval_method_id
  UNION ALL
  SELECT 'similarity_candidate_source run is a retrieve run of its configuration and method', count(*)
  FROM embeddings.similarity_candidate_source x JOIN processing.analysis_run r ON r.id = x.run_id
  WHERE r.kind <> 'retrieve' OR r.encoding_config_id <> x.encoding_config_id OR r.retrieval_method_id <> x.retrieval_method_id
  UNION ALL
  SELECT 'context_candidate run is a retrieve_context run of its configuration and method', count(*)
  FROM semantics.context_candidate x JOIN processing.analysis_run r ON r.id = x.run_id
  WHERE r.kind <> 'retrieve_context' OR r.encoding_config_id <> x.encoding_config_id OR r.relation_method_id <> x.relation_method_id
  UNION ALL
  SELECT 'pair_judgment run is a judge run', count(*)
  FROM semantics.pair_judgment x JOIN processing.analysis_run r ON r.id = x.run_id WHERE r.kind <> 'judge'
  UNION ALL
  SELECT 'passage_relation run is a relate run of its configuration and method', count(*)
  FROM semantics.passage_relation x JOIN processing.analysis_run r ON r.id = x.run_id
  WHERE r.kind <> 'relate' OR r.encoding_config_id <> x.encoding_config_id OR r.relation_method_id <> x.relation_method_id
  UNION ALL
  SELECT 'relation_source run is a relate run of its configuration and method', count(*)
  FROM semantics.relation_source x JOIN processing.analysis_run r ON r.id = x.run_id
  WHERE r.kind <> 'relate' OR r.encoding_config_id <> x.encoding_config_id OR r.relation_method_id <> x.relation_method_id
  UNION ALL
  SELECT 'segment_neighbor run is a neighbors run of its configuration', count(*)
  FROM embeddings.segment_neighbor x JOIN processing.analysis_run r ON r.id = x.run_id
  WHERE r.kind <> 'neighbors' OR r.encoding_config_id <> x.encoding_config_id
  UNION ALL
  SELECT 'span_neighborhood run is a neighbors run of the same model', count(*)
  FROM embeddings.span_neighborhood x JOIN processing.analysis_run r ON r.id = x.run_id
  JOIN embeddings.encoding_config rc ON rc.id = r.encoding_config_id JOIN embeddings.encoding_config xc ON xc.id = x.context_encoding_config_id
  WHERE r.kind <> 'neighbors' OR rc.model_key <> xc.model_key OR xc.unit_kind <> 'context_span'
  UNION ALL
  SELECT 'results compare only segment configurations', count(*)
  FROM (SELECT encoding_config_id FROM embeddings.similarity_candidate UNION SELECT encoding_config_id FROM semantics.context_candidate
        UNION SELECT encoding_config_id FROM semantics.passage_relation UNION SELECT encoding_config_id FROM embeddings.segment_neighbor) x
  JOIN embeddings.encoding_config c ON c.id = x.encoding_config_id WHERE c.unit_kind <> 'segment'
  UNION ALL
  SELECT 'every result target lies in another work, which is the target''s own work', count(*)
  FROM (SELECT source_segment_id, target_segment_id, target_work_id FROM embeddings.similarity_candidate
        UNION ALL SELECT source_segment_id, target_segment_id, target_work_id FROM semantics.context_candidate
        UNION ALL SELECT source_segment_id, target_segment_id, target_work_id FROM semantics.passage_relation
        UNION ALL SELECT source_segment_id, target_segment_id, target_work_id FROM embeddings.segment_neighbor) x
  JOIN public.segment s ON s.id = x.source_segment_id JOIN public.text_version_revision sr ON sr.id = s.revision_id
  JOIN public.text_version sv ON sv.id = sr.text_version_id
  JOIN public.segment t ON t.id = x.target_segment_id JOIN public.text_version_revision tr ON tr.id = t.revision_id
  JOIN public.text_version tv ON tv.id = tr.text_version_id
  WHERE tv.work_id <> x.target_work_id OR sv.work_id = tv.work_id
  UNION ALL
  SELECT 'context members are consecutive segments of the span range', count(*)
  FROM semantics.context_span_member m JOIN semantics.context_span s ON s.id = m.context_span_id
  JOIN public.segment g ON g.id = m.segment_id
  WHERE g.seq <> s.first_sequence + m.ordinal - 1
  UNION ALL
  SELECT 'unit context: the unit is a member and the side counts match its position', count(*)
  FROM semantics.unit_context c JOIN semantics.context_span s ON s.id = c.context_span_id
  LEFT JOIN semantics.context_span_member m ON m.context_span_id = s.id AND m.segment_id = c.segment_id
  WHERE m.ordinal IS NULL OR c.units_before <> m.ordinal - 1 OR c.units_after <> s.member_count - m.ordinal
  UNION ALL
  SELECT 'every admitted revision has an embeddings authorization record', count(*)
  FROM processing.input_revision r
  WHERE NOT EXISTS (SELECT 1 FROM processing.input_authorization a WHERE a.revision_id = r.revision_id AND a.use = 'embeddings')
  UNION ALL
  SELECT 'every authorization record names an approved authorization of the revision''s dataset', count(*)
  FROM processing.input_authorization a JOIN public.usage_authorization ua ON ua.id = a.authorization_id
  JOIN public.text_version_revision r ON r.id = a.revision_id JOIN public.dataset_version dv ON dv.id = r.dataset_version_id
  WHERE ua.dataset_id <> dv.dataset_id OR ua.use <> a.use OR ua.status <> 'approved'
  UNION ALL
  SELECT 'every admitted revision still has its admitted content digest and segment count', count(*)
  FROM processing.input_revision i JOIN public.text_version_revision r ON r.id = i.revision_id
  WHERE r.content_digest IS DISTINCT FROM i.content_digest
     OR (SELECT count(*) FROM public.segment g WHERE g.revision_id = i.revision_id) <> i.segment_count
     OR (SELECT count(*) FROM processing.analysis_unit u WHERE u.revision_id = i.revision_id) <> i.segment_count
  UNION ALL
  SELECT 'one import record per source', count(*) - count(DISTINCT source_key) FROM processing.analysis_import
) c
ORDER BY check_name
