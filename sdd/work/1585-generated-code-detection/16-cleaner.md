Role: cleaner
Commit: 1ae7d3e
Verdict: clean

Repair round after `14` and `15`. Scope: the three C# files changed since `97e6918`. The prompt carried no intended fix or hoped-for verdict.

## Formatted
_None._ (`scripts/format.sh`: 0 of 3 files changed.)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project cli --filter "FullyQualifiedName~EditorConfig"`: Failed 0, Passed 139, Skipped 3 (Windows only), Total 142.

## Follow-up candidates
_None._
