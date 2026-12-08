Role: test implementer
Commit: 7a6ac70c
Verdict: tests written

Repair round 2 (decisions 22–24): tests for auditor 17 findings #1 and #2, and a cost test for #3/#4. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from FMT-PIPE-035 (*Joins inside a part*, *The later lines of a part*, *A part that cannot keep its lines*) and the rule specs, not from the code. Every fixture follows one of the auditor's under `/tmp/au1774`. Each test runs under LF and CRLF through `VerifyCodeFixWithEndOfLine`, so it covers one-pass convergence and the raw-text result. The RH5308 test applies the fix with `TryApplyCodeFixAtAsync` instead, because the kept inner conditional stays reported.

On the current tree (production unchanged since fe223722), 13 tests fail, 26 rows across LF and CRLF. All 12 fail on the auditor's expected-versus-observed difference. The 5 tests for members that already hold pass, and so do the existing tests: the four classes give 385 passed and 24 failed, which are exactly the new rows. Architecture: 282/282.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5403…AnalyzerTests.FixKeepsTheLineBreaksBehindTheOperatorsOfAConditionalInAStatement` (LF, CRLF) | RH5403-003, FMT-PIPE-035 (#1, FC-016/FC-044) | `VerifyCodeFixWithEndOfLine` | fail: `a ?⏎b :⏎c` collapses to `a ? b : c` |
| `RH5101…AnalyzerTests.FixKeepsTheLineBreaksBehindTheOperatorsOfAConditionalArgument` | RH5101-003, FMT-PIPE-035 (#1) | same | fail: `M(a ? 1 : 2,` instead of `M(a ?⏎      1 :⏎      2,` (shift −2) |
| `RH5101…AnalyzerTests.FixKeepsTheLineBreakBehindTheQuestionMarkOfAConditionalArgumentWhoseColonStartsItsLine` | RH5101-003, FMT-PIPE-035 (#1) | same | fail: `M(a ? 1⏎: 2` instead of `M(a ?⏎1⏎: 2` |
| `RH5404…AnalyzerTests.FixKeepsTheLineBreaksBehindTheOperatorsOfAConditionalInAFieldInitializer` | RH5404-003, FMT-PIPE-035 (#1) | same | fail: `int _x = a ? 1 : 2;` instead of the kept lines at column 9 (shift −21) |
| `RH5308…AnalyzerTests.FixKeepsTheLineBreaksBehindTheOperatorsOfAConditionalInParenthesesInABranch` | RH5308-004, FMT-PIPE-035 (#1) | `TryApplyCodeFixAtAsync` + markup `Verify` before and after the fix | fail: `: (b ? 2 : 3);` instead of `(b ?` with `2 :` and `3);` at column 25 (shift +7), the inner `?` still reported |
| `RH5403…AnalyzerTests.FixKeepsTheLineBreaksBehindABinaryOperatorAndAPatternCombinatorInAStatement` | RH5403-003, FMT-PIPE-035 (#1, holding member) | `VerifyCodeFixWithEndOfLine` | pass: `b +⏎c` and `is > 0 and⏎< 9` kept |
| `RH5403…AnalyzerTests.FixJoinsTheLineBreaksBehindTheDotsOfAChainAndBehindIsInTheStatements` | RH5403-003, FMT-PIPE-035 (#1, holding member, other side of the condition: real joins) | same | pass: trailing-dot chain, `is⏎string`, `is⏎> 0`, `is⏎string v && …` joined |
| `RH5403…AnalyzerTests.FixKeepsTheLinesOfARawStringInAStatementThatKeepsItsColumn` | RH5403-003, FMT-PIPE-035 (#2a, FC-015/FC-022) | same | fail: `text` and `"""` go from column 16 to 20 with shift 0 |
| `RH5403…AnalyzerTests.FixMovesTheLinesOfARawStringByTheShiftOfItsStatement` | RH5403-003, FMT-PIPE-035 (#2a) | same | fail: shift +6 puts them at 20, spec gives 16 |
| `RH5101…AnalyzerTests.FixMovesTheLinesOfARawInterpolatedStringArgumentByItsShift` | RH5101-003, FMT-PIPE-035 (#2a) | same | fail: lines move +9, spec gives +10 |
| `RH5403…AnalyzerTests.FixKeepsTheColumnOfAnIndentedDirectiveInsideAStatementThatMoves` | RH5403-003, FMT-PIPE-035 (#2b) | same | fail: `#pragma` goes to column 0, spec keeps 14 |
| `RH5101…AnalyzerTests.FixKeepsTheColumnOfAHoleLineOfAVerbatimInterpolatedStringArgumentThatMovesRight` | RH5101-003, FMT-PIPE-035 (#2c) | same | fail: `x}b` goes from 6 to 16 |
| `RH5101…AnalyzerTests.FixKeepsTheColumnOfAHoleLineOfAnInterpolatedStringArgument` | RH5101-003, FMT-PIPE-035 (#2c) | same | fail: `x}b` goes from 0 to 10 |
| `RH5101…AnalyzerTests.FixKeepsTheColumnOfAHoleLineOfAVerbatimInterpolatedStringArgumentThatMovesLeft` | RH5101-003, FMT-PIPE-035 (#2c; *cannot keep* counts only moving lines) | same | fail: the hole line counts toward *cannot keep*, so the argument is laid out as on `main` (`x}b` at 12, spec keeps 6) |
| `RH5403…AnalyzerTests.FixIsOfferedForATabInFrontOfADirectiveLineInsideAStatementThatMovesAndKeepsTheTab` (added after 18) | SHARED-FIX-013, RH5403-003, FMT-PIPE-035 (18 *Withholding* example, decision 26) | `VerifyCodeFixWithEndOfLine` with `ExpandWhitespaceMarkers` | fail: the fix is offered, but `→#pragma` loses its tab and goes to column 0 |
| `RH5403…AnalyzerTests.FixKeepsTheColumnsOfDirectivesInColumnZeroAndOfDisabledTextInsideAStatementThatMoves` | RH5403-003, FMT-PIPE-035 (#2, holding member) | same | pass |
| `RH5403…AnalyzerTests.FixMovesTheCommentLinesInsideAStatementWithIt` | RH5403-003, FMT-PIPE-035 (#2, holding member) | same | pass: an aligned comment and one off-column comment, each +2 |
| `RH5101…AnalyzerTests.FixKeepsTheColumnOfTheClosingQuoteOfAVerbatimInterpolatedStringArgument` | RH5101-003, FMT-PIPE-035 (#2, holding member) | same | pass |
| `RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests.ApplyingTheFixGrowsLinearlyWithTheNumberOfArguments` (new file) | FC-046 (#3, #4); no tag | hand-rolled, like `TargetAttributePlacementCodeFixProviderBaseCostTests` | fail: ratio 44.4, bound 20 |

The tests are in `tests/Reihitsu.Analyzer.Test/Formatting/`. `RH5101…`, `RH5308…`, `RH5403…`, and `RH5404…` stand for the existing test classes of those rules.

**The cost test.** It applies the fix to `M(⏎    1+2, 1+2, …)` with 400 and with 3200 arguments. Each document is parsed and compiled before it is measured, so parsing does not count.
- **Measurement.** Each sample of the short list holds 8 applications and each sample of the long list holds 1. A round takes one sample of each, at least 3 and at most 7 rounds, and each time is the minimum over the rounds. Both processor time and wall-clock time are measured, and the smaller ratio counts. The first check asserts the exact fixed text: each argument keeps `1+2`, and the list sits on one line.
- **Measured ratios.** On this tree the ratio per application is 44.0 (processor) and 44.4 (wall clock): the short list takes about 125 ms per application, the long list 5.5 s. On `main` 69c6a114, the same test, with the text assertion removed because `main` formats `1 + 2`, gives 5.2 and 6.0. A 250/2000 sizing gave 36 on this tree and about 5 on `main`.
- **The bound** is 20. It is 2.2× below what this tree gives and 3.3× above `main`.
- **Run time.** While the test fails it runs about 60 s, which is far below the 10-minute hang timeout. It stops at LF, because the assertion inside the line-ending loop throws.

## Not covered, and why
- **RH5102, RH5303, RH5304, RH5305, RH5417 conditionals in a part (#1).** All eleven part providers call `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`, which calls `ReihitsuFormatter.FormatNodeInDocumentAsync(document, construct, parts, …)`. `rg -n "FormatAroundPartsAsync" src/Reihitsu.Analyzer.CodeFixes` shows this. The join-or-move decision is made in that one place, `KeptParts.MarkJoinedGaps` (`rg -n "MarkJoinedGaps|IsLineBreakMovingToken" src/Reihitsu.Formatter`), with no per-provider override. Four rules with different targets already cover it: a statement, an argument, a member, and a conditional branch.
- **Raw string aligned under its opening quotes (#2, holding).** The existing RH5101 raw-string tests cover it; the auditor confirmed this.
- **Verbatim string line (#2, holding).** `RH5101…FixKeepsTheColumnOfALineInsideAVerbatimStringArgument` covers it.
- **`#pragma` in column 0 inside a part (`/tmp/au1774/tabdir` c.cs).** It is the same keep-column branch as the `#if`/`#else`/`#endif` lines in column 0 of the new directive test.
- **#5 / decision 26 (tab in front of a directive line).** Covered by `FixIsOfferedForATabInFrontOfADirectiveLineInsideAStatementThatMovesAndKeepsTheTab`, added at the coordinator's request from 18's *Examples for the tests*.
- **The other examples of 18.** I checked every example against the table above. Each one has a test, `o is⏎string` included (the join test). The tab in front of a code line, which is still withheld, has existing tests.
- **FC-046 nesting depth.** Not measured. The auditor measured the list length, which is the axis whose part count grows. A nested argument is one part, so the per-part replace calls of #3 do not grow with depth. `FixCompletesForALongListAndADeeplyNestedArgument` (depth 200) still completes.
- **`FixCompletesForALongListAndADeeplyNestedArgument` (#4).** I left it unchanged: it pins the output for 2000 arguments and depth 200. The new cost test supplies the time bound it lacks.

## Note for the spec author
Decision 26 and 18's *Internal choices* confirm this reading; the note stays for the record.

`FixMovesTheLinesOfARawInterpolatedStringArgumentByItsShift` reads a line that starts in a hole of a *raw* interpolated string as a raw-string line, so it moves by the shift (the auditor's reading, #2a). It does not read it as a hole line that keeps its column: FMT-PIPE-035 says "another string literal … an interpolated string, also where the line starts at a hole", and "another" excludes raw literals. If the reworded bullet decides otherwise, the expected `x}b` column (16) changes to 6.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests|FullyQualifiedName~RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineAnalyzerTests|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnalyzerTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests"
```

## Follow-up candidates
_None._
