Role: test implementer
Commit: c2786a5b
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This pass writes the tests 04 held back (*Pending* in `04-test-implementer.md`) against the specs as 05 left them: CLI-027 (stop the run), CLI-026 (unchanged parts), CLI-017, and SHARED-FIX-014 (code fixes pass 2147483647). The inputs were `00-lead.md` (batches 2–4, decision rows 12–14) and the spec diff against `origin/main`.

## Members the implementer must add (complete list, 04's and this pass's)

The test projects Cli.Test, Formatter.Test, and Analyzer.Test do not compile until these exist. ArchitectureTests references all three, so it does not build either. The only build errors left are CS0117, CS1061, CS1501, and CS1739 on these members.

Formatter (`Reihitsu.Formatter`):
- `FormattingContext`: an optional constructor parameter `maximumLineLength` (default 150) and a property `int MaximumLineLength`. `WithKeptParts` keeps the value.
- `FormattingPipeline.ObserveContexts(Action<FormattingContext>)` returns an `IDisposable`. While its scope is open, every context a phase receives goes to the observer. The scope must be async-flow scoped (`AsyncLocal`), because test methods run in parallel. It must also reach a code fix that the Roslyn code-fix verifier runs from inside the scope (`RH3202…Tests.VerifyFixFormatsWithoutAMaximumLineLength…`, in Analyzer.Test, which sees Formatter internals).
- An optional `int` parameter named exactly `maximumLineLength` on these methods:
  - `ReihitsuFormatter.FormatDocumentAsync`, `FormatSyntaxTree`, and `FormatNode`;
  - both public `FormatNodeInDocumentAsync` overloads, and `FormatNodeInDocumentWithContextAsync`;
  - **new in this pass:** the internal `FormatNodeInDocumentAsync(document, targetNode, parts, keepsLinesAboveParts, keepsLineBreaksInParts, cancellationToken)`.
  
  Tests pass `keepsLinesAboveParts`, `keepsLineBreaksInParts`, `cancellationToken`, and `maximumLineLength` by name, so the parameter can go anywhere. The architecture test finds the argument by the parameter name `maximumLineLength`.

CLI (`Reihitsu.Cli`):
- `ParseResult.MaxLineLength` is an `int?`, and `null` when the option is absent.
- `ISourceFormatter.FormatSyntaxTree(SyntaxTree syntaxTree, int? maximumLineLength, CancellationToken cancellationToken)`. `null` means "passes none".
- **New in this pass:** the CLI reads each configuration file through `IFileSystem.ReadFileAsync` of `FormatCommandDependencies.FileSystem`. The tests record reads there, and they inject a read failure there (`UnauthorizedAccessException`, `IOException`). `<message>` in `the file could not be read (<message>).` is the thrown exception's `Message`. For undecodable bytes, it is the `DecoderFallbackException.Message` of the strict decoding that `DefaultFileSystem.ReadFileAsync` already performs.
- **New in this pass:** in a run that stops, no C# file goes through `ReadFileAsync` or `ReadSourceHeaderAsync`, no file is written through `WriteAllTextAsync`, `ISourceFormatter.FormatSyntaxTree` is not called, `IConsoleInput.ReadLine` is not called, and nothing goes to `IConsoleOutput.WriteLine`. The error lines go through `WriteErrorLine`, one call per line.

