# M07-F — tradition descriptions: review packet for the owner

**Created:** 2026-11-14 (Bridge run 20261114-003, task 001) · Related: [M07F_DESIGN_VERIFICATION](M07F_DESIGN_VERIFICATION.md) · [M07_PROGRESS §10](M07_PROGRESS.md#10-block-m07-f-implemented-and-verified-in-isolation-2026-11-14) · [D-051, D-059](DECISIONS.md) · [M05_PROGRESS §3](M05_PROGRESS.md#3-editorial-introductions-basis-and-sources-lib-19) · [Roadmap M07](ROADMAP.md#m07--database-foundation--p1)

> **Decided on 2026-11-15 ([D-104](DECISIONS.md#d-104)).** After viewing the final M07 candidate in the preview, the owner wrote «Окей, я всё подтверждаю и утверждаю, что дальше?» and so approved **all six r1 texts of §2 as written** (en, uk and ru), together with accepting M07. The curated record now lists them as *Reviewed*: reviewer "Serhii (project owner)", 2026-11-15, approval reference D-104. Their wording and every other value are unchanged (Bridge run 20261115-002).
> - **Not approved:** the optional r2 wording suggested in run 20261115-001's owner packet, and general descriptions of the religions. For §1 item 2, the approved descriptions are the collection-scope texts.
> - **Kind of review:** the owner's own review, not a native-speaker review of uk and ru (§1 item 3).
> - **Still needed:** the rollout, commit and push each need their own authorization.
> - *Later on 2026-11-15 ([D-105](DECISIONS.md#d-105), Bridge run 20261115-003):* rolled out to the local stack, where the six texts are served and shown as reviewed, then committed and pushed.
>
> The text below keeps its date and wording as prepared on 2026-11-14.

**Nothing in this packet is approved.** The six texts below are **drafts**. They are recorded as drafts in the isolated verification databases only, and the API never serves them. The worker, the code review and the Bridge assignment do not approve any wording; only the owner does (D-051, LIB-19). This packet prepares that decision and records no decision.

## 1. What is asked of the owner

1. **Wording.** For each of the six texts: approve as written, approve with changes, or reject.
2. **Kind of description.** The drafts restate the approved Phase 1 *collection scope* (D-059); they do not describe the traditions themselves. Whether a scope statement is enough for "owner-approved editorial descriptions" (ROADMAP M07 scope, acceptance 4), or whether general descriptions of Christianity and Buddhism are wanted, is the owner's choice. General descriptions need sources chosen by the owner first (§4).
3. **Languages.** The uk and ru texts are AI translations with no native-speaker review (L10N-15). Approve them, have them reviewed, or approve only the en texts (uk and ru readers then see the en text, marked as English; §5).

Deployment, recording on the live database, commit and push are separate authorizations; approving a wording does not give them.

## 2. The six drafts

All six are revision 1, state **Draft**, origin *editorial*, AI-assisted (drafted and translated by Claude, 2026-10-26, M05 task 001), with **no citation**. Each is byte for byte the UI introduction the tradition pages have shown since M05 (`TraditionText` resources `Tradition.{key}.Intro`; checked by script, `data/verification/20261114-003/build/drafts-vs-resx.txt`). All are in Unicode NFC.

| Key | Lang | Text |
|---|---|---|
| `christianity-description-en-r1` | en | The planned collection covers the four canonical Gospels and available non-canonical Gospels, with their manuscript witnesses, editions and translations. |
| `christianity-description-uk-r1` | uk | Запланована колекція охоплює чотири канонічні Євангелія та доступні неканонічні євангелія разом із рукописними свідками тексту, виданнями й перекладами. |
| `christianity-description-ru-r1` | ru | Запланированная коллекция охватывает четыре канонических Евангелия и доступные неканонические евангелия вместе с рукописными свидетелями текста, изданиями и переводами. |
| `buddhism-description-en-r1` | en | The planned collection covers the Pali Sutta Piṭaka, the parallel Chinese Āgamas, Sanskrit and Gāndhārī witnesses and selected Mahāyāna sūtras. |
| `buddhism-description-uk-r1` | uk | Запланована колекція охоплює палійську Сутта-пітаку, паралельні китайські Агами, санскритських і гандхарських свідків тексту та вибрані сутри махаяни. |
| `buddhism-description-ru-r1` | ru | Запланированная коллекция охватывает палийскую Сутта-питаку, параллельные китайские Агамы, санскритских и гандхарских свидетелей текста и избранные сутры махаяны. |

Recorded with each text (`Curation/Library/editorial-texts.json`):
- **Basis:** "Restates the Phase 1 collection scope approved by the owner in decision D-059 (docs/DECISIONS.md); first written as the M05 prototype introduction (docs/M05_PROGRESS.md §3). No bibliographic citation: the text makes no claim beyond that decision."
- **Curation reference:** "Bridge run 20261114-003 (owner-approved goal of 2026-11-14): M07-F drafts prepared for owner review. This authorizes recording the drafts, not their wording." The system refuses an approval reference equal to it.

## 3. Comparison with D-059

D-059 (approved) is the only basis. The drafts shorten it; the owner may want some of the omitted qualifications back.

| Tradition | D-059 says | The en draft | Left out or changed |
|---|---|---|---|
| Christianity | "the four canonical Gospels; available non-canonical Gospels; ancient manuscript witnesses and machine-readable transcriptions; relevant textual editions and published translations" | "the four canonical Gospels and available non-canonical Gospels, with their manuscript witnesses, editions and translations" | "ancient"; "machine-readable transcriptions"; "relevant textual"; "published". "with their" ties the witnesses, editions and translations to these Gospels, which D-059 implies but does not say |
| Buddhism | "the Pali Sutta Piṭaka, prioritizing foundational discourses; parallel Chinese Āgamas; relevant Sanskrit and Gāndhārī witnesses; selected foundational Mahāyāna sūtras, introduced incrementally" | "the Pali Sutta Piṭaka, the parallel Chinese Āgamas, Sanskrit and Gāndhārī witnesses and selected Mahāyāna sūtras" | "prioritizing foundational discourses"; "relevant"; "foundational" (sūtras); "introduced incrementally" |

Points in the uk and ru wording to check (not errors found, only choices a native speaker should confirm):
- "свідків тексту" / "свидетелей текста" ("witnesses of the text") is longer than the en "witnesses".
- Canonical "Євангелія"/"Евангелия" is capitalized and non-canonical "євангелія"/"евангелия" is not; the en text capitalizes both.
- The transliterations "Сутта-пітака", "Агами", "махаяна" / "Сутта-питака", "Агамы", "махаяна", and the omitted diacritics (Piṭaka, Āgamas, sūtras).
- "Запланована колекція" / "Запланированная коллекция" for "the planned collection".

The texts describe a *planned* collection. The library holds one text today (the Gospel of John, Synodal translation); the texts make no claim about what is already available.

## 4. Sources

The drafts cite nothing because they state only the project's own approved scope; their basis names D-059. A general description of a tradition makes factual claims and needs verifiable sources (D-051, I-17).

On 2026-10-26 (M05_PROGRESS §3), Britannica and Merriam-Webster returned HTTP 403 to the worker's fetch tool, the Harvard Religious Literacy Project host did not resolve, and SEP "Buddha" (Siderits, substantive revision 2023-03-06) was verified but not used because no equivalent source for Christianity was found. The owner's choice of sources for general descriptions is still pending. This run acquired no sources (the goal excludes it) and invented no citation.

The five recorded bibliographic references (M07-D) are about specific Buddhist parallels and the Gospel of Thomas; none supports a general description of either tradition.

## 5. How an approval is recorded

The system lets an approval be recorded only as evidence, never by a flag alone:
- **Approve as written:** in `backend/ReligionTexts.Api/Curation/Library/editorial-texts.json`, change that text's `"state": "Draft"` to `"Reviewed"` and add

  ```json
  "review": {
    "reviewer": "<who reviewed>",
    "reviewedOn": "<yyyy-MM-dd>",
    "approvalReference": "<where the owner's approval is recorded, e.g. a DECISIONS entry>"
  }
  ```

  leaving every other value byte for byte the same. `editorial record` then marks the recorded draft as reviewed and writes nothing else. The review date may not be later than the day it is recorded; the approval reference must differ from the curation reference.
- **Approve with changes:** add a **new** text with a new key and revision 2 (for example `christianity-description-en-r2`) with the approved wording, as `Reviewed` with its review. Revision 1 stays recorded as a draft and is never served. A recorded text is never rewritten.
- **Reject or postpone:** change nothing. The tradition page keeps the UI introduction, labelled "Editorial draft, not yet reviewed" and "Based on the collection scope approved for this project."
- **Only some languages:** approve those. The page then shows, for each UI language, the approved text in that language, otherwise the approved English text, otherwise the first approved one by language tag, and marks the text's language whenever it differs from the UI language (L10N-09).

What a reader sees for a reviewed text (verified with synthetic texts in an isolated database only): the paragraphs, "Editorial text, reviewed on ‹date›", "Approval: ‹reference›", "Drafted with AI assistance." when it is, the language badge when needed, and the sources in their recorded order. Recording an approval on the live database needs a separately authorized deployment of this block.

*2026-11-15 (Bridge run 20261115-001; candidate `verify-m07h-20261115`, not deployed):* the home page's cards now show the same as the tradition page: a reviewed text, when there is one, replaces the draft there too, and a failed request shows an error with *Retry* instead of the draft ([M07_ACCEPTANCE_REPORT §5.2](M07_ACCEPTANCE_REPORT.md#52-home-page-and-request-failure-resolved)). "Reject or postpone" above still keeps the labelled draft. The owner's Russian packet of that run lists the six texts and the decisions asked for.

*2026-11-15 (Bridge run 20261115-002):* the owner's approval as written was recorded by the "approve as written" path above, for all six texts: `"state": "Reviewed"` plus `review` (reviewer "Serhii (project owner)", `reviewedOn` 2026-11-15, `approvalReference` "D-104 (docs/DECISIONS.md): the owner's approval of 2026-11-15"). Every other value is byte for byte the same. It is in the candidate `verify-m07i-20261115`, which was verified in isolation ([M07_ACCEPTANCE_REPORT §4.1](M07_ACCEPTANCE_REPORT.md#41-approved-descriptions-candidate-i-run-20261115-002)) and is not deployed. The last sentence of this packet ("Recording the owner's approval in DECISIONS is the owner's step") was followed: the owner instructed the recording of D-104 through the owner-approved goal of that run.

Recording the owner's approval in [DECISIONS](DECISIONS.md) is the owner's step; the worker never adds an approved decision.
