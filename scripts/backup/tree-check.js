// ReligiousTexts backup scripts: order-independent check of a directory tree against a sha256sum list. Written and verified
// (17 fixture cases) in Bridge run 20261122-001, where it replaced an order- and locale-dependent list comparison; moved
// here unchanged apart from these header lines and the tool name in run 20261122-002 (M08 release).
// READ-ONLY. Compares a directory tree with an expected list in `sha256sum` format ("<64 hex> <space|*><path>"), as an
// exact SET of relative paths with one SHA-256 each. The result does not depend on the order of the list's lines, on the
// locale or on how `find`/`sort` order names: the list is read into a map, the tree is walked, and the two are compared
// path by path. Reported paths are ordered by code point (deterministic everywhere).
//   PASS (exit 0): the same paths, and every file's SHA-256 equals the listed one.
//   FAIL (exit 1): any missing path, extra path or different hash (each listed).
//   STOP (exit 2): usage error, unreadable directory, a malformed or empty list, a duplicate path, or a non-regular file.
// usage: node tree-check.js <dir> <expected-list> [<result.json>]
'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const [dir, listFile, resultFile] = process.argv.slice(2);
const result = { tool: 'scripts/backup/tree-check.js', dir, list: listFile, result: 'STOP', reason: '', expected: 0, actual: 0, missing: [], extra: [], changed: [] };
const done = (code) => { if (resultFile) fs.writeFileSync(resultFile, JSON.stringify(result, null, 2) + '\n'); process.exit(code); };
const stop = (reason) => { result.result = 'STOP'; result.reason = reason; console.log('STOP ' + reason); done(2); };
const byCodePoint = (a, b) => (a < b ? -1 : a > b ? 1 : 0);
const norm = (p) => p.replace(/\\/g, '/').replace(/^(\.\/)+/, '');

if (!dir || !listFile) stop('usage: node tree-check.js <dir> <expected-list> [<result.json>]');
let st; try { st = fs.statSync(dir); } catch { stop('directory not readable: ' + dir); }
if (!st.isDirectory()) stop('not a directory: ' + dir);
let text; try { text = fs.readFileSync(listFile, 'utf8'); } catch { stop('list not readable: ' + listFile); }

const expected = new Map();
const lines = text.split(/\r?\n/);
lines.forEach((line, i) => {
  if (line === '') return;
  const m = /^([0-9a-f]{64}) [ *](.+)$/.exec(line);
  if (!m) stop(`malformed line ${i + 1} of the list: ${JSON.stringify(line.slice(0, 80))}`);
  const p = norm(m[2]);
  if (p === '' || p.split('/').some((s) => s === '..' || s === '.' || s === '')) stop(`unsafe or empty path on line ${i + 1}: ${m[2]}`);
  if (expected.has(p)) stop(`duplicate path in the list: ${p}`);
  expected.set(p, m[1]);
});
if (expected.size === 0) stop('the list names no file');

const actual = new Map();
const walk = (abs, rel) => {
  for (const ent of fs.readdirSync(abs, { withFileTypes: true })) {
    const a = path.join(abs, ent.name), r = rel ? rel + '/' + ent.name : ent.name;
    if (ent.isDirectory()) walk(a, r);
    else if (ent.isFile()) actual.set(r, crypto.createHash('sha256').update(fs.readFileSync(a)).digest('hex'));
    else stop('not a regular file or directory: ' + r);
  }
};
walk(dir, '');

result.expected = expected.size; result.actual = actual.size;
for (const [p, h] of expected) {
  if (!actual.has(p)) result.missing.push(p);
  else if (actual.get(p) !== h) result.changed.push({ path: p, expected: h, actual: actual.get(p) });
}
for (const p of actual.keys()) if (!expected.has(p)) result.extra.push(p);
result.missing.sort(byCodePoint); result.extra.sort(byCodePoint); result.changed.sort((a, b) => byCodePoint(a.path, b.path));
const bad = result.missing.length + result.extra.length + result.changed.length;
result.result = bad === 0 ? 'PASS' : 'FAIL';
result.reason = bad === 0 ? `${expected.size} paths, all hashes equal` : `${result.missing.length} missing, ${result.extra.length} extra, ${result.changed.length} changed`;
for (const p of result.missing) console.log('missing ' + p);
for (const p of result.extra) console.log('extra   ' + p);
for (const c of result.changed) console.log('changed ' + c.path);
console.log(`${result.result} ${result.reason} (expected ${result.expected}, found ${result.actual})`);
done(bad === 0 ? 0 : 1);
