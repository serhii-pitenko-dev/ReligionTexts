#!/usr/bin/env bash
# M12.1 M11 analysis transfer: API parity sweep. Version 1. Read-only: one read-only query on the target database for
# the passage list, then HTTP GET only.
#
# usage: api-sweep.sh --config <file> --out <dir> [--result <file>]
#
# The configuration adds SWEEP_A_URL (the reference API, e.g. the stand on the M11 reader) and SWEEP_B_URL (the API on
# the unified analysis schemas). For every analysis unit of the target database (text version key and segment key, in
# revision scope order and sequence) both APIs are asked GET /api/text-versions/{key}/similar?segment={segment}; the
# check is that both answer 200 and that the two bodies are byte-identical. Writes passages.tsv, results.tsv and the
# bodies of the first 20 differences into a new <dir>.
. "$(dirname "$0")/common.sh"
parse_args "$@"
OUT=$M11U_OUT
[ -n "$OUT" ] || stop "--out <dir> is required"
[ -e "$OUT" ] && stop "$OUT exists"
[ -n "${SWEEP_A_URL:-}" ] && [ -n "${SWEEP_B_URL:-}" ] || stop "SWEEP_A_URL and SWEEP_B_URL must be set in the configuration"
mkdir -p "$OUT/differences"

printf '%s\n' 'BEGIN ISOLATION LEVEL REPEATABLE READ READ ONLY;' \
  "COPY (SELECT tv.key, s.segment_key FROM processing.analysis_unit u JOIN processing.input_revision ir ON ir.revision_id = u.revision_id
   JOIN public.segment s ON s.id = u.segment_id JOIN public.text_version_revision r ON r.id = u.revision_id
   JOIN public.text_version tv ON tv.id = r.text_version_id ORDER BY ir.scope_order, ir.revision_id, s.seq) TO STDOUT;" 'COMMIT;' \
  | dst_psql -At -f - > "$OUT/passages.tsv"
total=$(wc -l < "$OUT/passages.tsv" | tr -d ' ')
check "passage list from the target's analysis units ($total)" test "$total" -gt 0
[ ${#_failures[@]} -eq 0 ] || finish

started=$(date +%s); same=0; differ=0; bad=0; analyzed=0
a="$OUT/a.json"; b="$OUT/b.json"
: > "$OUT/results.tsv"
while IFS=$'\t' read -r key segment; do
  path="/api/text-versions/$key/similar?segment=$segment"
  ca=$(curl -s -o "$a" -w '%{http_code}' "$SWEEP_A_URL$path" || echo 000)
  cb=$(curl -s -o "$b" -w '%{http_code}' "$SWEEP_B_URL$path" || echo 000)
  if [ "$ca" != 200 ] || [ "$cb" != 200 ]; then bad=$((bad + 1)); verdict="http $ca/$cb"
  elif cmp -s "$a" "$b"; then same=$((same + 1)); verdict=same; grep -q '"state":"Analyzed"' "$a" && analyzed=$((analyzed + 1))
  else differ=$((differ + 1)); verdict=differ
    if [ "$differ" -le 20 ]; then cp "$a" "$OUT/differences/$key-$segment.a.json"; cp "$b" "$OUT/differences/$key-$segment.b.json"; fi
  fi
  printf '%s\t%s\t%s\n' "$key" "$segment" "$verdict" >> "$OUT/results.tsv"
done < "$OUT/passages.tsv"
rm -f "$a" "$b"
seconds=$(( $(date +%s) - started ))
check "every passage answered 200 by both APIs (failures $bad)" test "$bad" = 0
check "every body byte-identical ($same of $total; $differ differ)" test "$same" = "$total"
note "$analyzed of $total passages are Analyzed; sweep took $seconds s"
finish
