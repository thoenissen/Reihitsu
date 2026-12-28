Role: cleaner
Commit: 8ed27d9
Verdict: clean

Repair round 2. The only C# file changed since handover 14 is `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterLayoutOnlyModeKeptDirectiveLineTests.cs`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/format.sh` on the changed file: `Formatted 0 of 1 file(s).`
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project formatter --no-build --filter "FullyQualifiedName~LayoutOnlyModeKeptDirectiveLine"`: `Passed! - Failed: 0, Passed: 16, Skipped: 0, Total: 16`

## Follow-up candidates
_None._
