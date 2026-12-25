Role: cleaner
Commit: 3d6a8c9
Verdict: clean

No intended fix, suspected cause, or hoped-for verdict came with the prompt.

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/format.sh` on the two changed C# files (the RH8302 code fix provider and its new test class): `Formatted 0 of 2 file(s).`
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH8302|FullyQualifiedName~RH5022"`: `Passed! - Failed: 0, Passed: 188, Skipped: 0, Total: 188` (Release)

## Follow-up candidates
_None._
