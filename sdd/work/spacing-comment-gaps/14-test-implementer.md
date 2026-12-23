Role: test implementer
Commit: 0dda0dc
Verdict: tests written

Repair round for thoenissen/Reihitsu#1078, rows 10 and 11 of `00-lead.md`. No production code is touched. `13-auditor.md` suggests a repair and names causes; the expected values here (linear growth, one reported gap) do not come from it.

## Tests

New class `Reihitsu.Analyzer.Test.Shared.SpacingAnalysisCostTests` (category `Cost`, serial), in `tests/Reihitsu.Analyzer.Test/Shared/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ManyGapsWithACommentInFrontOfTheTokenAreAnalyzedInLinearTime` (RH6003, `a = 1 /* c */;`) | FC-046, row 10 | `LinearCostVerifier` | red, ratio 48 to 79 |
| `ManyGapsWithACommentBehindTheTokenAreAnalyzedInLinearTime` (RH6006, `M( /* c */ a);`) | FC-046, row 10 | `LinearCostVerifier` | red, ratio 65 to 76 |
| `ManyCommasOfOneListAreAnalyzedInLinearTime` (RH6002, `new[] { 1, 1, … }`, no comment) | FC-046, row 11 | `LinearCostVerifier` | red, ratio 55 to 66 |
| `CostTestCategoryTests.CostCategoryHoldsExactlyTheSerialCostClasses` (existing; the new class added to its list) | – | – | green |

- Each input has 1,000 and 8,000 siblings, and the accepted ratio is 20, as in the RH3002 cost tests. A linear cost gives about 8 and a quadratic one about 64.
- Each test is red on the ratio assertion under LF, so CRLF is not reached yet. Before measuring, it asserts that both inputs parse and report exactly the one wrong gap at their end; that part passes now.
- No requirement states a cost, so the new tests carry no `[Requirement]` tag.
- The tests can pass, and each separates its cause. In a scratch copy outside the repository, since deleted, I made the calls the auditor measured linear. With the comment lookup alone, both row 10 tests passed and the RH6002 test stayed red. With `GetPreviousToken` replaced as well, RH6002 was still red (51 to 56). With `GetNextToken` replaced too, all three passed twice, in 3 s per run for LF and CRLF together. On the current code the class takes about 22 s.

## Not covered, and why

- The other rules that reach the shared decision (RH6001, RH6005, RH6007 to RH6022): every one calls `AdjacentTokenSpacingUtilities.TouchesCommentInFront` or `.TouchesCommentBehind`, directly, through `SameLinePrecedingWhitespaceAnalysis.GetSpan`, or through another method of that class (`rg "SameLinePrecedingWhitespaceAnalysis.GetSpan|AdjacentTokenSpacingUtilities\." src/Reihitsu.Analyzer/Rules`). One test per direction covers them.
- RH6002 with comments in the list: the two causes are each covered by a test above.
- Nesting depth: the auditor measured a chain of 4,000 accesses at no more than the base cost.
- The RH6002 fix: no cost was reported or measured for it. It calls the same `AnalyzeSpacing`.

## Commands

```shell
scripts/test.sh --project cost --filter "ClassName~SpacingAnalysisCostTests"
scripts/test.sh --project architecture
```

`--project analyzer` leaves the `Cost` category out and finds no test of this class. The default run does too, so the validator needs the first command.

## Follow-up candidates

_None._
