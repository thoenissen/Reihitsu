Role: cleaner
Commit: d97d826
Verdict: clean

Repair round 2, changes since `001cace`. The commit above is the head that was checked.

## Formatted
_None._ The format command ran over the four changed C# files and changed none.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptConcurrentBuildTests|FullyQualifiedName~TextOnlyProofPathClassTests"`: Passed, 48 of 48, 0 skipped.

## Follow-up candidates
_None._
