# Lead — comment-anchor-and-construct-table

- Issues: thoenissen/Reihitsu#1097 (`agent-filed`), thoenissen/Reihitsu#1098 (`agent-filed`). Both texts record maintainer decisions of 2026-10-18 on thoenissen/Reihitsu#1058; the text itself is agent-written.
- Branch: `claude/sharp-galileo-x4mwt4`; PR: thoenissen/Reihitsu#2453 (draft)
- Lane: behavior-change — both issues change which comments the region rules report and need a change doc; #1098 also changes the formatter's list-element join. They share the mechanism: the comment-position decision of `sdd/specs/shared/comment-placement.md`.
- Roles run: all of the lane. Skipped: none.
- Maintainer clarifications in issue comments: none (neither issue has comments).

## Intake check (main dedcf31, `scripts/apply-fix.sh --diagnostics-only`, RH5038 and RH5049, LF and CRLF)

- #1097: goal does not hold yet. RH5038 today reports a comment before `.Name` in `a.B().Name` and before `!?.C()`, and does not report one before `?[0]` after a call, before `++`, or before `is Color.Red`. Already as decided: `a.B()`, `?.Q`, `->B()`, `is null`, `+ b`.
- #1098: goal does not hold yet. RH5038 today reports none of the five examples marked "reported"; the two "still exempt" examples are already not reported. The formatter goal was not run.

## Maintainer answers

Batch 1 (shape questions 1 to 4 of `01-spec-author.md`, on #1098), answered 2026-12-23: 1A, 2A, 3A, 4A.

- 1A: everything between a construct's opening and closing brace belongs to the construct; none of the four inputs is reported.
- 2A: the clauses of a query behind its first `from` clause count like the arms of a `switch` expression; neither input is reported.
- 3A: a comment outside the delimiters is reported for all five constructs; the list of five is complete.
- 4A: the formatter joins the four shown line breaks inside list elements, in every list whose elements it joins; the exceptions the question lists stay as they are.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 1 | Spec author | #1097 says RH5048 and the region rules never report the same comment; `Use(a` / comment / `.B())` gets both today | Keep both reports; leave the sentence out of spec and change doc; the PR states the departure | The issue's own example requires the region report, RH5048-001 the other, SHARED-COMMENT-003 both | Both outputs are demanded by unchanged requirements and stay as on `main` | - |
| 2 | Spec author | #1098 asks for one narrowed table; FMT-INDENT-013 reads the same decision | Analyzer and list-element join share the narrowed boundary; FMT-INDENT-013 stays unchanged; a brace another requirement places on its own line is not joined | The prototype showed wrong lambda-block columns when it was narrowed there too | The indentation output stays as on `main`; the join output is question 4 | - |
| 3 | Spec author | One change doc or two | One for both issues | Both change SHARED-COMMENT-004 | Internal | - |
| 4 | Spec author | A comment between `(1, 2)` and `{ X: 1 }` of one pattern | Reported | #1098 decides it: a comment between a construct's leading part and its opening delimiter is reported, and the property pattern is named there; 3A's list, answered as complete, is not extended | Decided by the maintainer's decision in #1098; listed in the PR | 1c9aeb7 |
| 5 | Spec author | `checked` / `typeof` with a line break in front of their parenthesis, in front of `switch`, inside a list element | Joined | Answered pattern of 4A: the break splits one element without structuring it | Covered by answer 4A; listed in the PR | 1c9aeb7 |
| 6 | Spec author | RH5401 and RH5419 offer their fix where only such a break kept the member on several lines | Accept | Unchanged RH5401-004 and RH5419-004 demand it | Demanded by unchanged requirements | 1c9aeb7 |
| 7 | Spec author | SHARED-COMMENT-009 with its own chain model; `is`/`as` named in RH5049-001; boundary stated once in SHARED-COMMENT-006; property and positional clause as two constructs | As drafted | One statement per rule | Internal | 1c9aeb7 |

## Open output questions (batch 2, before the test implementer)

- RH5049 rule page, first sentence of *Description* (`02-spec-author.md`).

## Follow-up candidates

None yet.

## State

Spec draft done (02). Skeptic (handover 03) running, resumed once after a usage limit; then batch 2. `origin/main` has moved to cfbcf32; merge before the auditor.
