Role: test implementer
Commit: 9f26b6b
Verdict: tests written

Behavior change, so no reproduction. In the classes below, 132 test cases are red (CLI 114, Formatter 10, Playground 7, Tooling 1); all others are green. The architecture project is green (368 of 368), so CLI-028, CLI-029, and SHARED-GEN-001 to SHARED-GEN-003 now have covering tests. No intended fix or hoped-for verdict was in the prompt; `02-spec-author.md` and `03-skeptic.md` name places in the code, which no test uses.

## Tests

"Mixed" means that the rows whose output changes are red and the stable neighbours are green. Every red test fails on its assertion about the specified output.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CliGeneratedCodeSettingEndToEndTests.SettingDecidesBeforeNameAndHeader` (5 files, 8 settings each) | CLI-028, CLI-007, CLI-008, SHARED-GEN-003 | `SingleFileCheck` (new) | red |
| `…FileDeclaredNotGeneratedIsProcessedLikeAnyOther` (5 contents, by name, header, and both) | CLI-007, SHARED-GEN-003, FMT-PIPE-006 | `SingleFileCheck` | red |
| `…FileDeclaredGeneratedIsSkippedWhateverItHolds` | CLI-007, SHARED-GEN-003 | `SingleFileCheck` | red |
| `…WriteRunFormatsAMarkedFileDeclaredNotGenerated` (LF, CRLF, second run) | CLI-028, FMT-PIPE-006 | `SingleFileCheck` | red |
| `…WriteRunLeavesAnOrdinaryFileDeclaredGeneratedUnchanged`, `…DryRunShowsTheDiffOfAMarkedFileDeclaredNotGenerated`, `…EachFileOfARunIsDecidedByItsOwnSettings` | CLI-007, CLI-028 | `SingleFileCheck` | red |
| `CliEditorConfigLookupEndToEndTests.NearerFileBelowOneThatDeclaresFilesGenerated` (23 rows) | CLI-028 | `SingleFileCheck` | mixed |
| `…FileFurtherUpAppliesWithoutANearerFile` | CLI-028 | `SingleFileCheck` | red |
| `…ConfigurationThatDoesNotApplyLeavesTheFileNotGenerated`, `…FileNameInAnotherCasingIsAnotherFile` | CLI-028 | `SingleFileCheck` | green |
| `…SectionWithADirectoryMatchesBelowTheConfigurationFile`, `…SymbolicLinksAreNotResolved`, `…SectionHeaderWithInvalidBytesDoesNotMatchTheIntendedName` | CLI-028 | `SingleFileCheck` | mixed |
| `…SettingIsReadInEveryEncodingAlsoWithInvalidBytes` (8 encodings, with and without the setting) | CLI-028 | `SingleFileCheck` | red |
| `CliGeneratedNameAndMarkerEndToEndTests.NameDecidesWithoutMarkerAndSetting` (16 names) | CLI-007, SHARED-GEN-001 | `SingleFileCheck` | mixed |
| `…DirectoryNameDoesNotMarkAFileAsGenerated` | CLI-007, SHARED-GEN-001 | `SingleFileCheck` | green |
| `…FileWithAGeneratedNameIsSkippedWhateverItHolds` | CLI-007, CLI-008 | `SingleFileCheck` | red |
| `…HeaderDecidesWithoutNameAndSetting`, `…FileWhoseMarkerDoesNotCountIsProcessedLikeAnyOther` | CLI-007, SHARED-GEN-002 | `SingleFileCheck` | mixed |
| `FormatCommandHandlerGeneratedCodeTests.FileGeneratedBySettingOrNameIsNotRead` | CLI-007 | `RecordingFileSystem` | mixed |
| `…LargeRunOverFilesThatAreNotGeneratedAsks`, `…LargeRunOverGeneratedFilesDoesNotAsk` | CLI-018 | `RecordingFileSystem` | mixed |
| `…TheTwentySixthFileCountsByItsSetting` | CLI-018 | `RecordingFileSystem` | red |
| `FormatCommandHandlerEditorConfigCheckTests.UnreadableFileStopsEveryModeBeforeAnyFileIsRead` | CLI-029, CLI-017 | `RecordingFileSystem.FailReadsOf` | red |
| `…OtherReadFailureStopsTheRunWithItsMessage`, `…LinkToAMissingFileStopsTheRun` (a real link), `…UnreadableFileOfAFileTheRunWouldSkipStopsTheRun`, `…UnreadableFileFurtherUpThatAppliesStopsTheRun`, `…UnreadableFileThatAppliesToOneOfTheFilesStopsTheRun`, `…TwoUnreadableFilesAboveOneAnotherAreBothReported`, `…UnreadableFileOfSeveralFilesIsReportedOnce` | CLI-029 | `RecordingFileSystem` | red |
| `…UnreadableFileAboveARootDoesNotStopTheRun`, `…UnreadableFileOfNoSelectedFileDoesNotStopTheRun` | CLI-029 | `RecordingFileSystem` | green |
| `…ProblemsOfBothKindsAreWrittenInOrdinalPathOrder`, `…MaxLineLengthLeavesOnlyTheEditorConfigLine` | CLI-029, CLI-027 | `RecordingFileSystem` | red |
| `…LargeWriteRunBelowAnUnreadableFileAsksNothing` | CLI-029, CLI-018 | `RecordingFileSystem` | red |
| `PipelineTraceCommandGeneratedCodeTests` (3 tests) | none (tool; `scripts/README.md`, decision 4) | `PipelineTraceCommand.ExecuteAsync` | mixed |
| `ReihitsuFormatterGeneratedMarkerTests.HeaderWithTheMarkerLeavesTheFileUnchanged` (12 headers) | SHARED-GEN-002, FMT-PIPE-006 | `FormatterTestsBase`, both document entry points, LF and CRLF | green |
| `…FirstLineWhoseMarkerDoesNotCountIsKeptAndTheFileIsFormatted` (LF, CRLF, second pass) | SHARED-GEN-002, FMT-PIPE-006 | same | mixed |
| `…MarkerElsewhereDoesNotMarkTheFile` | SHARED-GEN-002 | `GetDocumentSkipReason` | green |
| `…HeaderWhoseMarkerDoesNotCountIsTreatedAsOneWithoutAMarker` (above a type, above usings; second pass) | FMT-PIPE-006 | `FormatterTestsBase` | red |
| `GeneratedInputTests.SpecExampleMarkerThatDoesNotCountIsFormattedWithoutMessage` | PLAY-015, SHARED-GEN-002 | `PlaygroundMarkup` | red |
| `GeneratedInputTests.InputWhoseMarkerDoesNotCountShowsTheMessageOfItsOwnReason` | PLAY-015 | `PlaygroundMarkup` | red |
| `ComplexityJudgedCodeTests.InputWhoseGeneratedMarkerDoesNotCountShowsItsNotes` | PLAY-021, PLAY-015 | `ComplexityPage` | red |
| `RH2002AsyncVoidShouldNotBeUsedAnalyzerTests.VerifyGeneratedNameOrMarkerOfTheImplementingPartMovesTheDiagnosticToTheDefiningPart`, `…VerifyNameOrMarkerThatDoesNotCountLeavesTheDiagnosticOnTheImplementingPart` | SHARED-DIAG-012, SHARED-GEN-001, SHARED-GEN-002; FC-015 | `Verify` | green; what the analyzers report stays |
| `TriviaFreeCommandMeasurementTests.ExecuteAsyncDoesNotReadTheGeneratedCodeSetting` | none (tool; `scripts/README.md`) | `RunAsync` | green |

Existing tests changed because an output changes:

| Test | Change | Expected now |
|---|---|---|
| `ReihitsuFormatterHelpersTests.IsAutoGeneratedSourceIsCaseInsensitive` | now `IsAutoGeneratedSourceReturnsFalseForMarkerInAnotherCasing`, asserts false, also tagged SHARED-GEN-002 | red |
| `ReihitsuFormatterEntryPointTests.FormatSyntaxTreeReturnsFileWithHeaderMarkerUnchanged` | rows `<AUTO-GENERATED />` and `<AutoGenerated>` written in lower case; the handovers did not name this test | green |
| `GeneratedInputTests.MarkerFormsInTheLeadingTriviaOfTheFirstTokenShowTheMessage` | rows "Other spelling and case" and "Upper case" replaced by "Other spelling" | green |
| `FormatCommandHandlerTests.ExecuteAsyncSkipsGeneratedFileNamesInOtherCasing`, `…ExecuteAsyncFormatsFileNamesThatOnlyResembleGeneratedNames` | two rows each for the new names; comment of the second | first red in the new rows, second green |
| `TriviaFreeCommandMeasurementTests.ExecuteAsyncLeavesOutGeneratedFileNamesInOtherCasing`, `…ExecuteAsyncMeasuresFileNamesThatOnlyResembleGeneratedNames` | two files each for the new names; comments | first red, second green |
| `SelfReferentialTrackerReferenceTests._generatedFileSuffixes` | comment only: it no longer says that the list matches the CLI's | green |

How the expected values were checked, without any changed production code:

- Every row of `NearerFileBelowOneThatDeclaresFilesGenerated`, the section headers, the encodings, `is_global`, and the values were compared with `AnalyzerConfigSet` of `Microsoft.CodeAnalysis` 5.13.0: no difference.
- The outputs for a marker that does not count were run with stand-ins that are no marker (`<Auto-Made/>`, `/// <auto-made/>`) in the same tests: all green. The outcomes of `SingleFileCheck` were run with the CLI on files headed `// <auto-made/>`.

