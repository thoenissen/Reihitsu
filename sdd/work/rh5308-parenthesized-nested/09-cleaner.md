Role: cleaner
Commit: the commit that adds this file
Verdict: clean

The prompt carried no suspected cause, intended fix, or hoped-for verdict.

## Formatted
`src/Reihitsu.Analyzer/Rules/Layout/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.cs`: one continuation line (the `??` in the return of `FindFirstMisalignment`) indented four columns further. The formatter of `origin/main` gives the same output for that file, so this is not an effect of the run's formatter change. The other 10 changed C# files were unchanged.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
- `scripts/build.sh` after formatting: Build succeeded, 0 Warning(s), 0 Error(s).
- analyzer `~RH5308`: 261 of 261 passed.
- cost `~RH5308`: 4 of 4 passed.
- core `~SyntaxNodeUtilitiesTests`: 148 of 148 passed.
- formatter `~ParenthesizedNestedConditionalLayoutTests|~ConditionalExpressionFullPipelineTests`: 36 of 36 passed.

## Follow-up candidates
_None._
