# Run nested-initializer-rules

- **Issues:** thoenissen/Reihitsu#1271 (`agent-filed`), thoenissen/Reihitsu#2052 (`agent-filed`), in this order.
- **Branch:** `claude/issues-1271-2052-nested-initializer-rules`
- **Pull request:** thoenissen/Reihitsu#2583 (draft claim)
- **Base at claim:** 909710e6f122f1fe9dfe6d2f57c4179fd1a4774d
- **Lane:** behavior change. Both issues ask for diagnostics that `main` does not report. Both concern which initializers inside an object initializer the RH530x rules check, so they share a mechanism.
- **Roles:** spec author, skeptic, test implementer, implementer, cleaner, spec checker, auditor, validator; issue manager when there are candidates. None skipped.

## Intake check

Run on `main` with `scripts/apply-fix.sh --diagnostics-only` for RH5301, RH5303, RH5304, and RH5111, under LF and CRLF, and with `scripts/format.sh`.

- #1271 instance 1 (`Inner = { P = 1,⏎ Q = 2 }`): none of the four rules reports. Goal does not hold.
- #1271 instance 2 (`{   P = 1,⏎ Q = 2⏎ }`, first member on the brace line): none reports. Goal does not hold.
- #1271 instance 3 (nested element braces, run as `L2 =⏎{⏎{⏎1⏎}⏎}`): RH5304 and RH5111 both report, each on the whole assignment. The fixture also has the opening brace below `=`, so the run does not show whether the nested element is checked. The case without that other violation was not run.
- #2052 (`Items = {⏎ }`, `Inner = {⏎X = 1⏎ }`, `Headers = {⏎["a"] = "b"⏎ }`, each misaligned): none of the four rules reports, the dictionary case included. Goal does not hold.
- The formatter lays out each of these with the members one level deeper than the opening brace and the closing brace in the opening brace's column. The issue #2052 "Preferred Compliant Example" shows a different layout (closing brace under the member name).

## Maintainer clarifications

- Triage of 2026-12-01 on #2052 (the comment carries the agent footer, so it is a proposal by `sdd/policy.md`, *Issue intake*): one run together with #1271; the run settles how far #2052 duplicates it.
- #1271 refers to decisions on #1211 (Q1, Q2) and #1214 (Q2) and to P11; #1161 (P11 wording) is closed as completed, so nothing blocks the run.

## Maintainer answers

None yet. Batch 1 asked: questions 1 to 5 of `01-spec-author.md` with unchanged labels, and question 6, added by the lead as the neighbour of question 5: whether RH5303 and RH5304 report an element, or a closing brace, that stands in the right column behind other code. Options: 6A both rules report it, 6B unchanged. Observed on `main` with `scripts/apply-fix.sh`: neither rule reports `int.Parse(⏎"1"),       2` with `2` in the element column, and RH5304 does not report a closing brace behind such an end; both rules report an element on the opening brace's line.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | One change doc for both issues or one each | One | They share the cause: RH5301 and RH5304 look only at the initializer directly behind a `new` | Structure of a document | pending |
| 2 | Spec author | Change RH5301-001 to RH5301-004 or add parallel requirements for the nested form | Change them | A parallel set states the member and comment rules twice | Spec wording | pending |
| 3 | Spec author | Remove the unreachable recursion in `FindFirstComplexElementMisalignment` | Remove it in this run as an adjacent cleanup | The shape it needs is a parse error, and the run changes this code anyway; #1244 asked for it | No input reaches it | pending |
| 4 | Spec author | #2052's preferred layout (closing brace under the member name) | Drop the goal | FMT-INDENT-023, unchanged, gives exactly one output, the opening brace's column | An unchanged requirement decides it | none |

## Follow-up candidates

None yet.

## State

Spec author handed over `shape question` (`01-spec-author.md`). Waiting for the maintainer's answers to batch 1. Next step: record the answers and have the spec author write the full draft (a fresh agent when the first one is large and its cache cold).
