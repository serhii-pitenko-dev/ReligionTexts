// ReligiousTexts backup scripts, version 1 (M08, Bridge run 20261120-004; first used in run 20261120-003): compares two
// release-facts JSON documents (release-facts.sql) by content, with object keys
// sorted (json_object_agg key order is not significant) and the database name ignored. Exit 0 when equal.
// usage: node compare-facts.js <a.json> <b.json>
'use strict';
const fs = require('fs');
const canon = (v) => Array.isArray(v) ? v.map(canon) : v && typeof v === 'object'
  ? Object.fromEntries(Object.keys(v).sort().filter((k) => k !== 'database').map((k) => [k, canon(v[k])])) : v;
const [a, b] = process.argv.slice(2).map((f) => canon(JSON.parse(fs.readFileSync(f, 'utf8'))));
const same = JSON.stringify(a) === JSON.stringify(b);
console.log(`release facts equal by content: ${same} (${(a.versions || []).length} versions, ${JSON.stringify(a.totals)})`);
if (!same) for (const k of Object.keys(a)) if (JSON.stringify(a[k]) !== JSON.stringify(b[k])) console.log(`  differs: ${k}`);
process.exitCode = same ? 0 : 1;
