#!/usr/bin/env bash
# M12.1 M11 analysis transfer: verification. Version 1. READ-ONLY on both databases; writes only into WORK_DIR/verify.
#
# usage: verify.sh --config <file> [--skip-source] [--result <file>]
#
#   1. the target's canonical digest equals the export manifest's, table by table (exact preservation);
#   2. the source's canonical digest still equals the manifest (the source was not changed; skipped with --skip-source);
#   3. the target integrity checks (sql/verify-target.sql) find no violation;
#   4. the target's import record names this manifest;
#   5. semantic query parity for SAMPLE_KEYS: pgvector on the source vs real[] in the target vs the stored candidates,
#      tolerance 1e-5 (compare-parity.js; skipped with --skip-source, which also skips the source side).
. "$(dirname "$0")/common.sh"
parse_args "$@"

verify_work_dir || stop "WORK_DIR $WORK_DIR does not verify against its manifest"
pass "work directory verifies against its manifest"
out="$WORK_DIR/verify"; mkdir -p "$out"
awk -F'\t' '$1 == "digest" { print $2 "\t" $3 "\t" $4 }' "$(manifest_file)" > "$out/manifest-digest.tsv"

{ printf '%s\n' 'BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;' "SET LOCAL work_mem = '256MB';" 'COPY ('
  cat "$M11U_SQL/target-digest.sql"; printf '%s\n' ') TO STDOUT;' 'COMMIT;'; } | dst_psql -At -f - > "$out/target-digest.tsv"
check "target digest equals the manifest (21 tables, counts and SHA-256)" cmp -s "$out/manifest-digest.tsv" "$out/target-digest.tsv"
diff "$out/manifest-digest.tsv" "$out/target-digest.tsv" > "$out/target-digest.diff" || true

if [ "$M11U_SKIP_SOURCE" != 1 ]; then
  { printf '%s\n' 'BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;' "SET LOCAL work_mem = '256MB';" 'COPY ('
    cat "$M11U_SQL/source-digest.sql"; printf '%s\n' ') TO STDOUT;' 'COMMIT;'; } | src_psql -At -f - > "$out/source-digest.tsv"
  check "source digest still equals the manifest (source unchanged)" cmp -s "$out/manifest-digest.tsv" "$out/source-digest.tsv"
else
  note "source digest skipped (--skip-source)"
fi

{ printf '%s\n' 'BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;' 'COPY ('
  cat "$M11U_SQL/verify-target.sql"; printf '%s\n' ') TO STDOUT;' 'COMMIT;'; } | dst_psql -At -f - > "$out/integrity.tsv"
check "integrity checks ran (19 expected)" test "$(wc -l < "$out/integrity.tsv" | tr -d ' ')" -eq 19
while IFS=$'\t' read -r name n; do check "integrity: $name (violations $n)" test "$n" = 0; done < "$out/integrity.tsv"

check "import record names this manifest" test "$(dst_value "SELECT coalesce((SELECT manifest_sha256 FROM processing.analysis_import WHERE source_key = '$SOURCE_KEY'), '')")" = "$(manifest_sha)"

if [ -n "$SAMPLE_KEYS" ] && [ "$M11U_SKIP_SOURCE" != 1 ]; then
  src_psql -At -v sample_keys="$SAMPLE_KEYS" -f - < "$M11U_SQL/parity-source.sql" > "$out/parity-source.tsv"
  dst_psql -At -v sample_keys="$SAMPLE_KEYS" -f - < "$M11U_SQL/parity-target.sql" > "$out/parity-target.tsv"
  check "semantic query parity (tolerance 1e-5)" node "$M11U_DIR/compare-parity.js" "$out/parity-source.tsv" "$out/parity-target.tsv" 1e-5 "$out/parity.json"
else
  note "semantic parity skipped (no SAMPLE_KEYS or --skip-source)"
fi
finish
