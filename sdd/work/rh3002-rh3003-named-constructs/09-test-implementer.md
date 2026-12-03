Role: test implementer
Commit: see the commit that adds this file (test restructure and handover in one commit)
Verdict: tests written

Repair of the three test methods `08-implementer.md` disputed, as `00-lead.md` decision 8 routes it: wrong in structure, not in asserted output. My prompt carried no intended fix or hoped-for verdict beyond that decision.

## What changed

`VerifyCodeFixWithEndOfLine` asserts that one fix, applied to the source without markup, yields the whole fixed text; with several marked diagnostics no implementation can pass that. I added one helper to `tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`, `VerifyEachCodeFixWithEndOfLine(source, fixedSource, endOfLine)`. It:

1. runs `Verify` on both texts converted to `endOfLine`, as before. That checks every diagnostic, the Fix All state, and the incremental fixed state.
2. applies `ApplyCodeFixAsync` once per marked diagnostic (counted from the markup, and asserted to be more than one), each time to the raw text the previous fix returned, and after each fix asserts that the text has no line break other than `endOfLine`;
3. asserts that the raw end result equals the expected fixed text exactly, line endings included.

So every output the old methods asserted is still asserted: the diagnostics, the fixed text, and that the line ending is kept on the raw, unnormalized path. The raw path now checks each single fix in turn, not only the first. The three methods only switch their last call from `VerifyCodeFixWithEndOfLine` to `VerifyEachCodeFixWithEndOfLine`. Their inputs, expected texts, data rows, and requirement tags are unchanged. No other test changed, and `VerifyCodeFixWithEndOfLine` is unchanged for its existing single-diagnostic callers.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH3002StatementMustNotUseUnnecessaryParenthesesOperandTests.FixSeparatesTheContentFromAKeywordWrittenDirectlyBehindTheParentheses` (`\n`, `\r\n`) | RH3002-008 | `VerifyEachCodeFixWithEndOfLine` (6 fixes) | pass |
| `RH3002StatementMustNotUseUnnecessaryParenthesesOperandTests.FixKeepsTheDirectivesInFrontOfTheParenthesesOfAnOperand` (`\n`, `\r\n`) | RH3002-008 | `VerifyEachCodeFixWithEndOfLine` (2 fixes) | pass |
| `RH3002StatementMustNotUseUnnecessaryParenthesesWholeExpressionPositionTests.FixSeparatesTheContentFromAKeywordWrittenDirectlyInFrontOfTheParentheses` (`\n`, `\r\n`) | RH3002-008 | `VerifyEachCodeFixWithEndOfLine` (4 fixes) | pass |

On a54e28d with the old helper, these 6 runs failed on the single-fix assertion (actual still held all but one pair). With the new helper all 412 RH3002 and RH3003 tests pass.

## Scenarios (bug fix)
_N/A (behavior change)._

## Not covered, and why
Nothing removed. Coverage is unchanged except that the raw line-ending path now covers every fix, not only the first.

## Commands
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002|FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3003"`: Failed 0, Passed 412, Total 412
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Total 282

## Follow-up candidates
_None._
