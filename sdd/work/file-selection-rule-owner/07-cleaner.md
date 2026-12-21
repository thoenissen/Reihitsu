Role: cleaner
Commit: 8314985
Verdict: clean

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Formatted
_None._ `scripts/format.sh` over the 8 changed C# files that exist in the tree reported `Formatted 0 of 8 file(s).`

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|
| _None._ | | |

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project cli`, filtered to `FormatCommandHandlerTests`, `CliEndToEndTests`, `FormatCommandHandlerIntegrationTests`, `CliGeneratedSkipEndToEndTests`, `PipelineTraceCommandTests`, `FormatCommandHandlerParallelTests`: Passed 214/214
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~TriviaFreeCommandMeasurementTests"`: Passed 26/26
- `scripts/test.sh --project architecture`: Passed 331/331

## Follow-up candidates
_None._
