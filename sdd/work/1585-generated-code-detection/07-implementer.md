Role: implementer
Commit: fd9e868
Verdict: tests pass

The handed-over tests failed as the handover says: 114 CLI, 10 Formatter, 7 Playground, 1 Tooling. All are green now. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/GeneratedFileUtilities.cs` (new) | The one definition of the names and of the header marker | SHARED-GEN-001, SHARED-GEN-002 |
| `src/Reihitsu.Analyzer/Core/PartialMemberUtilities.cs` | Its private name list and marker test are deleted; it asks the new owner. The logic moved unchanged | SHARED-DIAG-012, SHARED-GEN-001 to SHARED-GEN-003 |
| `src/Reihitsu.Formatter/Utilities/ReihitsuFormatterHelpers.cs`, `ReihitsuFormatter.cs` | The marker test asks the new owner; `FormatSyntaxTree` and an overload of `GetDocumentSkipReason` take `isNotGenerated` | FMT-PIPE-006, SHARED-GEN-002 |
| `src/Reihitsu.Cli/EditorConfigLookup.cs` (new) | Finds, reads, and evaluates the `.editorconfig` files with the compiler's `AnalyzerConfigSet` | CLI-028, CLI-029 |
| `src/Reihitsu.Cli/FileSettingsLookup.cs`, `FileSettings.cs`, `ConfigurationFileProblem.cs` (new) | The settings of each file, and the problems of both kinds of file in one ordinal path order | CLI-025 to CLI-029 |
| `src/Reihitsu.Cli/ConfigurationFileLookup.cs` | Returns problems with their path instead of finished lines | CLI-027 |
| `src/Reihitsu.Cli/FormatCommandHandler.cs`, `FileSelection.cs` | Skip, confirmation count, and formatting follow setting, name, header | CLI-007, CLI-008, CLI-018 |
| `src/Reihitsu.Cli/Abstractions/` (`IFileSystem`, `DefaultFileSystem`, `ISourceFormatter`, `DefaultSourceFormatter`) | `ReadTextWithReplacementAsync`; `FormatNotGeneratedSyntaxTree` | CLI-028, FMT-PIPE-006 |
| `src/Reihitsu.Cli/Diagnostics/PipelineTraceCommand.cs` | Uses the same settings lookup and decision | none (tool) |
| `src/Reihitsu.Tooling/TriviaFreeCommand.cs`, `src/Reihitsu.Playground/PlaygroundFormatter.cs` | Passes no setting; documentation reference to the overload | none; PLAY-015 through the formatter |
| `sdd/specs/shared/generated-files.md`, `sdd/specs/cli/reihitsu-format.md`, `sdd/specs/README.md` | `Code owners` only: `GeneratedFileUtilities`; `EditorConfigLookup`, `FileSettingsLookup`, `ConfigurationFileProblem` | — |
| `tests/Reihitsu.Cli.Test/Helpers/RecordingFileSystem.cs`, `SharedFileFileSystem.cs` | Implement the new `IFileSystem` member; the recording one records the path and throws for it. No assertion, input, or expected output changed | — |

How `EditorConfigLookup` learns `root` and `is_global`: Roslyn does not expose them publicly. It puts a setting of its own into a configuration and asks `AnalyzerConfigSet` where that setting applies, so no parsing rule of the compiler is copied.

## Policy owners
- Names and marker — `rg -n 'TemporaryGeneratedFile_|<auto-?generated|\.g\.i\b|\.designer|\.Designer\.cs' src tests -g '*.cs'`: in `src/`, only `GeneratedFileUtilities` defines them (`FixtureRunner` names them in a comment). In tests, `RepositoryRoot.IsGeneratedSourceFile` and `SelfReferentialTrackerReferenceTests` keep lists for this repository's own files, held by the deferred register (`06`).
- `generated_code` — `rg -l 'generated_code|AnalyzerConfigSet' src -g '*.cs'`: `EditorConfigLookup` reads it for the CLI and the trace. `PartialMemberUtilities` gets the compiler's decision. `FixtureRunner` writes it to switch the heuristic off.
- Precedence (SHARED-GEN-003): `FileSelection.IsGeneratedFile` and `FormatCommandHandler` for the CLI, `PartialMemberUtilities.IsGeneratedCode` on the compiler's answer for the analyzers.
- The text "the file could not be read": `ConfigurationFileProblem.CreateUnreadable`, for both kinds of file.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 19 files changed, 544 insertions(+), 186 deletions(-), of which 16 insertions are the spec author's `src/Reihitsu.Cli/README.MD`. New types: `GeneratedFileUtilities`, `EditorConfigLookup`, `FileSettingsLookup`, `FileSettings`, `ConfigurationFileProblem`.

## Deleted special cases
_N/A._

## Tests run
All with `scripts/test.sh --configuration Debug`:

- `--project cli` (whole project): 869 passed, 1 skipped, 0 failed. After the formatting run, `--filter "FullyQualifiedName~Generated|FullyQualifiedName~EditorConfig|FullyQualifiedName~FormatCommandHandler|FullyQualifiedName~PipelineTrace|FullyQualifiedName~DefaultSourceFormatter"`: 430 passed.
- `--project formatter --filter "FullyQualifiedName~ReihitsuFormatterEntryPointTests|FullyQualifiedName~ReihitsuFormatterHelpersTests|FullyQualifiedName~GeneratedMarker|FullyQualifiedName~ReihitsuFormatterMaximumLineLengthTests"`: 122 passed.
- `--project playground --filter "FullyQualifiedName~GeneratedInputTests|FullyQualifiedName~ComplexityJudgedCodeTests"`: 34 passed.
- `--project tooling --filter "FullyQualifiedName~TriviaFreeCommand"`: 79 passed.
- `--project analyzer --filter "FullyQualifiedName~RH2002|FullyQualifiedName~Partial"`: 706 passed.
- `--project architecture`: 368 passed, again after the formatting run.

Not run: an `.editorconfig` in the root directory of the file system, and Windows.

## Disputed tests or scope
No test is disputed. For the lead:

- **New public members.** `ReihitsuFormatter.FormatSyntaxTree` has the optional parameter `isNotGenerated` in front of `cancellationToken`, `ReihitsuFormatter.GetDocumentSkipReason` has an overload with it, and `GeneratedFileUtilities` is public in `Reihitsu.Core`.
- **No direct test of `FormatSyntaxTree` with `isNotGenerated: true`.** `06` left it out because the signature did not exist; it does now. The CLI tests cover it end to end.
- **The trace checks the configuration files before it skips a generated name.** On `main`, `scripts/trace.sh Model.g.cs` below a faulty `reihitsu.json` reported the skip and exit code 0; now it reports the problem and exit code 2, as `reihitsu-format` does (CLI-027). No test covers this input.

## Architecture findings
_None._

## Follow-up candidates
_None._
