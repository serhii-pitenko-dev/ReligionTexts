# Spec review: 0002-test-foundation

## Round 1

The answer of Codex is copied word for word; the decisions are of the Architect, checked against the code. Criteria in the findings have the numbers of 688e95e, in the decisions the new ones.

Review id: 0002-spec-r1, round 1
Reviewed commit: 688e95ea84691983a1c68cff049fdd89e4764bcf

Both required Git checks exited 0. Git reported permission denied reading the user-level Git ignore file. I did not retry that access. This was a static review of committed files only. I did not inspect `data/`, run builds or tests, or verify the reported trials.

Line references to the spec mean `specs/0002-test-foundation/spec.md`. C# filenames below identify files in the named project areas.

### SR-1 · major · E, AC-13 — Acquisition can satisfy its own precondition

**Problem and evidence.** An empty registry does not simulate a missing evaluation. Acquisition takes a required evaluation from the curated record, registers the dataset and saves rights before checking storage. It then verifies the terms before downloading the package (`CuratedSource.cs:13–18`, `AcquireSourcePackage.cs:47–73,154–170`). Import checks profile authorization separately from storage, both at enqueue and at execution (`ImportJobQueue.cs:26–38`, `ImportAttempt.cs:66–82`). The existing policy tests exercise assessment and authorization in memory (`UsageRightsTests.cs:16–58`).

**Impact.** AC-13 can fail on valid first acquisition or pass on an unrelated missing profile/file. A download followed by deletion also passes “no text is stored.” A profile outside the authorized work scope could import undetected.

**Change.** Specify the missing-evaluation case at the catalogue boundary or against a registered dataset without an evaluation at import. With otherwise valid inputs, separate unknown assessment, permitted use without owner authorization, and unauthorized profile. Assert the specific refusal, zero downloader calls on storage denial, no new file/version or import job as applicable, and preservation of existing records. Add changed terms with zero package calls and a repeat acquisition after revocation that cannot revive the old approval (`AcquireSourcePackage.cs:274–300`).

**Decision: accepted.** Confirmed: `AcquireSourcePackage.cs:47-60` records the curated evaluation before it checks storage, so "no evaluation" cannot be reached there. Now AC-15 to AC-18, one cause each, with no download on refusal.

### SR-2 · major · E and I, AC-14, AC-15, AC-25 — Private reading can be bypassed

**Problem and evidence.** All three criteria can pass if the private-reading predicate disappears. Reading, indexing and embeddings have distinct verdicts. The reader and lexical search have separate selections, and the index builder additionally recomputes eligibility (`ReadableTextVersions.cs:23–52`, `SearchableTextVersions.cs:28–52`, `BuildSearchData.cs:137–159`, `GetSimilarPassages.cs:47–64,86–112,123–151`). Reference search legitimately uses reading alone (`SearchReference.cs:14–17,28–35`).

**Impact.** A withdrawn edition could remain visible in snippets, candidate contexts or reference results. Testing only one denied dataset also lets a global shutdown pass.

**Change.** Start with two visible datasets matching the same query. Revoke private reading alone through the command, leaving lexical and embedding approvals intact. Before rebuilding, check reader denial, reference exclusion, exact/phrase/full-text hits and totals, page sources, similarity scope, contexts and withheld counts while the control stays visible. Check removal of both index header and rows after rebuilding. For lexical-only denial retain reader and reference access. Distinguish an unreadable source from a readable one lacking embeddings (`Unavailable/NotAuthorized`).

**Decision: accepted.** Confirmed: reading and indexing are separate conditions in `SearchableTextVersions`, and the old criteria never revoked reading alone. AC-19 and AC-20 use two texts, one of which must stay visible; AC-40 the same for embeddings.

### SR-3 · major · F, AC-17–19 — Repeat, replacement and tampering overlap

**Problem and evidence.** The same input includes profile, adapter, version and file (`ImportInput.cs:13–16`). A completed repeat creates a job and an `Unchanged` run, reusing the published or held revision **before** checking the stored file (`ImportJobQueue.cs:54–62`, `ImportAttempt.cs:89–107,313–334,593–605`). Changed bytes under the same upstream anchor are refused during acquisition (`AcquireSourcePackage.cs:97–114`).

