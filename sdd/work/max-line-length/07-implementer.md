Role: implementer
Commit: 081b86e3
Verdict: test disputed

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: `00-lead.md` (answers of batches 1–4, decision rows 1–15), `04-test-implementer.md`, `06-test-implementer.md`, `05-spec-author.md`, the change doc, and the spec diff against `origin/main`.

Every handed-over test passes except four CLI tests. Their mocks read the cancellation token at the argument index the token had before the prescribed signature change (*Disputed tests or scope*).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Data/FormattingContext.cs` | `DefaultMaximumLineLength = 150` (the one default); constructor parameter `maximumLineLength` (optional, last); property `MaximumLineLength`; `WithKeptParts` copies it | FMT-PIPE-040, SHARED-LIMIT-003 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs`, `ReihitsuFormatter.SplitField.cs` | Optional `int maximumLineLength = FormattingContext.DefaultMaximumLineLength` after `cancellationToken` on `FormatDocumentAsync`, `FormatSyntaxTree`, `FormatNode`, both public `FormatNodeInDocumentAsync` overloads, the internal kept-lines overload, and `FormatNodeInDocumentWithContextAsync`; the value goes into every context they build, including the private `FormatContext` and `FormatSplitFieldInContext`; the crefs name the new signatures | FMT-PIPE-040 |
| `src/Reihitsu.Formatter/Pipeline/FormattingPipeline.cs`, new `FormattingContextObserverScope.cs` | `ObserveContexts(Action<FormattingContext>)`, an `AsyncLocal` observer invoked with the context before each phase runs; the scope restores the previous observer | FMT-PIPE-040 (test seam) |
| `src/Reihitsu.Analyzer/Data/ConfigurationManager.cs`, `Configuration.cs`, new `ConfigurationCategoryFormatting.cs` | Section `formatting` with `maximumLineLength`. The design, formatting, and naming sections now share one loop, `ParseSettingsSection` plus the `ParseSetting` dispatch: not-object check, repeated setting, and unknown setting are written once. `ParseLimit` takes the section name. `LoadConfiguration(SourceText)` is split out of `GetConfiguration`. `ConfigurationFileName` is internal | RH0001-004, -008, -009, -011 |
| `src/Reihitsu.Analyzer/Properties/AssemblyInfo.cs` | `InternalsVisibleTo("Reihitsu.Cli")` | decision row 1 |
| `src/Reihitsu.Cli/Reihitsu.Cli.csproj` | Project reference to `Reihitsu.Analyzer` | decision row 1 |
| `src/Reihitsu.Cli/ParseResult.cs`, `Program.cs` | `MaxLineLength` (`int?`); option `--max-line-length` parsed like `--max-parallelism` (shared `TryParseWholeNumber`, renamed from `TryParseMaxParallelism`); two usage lines; passed to the handler | CLI-001, CLI-002, CLI-025 |
| new `src/Reihitsu.Cli/ConfigurationFileLookup.cs` | Nearest exact-name `reihitsu.json` per selected file, searched lexically up to the root through `IFileSystem.FileExists`, with a per-directory cache. Each config file is read once through `IFileSystem.ReadFileAsync` and loaded by `ConfigurationManager.LoadConfiguration`. Error lines are ordered by ordinal full path, then by problem position (stable sort on span start). A read failure gives `the file could not be read (<message>).` | CLI-026, CLI-027 |
| `src/Reihitsu.Cli/FormatCommandHandler.cs` | Optional constructor parameter `maxLineLength`. `GetMaximumLineLengthsAsync` runs after file collection and before the confirmation: with the option, no config file is read; otherwise the lookup runs, and on problems it writes the `Error:` lines and returns exit code 2. The per-file length is passed to `ISourceFormatter.FormatSyntaxTree` | CLI-017, CLI-025, CLI-026, CLI-027 |
| `src/Reihitsu.Cli/Abstractions/ISourceFormatter.cs`, `DefaultSourceFormatter.cs` | `FormatSyntaxTree(SyntaxTree, int?, CancellationToken)`; `null` passes nothing (150) | CLI-026 |
| new `src/Reihitsu.Analyzer.CodeFixes/Core/CodeFixLineLength.cs` + 13 code-fix files | `CodeFixLineLength.NoLimit = int.MaxValue`, passed at all 16 call sites of the three node-level entry points | SHARED-FIX-014 |
| `sdd/specs/formatter/pipeline.md`, `shared/code-fixes.md`, `cli/reihitsu-format.md`, `sdd/specs/README.md` | Code owners and index rows gain `FormattingContextObserverScope`, `CodeFixLineLength`, `ConfigurationFileLookup` | step 5 |

`ConfigurationCategoryFormatting` is not named as an owner. Its siblings `ConfigurationCategoryDesign` and `ConfigurationCategoryNaming` are data holders that no spec names either.

