Role: test implementer
Commit: d98962d5
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Mid-run, the coordinator held two areas back for the maintainer: the CLI on a `reihitsu.json` with any RH0001 problem (CLI-027), and the maximum line length code fixes pass (SHARED-FIX-014, and the code-fix reader of SHARED-LIMIT-001). Commit `0643186a` landed while I was working. It rewrites CLI-027 as "stop the run" and SHARED-FIX-014 as "pass the largest length". I followed the coordinator's hold and wrote no test for either; see *Pending*. Every test below uses only absent configuration files or files in which RH0001 reports no problem, so each one holds under both the old and the new CLI-027.

## API the tests compile against (the implementer provides it)

The Analyzer tests compile today. The Cli.Test and Formatter.Test projects do not compile until these members exist. Reihitsu.ArchitectureTests references both projects, so it cannot build until then either.
- `FormattingContext`: a constructor parameter `maximumLineLength` (optional, default 150) and a property `int MaximumLineLength`. `WithKeptParts` keeps it.
- `FormattingPipeline.ObserveContexts(Action<FormattingContext>)` returns an `IDisposable`. It is the test seam: every phase's received context goes to the observer while the scope is open. It must be async-flow scoped (`AsyncLocal`), because the test projects run in parallel at method level.
- `ReihitsuFormatter.FormatDocumentAsync`, `FormatSyntaxTree`, `FormatNode`, `FormatNodeInDocumentAsync` (both public overloads, including the one that takes `parts`), and `FormatNodeInDocumentWithContextAsync`: an optional parameter `maximumLineLength`. The tests pass it, and `cancellationToken`, by name only, so where it sits is free. They pass `int` values only.
- `ParseResult.MaxLineLength` is `int?`, and `null` when the option is absent.
- `ISourceFormatter.FormatSyntaxTree(SyntaxTree syntaxTree, int? maximumLineLength, CancellationToken cancellationToken)`, where `null` means "passes none" (decision 2). `DefaultSourceFormatter` hands the value to `ReihitsuFormatter.FormatSyntaxTree`. I changed the existing NSubstitute setups in `FormatCommandHandlerTests` (6), `FormatCommandHandlerAliasTests` (1), and `FormatCommandHandlerParallelTests` (1) to this signature, adding `Arg.Any<int?>()` and changing nothing else.
- The CLI lookup is tested through `Program.CreateHandler(Program.ParseArguments(args), paths, dependencies)` with `DefaultFileSystem`, so no constructor parameter name is prescribed.