**Impact.** Literal “nothing is added” contradicts audit history. Tampering after a successful import can take the unchanged path, and changing bytes alone need never reach the hold decision. The stop rule at spec line 33 makes these distinctions consequential.

**Change.** Require stable content IDs, counts and original revision provenance plus a new auditable unchanged run, including a repeat while held. Give AC-18 a distinct anchor and distinguishable old/new search terms. Rebuild while held and assert only the old revision has search data. Separately reject changed bytes under an existing anchor. For AC-19 corrupt a newly acquired file before first import, keeping its length constant. Flag verification on an already-imported repeat as a separate behavior decision.

**Decision: accepted, one part deferred.** Confirmed: a repeat writes a new run, and `FindSameInputAsync` runs before `VerifyStoredFileAsync`. AC-24 to AC-27. Deferred: whether a repeat must check the stored file is a decision about behaviour, noted for 0010 in `specs/queue.md`.

### SR-4 · major · Requirements 2–4, C and F — Provenance and report contents have no effective check

**Problem and evidence.** AC-16 requires a hash, adapter version and report to exist. IMP-03 and IMP-05 also specify evaluation evidence, nine decisions, validation and report contents (`docs/REQUIREMENTS.md:389–396,403–411`). Acquisition stores an anchor, terms verification, URL, size and retrieval time. Search attributes a hit to the evaluation at acquisition (`AcquireSourcePackage.cs:115–127`, `SearchText.cs:416–437`). Exclusions are appended to the job completion message after the run is saved, despite the adapter contract referring to the run message (`IUsfxSourceAdapter.cs:35–38`, `ImportAttempt.cs:469–478`).

**Impact.** A wrong hash copied from the fake, attribution to a later licence, a dropped warning, or silent acceptance of truncated but contiguous input can pass.

**Change.** From a fresh database scope trace revision → run → dataset version → file and acquisition evaluation. Compare stored bytes and independently calculated hash, URL, retrieval time, anchor, adapter/configuration, licence, evidence and decisions to fixed synthetic expectations. Supersede the evaluation with distinguishable terms and check attribution on a hit. Name the persisted run/job fields expected for success, exclusions and failure. Add a contiguous short file against a larger expected count and a duplicate locator. Map remaining IMP checks, including invalid language, to their actual boundary or mark coverage partial.

**Decision: accepted (partly).** AC-22, AC-23 and AC-27 follow the provenance and use expected values from the test, not from the code. Confirmed too: left-out parts go to the message of the job, the contract names the run; noted for 0010. Not taken: full coverage of IMP-03 and IMP-05; requirement 2 now says that it is partial.

### SR-5 · major · F, AC-19 — No failure after writes start

**Problem and evidence.** The listed failures can all occur before writing (`ImportAttempt.cs:105–116`). Chapters commit in batches before read-back, the final storage check and publication. Terminal cleanup removes partial content (`ImportAttempt.cs:359–430,250–258`, `ImportJobProcessor.cs:94–116`).

**Impact.** A broken publication recheck or abandoned partial revision passes every early rejection. This is independent of the deferred crash and unknown-retry work.

**Change.** Add a deterministic integration case with a small batch size and two chapters. Use a test-only checkpoint or database interceptor to revoke storage from a second scope after a committed batch and before publication. Prove the checkpoint occurred, then assert the recorded refusal, discarded partial content, unchanged prior current pointer and no new searchable revision. Avoid sleeps. A smaller separate case can enqueue, revoke and process via `ImportJobCommands.cs:11–23` to exercise the worker's own gate.

**Decision: accepted.** Confirmed: chapters are committed in batches and storage is read again before publication (`ImportAttempt.cs`, steps 2 and 3). AC-28. How to stop between two batches without production code is a feasibility check of the plan; `IImportJobLeases` is public and can be wrapped.

### SR-6 · major · B, C and F, AC-5–8, AC-16, AC-19 — The expected text depends on the adapter

**Problem and evidence.** Adapters return labels and source locators. Import creates segment keys (`IUsfxSourceAdapter.cs:23–31`, `ImportAttempt.cs:369–374`). USFX has three rule versions and a separate v3 reader, VRI observes XML line endings, and Gutenberg retains CRLF (`EbibleUsfxAdapter.cs:17–38,103–105`, `EbibleUsfxAdapter.Version3.cs:27–32`, `VriCstAdapter.cs:18–20`, `GutenbergTextAdapter.cs:40–42`). VRI wraps XML errors as findings while USFX reads XML directly (`VriCstAdapter.cs:87–105`, `EbibleUsfxAdapter.cs:81–109`).

