// M12.1 semantic query parity: compares the top-10-per-work lists of parity-source.sql (pgvector on the M11 store) and
// parity-target.sql (real[] in the unified store, plus the stored M11 candidates). Version 1.
//
// usage: node compare-parity.js <source.tsv> <target.tsv> <tolerance> <result.json>
//
// Criteria (quantified; see the runbook):
//   - every list (configuration, source unit, target work) exists in all three sets: source, computed, stored;
//   - a target in two lists has |score difference| <= tolerance;
//   - a target in only one of two lists is a boundary tie: its score is within tolerance of the other list's 10th score;
//   - a rank difference is allowed only inside a tie (the scores of the swapped targets differ by <= tolerance).
// Exit 0 when every criterion holds, 1 otherwise, 2 on a usage or input error.

'use strict';
const fs = require('fs');

function fail(message) { console.error(`STOP ${message}`); process.exit(2); }

const [sourceFile, targetFile, toleranceText, resultFile] = process.argv.slice(2);
if (!sourceFile || !targetFile || !toleranceText || !resultFile) fail('usage: compare-parity.js <source.tsv> <target.tsv> <tolerance> <result.json>');
const tolerance = Number(toleranceText);
if (!(tolerance > 0)) fail('tolerance must be a positive number');

function read(file) {
  const sets = new Map();
  for (const line of fs.readFileSync(file, 'utf8').split('\n')) {
    if (line === '') continue;
    const [set, config, source, work, rank, target, score] = line.split('\t');
    if (score === undefined) fail(`malformed row in ${file}`);
    const key = `${config}\t${source}\t${work}`;
    if (!sets.has(set)) sets.set(set, new Map());
    const lists = sets.get(set);
    if (!lists.has(key)) lists.set(key, []);
    lists.get(key).push({ rank: Number(rank), target, score: Number(score) });
  }
  for (const lists of sets.values()) for (const list of lists.values()) list.sort((a, b) => a.rank - b.rank);
  return sets;
}

const source = read(sourceFile).get('source') ?? new Map();
const target = read(targetFile);
const computed = target.get('computed') ?? new Map();
const stored = target.get('stored') ?? new Map();

const problems = [];
let pairs = 0, maxDelta = 0, boundaryTies = 0, tieSwaps = 0;

function compare(name, a, b) {
  for (const [key, listA] of a) {
    const listB = b.get(key);
    if (!listB) { problems.push(`${name}: list missing on the right: ${key}`); continue; }
    const byTarget = new Map(listB.map(x => [x.target, x]));
    const tenthB = listB[listB.length - 1]?.score ?? -Infinity;
    const tenthA = listA[listA.length - 1]?.score ?? -Infinity;
    for (const x of listA) {
      const y = byTarget.get(x.target);
      if (!y) {
        if (Math.abs(x.score - tenthB) <= tolerance && listB.length === 10) { boundaryTies++; continue; }
        problems.push(`${name}: ${key} target ${x.target} rank ${x.rank} only on the left (score ${x.score}, right 10th ${tenthB})`);
        continue;
      }
      pairs++;
      const delta = Math.abs(x.score - y.score);
      maxDelta = Math.max(maxDelta, delta);
      if (delta > tolerance) problems.push(`${name}: ${key} target ${x.target} score differs by ${delta}`);
      if (x.rank !== y.rank) {
        const other = listA.find(z => z.rank === y.rank);
        if (other && Math.abs(other.score - x.score) <= tolerance) tieSwaps++;
        else problems.push(`${name}: ${key} target ${x.target} rank ${x.rank} vs ${y.rank} outside a tie`);
      }
    }
    for (const y of listB) {
      if (!listA.some(x => x.target === y.target)) {
        if (Math.abs(y.score - tenthA) <= tolerance && listA.length === 10) { boundaryTies++; continue; }
        problems.push(`${name}: ${key} target ${y.target} rank ${y.rank} only on the right (score ${y.score}, left 10th ${tenthA})`);
      }
    }
  }
  for (const key of b.keys()) if (!a.has(key)) problems.push(`${name}: list missing on the left: ${key}`);
}

if (source.size === 0) problems.push('no source rows');
compare('source vs computed', source, computed);
compare('stored vs computed', stored, computed);

const result = {
  script: 'compare-parity.js', tolerance, lists: { source: source.size, computed: computed.size, stored: stored.size },
  comparedPairs: pairs, maxAbsScoreDelta: maxDelta, boundaryTies, tieSwaps,
  result: problems.length === 0 ? 'PASS' : 'FAIL', problems: problems.slice(0, 50), problemCount: problems.length,
};
fs.writeFileSync(resultFile, JSON.stringify(result, null, 2) + '\n');
console.log(`${result.result} lists ${source.size}/${computed.size}/${stored.size}, pairs ${pairs}, max |delta| ${maxDelta}, boundary ties ${boundaryTies}, tie swaps ${tieSwaps}, problems ${problems.length}`);
process.exit(problems.length === 0 ? 0 : 1);
