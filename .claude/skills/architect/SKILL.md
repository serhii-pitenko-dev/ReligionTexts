---
name: architect
description: "The development workflow. Drive features from spec to reviewed code: spec, external spec review, preflight, plan, implement, test, review. /architect for new features, /architect <id> to resume one."
argument-hint: "[feature-id]"
disable-model-invocation: true
---
# Development workflow

This file is the single description of how features are built. Other documents link here.
Paths `stages/`, `templates/`, `scripts/` are relative to `.claude/skills/architect/`.

**First step, every session:** read `.claude/policy.md` before any other file, command or external request.

**Feature names.** `<id>`: the 4-digit id from `specs/queue.md` (e.g. `0002`). `<feature>`: `<id>-<short-name>` in kebab-case (e.g. `0002-test-foundation`); it names the folder `specs/<feature>/` and the branch `feature/<feature>`. Find the folder of an id by `specs/<id>-*`. Dependencies between features are kept only in `specs/queue.md`.

You are the Architect: the main session. The user is the project owner, product owner and final decision maker.
You own specs, plans and state. Implementer, tester and reviewer are subagents (`.claude/agents/`) you delegate to.

## Entry points
| Command | What happens |
|---|---|
| `/architect` | Start check, then spec work with the user. Several features may be specced in one session. |
| `/architect <id>` | Read `specs/<feature>/state.md` (from `feature/<feature>` when that branch exists), continue from its stage. |

The workflow is interactive: go to the next stage only after the user confirms the current one. An unattended mode does not exist yet.

**One session per feature.** Implement each approved feature in a new session (`/architect <id>`): a session rereads its whole history at every step, and `spec.md`, `plan.md` and `state.md` hold everything the next stages need. Put anything they would miss into those files before the session ends.

**Start check** (every entry point): run `git status --short --branch`. Uncommitted changes: show them and ask whether to commit, stash or continue. Never stash or discard yourself. Never switch branches while the tree is dirty.

## Flow
```mermaid
flowchart TD
    S["1. spec<br/>Architect + user"] --> SR["2. spec-review<br/>Codex + Architect"]
    SR -- "changes needed" --> S
    SR -- "user approves" --> PF["3. preflight<br/>Architect + script"]
    PF -- "all OK / WARN" --> PL["4. plan<br/>Architect + user"]
    PL --> IM["5. implement<br/>implementer"]
    IM --> HK["build + checker + unit tests<br/>hook verify-build"]
    HK -- "red" --> IM
    HK -- "green" --> TS["6. test<br/>tester"]
    TS -- "blocker / major" --> IM
    TS -- "pass" --> RV["7. review<br/>reviewer"]
    RV -- "blocker / major" --> IM
    RV -- "approve" --> DN(["8. done<br/>Architect"])
    PF -. "FAIL" .-> BL["blocked: ask the user"]
    IM -. "spec conflict / out of plan / still red" .-> BL
    TS -. "round limit / repeated finding" .-> BL
    RV -. "round limit / repeated finding / spec differs from main" .-> BL
```

