> **M05 final status (2026-11-05): accepted complete in approved prototype scope.** Task053 reviewed; no open mandatory M05 blockers. Earlier pending-review wording below is historical and superseded by [Final review](M05_FINAL_REVIEW.md). Limits and owner exclusions remain explicit.

# M05 handoff: draft for review

Bridge run 20261027-001, tasks 052–053, 2026-11-05.
- **Blockers:** none open known. B1 was corrected in task 053, **pending final independent review**.
- **Not claimed:** M05 is not declared complete and there is no owner sign-off.

The criterion-by-criterion assessment is [M05_ACCEPTANCE_REPORT](M05_ACCEPTANCE_REPORT.md); the history is [M05_PROGRESS](M05_PROGRESS.md).

## App

- **Address:** <http://127.0.0.1:8080>, running and left running. It needs no account.
- **Start and stop:** `docker compose up -d` and `docker compose stop` in `backend/`. **Never** `down -v` ([backend/README](../backend/README.md)).
- **Containers:** `religiontexts-api-1`, image `religiontexts-api:local` `sha256:18b5a0e1…` (task 053), and `religiontexts-postgres-1`.
- **Smoke:** `scripts/smoke.ps1`, run directly. It passed 29/29, all 879 verses of John identical to the source, on this image (task 053).
- **Routes:**
  - Home, the two tradition pages, the library and the John reader (`/read/synodal-john/1`), Settings (`/settings`).
  - Seven labelled demonstrations under `/demo/…`, reached from Settings.

## Run and task state

- **Tasks 001–052:** reviewed and accepted, each within its stated scope, except the three interrupted tasks.
- **Interrupted tasks.** Tasks 037, 043 and 050 disconnected before reporting, and the Bridge reconciled them as blocked. They are not successful tasks. Their deliverables were checked, completed and reviewed through the recovery tasks 038, 044 and 051, without replaying them.
- **Task 053:** the B1 correction, awaiting final independent review.
- **Review notes:** each is in its task's section of M05_PROGRESS §2 and in the Bridge prompts.
- **Uncommitted:** all M05 work is uncommitted in the working tree. The run allows no commits; commit only when the owner asks (D-048).

## Owner decisions in this work

- **2026-10-26:** M05 authorized (run 20261026-002). OD-RT: the slice uses the real Russian Synodal Gospel of John (D-102, D-103).
- **2026-10-27:** complete M05 in small reviewed steps (run 20261027-001).
- **2026-10-30:** the Parallels demonstration uses one standard Gospel parallel with verified references and a cited source.
- **2026-11-01:** screen-reader validation is excluded from M05. This is excluded scope, not a pass.

**Not owner decisions:**
- the defaults delegated for OQ-21–OQ-24;
- T1 and T2;
- the shell's tablet drawer;
- the `lang=""` marking of B1;
- every other choice marked [R] in M05_PROGRESS.

The review's readings of D1, D2 and D5 are review decisions, not owner decisions. The owner may change any of these.

## Verified capabilities

Reviewed. The broad matrices behind them are worker evidence, run on the build current at their time:
- **Settings,** persisted and independent of each other:
  - interface language (en, uk, ru);
  - theme (light, dark, system);
  - preferred language of texts, with a truthful fallback;
  - reading text size.
- **Shell, home and tradition pages:**
  - the responsive shell and the three-area home with equal Christianity and Buddhism cards;
  - tradition pages with an editorial-draft description, works, and the timeline area's no-dating-data state.
- **The John reader:**
  - paging, passage selection and links, the breadcrumb;
  - the research panel (Original text, Translations, Witnesses, Parallels) with truthful no-data states.
- **Labelled, isolated demonstrations from authentic sourced samples:**
  - the fragmentary Greek markings, alone and in a reader-style layout with one witness;
  - one Gospel parallel;
  - a one-entry timeline;
  - Coptic, Classical Chinese and pointed Hebrew (RTL) specimens, with self-hosted OFL fonts.
- **Accessibility and localization:**
  - keyboard operation with visible focus, and contrast;
  - the axe scan and its fixes;
  - 360/768/1280/1920 layouts;
  - en/uk/ru with no missing keys;
  - the terminology list.

## Limitations

- **Platform:** Chrome 156 on Windows 11 only, with no real devices (D5). No screen reader, which the owner excluded.
- **Evidence age:**
  - the journeys (8e) ran on the build of 2026-10-31;
  - the 90 output screenshots are task 042's build of 2026-11-01.

  Later changes are covered by their own tasks' checks, not by a rerun on the final image.
- **Terminology and editorial content:**
  - uk/ru terms are provisional (OQ-39, before M09);
  - the tradition introductions are unapproved drafts (D-051).
- **Missing data:** no witness, parallel, dating or alignment data in the real catalogue. The populated layouts exist only as isolated demonstrations, and full §12.7–§12.8 behaviour is M09.
- **Advisory accessibility notes:** V3b (axe best practice) and the unnamed popup listbox (framework).
- **Not complete:** L10N-11. Devanagari, UX-04's Devanagari fallback and numerals inside RTL text are unverified Phase 1 obligations (D2).
- **The B1 marking:** the dataset title is marked as of unknown language, not tagged per part. Per-part tags need language-tagged metadata (L10N-12).

## Remaining actions

1. **Final review.** An independent review of task 053 (B1) and of this handoff.
2. **Decide on M05.** The review and the owner decide on M05 completion.
3. **On completion:** delete the run's monitoring and leave the app running (goal). Commit only if the owner asks.
4. **Later, not M05:**
   - the OQ-39 terminology review;
   - approval of the editorial introductions (D-051);
   - Devanagari and RTL numerals when such content arrives;
   - optional other browsers or devices (D5);
   - M07–M09 data for the timeline, witnesses, parallels, works metadata and tagged dataset titles.
