Role: cleaner
Commit: 7690618 (tree checked)
Verdict: clean

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh` changed 0 of the 4 changed `.cs` files; it skips the three file-based shims (`trace.cs`, `apply-fix.cs`, `compile-fixture.cs`) as syntax errors because of their `#:` directives.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh --no-install`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- The shims are outside `Reihitsu.sln`, so each was also built with `dotnet build scripts/<name>/<name>.cs --no-incremental`: no warning or error line for `trace`, `apply-fix`, or `compile-fixture`.
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~DeepNesting" --no-install`: `Passed!  - Failed: 0, Passed: 7, Skipped: 0, Total: 7`

## Follow-up candidates
_None._