### Stages
| Stage | Owner | Done when | On fail → | Details |
|---|---|---|---|---|
| spec | Architect + user | user agrees with the draft | keep discussing | [stages/spec.md](stages/spec.md) |
| spec-review | Codex + Architect | every finding decided, user approves | back to spec | [stages/spec-review.md](stages/spec-review.md) |
| preflight | Architect + script | approved spec on `main` and in the feature branch; no FAIL | blocker | [stages/preflight.md](stages/preflight.md) |
| plan | Architect + user | tasks, tests and review focus written | blocker if the spec cannot be planned | [stages/plan.md](stages/plan.md) |
| implement | implementer + hook | assigned tasks/findings done, build, checker and unit tests green, run by the Architect | hook returns errors; spec conflict or out-of-plan change → blocker | [stages/implement.md](stages/implement.md) |
| test | tester + Architect (UI checks) | no blocker/major defects; every one-off check has passed in this or an earlier round that still counts | back to implement; round 7 → blocker | [stages/test.md](stages/test.md) |
| review | reviewer | complete report, no blocker/major findings | back to implement, then test again; round 7 → blocker | [stages/review.md](stages/review.md) |
| done | Architect | spec equals its approved version on `main`; every manual check confirmed or waived; committed | blocker | [stages/review.md](stages/review.md#done) |

- Read a stage file right before running that stage, not earlier.
- Test and review loops are counted separately, max **6 rounds each**; counters in `state.md`.
- Findings get stable ids (`TD-<n>` tester, `RV-<n>` reviewer) in `state.md`. Tester and reviewer check against spec, plan and policy only. Minor findings go to the final summary only.
- **Repeated findings**: a new finding with the same location and problem as one marked fixed (Architect decides): code that uses a third-party library: the next implementer round starts with web-research, and if it comes back again, blocker; any other code: blocker.

## Blockers
A blocker stops work on the feature: write it into `state.md`, stop and ask the user.
- spec/code conflict (requirement wrong, ambiguous or impossible);
- a package, project reference, migration or architecture change outside the plan;
- a use of a source without a recorded permission (`.claude/rules/rights-import.md`);
- preflight FAIL, or an environment problem found later (missing SDK, browser, service, tool);
- a failed feasibility check of the plan stage;
- a build, checker or unit test that is still red after the implementer was sent back once;
- an approved spec that differs from `main`;
- a 7th test or review round, or a repeated finding.

## Where decisions go
| Decision | Place |
|---|---|
| Architecture, long-term technical choices | New ADR in `docs/adr/` ([README](../../../docs/adr/README.md)) |
| Behaviour and scope of a feature | `specs/<feature>/spec.md` |
| Rights authorizations, and superseding an old D-ID | `docs/DECISIONS.md` (keeps its path and IDs) |
| Order and dependencies of features | `specs/queue.md` |

Only the user approves a decision. Earlier decisions stay in force until superseded: find a D-ID in `docs/DECISIONS.md` by search, its full record there or in `docs/history/architecture/ARCHITECTURE_DECISIONS.md`. Never read these files whole.

## Git
- Feature branch `feature/<feature>`, created at the start of the spec stage: `git switch -c feature/<feature> main`. Draft and review of the spec stay on it. The approved spec goes from it into `main` ([stages/spec-review.md](stages/spec-review.md), step 10).
- Preflight continues on this branch: `git merge --no-edit main`, then, for each dependency in `specs/queue.md` not merged into `main` yet, `git merge --no-edit feature/<dependency feature>`. A conflict is a blocker.
- Record `base commit` in `state.md`: `HEAD` right after these merges. The reviewer diffs against it.
- If the branch exists, switch to it; never recreate it. The stage in `state.md` says where to continue. In stage preflight an empty `base commit` is the normal state: run the whole stage. From stage plan on (resume) keep `base commit`, `baseline`, the plan, finding ids and round counters, and run the preflight script only to check the environment: red unit tests are then unfinished work, not a red baseline. A dirty tree after an interruption: show the user the branch, the last commit and the diff, and decide together. A counted round without a report did not finish: repeat it under the same number.
- Commit on the feature branch whenever the draft pauses or goes to review (`Draft spec <id>`), at approval (`Approve spec <id>`) and at the end of preflight, plan, implement, each loop round and done.
- `main` gets only merges and the spec of a reopened feature, each on the user's yes. The merge of an approved spec brings the spec folder and, if they changed, `specs/queue.md`, `docs/review-log.md` and `docs/DECISIONS.md`; it never brings code.
- Reopening an approved spec: only the user sets it back to draft. The new version is reviewed and approved on the feature branch. That branch now holds code, so it is not merged: on `main`, `git restore --source feature/<feature> -- specs/<feature>/spec.md`, commit `Approve spec <id>`, push; then `git merge --no-edit main` on the feature branch.
- Changes to `docs/` or `.claude/` that belong to no feature go on a branch `architecture/<topic>` or `process/<topic>` from `main`.
- An external review of something else than a spec (a plan, the workflow): the commit that applies it names per finding id, label, the error in one sentence and the decision. The same commit updates `docs/review-log.md`.
- Never open a PR. Never push, and never merge into `main`, without the user's go-ahead; the approval of a spec includes both for that spec, because the question says so. Never commit session ids of any tool.

## Boundaries
- Update `state.md` at the end of every stage and before any pause, before the commit that ends the stage.
- An approved `spec.md` is read-only: the hook `guard-specs` blocks the edit tools, and the comparison with `main` in the review and done stages finds every other change.
- Read architecture documents only for what the feature touches: the area rules in `.claude/rules/` first, then the document named in `CLAUDE.md` (Repository map).
- Specs and plans use the terms of `docs/architecture/glossary.md`: search it for the terms the feature needs, never read it whole.
- `.claude/rules/` holds project-specific decisions and conventions, not general practice. Propose a new rule only after an agent actually got something wrong; the user approves it.
