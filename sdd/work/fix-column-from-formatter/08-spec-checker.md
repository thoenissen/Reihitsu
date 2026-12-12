Role: spec checker
Commit: f9ea8f5
Verdict: findings

The prompt carried no intended fix or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 5 | `documentation/rules/RH5103.md`, line 24 ("After applying the fix inside a `switch` that is written on a single line, check the indentation of the moved statement.") | The diff edits this sentence. It is a note about a corner case of the fix, which `create-rule-doc` does not allow on a page; the diff trimmed it where it should have removed it. The spec states the column (SHARED-STMT-007), so the page needs no hint. | spec author |

## Checked
1. ok. The change doc `sdd/changes/2026-12/moved-statement-column.md` is required (a code fix is offered where it was withheld, and the column changes). It is Accepted, has `Visible output changes`, and has no task list. The `Decisions` section records the maintainer's answers (Q1 B, Q2 A); Q3-Q5 are recorded under the lead's maintainer answers and in the spec.
2. ok. The diff changes behavior only through SHARED-STMT-004/007, SHARED-AFTERBRACE-002, SHARED-FIX-007, RH5103-003/005, RH5011-005 and RH3208-002, each stated in the specs. The new requirement SHARED-STMT-007 and the changed ones have examples with `{|RH####:...|}` markup, and the old refusal examples are removed.
3. ok. SHARED-STMT-007 is the next free number, sits at its sorted position, and no ledger line is removed or renumbered.
4. ok. `scripts/test.sh --project architecture`: Passed! Failed 0, Passed 295, Total 295. The `Uses` rows of the touched specs are updated.
5. finding 1. The rule page text is otherwise consistent (the hint about a multi-line `case` label is gone). No other page states a column or a refusal.
6. ok. `04-spec-author.md` lists no output questions. Q3-Q7 are answered in `00-lead.md`; the outside-the-run items (Q6, Q7a, RH5011 label column, `ComputeStatementIndentLevel`, RH5103/RH5002 disagreement) are under Follow-up candidates. None is written into the spec.
7. ok. The architecture result above covers SHARED-STMT-007. Tests tagged in the diff: SHARED-STMT-007 x55, SHARED-AFTERBRACE-002 x10, RH5103-003 x5 added (the remaining RH5103-003 tests carry the tag from earlier), RH5011-005 x2, SHARED-FIX-002 x2, SHARED-STMT-004 x1.
8. ok. I checked every RH5103 test in the table: each carries the tags the table lists. The counts of the other classes match the table. Each requirement under `Examples for the tests` (SHARED-STMT-007, RH5011-005, RH5103-003) is tagged on at least one added test.
9. ok. `sdd/work/` holds only `fix-column-from-formatter`.
