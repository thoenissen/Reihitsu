# Lead — formatter-documentation-modes

- Issue: thoenissen/Reihitsu#2436, labeled `agent-filed` (its goals are proposals).
- Pull request: thoenissen/Reihitsu#2438. Branch: `claude/stoic-ritchie-g5n1ky` (designated by the session).
- Lane: tooling. The issue names `sdd/policy.md` and `squad/**`, which the lane check counts as tooling, next to spec text; no production path, no wording, and no test is asked for.
- Intake check: a text goal, read on `main` (709b14e). It does not hold: `sdd/policy.md` names no documentation mode, `squad/failure-classes.md` (FC-040 and the matrix axis), `squad/roles/test-implementer.md`, and three formatter specs still treat `None` as an input of the formatter.
- Roles: implementer (process text), spec author (spec text; added to the lane, see Decision 1), spec checker, auditor, validator (build-free case). Skipped: skeptic (not in the lane), test implementer (the text has no tests), cleaner (no C# or build file changes).
- Clarifications: none from the maintainer. The issue's one comment is agent text: it proposes to run this issue after thoenissen/Reihitsu#2431, which is still an open draft.

## Maintainer answers

_None._

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Who writes the spec text in a tooling run, which has no spec author? | The implementer writes `sdd/policy.md` and `squad/**`; the spec author runs after it for `sdd/specs/**` | Spec clauses are the spec author's; the implementer owns process text in this lane | Text only | – |
| 2 | Lane | Where does the one statement of the modes stand? | `sdd/policy.md`, *Supported inputs*; every other place points there | The section already is the one statement of what the callers pass, and roles read it | Internal text | – |
| 3 | Lane | Does the run need a change doc? | No | No output changes for any input a caller passes; the specs drop clauses about an input none passes | Formatter output is unchanged | – |
| 4 | Start | Wait for thoenissen/Reihitsu#2431, as the triage comment proposes? | No; `origin/main` is merged when it moves, and the PR names the overlap | The maintainer started this run while that PR was an early draft, and the overlap is a few clauses in two spec files | Order of work only | – |

## Follow-up candidates

_None._
