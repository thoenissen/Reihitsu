Role: test implementer
Commit: 83aa508
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The change preserves behavior (change doc: no visible output change, CLI-006 and CLI-007 unchanged), so every new test pins current behavior and passes on this head. They test only through `FormatCommandHandler.ExecuteAsync` and `TriviaFreeCommand.ExecuteAsync`. None names the owner type, so the implementer is free to choose its name and signature.

To show that the tests can fail, I mutated the production code in a throwaway worktree (`git worktree add --detach /tmp/ti-wt HEAD`, since removed). Nothing in the shared tree was touched.
- **Tooling mutation.** `SelectFiles` used the full path instead of the path relative to the root. The segment check used `Contains("bin"/"obj", OrdinalIgnoreCase)`. The suffixes lost their leading dot and were compared `Ordinal`. Result: all 8 new Tooling cases failed on the file count (`no C# file found`, or a wrong `files:`/`measured:` count), and the existing Tooling tests passed.
- **CLI mutation.** The same three mutations in `FormatCommandHandler.IsInBuildOutputDirectory` and `GeneratedFileUtilities.IsGeneratedFile`. Result: all 16 new CLI rows failed on `Received`/`DidNotReceive` of `ReadFileAsync`, or on the summary line, and the existing CLI tests passed. One more row (`file.gcs.cs`) did not fail under the mutation and resembled nothing relevant, so I removed it.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.Cli.Test.Unit.FormatCommandHandlerTests.ExecuteAsyncSelectsFilesOfDirectoryTargetBelowBuildOutputDirectory` (rows `/test/bin/dir`, `/test/obj/dir`, `/bin/obj/dir`) | CLI-006 | substituted `IFileSystem`, `CreateHandler` | pass |
| `Reihitsu.Cli.Test.Unit.FormatCommandHandlerTests.ExecuteAsyncSelectsFilesBelowDirectoriesThatOnlyResembleBuildOutputNames` (`cabin`, `_obj`, `bin.old`, `objects`; next to an excluded `bin/Debug/file.cs`) | CLI-006 | same | pass |
| `Reihitsu.Cli.Test.Unit.FormatCommandHandlerTests.ExecuteAsyncSkipsGeneratedFileNamesInOtherCasing` (`Resources.designer.cs`, `Resources.DESIGNER.cs`, `file.G.cs`, `file.G.I.cs`, `file.g.I.cs`) | CLI-007 | same | pass |
| `Reihitsu.Cli.Test.Unit.FormatCommandHandlerTests.ExecuteAsyncFormatsFileNamesThatOnlyResembleGeneratedNames` (`Designer.cs`, `FormDesigner.cs`, `Log.cs`, `Big.i.cs`) | CLI-007 | same | pass |
| `Reihitsu.Tooling.Test.Unit.TriviaFreeCommandMeasurementTests.ExecuteAsyncMeasuresACorpusInsideABuildOutputDirectory` (`bin`, `obj`, `bin/Corpus`, `obj/Debug/Corpus`; with an excluded `obj/C.cs` below the root) | FC-015, FC-016 (Tooling copy must give the CLI's answer) | `TemporaryDirectoryFixture`, `RunAsync` | pass |
| `Reihitsu.Tooling.Test.Unit.TriviaFreeCommandMeasurementTests.ExecuteAsyncMeasuresFilesBelowDirectoriesThatOnlyResembleBuildOutputNames` | FC-015, FC-016 | same | pass |
| `Reihitsu.Tooling.Test.Unit.TriviaFreeCommandMeasurementTests.ExecuteAsyncComparesBuildOutputDirectoriesWithThePlatformCasing` (`BIN/B.cs`, `Sub/Obj/C.cs`: measured off Windows, left out on Windows) | FC-015, FC-016 | same | pass |
| `Reihitsu.Tooling.Test.Unit.TriviaFreeCommandMeasurementTests.ExecuteAsyncLeavesOutGeneratedFileNamesInOtherCasing` | FC-015, FC-016 | same | pass |
| `Reihitsu.Tooling.Test.Unit.TriviaFreeCommandMeasurementTests.ExecuteAsyncMeasuresFileNamesThatOnlyResembleGeneratedNames` | FC-015, FC-016 | same | pass |

The Tooling tests carry no `[Requirement]` tag. They test a tool, and CLI-006/007 bind the CLI, not the measurement (`scripts/README.md` states the contract).

**Existing tests that assert a changed output.** None: the change doc changes no output. The pinned cells are the skeptic's tables in `02-skeptic.md`, *Breaking inputs*. They stay as they are and pass on this head. The direct-child, nested, root-named-bin/obj, explicit-file, and platform-casing cells of the CLI, and the `.Designer.cs`/`.g.cs`/`.g.i.cs` cells and their callers, are pinned by:
- `CliEndToEndTests`
- `FormatCommandHandlerTests`
- `FormatCommandHandlerIntegrationTests`
- `FormatCommandHandlerParallelTests`
- `PipelineTraceCommandTests`
- `CliGeneratedSkipEndToEndTests`
- `TriviaFreeCommandMeasurementTests.ExecuteAsyncLeavesOutTheFilesTheCliSkips`

`rg` for `GeneratedFileUtilities|IsInBuildOutputDirectory|_generatedFileSuffixes|SelectFiles` in `tests/` finds no test that calls the owner's current members. The only hit is the summary of `SelfReferentialTrackerReferenceTests._generatedFileSuffixes` (`tests/Reihitsu.ArchitectureTests/General/SelfReferentialTrackerReferenceTests.cs:43`). That summary names `Reihitsu.Cli.GeneratedFileUtilities.IsGeneratedFile` by name and says the helper is internal to the CLI. Under decision 5 the test keeps its own list, but the summary's type name is stale if the type is renamed (FC-031).

## Scenarios (bug fix)

_N/A._ This is a behavior-preserving change, not a bug.

## Not covered, and why

- **CLI cells already pinned** (coverage first):
  - `binary`/`objects` look-alikes: `CliEndToEndTests.MainRecursiveTargetFormatsDirectoriesThatOnlyContainBuildOutputNames`. I added suffix look-alikes, which that test does not hold.
  - The root itself named `bin`/`obj`: `MainExplicitBuildOutputDirectoryTargetFormatsFile`.
  - `BIN`/`OBJ`: `MainRecursiveTargetUsesPlatformCasingForBuildOutputDirectories`.
  - Explicit file in `bin`/`obj`: `MainExplicitBuildOutputFileTargetFormatsFile`.
  - Callers of the generated-name check: the verbose line, the large-run threshold, and the trace command, pinned by the tests the skeptic lists.
- **Tooling, explicit file target:** not applicable, because the measurement takes directories only.
- **A backslash inside a Linux directory name** (`a\bin` as one segment). The CLI and Tooling both split on `\`. CLI-006 says "a directory named `bin`", so a name holding a backslash is a shape whose specified answer the code may not give. I wrote no test: no caller is known to produce such a directory (*Supported inputs*), and the change keeps the split as is.
- **The generated-name check on the full path** (`EndsWith` on the path, not the name). A difference from "name ends with" needs a path whose directory part ends in `.g` with a file named `.cs`. No caller is known to produce that; not tested.
- **Failure classes:**
  - FC-015, FC-016, FC-031: reach the change. FC-015 and FC-016 are covered above. FC-031 is a wording check for the auditor and spec checker, not a test.
  - FC-003: covered. Each condition the shared owner decides — the exact name vs a look-alike, the root vs below it, the platform casing, the suffix with vs without its dot, and the suffix casing — has a test on both sides, for the CLI and Tooling. The CLI's other sides are pinned by existing tests.
  - FC-001 to FC-002, FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046: cannot reach this change. It holds no formatter phase, code fix, analyzer, Roslyn node, trivia gap, or rename that a user's code reaches.
  - FC-017: the assertions check exact file selection (reads and counts), not a weaker proxy.
  - FC-032 to FC-035, FC-037: evidence classes. The expected values come from CLI-006/007 and the skeptic's tables, not from patched code; the mutation runs above show the tests can fail.
- **Matrices for every change:** none applies. There is no token removal, trivia gap, handled node, documentation comment, built tokens, positional pick, type read, analyzer-path walk, anchor column, or ordering move.
- **Line endings:** not involved, because no layout or file content is compared.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/file-selection-rule-owner/timing.log scripts/test.sh --project cli --filter "FullyQualifiedName~Reihitsu.Cli.Test.Unit.FormatCommandHandlerTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/file-selection-rule-owner/timing.log scripts/test.sh --project cli --filter "FullyQualifiedName~CliEndToEndTests|FullyQualifiedName~FormatCommandHandlerIntegrationTests|FullyQualifiedName~CliGeneratedSkipEndToEndTests|FullyQualifiedName~PipelineTraceCommandTests|FullyQualifiedName~FormatCommandHandlerParallelTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/file-selection-rule-owner/timing.log scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommandMeasurementTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/file-selection-rule-owner/timing.log scripts/test.sh --project architecture
```

Results on 83aa508 plus these tests:

| Run | Result |
|---|---|
| `FormatCommandHandlerTests` | 86/86 |
| CLI end-to-end, integration, trace, and parallel classes | 128/128 |
| `TriviaFreeCommandMeasurementTests` | 26/26 |
| architecture | 331/331 |

## Follow-up candidates

_None_ beyond C1 and C2 in `00-lead.md`.
