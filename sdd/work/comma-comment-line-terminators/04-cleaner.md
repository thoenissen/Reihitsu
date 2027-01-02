Role: cleaner
Commit: fcd2e7399e9279a7462a100ceb8478183ac4097e
Verdict: clean

## Formatted
_None._ `scripts/format.sh` over the four changed C# files: "Formatted 0 of 4 file(s)."

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s)
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.Precheck"`: Passed: 4626, Failed: 0, Skipped: 0
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests"`: Passed: 187, Failed: 0, Skipped: 0

## Follow-up candidates
_None._
