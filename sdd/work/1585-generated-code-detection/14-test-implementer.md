Role: test implementer
Commit: 99fc7f4
Verdict: tests written

Repair round 2, both findings of `12-auditor.md` and decisions 11 to 13. No production code changed. The prompt carried no intended fix or hoped-for verdict; the suggested changes in `12-auditor.md` decided no expected value.

Of the 63 new test cases, 32 are red, 28 green, and 3 skipped on Linux.

**Finding 1 on Linux: no test can show it.** `PathComparison.Comparer` is fixed by the operating system and has no seam, so every test of the unchanged code is green on Linux, CI included. The first test below runs on every platform and is red on Windows only. The two marked "Windows only" are skipped elsewhere. After the fix, a green CI run therefore does not prove finding 1; see *Scenarios* for how to simulate it.

## Tests

`Check` is `FormatCommandHandlerEditorConfigCheckTests`, `Lookup` is `CliEditorConfigLookupEndToEndTests`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Lookup.SettingReachesFilesSelectedThroughAnySpellingOfTheirDirectory` (6 rows: every member of finding 1, the directory argument, `false` with generated names, and one spelling throughout) | CLI-028, CLI-007; FC-001, FC-003 | `SingleFileCheck.Run`; a symbolic link gives the other spelling where names are case-sensitive | green on Linux; on Windows 5 red, the row with one spelling green |
| `Lookup.OnWindowsTheSettingReachesFilesSelectedThroughBothCasingsOfTheDriveLetter` | CLI-028, CLI-007 | same | Windows only; red there by reading, never run |
| `Check.OnWindowsAFileReachedThroughTwoSpellingsIsReportedOnce` (refused read, section header) | CLI-029; FC-003 | `RecordingFileSystem` | Windows only; refused read green, header red (finding 2) |
| `Lookup.OnLinuxDirectoriesDifferingOnlyInCaseHaveTheirOwnSettings` | CLI-028; FC-003 | `SingleFileCheck.Run` | green, Linux only |
| `Check.OnLinuxUnreadableFilesOfDirectoriesDifferingOnlyInCaseAreBothReported` | CLI-029; FC-003 | `RecordingFileSystem` | green, Linux only |
| `Check.HeaderThatCannotBeEvaluatedStopsEveryModeBeforeAnyFileIsRead` (6 modes) | CLI-029, CLI-017 | `RecordingFileSystem` | red |
| `Check.HeaderThatCannotBeEvaluatedStopsTheRunWithTheFirstMessage` (12 texts: the 4 failing members of finding 2, decision 13, the setting before, behind, and absent) | CLI-029 | same | red |
| `Check.HeaderThatCannotBeEvaluatedInAGlobalFileDoesNotStopTheRun` (3 values, decision 12) | CLI-029, CLI-028 | same | green |
| `Check.HeaderThatCannotBeEvaluatedFurtherUpStopsTheRun` (3 nearer files) | CLI-029 | same | red |
| `Check.HeaderThatCannotBeEvaluatedAboveARootDoesNotStopTheRun` | CLI-029 | same | green |
| `Check.RootCountsInAFileWithAHeaderThatCannotBeEvaluated` (8 forms of `root`, decision 11) | CLI-029, CLI-028; FC-044 | same | red |
| `Check.EachFileWithAHeaderThatCannotBeEvaluatedIsReportedOnce` | CLI-029 | same | red |
| `Check.HeaderThatCannotBeEvaluatedIsReportedWithTheReihitsuProblems` (2 orders, each also with `--max-line-length`) | CLI-029, CLI-027 | same | red |
| `Lookup.OddSectionHeaderMatchesWhatItMatchesForTheCompiler` (13 headers: the holding members of finding 2) | CLI-028, CLI-029 | `SingleFileCheck` | green |
| `Lookup.SettingIsReadInUnusualText` (CRLF, CR, malformed diagnostic key) | CLI-028 | `SingleFileCheck` | green |

The red tests fail with the `RegexParseException` that leaves `FormatCommandHandler`, which is the defect of finding 2: the run ends without a line for the file. The expected results of the odd headers and the four messages were taken from `AnalyzerConfigSet` of the compiler library, called directly and not through the CLI. Existing tests are unchanged.

## Scenarios (bug fix)

Finding 1, simulated on Linux in a throwaway copy outside the repository, with `PathComparison.Comparer` set to `OrdinalIgnoreCase` and a symbolic link for the second spelling (not run on Windows):

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `src/a.cs`, `SRC/b.cs`; the reverse; another parent directory; a directory argument | – | CLI | reproduced | the second file is `Not formatted` instead of `Skipped (generated)` |
| generated names with `false` | – | CLI | reproduced | the second file does not take the setting |
| one spelling that is not the one on the disk | – | CLI | holds | – |
| one unreadable file through two spellings | – | CLI | holds | one line. With the directory cache alone made ordinal, two lines: the Windows-only test then fails, so a fix has to keep the file named once |

## Not covered, and why

- **Which spelling names an unreadable file that a Windows run reaches through two.** CLI-029 asks for one line with the full path and does not choose the spelling; the test accepts either.
- **A header that cannot be evaluated above a file the run would skip, and in a large write run.** The problems of `EditorConfigLookup.CheckAsync` reach the handler as one list through `FileSettingsLookup.CheckAsync`, whatever their cause; `UnreadableFileOfAFileTheRunWouldSkipStopsTheRun` and `LargeWriteRunBelowAnUnreadableFileAsksNothing` pin what follows. The trace uses the same lookup (`PipelineTraceCommandGeneratedCodeTests`).
- **An unreadable file above a root without such a header, and the forms of `root` and `is_global` there** — pinned by `UnreadableFileAboveARootDoesNotStopTheRun` and `NearerFileBelowOneThatDeclaresFilesGenerated`.
- **The other lookups the auditor names as holding by reading** (`ConfigurationFileLookup`, the dictionaries keyed by file) — the spelling test runs through them; they get no test of their own, because the change does not touch them.
- **Failure classes.** No token, gap, rewrite, code fix, or phase is reached; see `06`.

## Commands
```shell
scripts/test.sh --project cli --filter "FullyQualifiedName~EditorConfig"
scripts/test.sh --project architecture
```

Results on Linux (red / green / skipped): 32 / 107 / 3, 0 / 368 / 0.

## Follow-up candidates
_None._