**Impact.** One USFX example can miss loss of notes or paragraph boundaries. Comparing raw input to stored markup is undefined. A generic failure can mask an unrelated malformed archive.

**Change.** Give each USFX version a small positive case. Specify expected ordered labels, locators, projected strings, structural nodes and declared exclusions independently of the parser. Require non-null nested markup to survive a database round trip. Specify one invalid invariant per schema and a format/version/defect matrix with the expected failure type or finding. Exercise DTD rejection in both XML readers with an inert fixture and no external access. Put continuity failures detected by `ImportAttempt.Validate` in F.

**Decision: accepted.** Confirmed: keys are made by the import, not by the adapter; the USFX reader does not turn XML errors into findings, the VRI reader does. AC-6, AC-8, AC-9 (table with the expected failure), AC-21; numbering gaps moved to AC-27.

### SR-7 · major · B, C, F and G — Witness evidence can be reversed or indexed from the wrong layer

**Problem and evidence.** MES distinguishes first-hand, supplied, damaged and corrected readings (`CntrMesAdapter.cs:26–38`, `SegmentMarkup.cs:124–139`). A coded absence and a missing line have different evidential meanings. An empty first-hand reading can be valid (`Transcriptions.cs:86–93,173–179,208–225`). Lexical search includes transcriptions even though the ordinary reader excludes them (`SearchableTextVersions.cs:28–40`, `ReadableTextVersions.cs:28–32`).

**Impact.** AC-19's unqualified empty-passage rule and tests using ordinary editions could turn missing evidence into absence, index editorial supplies or lose witness results entirely.

**Change.** Unit-test distinct first-hand and final strings with damaged and supplied characters. Carry one explicitly synthetic witness through import and search. Check persisted statuses for text, coded absence and no line, no fabricated segment for the missing line, and a first-hand hit with witness identity. Exclude supplied-only and correction-only matches. Limit the ordinary gap/empty rejection to applicable profiles.

**Decision: accepted.** Confirmed: transcriptions are searchable, an absent verse and a missing line are different statuses. AC-7 and AC-29; the rule on empty verses in AC-27 is limited to ordinary editions.

### SR-8 · major · A, D and G, AC-2, AC-20–21 — Search claims exceed the assertions

**Problem and evidence.** SRCH-04 includes fallback and relevance. SRCH-09 forbids silent rewriting (`docs/REQUIREMENTS.md:468–471,493–496`). Selecting a configuration in a unit test cannot prove PostgreSQL uses it. Equal hits cannot distinguish an unconditional language sort from the 1.25 relevance boost (`SearchText.cs:33–39,56–60`, `PostgresFullTextSearch.cs:31–61`). Folding maps UTF-16 units, while highlighting and clipping are separate (`LexicalForms.cs:49–97`, `SearchText.cs:516–519,619–660`).

**Impact.** Always folding, translating on a UI-language change, dropping a required full-text term or ranking every preferred hit above stronger matches could pass.

**Change.** Use positive and negative controls for literal versus folded exact, quoted phrase versus reversed/gapped words, and multiword full text including a simple-language whole-word case. Assert a decomposed match in an original-text snippet. Use a preferred tie that reverses key order and a clearly stronger nonpreferred hit, then verify totals across small pages and multiple/all language filters. Check decoded outgoing query via an in-process fake HTTP handler (`ReaderApi.cs:94–106`) and unchanged query and hit IDs across UI languages with preference fixed. Mark UI documentation and filter visibility outside this suite.

**Decision: accepted.** Confirmed: the preferred language is a factor of 1.25 for full text, not a sort order. AC-30 to AC-34, and AC-14 for the unchanged query. UI texts and the visible filter are named as not covered.

### SR-9 · major · G, AC-22 and open questions — Empty input has neither listed error

**Problem and evidence.** `SearchText.cs:70–105,165–167` returns `Empty` with null problem for whitespace, `Invalid/TooLong` above 200 UTF-16 units, and validation exceptions outside page 1–10,000 or size 1–50. A valid page beyond the hits is different. Malformed filters throw field-specific errors (`SearchConstraints.cs:58–110`).

