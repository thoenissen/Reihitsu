Role: implementer
Commit: 2f22ced
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Cli/LanguageVersionValue.cs` (new) | Decides validity, the resolved version, whether the value is too new, and the error sentence; also holds the option name. The caller chooses the first letter of the sentence; both forms are literals, so no culture-dependent case change happens | CLI-002, CLI-004 |
| `src/Reihitsu.Cli/Diagnostics/ToolLanguageVersionOption.cs` (new) | Reports a repeated option, then a missing value, then asks `LanguageVersionValue` | none |
| `src/Reihitsu.Cli/Program.cs` | Asks `LanguageVersionValue`; its option constant is gone; comment on the missing value updated | CLI-002, CLI-004 |
| `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs` | `TryParseLanguageVersion` removed; uses `ToolLanguageVersionOption` | none |
| `src/Reihitsu.Tooling/CodeFixRunCommand.cs` | `TryParseLanguageVersion` removed; uses `ToolLanguageVersionOption`; the class summary no longer claims the parser | none |
| `src/Reihitsu.Tooling/CompileFixtureCommand.cs` | Uses `ToolLanguageVersionOption` instead of `CodeFixRunCommand` | none |
| `sdd/specs/cli/reihitsu-format.md`, `sdd/specs/README.md` | `LanguageVersionValue` added as code owner; `ToolLanguageVersionOption` is not one, as the change doc decides | none |

## Policy owners
`rg -n "LanguageVersionFacts\.TryParse|Expected a C# language|may only be specified once|issing value for|ExceedsMaximum\(" src -g "*.cs"`:

- Parsing, the sentence, and the call of `ExceedsMaximum`: only `LanguageVersionValue`. `LanguageVersionResolver` still owns the newest version and the lowering.
- The repeated `--lang-version` and its missing value in the tools: only `ToolLanguageVersionOption`. The other hits are the messages of `--passes`, `--max-iterations`, and `--diagnostics-only`.
- `Program` keeps its missing-value message, which it shares with its other options.

The usage texts still spell the option name out.

## Production diff size
 6 files changed, 129 insertions(+), 136 deletions(-). New types: `LanguageVersionValue`, `ToolLanguageVersionOption`, both internal.

## Deleted special cases
_N/A._

## Tests run
All in Debug. The CLI and tooling tests passed before the change too, as `04-test-implementer.md` says, with the same counts.

- `scripts/test.sh --configuration Debug --project cli --filter "FullyQualifiedName~ProgramTests|FullyQualifiedName~PipelineTraceCommand|FullyQualifiedName~CliEndToEndTests.MainLangVersion"`: 154 passed, 0 failed
- `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~CodeFixRunCommand|FullyQualifiedName~CompileFixtureCommand"`: 95 passed, 0 failed
- `scripts/test.sh --configuration Debug --project architecture`: 331 passed, 0 failed
- `scripts/format.sh` over the changed C# files: 0 of 6 changed

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
