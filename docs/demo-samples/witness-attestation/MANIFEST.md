# Demonstration proposal: one witness with attestation statuses (P.Cair. Zen. 3 59450)

**Status:** a data and source specification from run 20261027-001, task 026 (2026-10-30), **accepted as preparation**, with the implementation decisions in §9. Its isolated demonstration was implemented in task 027 (§9) and is **accepted** as the isolated one-witness reader-layout demonstration, with its stated coverage and platform limits.
- **What it is:** a proposal only, with no UI. It is for an isolated, labelled *Witnesses* demonstration (UI_UX_GUIDELINES §12.7, RDR-23, TXH-02) placed in a reader-style layout beside the fragmentary markings already demonstrated (§12.9, RDR-24).
- **What it is not:**
  - Not an import authorization (D-097).
  - Not catalogue data.
  - Not a witness of John or of any work in the catalogue.
- **Changes:** no UI, page, provider, data file, CSS, font or Docker change was made, and nothing was downloaded.
- **Status of the choices:** those marked **[R]** are recommendations under delegated scope, not owner decisions.

Progress: [M05_PROGRESS](../../M05_PROGRESS.md) §2.25.

## 1. Source: reuse of the accepted Greek sample

The demonstration reuses the record of the accepted fragmentary-transcription demonstration (tasks 010 and 011). Its source, bytes and rights are in [fragmentary-greek/MANIFEST.md](../fragmentary-greek/MANIFEST.md).

**Files reused, re-hashed in task 026 (unchanged):**
- **DDbDP record** `p.cair.zen.3.59450.xml`: 4,063 bytes, SHA-256 `bfd90a90ded062950e43f5b247d68cdd1124af339c5f4eb87bb94d46d3696270`. The same bytes are in three places: the manifest's `source/`, the Web asset of task 011, and the task 010 evidence.
- **HGV metadata record 1089:** pinned at idp.data commit `d9387868bbe30de24f4674805b28ae1070029e1b`, path `HGV_meta_EpiDoc/HGV2/1089.xml`. 3,674 bytes, SHA-256 `74c43f365a14407a0c4ef6606ae4ab31f68b8991baa286809827ee3cfc58276c`, kept in the task 010 evidence. The task 011 page already quotes its title and links to it.

**Why reuse is enough for a minimal example:** the records support a truthful identity for one physical object, a transcription with line-level markup, a catalogue dating and stated unknowns (§2, §3). They cannot support several witnesses of one work. §6 lists what that leaves out, and no other source was sought.

## 2. Identity: what the records state, and what is unknown

| Field | Value | Source |
|---|---|---|
| Witness (physical object) | A papyrus fragment: material "Papyrus" | HGV `<material>` |
| Short description | "Fragment of letter from Iason to Zenon"; keywords "Brief (geschäftlich)", "Iason an Zenon" | HGV `<title>`, `<term>` |
| Designation | **P.Cair. Zen. 3 59450**, the principal edition and its number. It identifies the object through its publication | HGV principal edition; DDbDP `<head>` |
| Identifiers | Trismegistos text TM 1089; HGV 1089; DDbDP file 1089; `p.cair.zen;3;59450` | Both records' `<idno>` |
| Siglum | **None in the records**, and none is invented. Show *Designation*, not *Siglum* **[R]** | — |
| Holding institution, collection, inventory number | **Unknown.** HGV's `<msIdentifier>` holds only `<settlement>unbekannt</settlement>`. "P.Cair. Zen." is the name of a publication series, so nothing is inferred from it | HGV |
| Place of origin | **Unknown:** `<origPlace>unbekannt</origPlace>` | HGV |
| Date | `<origDate notBefore="-0275" notAfter="-0226" precision="low">Mitte III v.Chr.</origDate>`. HGV's general note gives the basis: "Datierung nach dem Rahmen des Zenon - Archivs." | HGV |
| Hands, correctors | **None recorded:** no `hand`, `handShift` or `handNote` | Both records |
| Illustrations | "keine". HGV links an IPAP query URL as a figure. It was **not inspected** and is not used, and no image is shown (D-066) | HGV |
| Editor of the 1928 edition | **Not named** in the records | — |