**Impact.** Correct behavior may stop implementation. An unrelated error could pass for multiple inputs. SEC-03 also addresses reference inputs, SQL parameterization and HTML rendering (`docs/REQUIREMENTS.md:1243–1245`).

**Change.** Specify exact outcomes and fields with one invalid input at a time, valid boundary controls and a valid empty page. Include literal punctuation with a decoy row. Describe this as handler-level coverage only. Keep the owner decision separate from test results and retain the explicit 0013 exclusion.

**Decision: accepted.** Confirmed: a blank query answers `Empty` without a problem. AC-35 names each outcome. The table of what is not tested keeps HTTP and 0013 out.

### SR-10 · major · H, AC-23 — A skipped migration can pass

**Problem and evidence.** `fixture-texts.sql:4–14` creates only a temporary table. `fixture-target.sql:2–4,34–36,50–57,69–80` consumes it in the same session, needs `id_offset`, and sets a synthetic digest derived from the work key. The next migration is additive (`20261224092632_UnifiedAnalysisSchemas.cs:10–18,25–32`). Existing migration tests check an empty database (`MigrationTests.cs:14–29`).

**Impact.** Zero rows before and after, unchanged stored digests, or a no-op upgrade can satisfy count/checksum equality.

**Change.** Start from an empty database migrated exactly to `20261127102340_FullTextSearch` (`docs/releases.md:18`). Assert the next migration is pending. Stream both fixture files together with explicit variables and stop on error. Require 12 persistent segments across three current revisions before upgrade. Compare ordered identity, revision, division, sequence, key and exact text plus provenance links afterward. Assert the new migration applied, analysis tables exist and no migrations remain. Keep rollback claims out of this check because Down discards analysis rows.

**Decision: accepted.** Confirmed: the fixture digest is made from the work key, so it cannot show a changed text. AC-36 compares identifiers and exact text and requires a pending migration before.

### SR-11 · major · I, AC-24–25 — Revision identity needs a real transition

**Problem and evidence.** The handler accepts a version key and segment key and resolves the current revision. An empty unified scope gives `NotConfigured` (`GetSimilarPassages.cs:40–75`, `PostgresSimilarPassageResults.cs:41–55`). A held revision never becomes current automatically (`DecideHeldRevision.cs:24–28,81–108`).

**Impact.** An unrelated version with no results does not catch stale reuse under the same key. A stub can miss a broken SQL join.

**Change.** Seed the unified PostgreSQL tables, exercise the registered reader, verify a known candidate, rank, context, model and run, then explicitly publish a synthetic replacement retaining the same keys with new IDs. Require `NotAnalyzed`, no stale candidates and unchanged old analysis links. For AC-25 retain an allowed candidate alongside the withheld one and assert exact counts per model. Keep synthetic permissions explicit and NLI authorization unresolved as in `specs/queue.md:34`.

**Decision: accepted.** Confirmed: the handler always reads the current revision. AC-38 to AC-40. The open question on NLI rights (N1) is not touched. The transition is a feasibility check of the plan.

### SR-12 · major · Requirement 5 and 0011 — Define the restore support boundary

**Problem and evidence.** `specs/queue.md:48–54` describes an empty M10 reproduction. `scripts/backup/common.sh:121–132` defaults to role `religiontexts`. `PostgresServer.cs:29–39,67–72,101–111` does not set that role and generates database names. `backup.sh:49–69` requires nonempty file rows and matching files. The migration fixture explicitly has no file (`fixture-target.sql:43–46`). `restore.sh:6–8,27–29` requires a separate empty destination. `verify-restore.sh:8–10,19,36–46,69` additionally needs an API and CLI.

**Impact.** Container name alone cannot reliably target the test database. An empty source can reproduce the raw fingerprint difference but cannot pass the full script setup.

**Change.** Expose the test container identifier, actual role and database name without logging credentials, an independent empty destination, and a script runner supporting same-session input, arguments, stdout, stderr and failure status. Exercise these capabilities in H. Give parallel tests unique store and script paths with cleanup on failure. Leave raw dump/restore, matching synthetic files for full scripts, and verification of all three comparisons to 0011.

