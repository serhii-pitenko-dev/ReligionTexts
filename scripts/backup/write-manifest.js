// ReligiousTexts: writes <backup-dir>/MANIFEST.json, the verifiable list of a backup's artifacts. Version 1 (M08, Bridge
// run 20261120-004). Every file under the backup directory except the manifest and its hash is listed with its SHA-256
// and size; the stored source files are listed with the database row that references them (read from the dump,
// db/source_file-rows.tsv). Exit 1 when an input is missing.
// usage: node write-manifest.js <backup-dir> <json-of-metadata>
'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const [dir, metaJson] = process.argv.slice(2);
if (!dir || !metaJson) { console.error('usage: node write-manifest.js <backup-dir> <json-of-metadata>'); process.exit(2); }
const meta = JSON.parse(metaJson);
const sha = (f) => crypto.createHash('sha256').update(fs.readFileSync(f)).digest('hex');
const walk = (d) => fs.readdirSync(d, { withFileTypes: true }).flatMap((e) => e.isDirectory() ? walk(path.join(d, e.name)) : [path.join(d, e.name)]);
const rel = (f) => path.relative(dir, f).split(path.sep).join('/');
const artifacts = walk(dir).filter((f) => !/^MANIFEST\.json(\.sha256)?$/.test(rel(f))).sort()
  .map((f) => ({ path: rel(f), bytes: fs.statSync(f).size, sha256: sha(f) }));
const rows = fs.readFileSync(path.join(dir, 'db/source_file-rows.tsv'), 'utf8').split('\n').filter(Boolean).map((l) => {
  const [id, datasetVersionId, storageKey, originalName, sourceUrl, sha256, sizeBytes, mediaType, retrievedAt] = l.split('\t');
  return { id, datasetVersionId, storageKey, originalName, sourceUrl, sha256, sizeBytes: Number(sizeBytes), mediaType, retrievedAt, backupPath: 'store/' + storageKey };
});
if (rows.length === 0) { console.error('the dump references no stored source file'); process.exit(1); }
const facts = JSON.parse(fs.readFileSync(path.join(dir, 'db/release-facts-source.json'), 'utf8'));
const manifest = {
  manifest: 'religiontexts-backup', formatVersion: 2, scriptsVersion: meta.scriptsVersion,
  createdStart: meta.start, createdEnd: meta.end,
  source: { target: meta.target, database: meta.database, apiImageId: meta.apiImageId || null, postgresImage: meta.postgresImage,
    migrations: facts.migrations, totals: facts.totals },
  dump: { path: 'db/database.dump', format: 'pg_dump custom (-Fc)' },
  consistency: 'pg_dump took one snapshot of the database; the whole-database fingerprint was identical before and after the dump (db/fingerprint-before-dump.txt = db/fingerprint-after-dump.txt), so the dump is that state. The stored-file list below is read from the dump itself (pg_restore -a -t source_file). Stored files are immutable and content-addressed: each must exist at store/<storageKey> with exactly this SHA-256 and size, or the backup is incomplete.',
  secrets: 'none: no password, connection string or env file of any stack is included; a restore target gets its own new credential.',
  scope: 'A local backup on the same host: it is not an off-site copy and not disaster recovery. The API image is identified, not exported.',
  timingsMs: meta.timingsMs,
  sourceFiles: rows,
  artifacts,
  totals: { artifactCount: artifacts.length, artifactBytes: artifacts.reduce((s, a) => s + a.bytes, 0), sourceFileCount: rows.length, sourceFileBytes: rows.reduce((s, r) => s + r.sizeBytes, 0) },
};
fs.writeFileSync(path.join(dir, 'MANIFEST.json'), JSON.stringify(manifest, null, 2) + '\n');
console.log(`manifest: ${artifacts.length} artifacts, ${manifest.totals.artifactBytes} B; ${rows.length} stored files, ${manifest.totals.sourceFileBytes} B`);
