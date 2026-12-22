Role: cleaner
Commit: d49e60d
Verdict: clean

## Formatted
_None._ (`scripts/format.sh` over the 11 changed C# files: 0 formatted.)

## Warnings resolved
_None._

## Unresolved
_None._

## Checks
- `scripts/build.sh`: Build succeeded, 0 Warning(s), 0 Error(s).
- `scripts/test.sh --project cli --filter "FullyQualifiedName~ProgramTests|FullyQualifiedName~PipelineTraceCommand|FullyQualifiedName~CliEndToEndTests.MainLangVersion"`: Passed 154, Failed 0, Skipped 0.
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~CodeFixRunCommand|FullyQualifiedName~CompileFixtureCommand"`: Passed 95, Failed 0, Skipped 0.

## Follow-up candidates
_None._
