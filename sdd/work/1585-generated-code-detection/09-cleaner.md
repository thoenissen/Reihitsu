Role: cleaner
Commit: b3a0b75
Verdict: clean

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Formatted
_None._ `scripts/format.sh --force` over the 36 changed C# files (`git diff --name-only origin/main...HEAD -- '*.cs'`): `Formatted 0 of 36 file(s).` `--force` only answers the confirmation that a run of this size asks, which fails without a terminal.

## Warnings resolved
| Warning | Location | Form-only change |
|---|---|---|

## Unresolved
_None._

## Checks
- `scripts/build.sh`: `Build succeeded. 0 Warning(s) 0 Error(s)`
- `scripts/test.sh --project cli --filter "FullyQualifiedName~Generated|FullyQualifiedName~EditorConfig|FullyQualifiedName~FormatCommandHandler|FullyQualifiedName~PipelineTrace|FullyQualifiedName~DefaultSourceFormatter"`: 431 passed, 0 failed
- `--project formatter --filter "FullyQualifiedName~ReihitsuFormatterEntryPointTests|FullyQualifiedName~ReihitsuFormatterHelpersTests|FullyQualifiedName~GeneratedMarker"`: 91 passed, 0 failed
- `--project playground --filter "FullyQualifiedName~GeneratedInputTests|FullyQualifiedName~ComplexityJudgedCodeTests"`: 34 passed, 0 failed
- `--project tooling --filter "FullyQualifiedName~TriviaFreeCommand"`: 79 passed, 0 failed
- `--project analyzer --filter "FullyQualifiedName~RH2002|FullyQualifiedName~Partial"`: 706 passed, 0 failed
- `--project architecture`: 368 passed, 0 failed

## Follow-up candidates
_None._