Code fixes (`Reihitsu.Analyzer.CodeFixes`):
- **New in this pass:** every call of `ReihitsuFormatter.FormatNode`, `FormatNodeInDocumentAsync` (all overloads, the internal one included), and `FormatNodeInDocumentWithContextAsync` passes the constant 2147483647 to `maximumLineLength`. `int.MaxValue`, the digits, or a `const` all pass; a non-constant value does not. There are 16 call sites today. None of these methods may be referenced as a method group. `BlankLineCodeFixUtilities.FormatNodeInDocumentAsync`, a code-fix method with the same name, is not checked; the `ReihitsuFormatter` call inside it is.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CliConfigurationCheckEndToEndTests.ConfigurationFileWithAProblemStopsTheCheckRun` (17 rows: every CLI-027 table row with a problem, a whitespace-only file, an RH0001-009-ignored `0` behind a repeated section, a `design` value, a `naming` setting, an unknown section) | CLI-027, CLI-017 | `Program.Main` | does not compile (project); on the current code it would run and exit 0/1 |
| `CliConfigurationCheckEndToEndTests.MaxLineLengthLetsTheCheckRunGoOnBelowAConfigurationFileWithAProblem` (same 17 rows) | CLI-027, CLI-025 | `Program.Main` | does not compile; the option is unknown on the current code |
| `CliConfigurationCheckEndToEndTests.AbsentOrValidConfigurationFileLetsTheCheckRunGoOn` (absent, valid, valid with UTF-8 BOM) | CLI-027 | `Program.Main` | does not compile; passes on the current code |
| `CliConfigurationCheckEndToEndTests.ConfigurationFileWithBytesNotValidInItsEncodingStopsTheRun` (invalid UTF-8; unpaired surrogate after a UTF-16 LE BOM) | CLI-027, CLI-026 | `Program.Main` | does not compile |
| `CliConfigurationCheckEndToEndTests.ProblemsOfTwoConfigurationFilesAreWrittenInPathOrder` (CLI-027 example, `b` then `a`, write mode, files unchanged) | CLI-027 | `Program.Main` | does not compile |
| `FormatCommandHandlerConfigurationCheckTests.ConfigurationFileWithAProblemStopsEveryModeBeforeAnyFileIsRead` (write, `--check`, `--dry-run`, `--force`) | CLI-027, CLI-017 | `RecordingFileSystem`, `CapturedConsoleOutput`, `ISourceFormatter` substitute | does not compile |
| `….ConfigurationFileOfAFileTheRunWouldSkipStopsTheRun` (`A.g.cs`, header-generated, syntax error, not decodable, CLI-021 hidden code) | CLI-027 | same | does not compile |
| `….UnreadableConfigurationFileStopsTheRun` (`UnauthorizedAccessException`, `IOException` injected) | CLI-027 | same | does not compile |
| `….LargeWriteRunBelowAConfigurationFileWithAProblemAsksNothing` (26 files; interactive and not) | CLI-027, CLI-018 | same + `IConsoleInput` substitute | does not compile |
| `….ConfigurationFileOfSeveralFilesIsReportedOnce` (three files, one file with `0, 120`: two lines, in position order) | CLI-027 | same | does not compile |
| `….ProblemsOfSeveralConfigurationFilesAreWrittenInOrdinalPathOrder` (`b a`, `a B`; parallelism 1 and 4) | CLI-027 | same | does not compile |
| `….MaxLineLengthReadsNoConfigurationFile` (file with a problem; read that would fail) | CLI-027, CLI-025 | same | does not compile |
| `….ConfigurationFileFurtherUpThanTheNearestOneIsNotChecked` (invalid file further up, `{ }` nearest: runs with no length, further-up file not read) | CLI-026, CLI-027 | same | does not compile |
| `….ConfigurationFileOfNoSelectedFileIsNotChecked` (`bin`, `obj`, a given `.txt`) | CLI-027 | same | does not compile |
| `ReihitsuFormatterMaximumLineLengthTests.LayoutOnlyModeThatKeepsLinesPassesTheCallersMaximumLineLength` (40, int.MaxValue; internal overload) | FMT-PIPE-040 | `ObserveContexts` | does not compile |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixFormatsWithoutAMaximumLineLengthWhateverTheConfigurationFileHolds` (`reihitsu.json` with 120, none, with `0`; SHARED-FIX-014 example) | SHARED-FIX-014 | `Verify` with additional file, `ObserveContexts` | does not compile (`ObserveContexts`, `MaximumLineLength`) |
| `CodeFixMaximumLineLengthTests.EveryCodeFixCallOfANodeLevelEntryPointPassesTheLargestMaximumLineLength` | SHARED-FIX-014 | Roslyn semantic scan of `src/Reihitsu.Analyzer.CodeFixes` against the host assemblies | project does not build; on the current source the scan finds 16 calls and 16 violations |
| `CodeFixMaximumLineLengthTests.CheckerReportsACallThatDoesNotPassTheLargestLength` (9 rows: none, 150, `int.MaxValue - 1`, a variable, each overload, a method group) | — (checks the checker, FC-003) | fixture compilation | project does not build |
| `CodeFixMaximumLineLengthTests.CheckerAcceptsACallThatPassesTheLargestLength` (10 rows: `int.MaxValue`, digits, `const`, each overload; `nameof`, a same-named method of another type, and `FormatDocumentAsync` count as 0 calls) | — (checks the checker, FC-003) | fixture compilation | project does not build |
| Helper `tests/Reihitsu.Cli.Test/Helpers/RecordingFileSystem.cs` | — | — | — |

Existing tests changed or removed: none. 05 calls four groups of tests obsolete: B2 warning tests, tests that expect a length from a file with a problem, `Warning:` ordering tests, and code-fix reader tests. 04 had written none of them, because it held those areas. I searched the test projects for `Warning:`, `SHARED-LIMIT-001`, `SHARED-FIX-014`, `CLI-027`, `"naming": 1`, and `maximumLineLength": 0`. The `SHARED-LIMIT-001` tags are on the RH2008, RH2009, and RH2111 `design` rows, which 05 says stand. `EachFileTakesTheLengthOfItsOwnNearestConfigurationFile` and the end-to-end `CheckBelowValidConfigurationFiles…` already use the valid `/work/tools` file of the new CLI-026 example. They now also guard the side of CLI-027 where nothing stops: each asserts exit code 0 or 1 and an empty standard error.

How I checked failures:
- The projects cannot run until the members above exist. The four builds (`cli`, `formatter`, `analyzer`, `architecture`) fail only with CS0117, CS1061, CS1501, and CS1739 on those members. No style or analyzer errors remain in the new files: I fixed two MSTEST0068 errors and one RH7103 error.
- I ran the architecture checker in a throwaway project against the current code-fix source and the built assemblies. The compilation has 0 errors. It finds the 16 calls, each reported as not passing the length, so the test fails for the right reason today.
- In the same run, the fixture rows behaved as intended:
  - a `FormatNode(node)` call without the length: 1 violation;
  - the internal overload, called by position: 1 violation;
  - a method group assigned to `Delegate`: 1 violation;
  - `nameof`, the same-named fixture method, and `FormatDocumentAsync`: 0 calls, 0 violations.
  
  The accepting rows that pass `maximumLineLength` need the parameter before they compile.

