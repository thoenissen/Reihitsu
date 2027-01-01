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

Batch 1, answered by the maintainer: the recommended option on all six questions, so **1A, 2A, 3A, 4A, 5A, 6A**.

- 1A: RH5301 also reports empty and dictionary initializers assigned to a member. The list of kinds is complete; plain elements belong to RH5304.
- 2A: a nested initializer whose braces stand on one line is not reported.
- 3A: a misplaced brace is reported on the whole assignment, a misplaced member on that member.
- 4A: with `{` below the `=`, RH5301 measures the block from its own `{` and reports it only when it is misaligned from there; RH5111 is unchanged.
- 5A: every member and both braces have to be the first code on their line, for an object creation and for a nested initializer; a comment in front is judged as today.
- 6A: RH5303 (on the element) and RH5304 (on the assignment) report an element in the right column behind other code; a closing brace behind such code is reported too, on the whole creation or assignment.
- Told to the maintainer with the batch, not asked as a question: the new diagnostics get a fix that lays out the reported assignment or creation, an ordinary trailing comment (`P = 1, // one`) keeps its fix, and the fix is withheld only for rare shapes where it could move or damage a comment or directive.

The batch as asked: questions 1 to 5 of `01-spec-author.md` with unchanged labels, and question 6, added by the lead as the neighbour of question 5: whether RH5303 and RH5304 report an element, or a closing brace, that stands in the right column behind other code. Options: 6A both rules report it, 6B unchanged. Observed on `main` with `scripts/apply-fix.sh`: neither rule reports `int.Parse(⏎"1"),       2` with `2` in the element column, and RH5304 does not report a closing brace behind such an end; both rules report an element on the opening brace's line.

Batch 2, answered by the maintainer: the recommended option on all three questions, so **7A, 8A, 9A**.

- 7A: an assignment that is misplaced and also has a misplaced brace gets one diagnostic, and its fix lays out the whole object creation.
- 8A: the fix of a nested initializer formats the whole assignment, the code inside its members included (`1+2` becomes `1 + 2`, a wrapped call is joined); code outside the assignment stays.
- 9A: comma-first code with the member or element in its column behind the comma (`, Q = 2`, the comma two columns left) is reported, by RH5301, and by RH5303 and RH5304 for elements. The two other comma-first layouts are reported as on `main`.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | One change doc for both issues or one each | One | They share the cause: RH5301 and RH5304 look only at the initializer directly behind a `new` | Structure of a document | pending |
| 2 | Spec author | Change RH5301-001 to RH5301-004 or add parallel requirements for the nested form | Change them | A parallel set states the member and comment rules twice | Spec wording | pending |
| 3 | Spec author | Remove the unreachable recursion in `FindFirstComplexElementMisalignment` | Remove it in this run as an adjacent cleanup | The shape it needs is a parse error, and the run changes this code anyway; #1244 asked for it | No input reaches it | pending |
| 4 | Spec author | #2052's preferred layout (closing brace under the member name) | Drop the goal | FMT-INDENT-023, unchanged, gives exactly one output, the opening brace's column | An unchanged requirement decides it | none |
| 5 | Spec author | Initializers assigned to an index (`[0] = { … }`) | Reported like an initializer assigned to a member, following answer 1A | The reason of 1A (the same braces are judged alike in both places) gives one output | Covered by a maintainer answer; listed in the PR | e8993db |
| 6 | Spec author | Expressions and the closing brace of a wrapped `{ key, value }` element behind other code | Reported, following answers 5A and 6A | The reason of 5A (a matching column is a coincidence) gives one output | Covered by a maintainer answer; listed in the PR | e8993db |
| 7 | Skeptic | One Fix All of RH5301 drops a fix that overlaps an earlier one (finding 1 of `03-skeptic.md`), also on `main` | RH5301 uses the document-order Fix All provider that RH5303, RH5304, and RH5111 use, with a test per failing member | SHARED-FIX-002, unchanged, demands it, and the change makes the case common | An unchanged requirement decides the output | pending |
| 8 | Skeptic | Diagnostics that move from an element to the construct are missing from the change doc (finding 2) | The change doc gets an entry with the three inputs | Answers 5A and 6A and RH5303-004 give exactly one output | Covered by maintainer answers | pending |
| 9 | Skeptic | Where "first code on the line" is decided | Once, in the shared alignment check all three rules use | A copy per rule would be a second owner | Structure | pending |
| 10 | Skeptic | How the fix knows whether to lay out the creation or the assignment | The analyzer passes the reason with the diagnostic | Recomputing it in the fix would be a second owner of the decision | Structure | pending |
| 11 | Skeptic | RH5301-001 lacks the "behind other code" clause RH5303-001 has | Add it | It can be read against SHARED-INIT-001 otherwise | Wording of an answered case | pending |
| 12 | Skeptic | #2052's goals "new rule or RH5304 widened" and "withheld next to a comment or directive" | Drop the first; narrow the second to what SHARED-FIX-010 and SHARED-FIX-017 withhold | RH5301 names the construct (answer 1A); a fix withheld next to every comment would be missing on common code | Answer 1A and unchanged requirements decide it | none |
| 13 | Spec author | A misplaced assignment inside an assigned initializer that also has a misplaced brace | One diagnostic; the fix lays out the outer assignment, following answer 7A | The reason of 7A (one diagnostic, one fix corrects both) gives one output | Covered by a maintainer answer; listed in the PR | 64d2e36 |
| 14 | Spec author | An expression of a wrapped `{ key, value }` element in its column behind a comma | Reported, following answer 9A and decision 6 | The reason of 9A (the column only happens to match) gives one output | Covered by a maintainer answer; listed in the PR | 64d2e36 |
| 15 | Spec author | RH5303-002's condition also held for a brace behind other code | Condition is now "neither brace is reported under RH5303-001" | The old wording allowed two readings | Wording; answer 6A decides the output | 64d2e36 |
| 16 | Lead | Accept the change doc | Accepted | The skeptic ran and its amendments are written | All visible changes are answered | 64d2e36 |
| 17 | Implementer | Two RH5303 tests expect two single fixes where one fix corrects both diagnostics | The dispute is upheld; the test implementer corrects the count | RH5303-005 lays out the whole object creation | The expected code and diagnostics stay; only the number of applications changes | pending |
| 18 | Implementer | `TheFixOfAMisplacedBraceLaysOutTheAssignmentInsideAReportedObjectCreation` applies the fix of the first diagnostic, which SHARED-FIX-010 withholds | The dispute is upheld; the test checks the same input and result in a way that does not take the first diagnostic | The helper cannot pass for an outer diagnostic without a fix | The expected code and diagnostics stay | pending |
| 19 | Implementer | New protected `CreateDiagnostic` overload with properties in `DiagnosticAnalyzerBase`, used by RH5301 alone | Accepted | It carries out decision 10 in the place that owns creating diagnostics | Internal API | 2e9566c |

## Follow-up candidates

- RH5301 now shares the known cost of the document-order Fix All for thousands of diagnostics in one document (`10-auditor.md`, hint): `register`, a sighting in `squad/deferred/fix-all-cost-many-constructs-per-document.md`.

## State

Auditor: pass (`10-auditor.md`), audited SHA a99abecc40b0e8dddcb2a421bf7eab61d68df465, zero repair rounds. Next step: validator, then publish (lead.md section 8). No issue manager: no candidate is marked `issue`.
