Role: cleaner
Commit: 6f9ec17
Verdict: clean

Scope: the 8 C# files changed since 66f9dff (tests in 7fd6bae).

## Formatted
_None._ (`Formatted 0 of 8 file(s).`)

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | - | - |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project cli --filter "FullyQualifiedName~MaximumLineLength|FullyQualifiedName~MaxLineLength|FullyQualifiedName~ConfigurationCheck"`: Failed 0, Passed 149, Skipped 0.
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~TraceScript"`: Failed 0, Passed 5, Skipped 0.

## Follow-up candidates
_None._
