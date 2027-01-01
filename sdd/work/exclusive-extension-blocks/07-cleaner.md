Role: cleaner
Commit: 28a58532439c458739aa273d8caf04dbff5c6b6d
Verdict: clean

## Formatted
_None._ The format command over the five changed C# files formatted 0 of 5.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: exit 0, 0 Warning(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2112"`: Failed: 0, Passed: 40, Total: 40.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH2112"`: Failed: 0, Passed: 2, Total: 2.
- `scripts/test.sh --project architecture`: Failed: 0, Passed: 375, Total: 375.

## Follow-up candidates
_None._
