# Lead — rh7004-skipped-text-fix

- Issue: thoenissen/Reihitsu#2576 (`agent-filed`; goals are proposals). Its one comment is agent text about the milestone order, not a maintainer clarification.
- Branch: `claude/issue-2576-rh7004-skipped-text-fix`; draft PR #2580; base `80f77a3`.
- Intake check: the goal does not hold yet. `scripts/apply-fix.sh RH7004` reports `invalid-result` under LF and CRLF for the issue's input and for the same input with `]`.
- Lane: `bug-fix` — the difference is between the code and the unchanged requirement SHARED-FIX-003.
- Roles: skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator. The spec author runs after the skeptic, for the clarification of decision 2 only.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Skeptic | Where the boundary of the refusal runs | The fix is withheld when the trivia of any token of the using declaration, the trailing trivia of its `;` included, holds text the parser skips; it stays offered for skipped text in front of the declaration and between or behind the moved statements | It is the cause the failing cells share; separating the harmless cells would model the parser | SHARED-FIX-003 demands the failing cells; the harmless cells inside the boundary are a refusal for a rare input class | pending |
| 2 | Skeptic | Whether the RH7004 spec records the refusal | Yes: one clarifying requirement, no change doc; the spec author runs for it | `sdd/policy.md`, *Code-fix coverage*, asks for the gap in the rule's spec | It writes down what decision 1 and SHARED-FIX-003 give | pending |
| 3 | Skeptic | Whether the tests cover only the issue's one input | No: cells 1 to 10 of `01-skeptic.md` | The issue's "Done when" is narrower than the class | No output changes by it | pending |
| 4 | Spec author | Whether the skeptic runs again on RH7004-009 | No; the spec checker checks the text | It states the boundary the skeptic recommended and examined, and the spec author ran its examples | No output changes by it | 5f5c072 |

## Follow-up candidates

- `register` — a using declaration inside a lambda loses its RH7004 fix when `#pragma warning restore RH7004` stands in front of the lambda's `{` and the lambda holds `#pragma foo` with a skipped `,` (`03-test-implementer.md`). Damages no user code, no corpus hit: passes no condition of the follow-up filter.

## State

- Done: claim, intake check, skeptic (`01`, proceed), spec author (`02`, RH7004-009 in 5f5c072), test implementer (`03`, reproduced, 1c4f44a, 19 red). Next: implementer (`04-implementer.md`), then lane check, cleaner (`05`).