**Entities kept apart (TXH-01).** The demonstration labels each by its kind and never presents one as another:
- the **witness** is the papyrus;
- the **transcription** is the DDbDP digital edition (the record above);
- the **printed edition** is P.Cair. Zen. 3 59450 (1928);
- the **text** is a documentary business letter (TM 1089). It is not a literary work and not in the catalogue.

**Not claimed.** The records do not say whether this papyrus is the letter as sent, a draft or a copy, and no autograph is assumed. They do not say whether other copies exist either. The demonstration says nothing about either question.

## 3. Bounded selection and what each line attests

**Selection:** the whole edition, lines 1–6, the same text the accepted demonstration shows.
- **References:** the edition's line numbers. They are physical locators, and they are the only reference scheme the records give; no other mapping is invented.
- **Unit:** one line at a time is selectable **[R]**.

**How each line is read.** The markup is read from the record (`checks/line-evidence.txt`). Statuses follow the derivation rules of DOMAIN_MODEL §6.6 (R-25).
- **Witness text:** in `choice`, the written form `orig`; in `subst`, both readings.
- **Not witness text:** supplied text and gaps.
- **Review state:** every basis is a direct source statement (transcribed text or lacuna markup). Each is therefore an **observation**, not *provisional* (R-38).

| Line | Markup in the record | Status | Basis |
|---|---|---|---|
| 1 | none | **Present in surviving text** | 14 transcribed letters; no gap or supplied text |
| 2 | ancient correction (`subst`, `add`, `del`) | **Present in surviving text** | Transcribed text. The correction is a matter of reading layers, not of status |
| 3 | regularized spelling (`choice`) | **Present in surviving text** | Transcribed text, as written |
| 4 | `supplied reason="lost"` twice (ς; ὀ in both forms); `unclear` φ, ον | **Breakdown, no single status** **[R]** | Transcribed text, plus text the record marks as lost and supplied by the editor (open point 2) |
| 5 | `gap reason="illegible"` 1 character; `gap reason="lost"` 3 characters; `supplied reason="lost"` " ἐν"; `unclear` τ | **Breakdown:** *present in surviving text* (τῶι δεσμω) and *physically missing or damaged* (the 4 characters under gap markup) | Transcribed text, plus lacuna markup with reasons lost and illegible. The supplied " ἐν" falls under open point 2 |
| 6 | `gap reason="lost" extent="unknown" unit="line"` | **Physically missing or damaged** | Lacuna markup: lines lost from here, number unknown |

**Statuses this source supports:**
- **Present in surviving text:** yes (lines 1–3; parts of 4 and 5).
- **Physically missing or damaged:** yes (line 6 onward; the 4 characters of line 5 under gap markup).

**Statuses not supported, and not shown or invented:**
- ***Absent where corresponding text survives:*** this needs another witness of the same text, or a source that states the absence. The records have neither.
- ***Outside manuscript coverage:*** this needs an extant-coverage record against a wider reference scheme. The loss after line 5 is marked as lost, which is *physically missing*, not outside coverage.
- ***Insufficient evidence:*** every line has transcription data, so no line falls back to this default.

**Coverage, as recorded:**
- **Transcription coverage:** edition lines 1–6.
- **Surviving text:** lines 1–5.
- **Line 6:** begins a loss of an unknown number of lines.
- **Original extent:** unknown.

## 4. Minimal demonstration data and actions [R]

One static record, held by the demonstration's own provider, like the other demonstrations (INT-03). The transcription is still read from the SHA-checked Web asset by the existing parser.

**The witness entry (§12.7):**
- **Designation and short description:** the HGV title, quoted in English with `lang="en"`, as task 011 already does.
- **Date:** the verbatim "Mitte III v.Chr." with a localized gloss ("mid-3rd century BCE"), attributed to HGV with its basis.
  - The numeric bounds stay in the data but are not displayed. Their year convention is not checked (§7).
- **Status for the selected line:** a chip with icon and text, `text-primary` on a neutral chip.
  - Icons: filled circle for *present*, broken circle for *physically missing or damaged*.
  - Lines 4 and 5 show their breakdown instead of one chip.
