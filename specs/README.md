# Specs

Process: see the [development workflow](../.claude/skills/architect/SKILL.md#flow). Order of features: [queue.md](queue.md).

One folder per feature: `NNNN-short-name/` (4-digit id from `queue.md`, kebab-case), created by `/architect`. Dependencies between features live only in `queue.md`.

| File | Content | Written by |
|---|---|---|
| `spec.md` | Requirements, rights and provenance, acceptance criteria; `status`: `draft` or `approved` | architect + owner |
| `plan.md` | Implementation, test and review scope | architect |
| `state.md` | Stage, branch, base commit, loop rounds, findings, blocker | architect |
| `reports/` | `spec-review.md`, `implement-<n>.md`, `test-<round>.md`, `review-<round>.md` | architect, subagents |

Only the owner approves a spec. An approved `spec.md` is read-only for Claude: the hook `guard-specs` blocks the edit tools, and the review and done stages compare it with `main`.

From approval the spec is the source of truth for the behaviour of its feature. `docs/REQUIREMENTS.md` is the backlog it takes from.

## Workflow trials, phase 1 (2026-12-24)

Hook trials ran in Claude Code (guard-specs 2.1.355, verify-build 2.1.358), the others in temporary clones.

| Trial | Result |
|---|---|
| Edit tool on a draft spec | passes |
| Edit and Write on an approved spec | blocked, file hash unchanged |
| Approved spec changed or deleted through a shell | found by the comparison with `main` |
| Review answer that names an old commit | rejected |
| Preflight: forbidden reference, missing project, no discovered test, uncommitted changes | red |
| Implementer stops with a build error | sent back three times, then `STILL RED`, `.review/verify-build.failed` stays |
| Implementer stops with a green build | not sent back, the marker is removed |

Not tested: `onFailure: block` when the guard script is missing or times out. Seen in the trial: `STILL RED` is stored only in the transcript of the implementer; the main session sees the marker file and the report.