**Decision: accepted.** Confirmed: `common.sh` expects the role `religiontexts`, the test container has another one. Requirement 5 lists what 0011 gets and what stays in 0011; AC-37 tests it.

### SR-13 · major · Requirement 8, AC-27–28 — The build checks can use different policies

**Problem and evidence.** `global.json:1–5` selects only the test runner. `Directory.Build.props:3–7` targets net10.0. The Dockerfile pins SDK 10.0.405, copies selected root files and publishes the API in Release. Its allowlist omits root analyzer configuration such as `.editorconfig`, the solution and tests (`backend/Dockerfile:6–21`, `backend/Dockerfile.dockerignore:3–8`). The inventory predates the new tests and only the local SDK trial is reported (spec lines 54–68,135–137).

**Impact.** A full checkout built inside the SDK image can pass while production publish fails. One failing violation cannot establish equivalent rule sets. Global exclusions also hide future handwritten violations, including CA1861 outside migrations.

**Change.** Define the intended analyzer level, warning scope and exact ten exceptions in configuration that reaches publish under AC-28. Prefer scoped exceptions where feasible. Record effective rules and SDK versions on both SDKs after adding tests. Check clean solution builds and the actual allowlisted Release publish inputs, plus an isolated active diagnostic failing by ID on each SDK. Report differences explicitly before expanding exclusions. Keep this independently reversible step separate from test delivery.

**Decision: accepted (partly).** The settings stand in `Directory.Build.props`, which the image build copies. Tried on 2026-12-25 on a scratch copy: solution with SDK 11.0.101 and with the pinned SDK image, publish by the Dockerfile, all without warnings; CA2200 fails with both. AC-42 repeats it after the tests exist. Not taken: limiting CA1861 to migrations; it needs a file under `backend/` (against AC-43), and the rule is about speed.

### SR-14 · minor · D, AC-10 and AC-12 — Negative-only and missing boundary controls

**Problem and evidence.** Always returning null passes AC-10. The regex also accepts dot-only version segments, so `read/../1` passes the pattern but resolves outside the reader. The plural rows never exercise the 12–14 exception (`WitnessFormat.cs:162–181`, `PluralForms.cs:21–31`).

**Impact.** Broken return navigation and incorrect Ukrainian/Russian “few” forms can pass.

**Change.** Require valid reader and search links to survive unchanged. Define the allowed destination after relative resolution, include dot segments and report the existing mismatch under line 33 if that is the intended rule. Add 12, 14 and 24 with explicit categories and restore UI culture after each case.

**Decision: accepted, one part deferred.** AC-11 also requires that valid addresses survive; AC-13 has 12, 14 and 24. Confirmed in the code: `read/../1` passes. It stays on this site, so it is no test here but part of 0013.

### SR-15 · minor · Scope, requirements 3–4, AC-26 and split

**Problem and evidence.** Spec lines 38–48 require reuse of untracked inputs and synthetic-only data. Their contents cannot be verified from this commit. Policy forbids invented source-like passages, references and relationships (`.claude/policy.md:6–8,37–38`). Lines 120–128 combine nine deliberate failures, parallel integration support and two SDK checks in one round.

**Impact.** Copying an old seed could preserve real identifiers or source-like fragments despite a placeholder label. One easy mutation per group gives little evidence about the highest-risk paths. **Estimate:** one round is optimistic given the untried USFX cases and second dataset (lines 134–138).

**Change.** Reuse scenarios only. Require a tracked fixture inventory and review of payloads, identifiers, permissions, analysis links and expected output, all synthetic and reproducible without local verification files. Use the committed neutral SQL placeholders directly. Split after D for independent unit delivery, move integration-only support with E–I, and keep 0002 open through the support needed by 0011. Specify one meaningful mutation per group, a passing baseline and the expected assertion failure. Build errors, fixture failures and timeouts do not count.

**Decision: accepted (partly).** Only scenarios are reused, the test files are new and listed (requirements 3 and 4); AC-41 says what counts as a caught error. One round is given up: three steps, each committed on its own. Not taken: two features, because the unit tests alone do not give 0011 what it needs.

## Round 2

The criteria have the numbers of d9c1454, which did not change after it.

