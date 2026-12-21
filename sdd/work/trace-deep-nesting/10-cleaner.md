Role: cleaner
Commit: 5f8e26f
Verdict: clean

## Formatted
_None._ `scripts/format.sh` changed none of the 2 changed C# files; it skips `scripts/trace/trace.cs` as a syntax error (file-based app `#:` directives).

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded. 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~DeepNesting"`: Passed 7, Failed 0.
- `scripts/test.sh --project selfhosting --filter "FullyQualifiedName~BuildConfigurationTests"`: Passed 22, Failed 0.

## Follow-up candidates
_None._
