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

## Follow-up candidates

None yet.

## State

Audited SHA: not applicable. Worklist: empty. Spec author done (28d27b7). Next: skeptic.
