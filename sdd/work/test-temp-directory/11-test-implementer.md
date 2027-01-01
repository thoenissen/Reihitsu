Role: test implementer
Commit: 7fd6bae
Verdict: tests written

Repair round 1, both items of the worklist in `00-lead.md`. Tests only; no production code, no spec, no suppression.

## Tests

`RecordingFileSystem.HideConfigurationFilesAbove(directory)` is new: for the run, no `reihitsu.json` exists in any directory above the given one, up to the root. Hiding the fixture's own file alone would not do, because the search then finds the one of this repository. The tests that use it also assert which configuration files were read, so a later change of the fixture cannot take the case away unnoticed.

Every test and row that handover 10 lists:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FormatCommandHandlerMaximumLineLengthTests.FileBelowNoConfigurationFileIsPassedNoLength` | CLI-026, SHARED-LIMIT-003 | `RecordingFileSystem` | green; pinned again |
| same class, `EachFileTakesTheLengthOfItsOwnNearestConfigurationFile` (`D.cs`) | CLI-026 | same | green; pinned again |
| same class, `EveryDegreeOfParallelismPassesTheSameLengths` (2 rows) | CLI-026 | same | green; pinned again |
| `FormatCommandHandlerConfigurationCheckTests.ConfigurationFileOfNoSelectedFileIsNotChecked` (3 rows) | CLI-027 | same | green; pinned again |
| same class, `AbsentConfigurationFileLetsTheCheckRunGoOn` (new) | CLI-027 | same | green; takes over the row `absent` of the next test |
| `CliConfigurationCheckEndToEndTests.ValidConfigurationFileLetsTheCheckRunGoOn` (2 rows), before `AbsentOrValid...` | CLI-027 | `Program.Main` | green; row `absent` removed |
| `CliMaxLineLengthEndToEndTests.EachFileIsWrappedAtTheLengthOfItsNearestConfigurationFile` | CLI-026, FMT-PIPE-040 | `Program.Main` | green; only the summary changed, it no longer claims "below none" |
| `PipelineTraceCommandMaximumLineLengthTests`, class, `ExecuteAsyncWrapsAtTheLengthReihitsuFormatTakes`, `ExecuteAsyncRejectsALengthReihitsuFormatRejects` | – | – | green; only the summaries changed |
| `CliMaxLineLengthEndToEndTests.CheckReportsAFileWithALineOverTheLength`, `WriteModeWrapsTheLongLineExampleOverTheLength` | CLI-025, FMT-PIPE-040 | `Program.Main` | green; unchanged, they say "without the option", which is true |

Trace tests: `Reihitsu.Tooling.Test/Helpers/TemporaryDirectoryFixture` now ends the search as the CLI fixture does, with an `.editorconfig` (`root = true`) and a `reihitsu.json` (`{}`) in the directory above. It applies to every test of the project that uses the fixture.

## Evidence

- Mutation of handover 10 (`configurationPath == null ? 77`), in a separate worktree that is removed again: the CLI project has 7 failing cases, exactly the 7 rows marked "pinned again" above. Before this repair it had none.
- Trace tests, with a `reihitsu.json` that holds `{ "formatting": 0 }` put into `tests/Reihitsu.Tooling.Test/bin` for the run: 4 of the 5 `TraceScript` cases fail with the old fixture, 5 of 5 pass with the new one. The file is removed.
- Unmutated: cli 934 passed, 4 skipped; tooling 653 passed; architecture 375 passed; self-hosting, the cases that match the filter below, 19 passed.

## Not covered, and why

- **No configuration file, through `Program.Main` and through the trace command.** Both create `DefaultFileSystem` themselves, so no double can be passed, and every directory below the test directory has a `reihitsu.json` of this repository above it. A suppressed use of the temporary directory would reach the case, but it is not needed: both take the length from `FileSettingsLookup.CheckAsync`, the one caller of `ConfigurationFileLookup.CheckAsync` (`rg "ConfigurationFileLookup.CheckAsync|FileSettingsLookup.CheckAsync|new DefaultFileSystem" src`), which gives `null` both for no file and for a file without the setting. Behind that method the two cases cannot differ, and the handler tests pin both in it. The 4 end-to-end and trace rows of handover 10 therefore stay green under the mutation.
- **`AbsentConfigurationFileLetsTheCheckRunGoOn` under the mutation**: green, because it checks the output and not the length.
- **Windows** — not run. The tooling fixture's paths are 6 characters longer than before.

## Commands

- `scripts/test.sh --project cli --filter "FullyQualifiedName~MaximumLineLengthTests|FullyQualifiedName~MaxLineLength|FullyQualifiedName~ConfigurationCheck"`
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~TraceScript"`
- `scripts/test.sh --project architecture`
- `scripts/test.sh --project selfhosting --filter "FullyQualifiedName~Cli.Test|FullyQualifiedName~Tooling.Test|Name~RH2011|Name~RH2008"`

## Follow-up candidates

_None._