CLI-026 says the CLI passes 150 when no file or no setting applies. At the `ISourceFormatter` seam the tests assert `null`. `DefaultSourceFormatterTests` closes the chain from `null` to 150 in every phase's context.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH0001…Tests.FormattingSectionWithValidMaximumLineLengthIsValid` (120, 1, 2147483647, `{ }`) | RH0001-004, RH0001-011 | `Verify` with additional file | fails: unknown section 'formatting' |
| `RH0001…Tests.FormattingSectionNextToOtherSectionsIsValid` | RH0001-004, RH0001-011 | same | fails: unknown section |
| `RH0001…Tests.InvalidMaximumLineLengthAndUnknownFormattingSettingAreReported` (spec example) | RH0001-002, RH0001-011 | same | fails |
| `RH0001…Tests.NonWholeNumberMaximumLineLengthIsReported` (13 rows: 0, -1, 2.5, 120.0, 150.0, 1e2, 1E2, 1.2e2, 2147483648, null, true, `[ 120 ]`, `{ }`) | RH0001-011, FC-003 | same | fails |
| `RH0001…Tests.StringMaximumLineLengthIsReported` ("120", "wide") | RH0001-011 | same | fails |
| `RH0001…Tests.UnknownFormattingSettingIsReported` (maximumLineWidth, MaximumLineLength, maximumMethodLines) | RH0001-011 | same | fails |
| `RH0001…Tests.FormattingSectionMustBeObject` (150, 1, `[ ]`, null) | RH0001-004 | same | fails |
| `RH0001…Tests.FormattingSectionThatIsNumberIsReportedAsNotObjectWhenOnlyWhiteSpaceFollowsRootObject` | RH0001-004 | same | fails |
| `RH0001…Tests.FormattingSectionNameDifferingInCaseIsUnknownSection` | RH0001-004 | same | passes (pins `Formatting` staying unknown) |
| `RH0001…Tests.MaximumLineLengthWrittenTwiceIsReportedOnSecondName` (100, 0) | RH0001-008, RH0001-009 | same | fails |
| `RH0001…Tests.InvalidFirstMaximumLineLengthIsValidatedNextToLaterValidValue` | RH0001-008, RH0001-009 | same | fails |
| `RH0001…Tests.MaximumLineLengthWrittenWithJsonEscapeIsRepeatedSetting` | RH0001-008 | same | fails |
| `RH0001…Tests.FormattingSectionNameWrittenWithJsonEscapeIsFormattingSection` | RH0001-011 | same | fails |
| `RH0001…Tests.FormattingSectionWrittenTwiceIsReportedOnSecondName` | RH0001-008 | same | fails |
| `RH0001…Tests.ProblemsInLaterFormattingSectionAreNotReported` | RH0001-009 | same | fails |
| `RH0001…Tests.UnpairedSurrogateEscapeInMaximumLineLengthIsInvalidJson` | RH0001-010 | same | passes (must stay invalid JSON) |
| `RH0001…Tests` changed: `ContentAfterRootObjectReportsOnlyInvalidJson` (`layout`, column 17), `UnknownSectionIsReportedWhenOnlyWhiteSpaceFollowsRootObject` (`layout`), `UnpairedSurrogateEscapeInsideUnknownSectionIsInvalidJson` (column 32), `SyntaxErrorBeforeUnpairedSurrogateEscapeIsReportedAtSyntaxError` (column 15) | RH0001-003, RH0001-004, RH0001-010 (tags unchanged) | same | pass |
| `RH2008…`, `RH2009…`, `RH2111…AnalyzerTests` data rows `"formatting": 1` → `"layout": 1` | tags unchanged | same | pass |
| `CliMaxLineLengthEndToEndTests.HelpListsMaxLineLengthAfterMaxParallelism` | CLI-025 | `Program.Main` | fails: lines absent |
| `CliMaxLineLengthEndToEndTests.InvalidLengthFailsBeforeAnyFileIsRead` (0, -1, +120, ` 120`, wide, 120.5, 2147483648) | CLI-002, CLI-025 | `Program.Main` | fails: `Unknown option` |
| `CliMaxLineLengthEndToEndTests.MissingLengthFailsWithMissingValueError` | CLI-002 | `Program.Main` | fails |
| `CliMaxLineLengthEndToEndTests.InvalidLengthTakesPrecedenceOverHelpAndVersion` | CLI-002 | `Program.Main` | fails |
| `CliMaxLineLengthEndToEndTests.CheckWithLengthWritesWhatCheckWithoutLengthWrites` (120, 1, 0120, 2147483647) | CLI-025, FMT-PIPE-040 | `Program.Main` | fails: exit 2 |
| `CliMaxLineLengthEndToEndTests.WriteModeFormatsLongLineExampleToTheSameOutputForEveryLength` (40, 150, none) | CLI-025, FMT-PIPE-040 | `Program.Main` | the 40 and 150 rows fail; the no-option row passes |
| `CliMaxLineLengthEndToEndTests.CheckBelowValidConfigurationFilesWritesWhatCheckWithoutThemWrites` | CLI-026, FMT-PIPE-040 | `Program.Main` | passes (output must stay as without the files) |
| `ProgramTests.ParseArgumentsWithoutMaxLineLengthSelectsNoLength`, `…MaxLineLengthMixesWithPathsAndOptions`, `…AcceptsDecimalLength` (1, 120, 2147483647, 0120), `…InvalidValueReturnsArgumentError` (15 rows), `…WithoutValueReturnsArgumentError`, `…ConsumesFollowingOptionAsValue`, `RepeatedMaxLineLengthUsesLastValue`, `InvalidMaxLineLengthFollowedByValidLengthReturnsArgumentError`, `…AfterSeparatorIsPath`, `…AndMaxParallelismAreIndependent` | CLI-001, CLI-002, CLI-025 (per test, as tagged) | `Program.ParseArguments` | does not compile (`ParseResult.MaxLineLength`) |
| `FormatCommandHandlerMaximumLineLengthTests.FileBelowNoConfigurationFileIsPassedNoLength` | CLI-026, SHARED-LIMIT-003 | real FS + `ISourceFormatter` substitute | does not compile |
| `….FileTakesTheLengthOfTheNearestConfigurationFile` (own directory, parent, grandparent) | CLI-026, SHARED-LIMIT-003 | same | does not compile |
| `….ConfigurationFileWithoutTheSettingGivesNoLength` (`{ }`, `{ "formatting": { } }`, design only) | CLI-026, SHARED-LIMIT-003 | same | does not compile |
| `….EachFileTakesTheLengthOfItsOwnNearestConfigurationFile` (CLI-026 example; no fall-through) | CLI-026 | same | does not compile |
| `….MaxLineLengthOverridesEveryConfigurationFile` | CLI-025 | same | does not compile |
| `….LastMaxLineLengthIsPassed` | CLI-025 | same | does not compile |
| `….DirectoryNamedLikeTheConfigurationFileIsPassedOver` | CLI-026 | same | does not compile |
| `….FileNameDifferingInCaseIsNotTheConfigurationFile` (Linux only, `OSCondition`) | CLI-026 | same | does not compile |
| `….ConfigurationFileWithByteOrderMarkGivesItsLength` (UTF-8, UTF-16 LE/BE with BOM) | CLI-026 | same | does not compile |
| `….FileGivenExplicitlyOrByRelativePathTakesTheLengthOfItsNearestConfigurationFile` | CLI-026 | same | does not compile |
| `….EveryDegreeOfParallelismPassesTheSameLengths` (1, 4) | CLI-026 | same | does not compile |
| `DefaultSourceFormatterTests.FormatSyntaxTreePassesTheLengthToEveryPhase` | CLI-025 | `ObserveContexts` | does not compile |
| `DefaultSourceFormatterTests.FormatSyntaxTreeWithoutLengthPassesTheDefaultToEveryPhase` | CLI-026 | `ObserveContexts` | does not compile |
| `ReihitsuFormatterMaximumLineLengthTests.ContextWithoutMaximumLineLengthCarriesTheDefault` | FMT-PIPE-040, SHARED-LIMIT-003 | direct | does not compile |
| `….ContextCarriesTheMaximumLineLengthItIsBuiltWith` (1, 40, int.MaxValue) | FMT-PIPE-040 | direct | does not compile |
| `….CopyForKeptPartsKeepsTheMaximumLineLength` | FMT-PIPE-040 | direct | does not compile |
| `….EntryPointPassesTheCallersMaximumLineLengthToEveryPhase` (5 entry points) | FMT-PIPE-040 | `ObserveContexts` | does not compile |
| `….EntryPointWithoutMaximumLineLengthPassesTheDefaultToEveryPhase` (5 entry points) | FMT-PIPE-040, SHARED-LIMIT-003 | `ObserveContexts` | does not compile |
| `….LayoutOnlyModePassesTheCallersMaximumLineLengthWithTheParts` | FMT-PIPE-040 | `ObserveContexts` | does not compile |
| `….WholeDocumentOutputIsTheSameForEveryMaximumLineLength` (40, 150, 1, none; LF and CRLF; second pass) | FMT-PIPE-040, FC-010, FC-017 | `FormatSyntaxTree`, `FormatDocumentAsync` | does not compile |
| `….NodeLevelOutputIsTheSameForEveryMaximumLineLength` (3 node-level entry points; LF and CRLF) | FMT-PIPE-040, FC-028 | node-level entry points | does not compile |

