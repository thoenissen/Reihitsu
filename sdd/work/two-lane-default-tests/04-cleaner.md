Role: cleaner
Commit: 773896a
Verdict: clean

## Formatted
_None._ `scripts/format.sh` over the 9 C# files of `git diff --name-only origin/main...HEAD` reported `Formatted 0 of 9 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded.`, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --no-build --project tooling --filter "FullyQualifiedName~TestScript|FullyQualifiedName~ScriptConcurrentBuildTests"`: 118 passed, 0 failed, 0 skipped.
- `scripts/test.sh --no-build --project architecture --filter "FullyQualifiedName~TestScriptProjectSelectionTests"`: 10 passed, 0 failed.

## Follow-up candidates
_None._
