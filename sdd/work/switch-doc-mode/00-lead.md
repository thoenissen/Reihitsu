# Lead state — switch-doc-mode

- Issue: thoenissen/Reihitsu#1564 (`agent-filed`). Branch `claude/friendly-euler-89sx7w`.
- Lane: tests — the spec text of an enforced requirement gains a dependency and the "Done when" asks for covering tests; no change of output is requested.
- Roles: spec author, skeptic, test implementer, cleaner, spec checker, validator. Skipped: implementer, auditor (not in the tests lane).
- Intake check: the text goal does not hold on `main`; FMT-BREAK-033 (`sdd/specs/formatter/line-breaks-statements.md`) names no documentation mode. No script formats with `DocumentationMode.None`, so that half of the issue's behavior is unchecked. The issue names `line-breaks.md`; the requirement has since moved.
- Maintainer's clarifications on the issue: none.

## Maintainer answers

| Kind | Question | Answer |
|---|---|---|
| Escalation 8 | #1564 (tests) and #2130 (docs) do not share a lane | Split; this run covers #1564 alone, #2130 gets its own run |

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | Change doc needed? | No, a clarification | The text writes down today's output | Output unchanged | 28d27b7 |
| 2 | Spec author | Own requirement for the documentation mode? | No; stated in FMT-BREAK-033, referenced by -034 and -035 | One statement of the rule | Spec structure only | 28d27b7 |
| 3 | Spec author | Clarify FMT-BREAK-006 too? | Yes, adjacent | FMT-BREAK-035 delegates to it and its wording contradicted the output in `None` | Output unchanged | 28d27b7 |
| 4 | Skeptic | Is the case reachable? | No: *Not reachable* applies; `Refs #1564`, spec part of 28d27b7 reverted, no tests; overrules rows 1 to 3 | CLI and Playground parse with `Parse`; `dotnet format` gave `Parse`/`Diagnose` when run; Roslyn's MSBuild loader and project system replace `None` | No caller formats with `None`, so no output an end user sees depends on it | revert commit |
| 5 | Skeptic | Remaining roles | Test implementer and cleaner skipped; spec checker and validator run | `lead.md`, *Not reachable* | Process only | – |

## Follow-up candidates

| # | Candidate | From | Mark |
|---|---|---|---|
| 1 | Formatter: a `/** */` comment between a `case` label and the block that forms the section's body stays on the label's line; FMT-BREAK-035 and FMT-BREAK-008 leave it undecided | 02-skeptic, candidate 1 | register — damages no code, no corpus hit named |
| 2 | Sighting for `line-start-token-behind-multi-line-comment-tail.md`: the opening brace of a section's block | 02-skeptic, candidate 2 | register — damages no code, no corpus hit named |
| 3 | Process: state once (for example in `sdd/policy.md`, *Supported inputs*) which documentation modes the formatter's callers pass (`Parse`, `Diagnose`; never `None`), and correct what assumes otherwise: FC-040 in `squad/failure-classes.md`, the `None` clauses of formatter specs, and the instruction to test every documentation mode in `squad/roles/test-implementer.md`. Analyzers do get `None` in builds, so their clauses stay | 02-skeptic, candidate 3 and *Premise* | issue — process, not filtered |

## State

Audited SHA: not applicable. Spec diff reverted (9b14dae); follow-up filed as #2436 (37e32dd); spec checker consistent (4301ad4); register entries written. Next: validator, then publish with `Refs #1564`.
