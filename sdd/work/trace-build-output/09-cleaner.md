Role: cleaner
Commit: d7ccac9ab7317ee4f8acdf24c46cbdd5f4a3279f
Verdict: clean

Repair round 3. C# file since the last cleaner pass: `tests/Reihitsu.Tooling.Test/Unit/TraceScriptBuildOutputTests.cs`.

## Formatted
_None._ `scripts/format.sh` on that file: "Formatted 0 of 1 file(s)."

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh --no-install`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --no-install --project tooling --filter "FullyQualifiedName~TraceScriptBuildOutputTests"`: Passed, Failed 0, Passed 3, Skipped 0, Total 3.

## Follow-up candidates
_None._
