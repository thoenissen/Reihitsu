# Lead — trivia-free-measurement

- Issue: thoenissen/Reihitsu#2175 — `agent-filed` (goals are proposals), labels `maintenance`, milestone 1.9.0.
- Slug: `trivia-free-measurement`
- Branch: `claude/trusting-brahmagupta-mhqnbw` (designated by the session)
- Draft PR: thoenissen/Reihitsu#2185
- Lane: **tooling** — the issue adds a repository script (`scripts/**`), its tooling code and tests, and changes `sdd/policy.md` and `.claude/commands/coordinator.md`; the lane-check table classifies all of these as tooling (or tests/text). The issue's own `Lane: tooling` line agrees.
- Roles run: test implementer (the tool gets tests — the issue asks for argument-handling tests), implementer, cleaner (C# expected), spec checker, auditor, validator. Skipped: spec author and skeptic (not in the tooling lane). Issue manager only if follow-up candidates arise.

## Intake check

`scripts/trivia-free.sh` does not exist on `main` (`09320fb7`); `sdd/policy.md` and `.claude/commands/coordinator.md` do not name the goal. The goal does not hold yet; the run goes on.

## Context from the issue

- The harness the script is built from lives on branch `coordinator` (`origin/coordinator`, `49e6bc43`) under `sdd/work/coordinator/inventory/trivia-free-harness/`; the 2026-12-08 result is `sdd/work/coordinator/inventory/trivia-free-status.md` on that branch. Read them with `git show origin/coordinator:<path>`.
- Maintainer clarification (coordinator comment, agent footer — so a proposal, not a binding clarification): 1.9.0 is a pilot of deciding per area first; this issue runs first in 1.9.0, after #2156 and #2159 (both closed). Its measurement feeds a milestone survey later.

## Maintainer answers

(none yet)

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | test implementer | Exit code when files differ | `Success` whenever the measurement ran; it is a measurement, not a check | The issue asks for a report of the pass rate, not a gate | Repository tooling only, no end-user surface | c6a09907 |
| 2 | test implementer | Where cloning happens | In the C# command, not the Bash shim | Keeps the shim thin like the other script shims; testable offline via `file://` | Tooling only | c6a09907 |
| 3 | test implementer | Report labels and `TRIVIA-FREE:` summary line | Taken as the handover states | Internal tooling output | Tooling only | c6a09907 |

## Follow-up candidates

(none yet)

## Worklist / next step

- Claimed (empty commit `Claim issue #2175`), draft PR #2185, `scripts/prepare.sh` green.
- Test implementer done (c6a09907): 17 tests / 24 cases for `TriviaFreeCommand`, failing on the missing type.
- Next: implementer.
