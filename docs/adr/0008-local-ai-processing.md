# ADR 0008: Local AI processing, separate from serving, with a resumable executor

Status: accepted (2026-12-24, by the owner on the decision card of 20:23 UTC)
Date: 2026-12-24
Covers or supersedes: D-018, D-030, D-031, D-032, D-100, D-135, D-136; also reflects D-144

## Context
Cost, privacy and independence matter for a non-commercial project (D-018). Analysis takes long and must be reproducible (D-031). Long runs must not depend on an assistant session and must be safe to stop (D-135). A silent retry, skip or change of model would make results incomparable and hide faults (D-136). A lost connection is a different case: repeating the step is safe and useful (D-144).

## Decision
- The core application supports local AI. Paid cloud AI is never mandatory for basic functionality.
- AI capabilities sit behind application-level interfaces; none exists yet. No orchestration framework without justification; Ollama is optional.
- Large analysis runs asynchronously on the owner's computer, separate from public serving. Results are stored, not computed when a page opens.
- Background processing starts inside the monolith, with progress, status, retries, failure reporting and recovery after a restart.
- Long analysis runs get an autonomous local executor, independent of Codex, Claude and Bridge:
  - it runs for a fixed active time, until a clock time, until completion, or until a manual stop;
  - pause finishes the current unit; stop and deadline interrupt it safely;
  - progress and results are saved atomically, without duplicates or late writes;
  - it shows progress and the remaining estimate, and releases the GPU;
  - after a reboot it resumes only on the owner's command.
- Failures, for imports and analysis runs alike (D-144):
  - transient (network or database connection lost, service restarting, deadlock): a few retries with a growing pause, then stop;
  - systemic (error in code, invalid data, missing right, out of memory or disk): stop at once and store the reason;
  - unknown: treated as systemic;
  - only the unfinished step is repeated, only if this cannot create duplicates, and every retry is logged.
- A stop ends the whole run: no skipping and no change of model. Completed work is kept, resources are released, diagnostics are written locally without secrets. The owner resumes the run after the correction. Uncertain content goes to review and is not a failure.

## Rejected alternatives
- **Retrying failed items separately**: a run that stops has no list of failed items (D-136).

## Consequences
- **The executor is not built.** It is feature 0004. Today only `processing.analysis_run` exists for the provenance of its runs.
- No application interface to an AI model exists in the code yet, because the site only reads prepared results.
- Import jobs exist and retry transient errors, three attempts by default; permanent errors fail at once. They also retry unknown errors, which D-144 treats as systemic; feature 0010 is proposed for this.
- The number of retries and the exact error classes for the executor are open and belong into the spec of feature 0004.
- Where executor state is hosted (OQ-55) and how results are published (OQ-56) stay open.