- **Basis:** one line, for example "Observation: lacuna markup in the transcription".
- **Reading:** the selected line, rendered with its markings by the existing renderer (`lang="grc"`).

**Witness details (§12.6):**
- the designation and identifiers;
- holding institution: unknown;
- origin: unknown;
- material;
- the dating with its source;
- the coverage of §3;
- the transcription's provenance and licence, with the DDbDP and HGV attribution (§5).

**Actions:**
- ***Open transcription:*** a link to the existing `/demo/fragmentary-transcription`.
- ***Witness details:*** a disclosure.
- ***External link*** to the papyri.info record, opening outside the app. It is labelled as the transcription's page, not as an archive.

**Not offered:**
- ***Show witnesses not covering this passage:*** there is one witness and nothing to hide. The page says so.
- No control for any unsupported status.
- No image.

**Layout:** an isolated page, reached only from Settings and labelled *Demonstration data*.
- **Text column:** the six lines, with the existing markings, legend and notes. Each line is selectable, as in the reader.
- **Panel:** a research-panel-style *Witnesses* section, beside the text from 1280 px and below it on smaller screens.
- **Unchanged:** the real reader, its panel, the catalogue, the API and the database.

**Wording (TXH-03).** Never "removed", "added", "original" or "corrupted" in any status or witness text.
- The accepted marking label "Added above the line" (task 011) describes the scribe's physical addition (EpiDoc `add`) and stays in the legend only.

## 5. Rights and attribution

