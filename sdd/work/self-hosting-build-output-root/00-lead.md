# Lead

| | |
|---|---|
| Issue | thoenissen/Reihitsu#2399 (`agent-filed`: its goals are proposals) |
| Slug | self-hosting-build-output-root |
| Branch | claude/affectionate-faraday-9gag0s |
| Pull request | #2400 (draft) |
| Lane | tests |

**Intake check.** None: the issue's input is a checkout below a `bin` or `obj` directory, which no repository script runs, and its goal is not text.

**Lane reason.** Every file the issue names lies under `tests/`, which the lane check classifies as test. No spec covers the helper and nothing a user sees changes.

**Roles run.** Skeptic, test implementer, cleaner, spec checker, validator.
**Roles skipped.** Spec author: the run adds no spec. Implementer and auditor: not in the tests lane; the test implementer owns every path under `tests/`, the shared test helper included.

**Maintainer clarifications.** None; the issue has no comments.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|

## Follow-up candidates

_None._

## Next step

Skeptic.