I watched the failures:
- The RH0001 tests that fail do so on `Unknown configuration section 'formatting'.` (36 failed, 566 passed in the four RH0001/RH2008/RH2009/RH2111 classes).
- The CLI end-to-end tests fail on `Unknown option: --max-line-length` and exit code 2 instead of 1 (17 failed, 2 passed).
- Cli.Test and Formatter.Test fail to build only on the missing members listed above: CS1061, CS1739, CS0117, CS1501. No analyzer or style errors remain in the new files.
- I ran `scripts/test.sh --project architecture` on a worktree at `15060801` (the commit before the API-dependent tests). It had 1 failure: `EveryRequirementOfAnEnforcedSpecIsCovered`, listing CLI-027, SHARED-FIX-014, and SHARED-LIMIT-003. SHARED-LIMIT-003 is tagged now. CLI-027 and SHARED-FIX-014 stay uncovered until the pending tests are written. Everything else passed, `ResourceTextLiteralTests` included.

## Pending (held back for the maintainer)

- **CLI on a nearest `reihitsu.json` with any RH0001 problem, or unreadable (CLI-027, and the CLI-026 rows for such files).**
  - Not written: every CLI-027 table row; the `0, 120` and surrogate rows of CLI-026; the `120, naming: 1` row; empty, `{ } junk`, `[ ]`, no read permission, and non-UTF-8 bytes; skipped-only use; confirmation ordering; parallel ordering; and the case of a file the formatter refuses as unsupported.
  - Changed from the spec example: in `EachFileTakesTheLengthOfItsOwnNearestConfigurationFile` and the end-to-end `CheckBelowValidConfigurationFiles…`, I wrote `/work/tools/reihitsu.json` as `{ "formatting": { "maximumLineLength": 100 } }` without the example's `"naming": 1`, so no test depends on the held case. Commit `0643186a` has since made the spec example the same.
  - Spec state: commit `0643186a` now specifies "stop the run with `Error:` lines, exit 2". Once the lead confirms the hold is lifted, these tests can be written against it.
  - Also unasserted: "with `--max-line-length`, the file is not read". The only observable proof uses an invalid or unreadable file.
