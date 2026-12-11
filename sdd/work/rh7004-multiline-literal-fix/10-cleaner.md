Role: cleaner
Commit: see git log (this commit)
Verdict: clean

## Formatted
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests.cs`
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveMoreTests.cs` (new)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| RH2009 (complexity 22) | `SyntaxIndentationUtilities.TryAppendShiftedLine` | Extracted the column decision into private `GetKeepsColumn`; logic unchanged |
| RH2111 (3187 lines) | `RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests` | Moved the tests from the line-2813 boundary on, unchanged, into new class `...MultiLineTokenAndDirectiveMoreTests` with its own `GetFixAllScenario` copy |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: 0 Warning(s), 0 Error(s).
- analyzer RH3004|RH7004 filter: Passed 540; core: Passed 1006; architecture: Passed 282.

## Follow-up candidates
_None._
