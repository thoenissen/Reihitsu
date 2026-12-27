Role: cleaner
Commit: 4819157d
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the five changed C# files: `Formatted 0 of 5 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFile|FullyQualifiedName~RH8402FileMust"`: `Passed! - Failed: 0, Passed: 491, Skipped: 0, Total: 491`

## Follow-up candidates
_None._
