Role: cleaner
Commit: b65a30b
Verdict: clean

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/format.sh` on the two changed C# files: `Formatted 0 of 2 file(s).`
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8204DoNotUsePlaceholderElementsAnalyzerTests"`: `Passed! - Failed: 0, Passed: 88, Skipped: 0, Total: 88`

## Follow-up candidates
_None._
