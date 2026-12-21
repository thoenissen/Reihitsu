# Run rh5304-fix-targets

- Issues: thoenissen/Reihitsu#1477 (`agent-filed`)
- Branch: `claude/exciting-maxwell-tqoaiw`; pull request thoenissen/Reihitsu#2405 (draft claim)
- Lane: tests — a requested behavior already holds and no test pins it.
- Roles run: skeptic, test implementer, cleaner, spec checker, validator. Skipped: spec author (the run adds no spec), implementer and auditor (not in the lane).

## Intake check

`scripts/apply-fix.sh RH5304` on four fixtures, LF and CRLF: a split `D = { { 1, 2 } }` assignment whose complex element stands behind `/* e */`, or behind the last line of a two-line comment, in (a) an object creation assigned by an assignment statement (`a = new C { ... };`) and (b) an object creation that is an expression body (`C P => new C { ... };`). Result: 8 fixed, one iteration each. The output of `scripts/format.sh` on the same four files matched the fix output. No existing test in the RH5304 analyzer test class was found for (a); (b) exists only for a comment above an ordinary element (`FixLaysOutACommentAboveAnElementWithTheElements`).

Stale statements in the issue: the test file is under `tests/`, not `src/`; `TryGetFormatTarget` of the RH5304 provider now always returns the reported assignment, whatever contains the object creation.

## Clarifications by the maintainer

None.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Intake | Lane | tests, without a spec author | behavior holds, no new requirement | only tests change | this commit |
| 2 | Skeptic | Goal "assert that the fix output equals the formatter's output" | Replaced by exact expected text with unformatted surroundings | A whole-document comparison needs formatted surroundings, so it passes even when the fix formats more than the assignment | only what a test asserts changes; the outputs are today's and RH5304-004 demands them | 204963d |
| 3 | Skeptic | Two tests or four; further containers | The two inputs of `01-skeptic.md`, *Inputs to cover*, under LF and CRLF; no formatter-comparison tests and no further containers | the fix has no branch for the container | tests only | 204963d |
| 4 | Checks | Order and split of the last two roles | Spec checker and validator run at the same time; the validator runs the default set per project in two parallel streams instead of one call | the spec checker changes nothing, and `test.sh --project <name>` applies the same filter as the default run, so the same tests run | process only | - |

## Follow-up candidates

None.

## State

Done: skeptic (proceed narrower). Done: test implementer (204963d). Done: cleaner (974970b). Running: spec checker and validator.
