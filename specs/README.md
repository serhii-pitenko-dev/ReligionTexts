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
