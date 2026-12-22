Role: test implementer
Commit: ea1679a
Verdict: tests written

Repair round 2, finding 1 of `13-auditor.md`, after answer 10. Production code is untouched. Every new test passes on this commit.

## thoenissen/Reihitsu#2105

### Tests

"On `main`" is the result of the same test on `6890905`, run in a separate worktree. A pass there means that the change keeps the behavior.

| Test | Requirement / failure class | Helper | Expected now | On `main` |
|---|---|---|---|---|
| `RH5403…HeaderTests.VerifyFixJoinsAnOrderByClauseInTheHeaderWithAOneLineOrderingThatFormattingWouldBreak` (6 orderings: lambda block, anonymous method block, nested conditional, switch expression, initializer, `with`) | RH5403-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-073 | `VerifyCodeFixWithEndOfLine` (LF, CRLF) | pass | fail |
| `RH5403…HeaderTests.VerifyFixJoinsEveryLineBreakAroundTheCommasOfAnOrderByClauseInTheHeader` (7 rows: both commas, the ordering first and last, in front of a comma, both sides, blank line, a join inside the ordering) | RH5403-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-073 | as above | pass | fail |
| `RH5403…HeaderTests.VerifyFixKeepsAnOrderByClauseInTheHeaderWithAnOrderingWrittenOverSeveralLines` (3 rows: lambda over several lines, next to a one-line lambda, line break in front of a comma) | RH5403-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-073 | as above | pass | pass |
| `RH5403…HeaderTests.VerifyFixWrapsAnOrderByClauseInAHeaderThatCannotKeepItsLines` | FMT-PIPE-035, FMT-BREAK-073, FMT-INDENT-041 | as above | pass | fail |
| `RH5102….VerifyFixJoinsAnOrderByClauseInAnArgumentWithAOneLineOrderingThatFormattingWouldBreak` (the same 6 orderings) | RH5102-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-073 | as above | pass | fail |
| `RH5102….VerifyFixKeepsAnOrderByClauseInAnArgumentWithAnOrderingWrittenOverSeveralLines` | RH5102-003, SHARED-FIX-013, FMT-PIPE-035, FMT-BREAK-073 | as above | pass | pass |
| `RH3202….VerifyFixWrapsAnOrderByClauseWhoseOrderingItBreaksOverSeveralLines` (a fix that formats the whole body) | SHARED-BODY-003, FMT-BREAK-073, FMT-INDENT-041 | as above | pass | fail |
| `OrderByClauseLayoutTests.OrderingOverSeveralLinesWrapsTheClause`, two new rows: anonymous method block, `with` | FMT-BREAK-073, FMT-INDENT-034, FMT-INDENT-041 | `AssertRuleResult` | pass | not run |

The expected column of the `with` row was wrong in the first run and was corrected from `sdd/specs/formatter/indentation.md` (the braces stand in the column of the `with` keyword), not from the output.

The new RH5403-003 example of `640e91c` is covered by the lambda row of the first test and the lambda row of the third, as two separate statements.

### Not covered, and why

- Document formatting of the lambda block, nested conditional, switch expression, and initializer: pinned by existing rows of `OrderByClauseLayoutTests.OrderingOverSeveralLinesWrapsTheClause`.
- A comment that keeps the line break: pinned by `VerifyFixKeepsAnOrderByClauseThatACommentWrapsInTheHeader`. A directive in the same gap has no fix-level test; the formatter's rows pin it.
- The other fixes under SHARED-FIX-013: not tested one by one. `13-auditor.md` states that they use the same path; this pass did not prove it.
- RH5401 and RH5404 with such an ordering: RH3202 stands for the fixes that format the whole node, and the RH5403 header test for a part that cannot keep its lines.
- Index lists: the run does not change them.
- Fix All: no new case; both test classes have their Fix All scenario.

### Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineHeaderTests|FullyQualifiedName~RH5102Arg|FullyQualifiedName~RH3202Exp"
scripts/test.sh --project formatter --filter "FullyQualifiedName~OrderByClauseLayoutTests"
scripts/test.sh --project architecture
```

Results: 456, 76, and 331 passed; none failed. The architecture run read the tree with the clarified specs of `640e91c`, before this handover existed.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2106

Nothing to do: finding 1 concerns `orderby` clauses only.
