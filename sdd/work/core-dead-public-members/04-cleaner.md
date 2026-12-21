Role: cleaner
Commit: a15fa8cd6b90e17bd437199775c22d75acda0da1
Verdict: clean

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ (`scripts/format.sh` over the 9 changed C# files: `Formatted 0 of 9 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project core`, filtered to `SyntaxTriviaUtilitiesTests`, `TokenGapAnalysisTests`, `FluentChainTests`: `Passed!  - Failed: 0, Passed: 189, Skipped: 0, Total: 189`
- Text-only proof: not applicable (no comment fix after an audit).

## Follow-up candidates
_None._
