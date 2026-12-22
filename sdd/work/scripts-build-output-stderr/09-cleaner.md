Role: cleaner
Commit: 3a19945
Verdict: clean

Repair round 2: covers the two test files of 3a19945. `scripts/README.md` is not C#, so there is nothing to format or build in it.

## Formatted
_None._ (`scripts/format.sh` on `ScriptBuildWarningTests.cs` and `ScriptOutputStreamTests.cs`: formatted 0 of 2.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptOutputStreamTests|FullyQualifiedName~ScriptBuildWarningTests"`: Passed, 30 of 30, 0 failed.

## Follow-up candidates
_None._