Review id: 0002-spec-r2, round 2
Reviewed commit: d9c1454eb1f9f48ab3a8273d02aa00dd7b36ad17

Both required Git checks exited 0. Git reported permission denied reading the user-level ignore file. I did not retry that access. This review uses committed files only. I did not run the reported trials.

### SR-16 · major · C, AC-9 — USFX does not reject a wrong number at this boundary

**Problem and evidence.** The per-format minimum in `spec.md:95` still demands a wrong-number refusal from USFX. Both readers check for missing IDs and locators, then preserve nonempty labels (`EbibleUsfxAdapter.cs:225–229,259–262,289`, `EbibleUsfxAdapter.Version3.cs:108–116,128–134,322`). Chapter order, verse order and locator agreement are checked by `ImportAttempt.cs:646–652,684–693`. The decision on SR-6 says numbering gaps moved to F (`reports/spec-review.md:72`).

**Impact.** A correctly parsed file with a wrong verse number fails the proposed unit criterion. Removing the ID instead tests a different defect.

**Change.** Require the wrong-number refusal only where the adapter validates that number. For USFX require refusal of a missing milestone attribute in C and the wrong number or mismatched locator at import in F.

**Decision: accepted.** Confirmed: the USFX reader checks only that number and locator exist; the order is checked in `ImportAttempt.Validate`. AC-9 and AC-27.

### SR-17 · major · F, AC-29 — Three distinct statuses can still reverse the evidence

**Problem and evidence.** `spec.md:121` requires different statuses and no segment for the missing line. Swapping the statuses of the coded absence and the missing line preserves both assertions. The mapping and segment lookup are separate operations (`Transcriptions.cs:208–225`, `ImportAttempt.cs:499–507`). The database allows five status values (`20261120115554_WitnessTranscriptions.cs:107–111`).

**Impact.** Missing evidence could be presented as affirmative evidence of absence while the test passes.

**Change.** Assert each stored locus against its source code and meaning. Require `text` → `PresentInSurvivingText`, `-` → `AbsentWhereCorrespondingTextSurvives`, and `no-line` → `InsufficientEvidence`. Check the segment link for both recorded lines and its absence for the third.

**Decision: accepted.** Confirmed in `Transcriptions.Attest`. AC-29 names the status of each verse and the link to its segment.

### SR-18 · major · E, AC-19–20 — A missing result can predate revocation

**Problem and evidence.** `spec.md:80,109–110` requires two indexed texts and a surviving control. That does not establish that the withdrawn text was ever a reference target or a similarity candidate. Reference search depends on schemes and locators (`SearchReference.cs:14–17,25–35`). Similarity also requires prepared results and embedding permission (`GetSimilarPassages.cs:61–90,107–112,123–151`). AC-20 drops AC-19's explicit checks of all three modes, totals and sources.

**Impact.** A candidate already excluded by its embedding verdict stays invisible even if the private-reading check is removed. A lexical revocation that hides rows but leaks counts or attribution can also pass.

**Change.** Require positive results for the affected text on each claimed surface immediately before revocation, with the independent permissions still allowed afterward. Check the withdrawn candidate from a still-readable source, including scope and context. Apply the three-mode, total and source assertions to both revocations.

**Decision: accepted.** AC-19 and AC-20 first assert that the text is shown in each place, and both check all three searches with totals and sources.

### SR-19 · major · F, AC-23 — Current permission and historical attribution are conflated

**Problem and evidence.** `spec.md:115` expects a hit after superseding an evaluation. Earlier approvals cease to apply, and curated approvals can be recorded again under the new evaluation (`Dataset.cs:64–83`, `AcquireSourcePackage.cs:181–184,222–226,272–305`). Search requires current reading and indexing verdicts. The page's source list exposes the acquisition licence and terms URL, not the verbatim statement (`SearchableTextVersions.cs:33–48`, `SearchText.cs:416–437`).

**Impact.** Correct denial can fail AC-23. Changing only the verbatim terms lets a join to the wrong evaluation pass.

**Change.** Specify that the new evaluation has effective storage, reading and indexing approvals and a different licence or terms URL. Require the hit's page source to retain the old visible values. Without renewed permissions the expected outcome is exclusion.

**Decision: accepted.** Confirmed: superseding an evaluation ends its permissions. AC-23 has both steps.

