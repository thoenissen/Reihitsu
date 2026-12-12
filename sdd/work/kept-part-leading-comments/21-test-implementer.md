Role: test implementer
Commit: fecdc67 (head; `main` checked in a throwaway worktree of origin/main 851157a)
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md` row 20, `18`–`20`, RH3005-009 and SHARED-FIX-013 as clarified in 4397d5e.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH3005UseReadableConditionsLinesAboveComparisonTests.SpecExampleTheLinesAboveTheComparisonStayAsWrittenAndATabInFrontOfOneWithholdsNothing` (LF, CRLF) | RH3005-009, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on head (fix withheld, text unchanged) |
| `…LinesAboveComparisonTests.FixIsOfferedForATabInFrontOfADocumentationCommentAboveTheComparisonAndKeepsTheTab` (LF, CRLF) | RH3005-009, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on head (withheld) |
| `…LinesAboveComparisonTests.FixIsOfferedForATabInFrontOfACommentThatSpansLinesAboveTheComparisonAndKeepsIt` (LF, CRLF) | RH3005-009, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on head (withheld) |
| `…LinesAboveComparisonTests.FixIsOfferedForATabInFrontOfACommentAboveAComparisonThatIsAnArgument` (LF, CRLF) | RH3005-009, SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on head (withheld) |
| `…LinesAboveComparisonTests.FixAllCorrectsComparisonsWithATabInFrontOfACommentAboveEach` (LF, CRLF) | RH3005-009, SHARED-FIX-013 | VerifyFixAllInOneIterationWithEndOfLine | fails on head (withheld) |
| `…LinesAboveComparisonTests.FixKeepsDirectiveLinesAboveTheComparisonAsWritten` (LF, CRLF; `#endregion` and `#pragma` off column) | RH3005-009 | VerifyCodeFixWithEndOfLine | passes |
| `…LinesAboveComparisonTests.NoFixIsOfferedForATabInFrontOfACommentAboveTheRightOperand` | RH3005-006, RH3005-009 | VerifyNoCodeFixIsOffered | passes |
| `…LinesAboveComparisonTests.NoFixIsOfferedForACommentAboveTheRightOperand` | RH3005-006, RH3005-009 | VerifyNoCodeFixIsOffered | passes |
| `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzerTests.SpecExampleATabInFrontOfACommentAboveTheConditionWithholdsNothing` (LF, CRLF) | SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on head (withheld) |
| `RH5308…AnalyzerTests.FixIsOfferedForATabInFrontOfACommentAboveTheOutermostConditionOfANestedConditional` (LF, CRLF; diagnostic on the nested conditional, fix target the outermost) | SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | fails on head (withheld) |
| `RH5308…AnalyzerTests.FixAllCorrectsConditionalsWithATabInFrontOfACommentAboveEachCondition` (LF, CRLF) | SHARED-FIX-013 | VerifyFixAllInOneIterationWithEndOfLine | fails on head (withheld) |
| `RH5308…AnalyzerTests.FixKeepsTheLinesAboveTheConditionAsWritten` (LF, CRLF; column-0 `//`, off-column `///`) | SHARED-FIX-013 | VerifyCodeFixWithEndOfLine | passes |

On head: 16 rows fail, all because the fix is withheld and the text stays unchanged (verifier diff "expected fixed, actual = input"). None fails on layout. The other 75 rows of the filter pass.

I copied both test files into a worktree of `main` (851157a) and ran the same filter there: `Passed! - Failed: 0, Passed: 91`. Every expected value equals `main`'s output, as `20-spec-author.md` and the change doc's status ("no visible output changes against `main`") require.

## Failure-class members the clarified text decides

The class is any fix that passes `keepsLinesAboveParts: true` and whose construct's first token is also a part's first token. `rg -n "HoldsTabInFrontOfALineOfAPart|FormatAroundPartsAsync" src --type cs` lists every caller. Their constructs and parts:
- **RH3005**: the comparison. Its parts are the left and right operands, so the first token is shared. Member.
- **RH5308**: the outermost conditional (`GetFormatTarget`). Its parts include the outermost condition, so the first token is shared. Member, also where the reported conditional is nested. That case has its own test, because the fix target differs from the reported node.
- **RH5101, RH5102, RH5107, RH5109**: argument or parameter lists, which start with `(`. **RH5305, RH5306**: start with `[`. **RH5307**: bracketed argument list, starts with `[`. **RH5403**: statement or block, starts with a keyword or `{`, and its parts are inner statements. **RH5404**: type or enum declaration, starts with a modifier or keyword, and its parts are members. **RH5417**: member, and its parts are body statements. None of these shares its first token with a part, so none is in the class.
- **RH5303, RH5304**: pass `false`, so the guard does not read lines above for them.

Trivia arms covered for RH3005 (`//`, `///`, the first line of a multi-line `/* */`): these go through different branches of `HoldsTabInFrontOfMovingLineAbove` on head (the `SingleLineDocumentationCommentTrivia` condition), so I wrote one test per arm. I did not use a one-call-site proof here.

## Not covered, and why
- **RH5308, a line above a part other than the outermost condition**: a branch's or a nested condition's lines above would stand between `?`/`:` and that part. RH5308-005 withholds the fix for that, and existing tests already pin it (`NoFixIsOfferedForAnInlineCommentBehindTheQuestionMark`, `NoFixIsOfferedForADirectiveBehindTheQuestionMark`). A line above `?`/`:` is that operator token's trivia and no line above a part. So RH5308 has no reachable "tab above a moving part" on the other side of the condition.
- **RH3005, the other side**: lines above the right operand, or above any token inside an operand, are pinned withheld by the two `NoFixIsOffered…RightOperand` tests (RH3005-006). The same holds on `main`.
- **Tab in front of the comparison's own line or a later operand line**: pinned by `RH3005UseReadableConditionsOperandLayoutTests.FixLaysOutTheRightOperandFromItsFirstTokenBehindATabInFrontOfTheStatement` and `FixIsWithheldForATabInFrontOfALaterLineOfAnOperand`. The clarification does not change these.
- **Tab before lines that keep their column** (column-0 `//`, non-region directive, disabled text) above the comparison or condition: these withhold nothing on head as well. The column-0 case sits inside the spec example. No separate test.
- **Formatter parity / idempotency**: the fixed output deliberately keeps lines that formatting would change (FMT-PIPE-017, the requirement's "also where formatting the document would change them"). For that reason the tests use `VerifyCodeFixWithEndOfLine` (fix plus re-analysis), not `VerifyCodeFixLaysOutAsFormatter`. One-pass convergence is covered by the verifier's re-analysis and by the Fix All one-iteration rows.
- **Existing tests whose asserted output changes**: none. The clarification restores `main`'s output. `rg "RH3005|RH5308"` over the test projects found no existing test with a line above the comparison or condition on its own line. `VerifyCommentBeforeTheComparisonIsOfferedACodeFix` has a comment on the comparison's own line, which gives no line above, and it still passes.
- **Failure-class catalog**: what reaches the change is the tab guard and line-ending handling (CRLF rows on every fixed test), plus Fix All co-occurrence (two Fix All rows). The catalog's unsupported-shape, naming, and formatter-phase classes cannot reach it, because the change touches no formatter phase, no renaming, and declares no shape.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005UseReadableConditionsLinesAboveComparisonTests|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5308"
scripts/test.sh --project architecture
```
`scripts/format.sh` was run over both test files. `--project architecture`: Passed 295/295.

## Follow-up candidates
_None._
