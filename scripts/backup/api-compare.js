// ReligiousTexts backup scripts, version 1 (M08, Bridge run 20261120-004; first used in run 20261120-003): READ-ONLY
// comparison of two running ReligiousTexts APIs (GET requests only), for example a backup source and its restore.
// Version 1 adds the witness records (/api/witnesses) of run 20261120-004.
// It discovers the text versions from the list endpoint, then reads every version's card, character counts, locators
// and every reader page of every division (paging with nextAfter), plus the catalogue, traditions, collections,
// schemes, bibliography, work pages, dates, both alignments and the witness passage of all of John (two halves).
// Problem-details traceId values are removed before comparing (they differ per request). Exit 0 when all equal.
// usage: node api-compare.js <baseA> <baseB> <out.tsv>
'use strict';
const fs = require('fs'), crypto = require('crypto');
const [A, B, out] = process.argv.slice(2);
const strip = (v) => Array.isArray(v) ? v.map(strip) : v && typeof v === 'object'
  ? Object.fromEntries(Object.entries(v).filter(([k]) => k !== 'traceId').map(([k, x]) => [k, strip(x)])) : v;
async function get(base, url) {
  const r = await fetch(base + url); const text = await r.text();
  let norm = text; try { norm = JSON.stringify(strip(JSON.parse(text))); } catch { /* not JSON */ }
  return { status: r.status, norm, json: (() => { try { return JSON.parse(text); } catch { return null; } })() };
}
const rows = []; let equal = 0, differ = 0;
async function cmp(url) {
  const [a, b] = await Promise.all([get(A, url), get(B, url)]);
  const same = a.status === b.status && a.norm === b.norm;
  same ? equal++ : differ++;
  rows.push([url, a.status, b.status, same ? 'equal' : 'DIFFER', crypto.createHash('sha256').update(a.norm).digest('hex').slice(0, 16), a.norm.length].join('\t'));
  return a.json;
}
(async () => {
  for (const u of ['/health/ready', '/health/live']) await cmp(u);
  for (const lang of ['en', 'uk', 'ru']) {
    await cmp(`/api/traditions?lang=${lang}`); await cmp(`/api/collections?lang=${lang}`);
    await cmp(`/api/reference-schemes?lang=${lang}`); await cmp(`/api/bibliography?lang=${lang}`);
  }
  const versions = await cmp('/api/text-versions?lang=en'); await cmp('/api/text-versions?lang=uk'); await cmp('/api/text-versions?lang=ru');
  for (const t of ['christianity', 'buddhism']) { await cmp(`/api/traditions/${t}?lang=en`); await cmp(`/api/traditions/${t}/description?lang=en`); }
  await cmp('/api/collections/new-testament?lang=en');
  for (const s of ['nt-verse', 'dhp-verse']) await cmp(`/api/reference-schemes/${s}?lang=en`);
  for (const w of ['john', 'luke', 'mark', 'matthew', 'dhammapada']) { await cmp(`/api/works/${w}?lang=en`); await cmp(`/api/works/${w}/dates?lang=en`); }
  await cmp('/api/works/john/alignment'); await cmp('/api/works/dhammapada/alignment');
  await cmp('/api/works/john/witnesses?from=John.1.1&to=John.10.42'); await cmp('/api/works/john/witnesses?from=John.11.1&to=John.21.25');
  const witnesses = await cmp('/api/witnesses');
  for (const w of ((witnesses && witnesses.witnesses) || [])) await cmp(`/api/witnesses/${w.key}`);
  await cmp('/api/witnesses/no-such-witness');
  const keys = (versions || []).map((v) => v.key);
  for (const k of [...keys, 'cntr-01-john', 'cntr-p66-john']) {
    const card = await cmp(`/api/text-versions/${k}?lang=en`);
    await cmp(`/api/text-versions/${k}/character-counts`); await cmp(`/api/text-versions/${k}/locators`);
    let divisions = 1;
    for (let d = 1; d <= divisions; d++) {
      let after = 0;
      for (;;) {
        const page = await cmp(`/api/text-versions/${k}/reader?division=${d}&size=100${after ? `&after=${after}` : ''}`);
        if (!page || !page.divisionCount) break;
        divisions = page.divisionCount;
        if (!page.hasMore) break; after = page.nextAfter;
      }
      if (!card) break;
    }
  }
  fs.writeFileSync(out, ['url\tstatusA\tstatusB\tresult\tsha256_16\tbytes', ...rows].join('\n') + '\n');
  console.log(`API ${A} vs ${B}: ${rows.length} requests, ${equal} equal, ${differ} differ; versions listed: ${keys.length} (${keys.join(', ')})`);
  for (const r of rows.filter((x) => x.includes('DIFFER')).slice(0, 20)) console.log('  ' + r);
  process.exitCode = differ ? 1 : 0;
})();
