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
| 5 | Spec author | Which formatter clauses are corrected? | Every one that decides or qualifies by `None`, also in the three spec files the issue does not name | The goal names the formatter specs, not only its list of files | Output in `Parse` and `Diagnose` is unchanged | 23d87d6 |
| 6 | Spec author | Clauses of analyzer and shared specs on what a code fix does under `None`? | Kept, no follow-up | The issue keeps those specs; the case is one no known host reaches | No text or output changes | - |
| 7 | Spec checker | Two kept `None` tests call their input a spec example that is gone | Left as they are | The issue keeps them as characterization tests; a rename would add test paths for no behavior | Test names only | - |
| 8 | Audit | Reduced or full audit? | Full | The diff changes `squad/failure-classes.md`, which the audit works from | Internal | - |
| 9 | Audit | Who fixes the two low text findings, and is a second audit due? | The implementer rewords FC-040, the cleaner corrects the six comments; a text-only proof against ff20f0f2 replaces a second audit | The implementer owns process text in this lane; the verdict was `pass, text cleanup` | Text and comments only | - |

Audited commit: ff20f0f2f704cfd980e761119b6fbb218932dac0. Open worklist: findings 1 and 2 of `04-auditor.md`; next the validator (default set, since C# files change), then publish.

## Follow-up candidates

_None._
