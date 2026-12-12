Role: lead
Commit: c20d397cb3fdd79185fb73ca0b17ef0b1540c224
Verdict: lane claimed

# Run: work-folder-pointer-check

- Issue: thoenissen/Reihitsu#2219 — "sdd: change docs and specs holding pointers to deleted work folders are flagged". Labels `maintenance`, `agent-filed` (goals are proposals). Milestone 1.8.0.
- Branch: `claude/ecstatic-cerf-u7dd3v` (session-designated). Draft PR: thoenissen/Reihitsu#2263.
- Slug: `work-folder-pointer-check`.

## Issue summary

`sdd/work/<slug>/` is deleted before a PR is ready, so a change doc or spec that points at a concrete file of a run's work folder (a path such as `sdd/work/<concrete-slug>/04-skeptic.md`) or at a run's handover by number (a phrase such as `(handover 05, output question 1)`) points at nothing once merged. The issue asks for a check over `sdd/changes/**` and `sdd/specs/**` that flags both forms, reports file and line, and lets general descriptions of the working folder pass (for example in `sdd/changes/2026-10/introduce-sdd.md`, which writes the placeholder form `sdd/work/<slug>/<nn>-<role>.md`). It offers an architecture test in `Reihitsu.ArchitectureTests` or a step of the lead's publishing section.

Maintainer clarifications: the only comment is a triage comment carrying the agent footer (milestone 1.8.0, own run) — agent text, no clarification.

## Intake check

The goal is a new check, not text and not an input a repository script runs; checked by reading `main`: no test in `tests/Reihitsu.ArchitectureTests/` scans `sdd/changes/**` or `sdd/specs/**` for work-folder pointers or handover numbers (only `SquadNoteReferenceTests` and `TemporaryDocuments` know `sdd/work/`, for other purposes). `rg` over `sdd/changes` and `sdd/specs` for concrete `sdd/work/<name>` paths and `handover <digits>` finds no current offender (thoenissen/Reihitsu#2215 removed them). The goal does not hold yet; the run goes on.

## Lane

`tooling` — the issue's change is a repository check that guards documentation, which the lane-check table classifies as tooling (squad files) or test paths (an architecture test); the tooling claim covers both (docs → tests → tooling). No production code, no visible surface.

Roles: test implementer (the check has tests) → implementer → cleaner (C# changes) → spec checker → auditor → validator. Skipped: spec author and skeptic (the tooling lane runs neither).

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Lane | Architecture test or a step of the lead's publishing section? | Architecture test in `Reihitsu.ArchitectureTests`, reporting `file:line` per finding, with fixture tests of the scan, following the existing scan tests of that project | It runs in CI for every contributor and every PR, not only squad runs; a lead step guards only squad runs and only when the lead remembers it | Repository tooling and documentation only; no formatter, analyzer, code-fix, rule-page, or CLI output changes | — |
| 2 | Lane | Who updates `sdd/README.md` (*Checks* lists the architecture tests that enforce its rules; *Temporary working docs* holds the rule the check enforces)? | The implementer, in the tooling lane, writes the documentation of the check it builds; the spec checker verifies it | The tooling lane runs no spec author; the issue names `sdd/README.md` as the rule the check enforces | Text in `sdd/README.md` only | — |
| 3 | Test implementer | Pin `sdd/work/<slug>/04-skeptic.md` (placeholder slug, concrete file) either way? | Leave it unpinned, as the test implementer proposed | The issue writes that shape only to describe the form of an offender with a concrete slug; the placeholder form is general description | Tooling only | d831a8e |
| 4 | Implementer | Resolve relative links into `work/` against the file's folder, or match them by shape? | Match by shape (`../…work/<name>`), as built | A relative link that ends in `work/<name>` from a change doc or spec can only aim at a run folder; resolving it adds code for no reachable case | Tooling only | 7a8bdc5 |
| 5 | Auditor | Finding #1 (pattern repeats the work-folder text instead of using `TemporaryDocuments`) | Repair round 1: route to the implementer (fresh agent), test owner unchanged | PR-introduced, same requirement | Tooling only | f3618bf |
| 6 | Auditor | Hint: the *Checks* paragraph in `sdd/README.md` is broader than the check (a placeholder without angle brackets is flagged) | Take into repair round 1, same owner as decision 2 | Cheap, in the text the run writes | Text only | f3618bf |
| 7 | Auditor | Hint: the tooling claim skipped the skeptic that the tests lane would run | Keep the tooling claim | The issue names tooling, the claim covers the diff, and the auditor ran on the full premise; a skeptic now would re-check a premise the audit confirmed against the removed offenders | Tooling only | — |
| 8 | Auditor | Hints: unflagged shapes (`handover #5`, `./../work/`, next-line numbers, …) | Not taken, no follow-up | No change doc or spec has ever written them | Tooling only | — |
| 9 | Validator | `LongExpressionCostTests.ConditionalChainInFalseBranchOneBranchPerLineGrowsLinearly` failed on its wall-clock ratio (20.8 > 16); the run stopped before the later projects | A failure that exists on `main`: the timing assertion is load-sensitive and already tracked by the open thoenissen/Reihitsu#2221, so no new follow-up; re-run the validator fresh to cover every project | The diff touches no formatter file; the assertion measures wall-clock time | Tooling only | — |
| 10 | Validator | Second run (11) failed on another row of the same timing class (`ConditionalChainInFalseBranchOnOneLineGrowsLinearly`, ratio 16.6 > 16), and the projects after the formatter tests again reported nothing | Same class as decision 9, tracked by thoenissen/Reihitsu#2221, no new follow-up; a fresh validator runs the projects the default run did not report (core, cli, architecture, tooling, playground) one by one | Analyzer and formatter results are in 10 and 11; the timing assertion is unrelated to the diff | Tooling only | — |

## Follow-up candidates

None yet.

## Worklist / next step

- Audited SHA (base): dbf08c71f75c8418acc686c137f6ae847965a19b; head bba9b0e.
- Last step finished: auditor (05, findings: #1 medium, b614996).
- Repair round 1: implementer (06), cleaner (07, clean), spec checker (08, consistent), auditor (09, pass). Audited head: 5f64c441154bbfdb35efedd5e3c9dfb39b5fc0fd.
- Validator (10): fail on a load-sensitive timing test (decision 9). Validator (11): same timing class (decision 10). Next: validator (12) on the unreported projects, then publish.
