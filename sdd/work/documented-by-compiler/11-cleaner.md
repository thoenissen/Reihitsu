Role: cleaner
Commit: 6ed445241d913a232acddbe259a5f4748f1b51f1
Verdict: clean

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh <70 changed C# files under src/ and tests/> --force`: `Formatted 0 of 70 file(s).` The `.cs` files under `sdd/work/documented-by-compiler/intake-fixtures/` were not passed: they are fixture inputs.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Test.Documentation.|FullyQualifiedName~Test.Core.|FullyQualifiedName~Test.Shared."`: `Passed! Failed: 0, Passed: 2655, Skipped: 0`
- `scripts/test.sh --project core --filter "FullyQualifiedName~Document"`: `Passed! Failed: 0, Passed: 135, Skipped: 0`

## Follow-up candidates
_None._
