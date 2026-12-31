Role: cleaner
Commit: 15762d60f4279f222f21b7e95f30b5dd2eb19e83
Verdict: clean

## Formatted
_None._ `scripts/format.sh` over the three changed C# files reported `Formatted 0 of 3 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded.`, `0 Warning(s)`, `0 Error(s)`.
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~StandInDotnetFixtureTests|FullyQualifiedName~ScriptOutputStreamTests|FullyQualifiedName~ScriptConcurrentBuildTests"`: `Passed!  - Failed: 0, Passed: 69, Skipped: 0, Total: 69`.

## Follow-up candidates
_None._