**DDbDP transcription:** unchanged from [fragmentary-greek/MANIFEST.md §2](../fragmentary-greek/MANIFEST.md#2-rights).
- CC BY 3.0, with the copyright notice kept.
- Authorized by review only for local storage and private display as isolated demonstration data.

**HGV metadata:**
- **Licence:** the HGV file has no licence statement of its own. The idp.data README states: "This data is made available under a Creative Commons Attribution 3.0 License, with copyright and attribution to the respective projects."
- **Proposed attribution [R]:** "Metadata: Heidelberger Gesamtverzeichnis der Griechischen Papyrusurkunden Ägyptens (HGV), record 1089, through papyri.info (idp.data), CC BY 3.0, <https://creativecommons.org/licenses/by/3.0/>."
- **Wider use than before:** task 011 displays only the HGV title. Displaying the date, place, material and holding fields extends that. Review should confirm it falls under the same local, private, isolated scope (open point 3).

**Not authorized:** commits, redistribution, public display or deployment, import, and any AI use (unchanged).

## 6. What this example covers, and what is still missing

**It would cover**, once implemented and reviewed:
- **RDR-23 acceptance 1, for one witness:** its status and reading for the selected line.
- **RDR-23 acceptance 3:** an external link opening outside the app.
- **TXH-02 for two of five statuses:** each with icon and text, a recorded basis and its review state.
- **TXH-01 kind labels.**
- **The §12.9 markings shown inside a reader-style layout:** an isolated layout, not the real reader.

**Still missing:**
- several witnesses of one work, and their sorting by dating hypothesis;
- *Show witnesses not covering this passage*;
- the statuses *absent*, *outside manuscript coverage* and *insufficient evidence*;
- a siglum and a holding institution;
- a corrector's siglum (§12.9);
- a mapping to a work's reference scheme;
- witness data in the real reader.

Most of these need a work with several witnesses and attestation data. That belongs to later milestones (LIB-11, TXH-04, TXH-05), or would be a witness of John, which this demonstration must not be.

## 7. Dating, recorded for possible later timeline work

**Recorded only.** No timeline work or dating research was done.
- **HGV's claim, verbatim:** "Mitte III v.Chr.", with `notBefore="-0275" notAfter="-0226" precision="low"`. The basis is HGV's note on the Zenon archive.
- **Proposed classification [R]:** a catalogue claim about the witness's production (event type W, DOMAIN_MODEL §6.10).
- **Left open:**
  - which basis category of the domain model fits HGV's note;
  - whether HGV's signed years are historical or astronomical. A later task must check this before converting.
    - **Checked in task 028** (accepted with qualifications): historical numbering with no year 0, so `-0275` is 275 BCE and `-0226` is 226 BCE ([timeline/MANIFEST.md §2](../timeline/MANIFEST.md#2-the-numeric-year-convention)). The demonstration of §9 still shows the date as text only. The bounds appear only on the separate timeline demonstration (task 029, timeline manifest §6).

**Where it could be used:** only in an isolated demonstration (TL-10 is not MVP). The business letter is not assigned to a tradition in this library, so it is never placed on a tradition's timeline.

## 8. Open points for review

1. **Reuse.** One documentary papyrus as the single witness of its own text. It is accepted as truthful but cannot show comparison across witnesses (§6).
2. **Lines 4 and 5.** DOMAIN_MODEL §6.6 derives *physically missing or damaged* from gap markup. It does not say whether `supplied reason="lost"` counts, nor how a line holding both surviving and lost text resolves.
   - **Recommended [R]:** show the breakdown without a resolved chip, and invent no rule. A demonstration limited to lines 1–3 and 6 is the smaller alternative.
3. **HGV fields.** Confirm that displaying the date, place, material and holding fields falls under the existing delegated scope (§5).
4. **Date display.** The verbatim expression with a gloss, and no numeric years until their convention is checked (§7).
5. **Label.** *Designation* in place of *Siglum*, because no siglum exists.

**Evidence:** `data/verification/20261027-001/task-026/` (local, not committed). `checks/line-evidence.js` reads the reused files and writes `checks/line-evidence.txt`: the hashes, the markup of each line and the HGV fields quoted above.

## 9. Decisions at acceptance and the implementation (task 027)

**Decisions at acceptance [R]** (task 027 prompt). These are delegated, scoped choices, not owner approvals. They settle the open points of §8:
1. **Reuse:** ONE displayed witness to its own text. It is never a witness of John, and nothing claims that no other copies exist.
2. **Lines 4 and 5:** a descriptive breakdown with no single resolved status. It separates surviving and uncertain text, text supplied by the editor where the papyrus is lost, explicitly lost gaps and illegible gaps. Illegibility is not equated with a physical cause, and DOMAIN_MODEL is unchanged.
   - **Line 6:** an unknown extent of loss begins here, not exactly one lost line.
   - **Lines 1–3 and 6:** these may show source-reported chips with their basis.
3. **HGV fields:** authorized within the approved isolated local scope, with attribution and source links. Unknown repository, holding and place fields read "not recorded in this source".
4. **Date:** "Mitte III v.Chr." with a localized gloss, shown as HGV's dating, without numeric bounds.
5. **Label:** *Designation*, with no invented siglum.

**Implementation (task 027, accepted):** `/demo/witness-attestation` ([M05_PROGRESS §2.26](../../M05_PROGRESS.md#226-witnesses-demonstration-one-witness-of-its-own-text-run-20261027-001-task-027)).
- **The text:** the accepted record of §1, through the same provider, parser and renderer.
- **What each line attests:** read from its markup in the reading the line shows (`LineEvidence`), not stored. The result is the per-line table of §3. Line 4's supplied ὀ is counted once: the other one belongs to the regularized form, which the notes show.
- **The panel:** §4's minimal data and the three actions. No image, siglum, hand, relationship, other witness, coverage filter or timeline is shown.
- **Source kept:** `source/hgv-1089.xml` (the HGV record at commit d9387868, 3,674 bytes) and `source/idp.data-README.md` (its licence statement).
  - Both are byte-identical to the task 010 evidence copies, with `SHA256SUMS`.
  - There is no line-ending conversion (`source/.gitattributes`).

| File | SHA-256 |
|---|---|
| `source/hgv-1089.xml` | `74c43f365a14407a0c4ef6606ae4ab31f68b8991baa286809827ee3cfc58276c` |
| `source/idp.data-README.md` | `4a637c86b5a3f3482315388721f28ba0d2576325e2276f0cb26ada490a2967f3` |

**Differences from §4 [R]:**
- The chips show the §17 status names in full, rather than §12.7's short chip texts, which have no uk or ru glossary entries.
- Coverage is stated from the transcription's lines.
- On lines that have a note, the breakdown says which reading it counted.

**Evidence:** `data/verification/20261027-001/task-027/` (local, not committed).
