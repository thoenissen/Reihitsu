Role: cleaner
Commit: c77dc70555cd3d1c35317d4ef10fa677d9f18d77
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 9 changed C# files: `Formatted 0 of 9 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~DeepNesting|FullyQualifiedName~StackLimited|FullyQualifiedName~CodeFixRunCommandDiagnosticsOnly|FullyQualifiedName~CodeFixRunCommandLanguageVersion"`: `Passed!  - Failed: 0, Passed: 48, Skipped: 0, Total: 48`

## Follow-up candidates
_None._