## Not covered, and why

- **No read permission on a real file.** The sandbox runs as root, so `chmod 000` does not stop a read. I cover the row by injecting `UnauthorizedAccessException` at `IFileSystem.ReadFileAsync`, the read path CLI-026 prescribes (CLI-009).
- **A run with no selected file**, or a missing path. CLI-027 checks the nearest configuration files of the selected files, so with none selected there is nothing to check. CLI-005 and CLI-006 pin what those runs output.
- **`FormatDocumentationElementInDocumentAsync` and `OrganizeUsingDirectivesInDocumentAsync`.** Code fixes call both, but SHARED-FIX-014 names only the three node-level entry points. The checker's accepting row pins that `FormatDocumentAsync` is not checked. See *Follow-up candidates*.
- **A CRLF variant of the SHARED-FIX-014 example.** The value passed does not depend on the line ending, and the existing RH3202 tests pin the fix's CRLF output.
- **Fix All with the limit.** The RH3202 class derives from `BatchCodeFixTestsBase`, and `Verify` there also runs Fix All, so every context it records is checked too.
- **One code fix per call site at runtime.** The call sites reach the formatter through different code. So the static scan covers every site, and the runtime test covers the spec example. The formatter tests check that each entry point forwards the value: 04's five entry points, and the internal overload from this pass.
- **Failure classes:**
  - FC-003 is applied on both sides of each condition:
    - no file or a valid file / a file with a problem;
    - without the option / with `--max-line-length`;
    - the nearest file / a file further up;
    - a selected file / one under `bin` or `obj`, or not a `.cs` file;
    - a problem RH0001 reports / one RH0001-009 ignores;
    - ordinal path order / selection order / case-insensitive order (`a` with `B`);
    - for the checker, an accepted call / a reported one.
  - FC-033: real file-system reads, a BOM, UTF-16, undecodable bytes in both encodings, and injected read failures.
  - FC-015 (one owner of RH0001's texts): the CLI tests assert RH0001's literal descriptions, which 04's RH0001 tests pin on the analyzer side.
  - FC-004, FC-005, FC-019 to FC-027, FC-029, and FC-036 cannot be reached: no token, trivia, or node is rewritten.
  - FC-007 to FC-009, FC-018, FC-030, and FC-043: no fix's output changes (FMT-PIPE-040). The only change for code fixes is the value they pass.
  - FC-038 to FC-042: no shape is declared unsupported.
  - FC-044 and FC-045: no guard models a computed result.
  - FC-046: no node walk is added to shipped code. The checker's walk is test code, and its own tests check it on both sides.
- *Matrices for every change*: none applies. No token is removed, no gap or node type is handled, and nothing picks an element by its position.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/max-line-length/timing.log scripts/test.sh --project cli --filter "FullyQualifiedName~CliConfigurationCheckEndToEndTests|FullyQualifiedName~FormatCommandHandlerConfigurationCheckTests|FullyQualifiedName~CliMaxLineLengthEndToEndTests|FullyQualifiedName~FormatCommandHandlerMaximumLineLengthTests|FullyQualifiedName~DefaultSourceFormatterTests|FullyQualifiedName~ProgramTests|FullyQualifiedName~FormatCommandHandlerTests|FullyQualifiedName~FormatCommandHandlerAliasTests|FullyQualifiedName~FormatCommandHandlerParallelTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/max-line-length/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterMaximumLineLengthTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/max-line-length/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH0001ConfigurationFileMustBeValidAnalyzerTests|FullyQualifiedName~RH2008MethodsShouldNotExceedTheLineLimitAnalyzerTests|FullyQualifiedName~RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzerTests|FullyQualifiedName~RH2111TypesShouldNotExceedTheLineLimitAnalyzerTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/max-line-length/timing.log scripts/test.sh --project architecture
```

`EveryRequirementOfAnEnforcedSpecIsCovered` should now find CLI-027 and SHARED-FIX-014 tagged; 04 tagged SHARED-LIMIT-003. Once the members exist, the architecture run will show whether that holds.

## Follow-up candidates

- **Two formatting entry points outside SHARED-FIX-014.**
  - Code fixes reach `ReihitsuFormatter.OrganizeUsingDirectivesInDocumentAsync` (2 call sites) and `FormatDocumentationElementInDocumentAsync` (2 call sites).
  - The first builds a `FormattingContext` without a length, so it gets the default 150.
  - Today, the value changes no output (FMT-PIPE-040).
  - Once the formatter wraps long lines, a fix through either entry point would not be bound by "no new line breaks through a code fix", unless SHARED-FIX-014 names them too.
  - Caller: the shipped code fixes that order using directives or lay out documentation elements.
