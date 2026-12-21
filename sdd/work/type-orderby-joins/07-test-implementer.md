Role: test implementer
Commit: 007929e
Verdict: tests written

Corrects the four disputed tests (7 rows) as decisions 8 to 11 of `00-lead.md` state. Production code is untouched. "Now" is the result on this commit.

## thoenissen/Reihitsu#2105

### Tests

| Test | Requirement / failure class | Helper | Change | Now |
|---|---|---|---|---|
| `OrderByClauseLayoutTests.OrderingOverSeveralLinesWrapsTheClause`, row "Line kept behind a line comment inside an ordering" | FMT-BREAK-073, FMT-INDENT-034 (tag added), FMT-INDENT-041 | `AssertRuleResult` | `y` is expected in column 20, four right of the line that starts with `orderby`; the clause still wraps | pass |
| `RH5403…HeaderTests.VerifyFixKeepsAnOrderByClauseThatACommentWrapsInTheHeader` (renamed from `VerifyFixAlignsTheOrderingsOfAWrappedOrderByClauseInTheHeader`) | RH5403-003, SHARED-FIX-013 (were FMT-BREAK-073, FMT-INDENT-041) | `VerifyCodeFixWithEndOfLine` | `-y` keeps its column; a third ordering on its line shows that the fix does not wrap the clause either | pass (LF, CRLF) |

## thoenissen/Reihitsu#2106

### Tests

| Test | Requirement / failure class | Helper | Change | Now |
|---|---|---|---|---|
| `RH3202….VerifyFixJoinsAnOrderByClauseAndAPartOfATypeInTheBodyOnly` (renamed from `VerifyFixJoinsAnOrderByClauseAndAPartOfTheReturnType`; also covers thoenissen/Reihitsu#2105) | SHARED-BODY-003 (tag added), FMT-BREAK-073, FMT-BREAK-074 | `VerifyEachCodeFixWithEndOfLine` | the return type keeps `int⏎? N()`; the body is now `(int⏎?)1`, which becomes `(int?)1`, so the fix's type join stays covered | pass (LF, CRLF) |
| `RH5419….VerifySpecificationExampleLineBreakInFrontOfAPartOfATypeDoesNotWithholdTheFix` | RH5419-004, FMT-BREAK-074 | `VerifyEachCodeFixWithEndOfLine` | helper only: the source has three diagnostics | pass (LF, CRLF) |

## Whole run

### Same mistake elsewhere

Checked by reading every code-fix test the run added against its rule's fix requirement:

- Wrong helper: the RH3202 test had it too (two diagnostics), corrected above. The other code-fix tests mark one diagnostic each.
- Code a fix keeps: the expected values of the RH5102, RH5401, RH5403 (join), and RH5404 tests follow from their rules, which join inside a part or format the whole property. The summaries of the RH5403 join test and the RH5404 test said the fix "lays out" the kept code; the text is corrected, the assertions are unchanged.
- Column of a continuation line: no other row has a line that a comment keeps inside the first ordering. The specification example covers it in a later ordering.

### Not covered, and why

- The RH5403 comment test pins behavior the change keeps, so it is not evidence for the change. The alignment of a wrapped clause is pinned by `OrderByClauseLayoutTests`.
- No test was run against the formatter before the change in this pass.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~OrderByClauseLayoutTests|FullyQualifiedName~QueryClauseAlignmentTests|FullyQualifiedName~TypePartJoinTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineHeaderTests|FullyQualifiedName~RH3202Exp|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnalyzerTests|FullyQualifiedName~RH5419Exp|FullyQualifiedName~RH5102Arg|FullyQualifiedName~RH5401Exp"
scripts/test.sh --project architecture
```

Results: 133, 897, and 331 passed; none failed.

### Follow-up candidates

_None._