- **Code fixes (SHARED-FIX-014, and the code-fix reader of SHARED-LIMIT-001).**
  - Not written: the call-site architecture test (decision 3) and the code-fix reader unit tests.
  - Removed: none. I had drafted the architecture test but never wrote it to disk.
  - Spec state: commit `0643186a` now says code fixes pass the largest length and read no file. `ContextCarriesTheMaximumLineLengthItIsBuiltWith` already pins that `int.MaxValue` is carried.
- The SHARED-LIMIT-001 maximum-line-length example. The CLI half for valid and absent files is covered under CLI-026 and SHARED-LIMIT-003. The rest of it is the held cases.

## Not covered, and why

- `--max-line-length` in a large write run with confirmation: the option changes nothing there. The confirmation tests of CLI-018 pin it.
- `PipelineTraceCommand` and the Playground: no requirement makes them pass a value (Playground passes none). `EntryPointWithoutMaximumLineLengthPassesTheDefaultToEveryPhase` covers the default path.
- The internal `FormatNodeInDocumentAsync` overload with `keepsLinesAboveParts`/`keepsLineBreaksInParts`: only the code fixes call it, and those are held. The public `parts` overload covers the kept-parts copy (`WithKeptParts`).
- Failure classes:
  - FC-004, FC-005, FC-019 to FC-027, FC-029, and FC-036 cannot be reached: no token, trivia, or node is rewritten, and output must not change.
  - FC-007 to FC-009, FC-018, FC-030, and FC-043 concern code fixes, which are held or not changed.
  - FC-038 to FC-042: no shape is declared unsupported.
  - FC-044 and FC-045: no guard models a computed result.
  - FC-046: no node walk is added.
  - FC-015 (one owner of the file's value) has no output seam now that the code fixes read no file. The CLI tests pin the CLI's values against the spec.
  - FC-033: the lookup is run on the real file system, with BOM/UTF-16, a directory named `reihitsu.json`, and case.
- *Matrices for every change*: none applies (no token removed, no gap, no node type, no positional pick). This agrees with handover 02.
- Stale tests: I searched the test projects for `"formatting"`, `--max-line-length`, the usage lines, and `FormatSyntaxTree(` mocks. The only outputs this change alters are the four RH0001 tests, the three RH2008/RH2009/RH2111 rows, and the mock signatures; all were changed. `HelpListsMaxParallelismWithItsDescription` stays valid with the two new lines after it.

## Commands

```shell
SQUAD_ROLE=… REIHITSU_TIMING_LOG=… scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH0001ConfigurationFileMustBeValidAnalyzerTests|FullyQualifiedName~RH2008MethodsShouldNotExceedTheLineLimitAnalyzerTests|FullyQualifiedName~RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests|FullyQualifiedName~RH2111TypesShouldNotExceedTheLineLimitAnalyzerTests"
scripts/test.sh --project cli --filter "FullyQualifiedName~CliMaxLineLengthEndToEndTests|FullyQualifiedName~FormatCommandHandlerMaximumLineLengthTests|FullyQualifiedName~DefaultSourceFormatterTests|FullyQualifiedName~ProgramTests|FullyQualifiedName~FormatCommandHandlerTests|FullyQualifiedName~FormatCommandHandlerAliasTests|FullyQualifiedName~FormatCommandHandlerParallelTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterMaximumLineLengthTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