## Policy owners
- Default 150: `rg -n "\b150\b" src --glob '*.cs'` finds `FormattingContext.DefaultMaximumLineLength` as the only value. The other hits are doc comments and the usage text, which CLI-025 prescribes verbatim.
- The `reihitsu.json` rules and texts: `rg -n 'reihitsu\.json"' src --glob '*.cs'` finds `ConfigurationManager.ConfigurationFileName`, which the CLI now reuses, and `LaneClassifier` (tooling, unrelated). The CLI holds no parser; it calls `ConfigurationManager.LoadConfiguration`.
- The code-fix "no limit" value: `rg -n "int\.MaxValue|2147483647" src/Reihitsu.Analyzer.CodeFixes` finds only `CodeFixLineLength.NoLimit`.
- Whole-number option parsing: `rg -n "NumberStyles.None" src` finds one owner, `Program.TryParseWholeNumber`, used by both options.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 31 files changed, 578 insertions(+), 174 deletions(-). This includes the spec author's `src/Reihitsu.Cli/README.MD` (+21).

New types: `FormattingContextObserverScope` (Formatter), `ConfigurationCategoryFormatting` (Analyzer), `ConfigurationFileLookup` (CLI), `CodeFixLineLength` (CodeFixes).

## Deleted special cases
_N/A._

## Tests run
All runs are in Debug, prefixed with `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=…/timing.log`.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterMaximumLineLengthTests"`: Passed 25, Failed 0.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.ReihitsuFormatter|FullyQualifiedName~Reihitsu.Formatter.Test.Unit.Pipeline"`: Passed 909, Failed 0.
- `scripts/test.sh --project analyzer --filter "…RH3202…|…RH0001…|…RH2008…|…RH2009…|…RH2111…|…RH4009|…RH8402"`: Passed 889, Failed 0.
- `scripts/test.sh --project analyzer --filter` over the fixes whose call sites changed (RH7101, RH3208, RH3004, RH5301, RH5419, RH5401, RH5206, RH5302, RH5111, RH5205): Passed 1577, Failed 0.
- `scripts/test.sh --project cli` (whole project): Passed 635, Failed 4, Skipped 1. The four are listed below.
- `scripts/test.sh --project architecture`: Passed 331, Failed 0. This includes `CodeFixMaximumLineLengthTests` and `SpecConsistencyTests`.
- `scripts/format.sh --force <changed .cs files>`: `Formatted 0 of 29 file(s).` The CLI built from this tree checked the repository's root `reihitsu.json` and found it valid.

## Disputed tests or scope
- **Four CLI tests read the cancellation token at the old argument index.** The prescribed signature (04/06) is `ISourceFormatter.FormatSyntaxTree(SyntaxTree, int?, CancellationToken)`, so the token is now argument 2. These `Returns` callbacks still call `callInfo.ArgAt<CancellationToken>(1)`, and argument 1 is now the `int?` length:
  - `tests/Reihitsu.Cli.Test/Unit/FormatCommandHandlerTests.cs:1347` (`ExecuteAsyncLargeRunConfirmedUsesContentReadAfterConfirmation`). The exception is caught as a per-file error, so the test sees exit code 2, not 0.
  - `tests/Reihitsu.Cli.Test/Unit/FormatCommandHandlerParallelTests.cs:224`, the shared formatter setup. It fails `WriteModeWritesEveryChangedFileAndKeepsSelectionOrder` ("C.cs must have been written while A.cs was still being formatted"), `CancellationSpecExampleNamesEveryFinishedFileInSelectionOrder`, and `CancellationNamesFinishedFilesInSelectionOrderWhenLaterFileFinishedFirst` (no `OperationCanceledException`).
  
  What they assert agrees with the spec. Only the mock's argument index is stale: when 06 changed the setups, it added `Arg.Any<int?>()` but did not move these `ArgAt` indices. I did not change them. The change is `ArgAt<CancellationToken>(2)`, or `callInfo.Arg<CancellationToken>()`, in both places.
- **Parameter position.** `maximumLineLength` comes after `cancellationToken` on every public entry point, as an optional parameter. About 400 existing test calls pass the token by position, and they must keep compiling. The convention of putting the token last is therefore broken for these entry points. The build reports no warning for it.
- **Test-project warnings left for the cleaner.** The changed signatures leave CS1574 cref warnings in the Formatter test project, in XML comments naming `FormatNodeInDocumentAsync(Document, SyntaxNode, CancellationToken)`. Examples are `EndOfFileWhitespaceTests.cs:175`, `NoElasticPhaseOutputTests.cs:73`, and `UnsupportedRegionInsideMemberTests.cs:745`. The Debug build has no `src/` warning.
- **Refactor beyond the new section.** Adding `formatting` pushed `ConfigurationManager` over the RH2111 limit (536 > 500 lines). The design, formatting, and naming loops are now one shared loop. Their texts, spans, and order are unchanged, and the RH0001 tests pass.

## Architecture findings
_None._

## Follow-up candidates
_None._ The candidates already in `00-lead.md` stand. One is `PipelineTraceCommand`, which still builds its context without a length and so traces with 150.
