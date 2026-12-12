# Lead — change-doc-edit-lane

- Issue: thoenissen/Reihitsu#2218 — "squad: a text-only edit of an existing change doc has a lane that admits it". Labels `maintenance`, `agent-filed`: its goals are proposals. Triage comment (agent text): milestone 1.8.0, own run.
- Branch: `claude/great-bohr-pjdkfs` (session-designated). Draft PR: thoenissen/Reihitsu#2259.
- Slug: `change-doc-edit-lane`.

## Intake check

Run on `main` (c20d397): appending a blank line to `sdd/changes/2026-10/doc-comment-move-owner.md` and running `scripts/lane-check.sh docs --head worktree` prints `TEXT-ONLY PROOF: PASS` and `LANE CHECK: mismatch — claimed docs, diff needs behavior-change`. The goal does not hold yet; the run goes on.

## Lane

**Tooling.** The issue changes the lane-check classifier in `src/Reihitsu.Tooling/` with its tests in `tests/Reihitsu.Tooling.Test/`, and its statement in `scripts/README.md` and `squad/lanes.md` — all tooling, test, or text paths.

Roles: test implementer (the tool has tests) → implementer → cleaner (C# changes) → spec checker → auditor → validator. Skipped: spec author and skeptic — the tooling lane runs neither; no spec under `sdd/specs/` covers the lane check.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Claim | Which lane does a text-only edit of an existing change doc need (the issue's open choice)? | The `docs` lane admits it: a change doc the diff **modifies** — present at the base and at the head — is classified as text. A change doc the diff **adds** or **deletes** (a rename counts as both, as today) keeps the change-doc category and its current rules, so a new change doc still needs `behavior-change`, and a `behavior-change` claim still needs an added change doc in its diff. `scripts/README.md` (the lane-check table and rules) and `squad/lanes.md` state this one rule, and the classifier and its tests agree with it. | Change docs are history and are not edited after merge to record later decisions (`sdd/README.md`, *Change docs*); a modification of a merged one is a record correction, which the docs lane (spec author writes, spec checker checks) fits. A change doc a run writes is new against `main`, so a run that records a decision always adds one. | Lanes and tooling are internal (`squad/maintainer.md`). | — |
| 2 | Claim | Change doc for this run? | None. | The run touches no spec; `sdd/README.md`, *When a change doc is required*. The rule lives in the lane-check table and `squad/lanes.md`. | Process-only. | — |

## Follow-up candidates

None yet.

## Worklist / next step

- Next: spawn the test implementer (tooling lane, first role).
