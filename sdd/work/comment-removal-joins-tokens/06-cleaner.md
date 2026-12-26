Role: cleaner
Commit: 98e5006
Verdict: clean

## Formatted
_None._ The format command ran over the four changed C# files and formatted 0 of 4.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5104"`: Passed, Failed: 0, Passed: 410, Total: 410.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5104"`: Passed, Failed: 0, Passed: 10, Total: 10.
- `scripts/test.sh --project architecture`: Passed, Failed: 0, Passed: 368, Total: 368.

## Follow-up candidates
_None._