### SR-20 · major · F, AC-25 — Search can hide an improperly indexed held revision

**Problem and evidence.** `spec.md:117` tests the visible revision after rebuilding. The builder selects current published revisions, and the query independently selects current published revisions (`BuildSearchData.cs:48–54,105–121`, `SearchableTextVersions.cs:33–48`). The stored-data assertion from SR-3 remains absent (`reports/spec-review.md:40–42`).

**Impact.** A builder that also indexes the held revision can return exactly the expected reader and search results. The staged content has nevertheless entered the index.

**Change.** Check that the old revision retains its search data and that the held revision has neither a revision header nor segment search rows after the build. This is separate from the repeat-file decision deferred to 0010.

**Decision: accepted.** AC-25 checks the stored search data as well.

### SR-21 · major · G, AC-33 — Tie-breaking alone passes the preference test

**Problem and evidence.** `spec.md:127` checks equal relevance and a clearly stronger alternative. Full-text ordering multiplies the preferred score by 1.25 and separately favors the preferred language on ties (`SearchText.cs:56–60`, `PostgresFullTextSearch.cs:44–61`). SRCH-07 covers comparable relevance (`docs/REQUIREMENTS.md:483–486`).

**Impact.** Changing the factor to 1 while retaining the tie-break passes both cases and loses the preference for close results.

**Change.** Require one unequal pair where the nonpreferred hit leads by less than 25% without preference and the order reverses with preference. Keep the stronger-hit control.

**Decision: accepted.** AC-33 has a pair within the 25%.

### SR-22 · minor · G, AC-32 — Stop words qualify the all-words rule

**Problem and evidence.** `spec.md:126` requires every query word. English and Russian discard stop words, and a configuration with no surviving terms returns no matches for its languages (`FullTextForms.cs:14–26,30–35`, `SearchText.cs:249–254`).

**Impact.** A correct hit can omit a query stop word. An implementation requiring that word literally could pass examples containing only content words.

**Change.** Require all terms surviving analysis in each configuration. Distinguish a mixed query from an all-stop-word query for that configuration.

**Decision: accepted.** AC-32.

### SR-23 · minor · H, AC-37 and constraints — Database count conflicts

**Problem and evidence.** `spec.md:51,133` requires a second empty database and an unchanged first database. Line 147 specifies one database per test without exception.

**Impact.** AC-37 cannot satisfy the literal count. Borrowing another test's database would break parallel isolation.

**Change.** Specify exclusive ownership per test, with two databases for AC-37. This requires no feature split.

**Decision: accepted.** Constraints: a test owns its databases alone.

### SR-24 · major · Transport — The first request precedes the required check

**Problem and evidence.** `.claude/skills/architect/stages/spec-review.md:35,42–54,56–64` requires model and effort checks before every request, yet starts a new process with the request already on standard input and checks its log afterward. The text also requires an immediate stop for a missing entry without establishing that the first token-count entry exists at startup.

**Impact.** Stopping after dispatch cannot guarantee the request was withheld from a mismatched session. The timing of the first token-count entry is unverified.

**Change.** Separate new-session initialization from review dispatch. Use a harmless initialization turn, check the required entries once it completes, and send the review only after a match. Distinguish a missing session from an existing session with missing or mismatched evidence so the restart and stop rules at lines 38 and 54 have one outcome each.

**Decision: accepted.** It also is what the owner asked for on 2026-12-25: the model is checked before a request is sent. A new session is started with a harmless message first. Tried the same day: the log then has all entries of the table.

### SR-25 · major · Transport — The owner-session callback conflicts with the review limits

**Problem and evidence.** `.claude/skills/architect/stages/spec-review.md:51,66,68–73` requires an owner-opened reviewer to notify a cloud session while imposing a closed network and a no-network instruction. The message definition supplies no callback identifier. The stage already describes a Claude-side file wait.

**Impact.** Delivery of a completed review can depend on an action the reviewer is forbidden to perform. A missing notification can be mistaken for an unfinished review.

**Change.** Make the response file the completion signal for owner-opened sessions and let Claude own the bounded wait. Keep process completion for Claude-started sessions. On timeout or missing response report the failure before step 4.

**Decision: accepted.** The notification of the owner's session is removed; the response file is the signal.