## Scenarios (bug fix)

_N/A._ (behavior change)

## Not covered, and why

- **`FormatSyntaxTree` called directly with the statement that the tree is not generated (FMT-PIPE-006).** The statement has no signature yet, so a test that calls it does not compile. The CLI is its only caller that formats, and `FileDeclaredNotGeneratedIsProcessedLikeAnyOther` and `WriteRunFormatsAMarkedFileDeclaredNotGenerated` check through it that the tree is formatted, and that syntax errors, hidden code, and unsupported syntax still refuse it.
- **A file that is really without read permission.** The tests run as root here, so `RecordingFileSystem.FailReadsOf` stands in; the link to a missing file is real. `FailReadsOf` and the read lists cover only `ReadFileAsync` and `ReadSourceHeaderAsync`: a further reading member of `IFileSystem` has to record the path and throw for it in `RecordingFileSystem` too, or the CLI-029 tests cannot see the read.
- **The markers behind the first token and in a member, FMT-PIPE-006 for the node-level entry points** — pinned by `ReihitsuFormatterEntryPointTests` and `ReihitsuFormatterTests`. The generated header beside hidden code and unsupported syntax without a setting — pinned by `CliGeneratedSkipEndToEndTests`. The prompt's answers, `--check` and `--dry-run` without a prompt, and the threshold — pinned by `FormatCommandHandlerTests`.
- **`.globalconfig` for the analyzers, and SHARED-GEN-003 for the analyzers** — the compiler decides it; no code of the repository changes there.
- **`RepositoryRoot.IsGeneratedSourceFile` and the suffix list of `SelfReferentialTrackerReferenceTests`** — they choose files of this repository, none of which has a new name; the register entry `squad/deferred/repository-scan-build-output-checks-in-test-projects.md` holds that cleanup.
- **Failure classes.** Covered: FC-002, FC-003, FC-010, FC-015, FC-016, FC-017, FC-033 (the CLI and analyzer tests run without `scripts/apply-fix.sh`), and FC-035. FC-031 is for the implementer and the auditor. The others cannot reach the change: no token, gap, rewrite, code fix, phase, unsupported shape, or analyzer walk changes. No matrix of *Matrices for every change* applies, for the same reason.

## Commands

```shell
scripts/test.sh --project cli --filter "FullyQualifiedName~Generated|FullyQualifiedName~EditorConfig|FullyQualifiedName~FormatCommandHandlerTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterEntryPointTests|FullyQualifiedName~ReihitsuFormatterHelpersTests|FullyQualifiedName~GeneratedMarker"
scripts/test.sh --project playground --filter "FullyQualifiedName~GeneratedInputTests|FullyQualifiedName~ComplexityJudgedCodeTests"
scripts/test.sh --project tooling --filter "FullyQualifiedName~TriviaFreeCommandMeasurementTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2002"
scripts/test.sh --project architecture
```

Results in this order (red / green): 114 / 166, 10 / 74, 7 / 27, 1 / 27, 0 / 34, 0 / 368.

## Follow-up candidates

_None._
