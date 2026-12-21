Role: skeptic
Commit: 1805dc5
Verdict: proceed narrower

The prompt carried no intended fix, suspected cause, or hoped-for verdict. I judged the issue's candidate owners and the spec author's choices on the evidence below.

## Premise

The premise is real, but only as a structural fact. Today no copy gives a wrong result on any input a caller passes.

- **CLI.** `FormatCommandHandler.IsInBuildOutputDirectory` (private, `src/Reihitsu.Cli/FormatCommandHandler.cs:230`) is reached only from `CollectFiles`, on the directory branch. `GeneratedFileUtilities.IsGeneratedFile` has three callers: `ProcessSelectedFileAsync` (:463), `ConfirmLargeRunIfRequiredAsync` (:736), and `PipelineTraceCommand` (:120).
- **Tooling.** `TriviaFreeCommand.SelectFiles`/`IsInBuildOutputDirectory`/`_generatedFileSuffixes` (`src/Reihitsu.Tooling/TriviaFreeCommand.cs:52, 210-233`) behaves the same as the CLI on every input. It uses the platform comparer, splits on both `\` and `/` with `RemoveEmptyEntries`, ignores the last segment, and uses the same three suffixes compared with `OrdinalIgnoreCase`. `scripts/README.md:153` states the contract the copy serves: "the files of a corpus are the ones `reihitsu-format` formats from a directory argument". This is the one place outside the CLI that has to give the same answer as CLI-006/CLI-007.
- **Architecture tests.** `BuildOutputDirectories` compares with `OrdinalIgnoreCase` and splits on `DirectorySeparatorChar`/`AltDirectorySeparatorChar`, so on Linux it does not split on `\`. It also has no `RemoveEmptyEntries`. The "drift" the change doc names is real. It is invisible, because the repository holds no `Bin`/`Obj`/`BIN`/`OBJ` directory (the spec author checked).
- **The issue's list of four places is incomplete.** The same rule is also written in these places:
  - `tests/Reihitsu.ArchitectureTests/Analyzer/CodeFixMaximumLineLengthTests.cs:340-345` `IsBuildOutput`: first segment below the project only, `is "bin" or "obj"`, case-sensitive.
  - `tests/Reihitsu.Formatter.Test/Unit/Indentation/LayoutContributorOwnershipTests.cs:85-92` `IsBuildOutput`: the same first-segment form.
  - `tests/Reihitsu.SelfHosting.Test/Utilities/RepositoryRoot.cs:71-87`: `IsInBuildOutputPath` (`Contains("/bin/")`/`"/obj/"`, `OrdinalIgnoreCase`) and `IsGeneratedSourceFile` (the same three suffixes).
  - `tests/Reihitsu.SelfHosting.Test/Formatting/FormatterSelfHostingTests.cs:164-165`: an inline `/bin/`, `/obj/` assertion.

  Neither `Reihitsu.Formatter.Test` nor `Reihitsu.SelfHosting.Test` references `Reihitsu.Cli`.
- **Not copies; they must stay.** `src/Reihitsu.Analyzer/Core/PartialMemberUtilities.cs:258` `IsGeneratedFileName` is the compiler's generated-name rule (`TemporaryGeneratedFile_`, `.generated`, …). That is a different decision. `src/Reihitsu.Tooling/FixtureRunner.cs:29` is a comment about Roslyn's heuristic.
- **Reachability** (`sdd/policy.md`, *Supported inputs*). The run changes no input's result. Its subject is a rule written in several places (`squad/findings.md`, *Architecture findings*), not a reported case. No caller-visible defect exists to reproduce. The issue's "Done when" item "the CLI's existing tests pass unchanged" is the right proof.
- **The issue's claim that a Tooling→Cli reference works.** I verified it in a throwaway worktree (`git worktree add --detach /tmp/skeptic-wt HEAD`, since removed). I added `<ProjectReference Include="..\Reihitsu.Cli\Reihitsu.Cli.csproj" />` to `src/Reihitsu.Tooling/Reihitsu.Tooling.csproj` and ran `scripts/compile-fixture.sh /tmp/skeptic-fixture` on a one-class fixture. It printed `COMPILE-FIXTURE: 1 fixture(s) — 1 compiled, 0 with errors` before and after the change.
  - Wall time before: 14 s cold, 3 s warm.
  - Wall time after: 6 s for the first run after the change, then 3 s and 4 s.
  - The file-based app's output (`~/.local/share/dotnet/runfile/compile-fixture-*/bin/debug/`) then holds `Reihitsu.Cli.dll`. The build also packed `src/Reihitsu.Cli/bin/Debug/Reihitsu.Cli.1.8.0.nupkg` (`GeneratePackageOnBuild`).

  So the reference builds and runs for the file-based apps (`apply-fix`, `compile-fixture`, `lane-check`, `trivia-free`). Its warm cost cannot be measured at this granularity. `scripts/trace/trace.cs` already references `Reihitsu.Cli`, which is a precedent.

## Mechanism and candidates

_N/A._ This is not a bug. There is no mechanism to state.

## Breaking inputs

Failure classes that reach the change:

- FC-015, one policy with several owners: the subject of the run.
- FC-016, other private copies keep the hazard: the copies listed under *Premise* that the issue misses.
- FC-031, summaries that describe the old structure:
  - `TriviaFreeCommand.SelectFiles` says "the tool's own checks are internal … so these restate them".
  - `SelfReferentialTrackerReferenceTests._generatedFileSuffixes` says "with no `InternalsVisibleTo` to this project … so this repeats the list".
  - `BuildOutputDirectories` says "in any casing".
  - Two `cref`s point at `BuildOutputDirectories`.

No matrix of *Matrices for every change* applies: there is no code fix, no formatter phase, and no Roslyn node handled.

The change must keep the CLI's results. Its cells come from the decision code, `CollectFiles` and the three callers of `IsGeneratedFile`, not from the issue.

**Build-output decision (CLI-006):**

| Axis | Member | CLI pin | Tooling pin |
|---|---|---|---|
| Segment position | given directory itself named `bin`/`obj` (never excluded) | `CliEndToEndTests.MainExplicitBuildOutputDirectoryTargetFormatsFile` (6 rows) | none found |
| | file given explicitly inside `bin`/`obj` | `CliEndToEndTests.MainExplicitBuildOutputFileTargetFormatsFile` | n/a (directory only) |
| | direct child `bin`/`obj` | `FormatCommandHandlerTests.ExecuteAsyncSkipsBinDirectory`, `ExecuteAsyncSkipsObjDirectory`; `FormatCommandHandlerIntegrationTests.ExecuteAsyncSkipsBinAndObjDirectories` | `TriviaFreeCommandMeasurementTests.ExecuteAsyncLeavesOutTheFilesTheCliSkips` (`bin/B.cs`) |
| | nested `bin`/`obj` (`Sub/obj/C.cs`) | the unit tests above use `/test/dir/bin/Debug/file.cs` | `ExecuteAsyncLeavesOutTheFilesTheCliSkips` (`Sub/obj/C.cs`) |
| | `bin`/`obj` above the root (never counts) | none found | none found |
| Name | other casing `BIN`/`OBJ` (platform) | `CliEndToEndTests.MainRecursiveTargetUsesPlatformCasingForBuildOutputDirectories` | none found |
| | look-alikes `binaries`, `cabin`, `_obj`, `objects` (selected) | none found | none found |
| Root spelling | relative, dot-relative, absolute | the two `MainExplicitBuildOutput…` tests | n/a |

**Generated-name decision (CLI-007):**

| Axis | Member | CLI pin | Tooling pin |
|---|---|---|---|
| Suffix | `.Designer.cs`, `.g.cs`, `.g.i.cs` | `FormatCommandHandlerTests.ExecuteAsyncSkipsDesignerCsFiles`, `ExecuteAsyncSkipsGCsFiles`, `ExecuteAsyncSkipsGICsFiles` | `ExecuteAsyncLeavesOutTheFilesTheCliSkips` |
| | other casing (`X.designer.cs`, `X.G.CS`) | none found | none found |
| | look-alikes without the leading dot (`Designer.cs`, `Debug.cs`) (selected) | none found | none found |
| Caller | verbose line / summary | `FormatCommandHandlerTests.ExecuteAsyncVerboseLogsSkippedGeneratedFiles`; `FormatCommandHandlerParallelTests.GeneratedFileSkippedByNameKeepsSelectionOrder` | n/a |
| | large-run threshold | `FormatCommandHandlerTests.ExecuteAsyncGeneratedFilesDoNotCountTowardThreshold` | n/a |
| | trace command | `PipelineTraceCommandTests.ExecuteAsyncInvalidOrGeneratedSourceIsSkipped` | n/a |

**Where the copies differ, the owner has to settle on one answer.** CLI-006 decides each of these, and the owner follows the CLI:

- Case comparison: the architecture tests ignore case on every platform.
- Splitting on `\` on Linux: the CLI and Tooling split; the architecture tests do not.
- First-segment-only copies: `CodeFixMaximumLineLengthTests`, `LayoutContributorOwnershipTests`.
- Ancestors above the root: the self-hosting `IsInBuildOutputPath` counts them on full paths.

Only consumers that adopt the owner change their answer. No user-visible output changes.

Candidates for the test implementer, if the owner gets its own tests:

- the look-alike names;
- `bin`/`obj` above the root;
- the generated suffix in other casing;
- the look-alike generated names.

All other cells are already pinned (`coverage-first.md`). The existing `BuildOutputDirectoriesTests` already pins look-alikes, a root under `bin`/`obj`, and forward slashes for the test helper. If the helper's decision moves to the owner, those rows move with it rather than being rewritten.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| CLI behavior (CLI-006, CLI-007) | must stay: selection, skip counts, verbose lines, exit codes, trace command |
| `Reihitsu.Cli` code (`FormatCommandHandler`, `GeneratedFileUtilities`, `Properties/AssemblyInfo.cs`) | must change: owner and `InternalsVisibleTo` |
| `Reihitsu.Tooling` (`TriviaFreeCommand.SelectFiles`, csproj) | must change: calls the owner, plus a ProjectReference |
| `Reihitsu.ArchitectureTests` helpers | lead's choice (see *Internal choices*) |
| `Reihitsu.SelfHosting.Test`, `Reihitsu.Formatter.Test` copies | not in the issue; see *Internal choices* and *Follow-up candidates* |
| Analyzer `PartialMemberUtilities.IsGeneratedFileName` | must stay (a different rule) |
| `Reihitsu.Core` | not involved (`netstandard2.0`, confirmed in `src/Reihitsu.Core/Reihitsu.Core.csproj:4`) |
| Formatter, analyzers, code fixes, rule docs | not involved |
| Specs | CLI-006/007 unchanged; only the `Code owners` cells if the type is renamed (lead decision #4) |
| `scripts/README.md` | must stay (line 153 already states the contract) |

## Refuse option

- **Refuse (no change).** Zero lines. The Tooling copy is 10 lines and its results are pinned by `ExecuteAsyncLeavesOutTheFilesTheCliSkips`. The risk it leaves is that the next change to CLI-006/007 forgets the Tooling copy. That trigger is rare: such a change needs a maintainer decision.
- **Requested change in its narrow form (CLI + Tooling).** About 3 lines of attributes and 1 ProjectReference. The CLI's two checks move into one internal type, and Tooling deletes about 15 lines. The build cost measured above is negligible. It also gives thoenissen/Reihitsu#2015 the reference it needs.

  This narrow form is cheap enough that refusing gains nothing. Proceed with it.
- **Unsupported shape.** Not an option: no formatter phase, code fix, or precheck is involved.
- **Existing helper.** `PathComparison.Comparer` already owns the case decision and should be reused, as the change doc says. `src/Reihitsu.Core` has no file-selection helper; it holds Roslyn utilities only.

## Output questions

_None._

- `reihitsu-format` selects and skips the same files under every reading below.
- The trivia-free measurement and the architecture/self-hosting test scans are not visible surfaces (`maintainer.md`).
- The change doc lists no visible output change, and I found none.

## Internal choices

1. **Should the test-scan helpers share the CLI's owner at all? My recommendation is no: drop the architecture-tests goal.**

   The arch-test scans and CLI-006 make look-alike decisions with different owners and purposes. CLI-006 decides which user files the tool formats; it is a visible behavior that only the maintainer changes. `BuildOutputDirectories` decides which repository files a convention scan reads. Eleven call sites use it, including the Markdown and squad-folder scans (`MarkdownLinkTests:503`, `SquadFolderReferences:98`), which are not about `*.cs` selection at all.

   Coupling them has these consequences:
   - A future visible change to CLI-006 would silently change what the convention scans read. Examples: skipping `artifacts/`, or honoring `.gitignore`.
   - The CLI owner gains `IsBuildOutputDirectoryName`, a member no CLI path calls, so production code would serve only tests.
   - `Reihitsu.Cli` gains `InternalsVisibleTo("Reihitsu.ArchitectureTests")`.
   - The `BuildOutputDirectoriesTests` rows that pin other casings flip on Linux.

   Even if it is done, the issue's "restatements are gone" still fails. The four test copies listed under *Premise* remain unless `Reihitsu.Formatter.Test` and `Reihitsu.SelfHosting.Test` also get a `Reihitsu.Cli` reference and `InternalsVisibleTo`. That widens the run into two more projects.

   The narrow reading: share the owner between the CLI and Tooling only. `scripts/README.md:153` makes that one a stated contract. The architecture tests keep `BuildOutputDirectories` as the one owner of their own scans. `SelfReferentialTrackerReferenceTests._generatedFileSuffixes` either keeps its list with a summary that calls it the scan's own decision (fixing FC-031 wording), or is left as it is.

   - Consequence for the change doc: drop the decisions "The architecture tests take the CLI's case sensitivity" and "The owner decides a single directory name too", and drop that part of *What*.
   - Consequence for lead decision #3: it becomes moot.

   The alternative, the full issue, is legitimate too. If the lead keeps it, the same reasoning puts the four further copies in scope, or the lead records them as left. Nothing visible depends on the choice.
2. **Where the owner lives.** I agree with lead decision #1 (`Reihitsu.Cli` + `InternalsVisibleTo("Reihitsu.Tooling")`), with the evidence above that the reference builds and runs.

   An option the change doc does not list: link one source file into both projects (`<Compile Include=… Link=…>`). It needs no assembly reference. Its consequence is that Tooling compiles a second copy of the type, and of `PathComparison` or a comparer parameter. The ProjectReference also serves thoenissen/Reihitsu#2015, so I recommend the ProjectReference.
3. **Owner signature.** The CLI checks `(fullPath, selectionRoot)`. Tooling passes a path relative to the root. Either form keeps the results. What matters is that the CLI's form is kept: both separators split, `RemoveEmptyEntries`, last segment ignored. That form is the specified behavior. The architecture tests' split differs (no `\` on Linux) and is not the CLI's.

## Issue goals

- **"The architecture tests all call it."** I would drop it (*Internal choices* 1). No visible output changes.
- **"The restatements are gone."** Stale as a count: besides the four places the issue names, four more test copies exist (*Premise*). As worded it is reachable only by widening into `Reihitsu.Formatter.Test` and `Reihitsu.SelfHosting.Test`. Narrow it to "Tooling's restatement is gone". No visible output changes.
- **"The CLI's existing tests pass unchanged."** Keep it. It is the proof.
- **"Candidate owners: a public helper in `Reihitsu.Core`."** This is a prescribed solution. It is rightly rejected (`netstandard2.0`).

## Architecture findings

The run's own subject is one rule stated in several places (`findings.md`, *Architecture findings*):

- the CLI's `bin`/`obj` and generated-name checks;
- `TriviaFreeCommand`;
- `BuildOutputDirectories` and `SelfReferentialTrackerReferenceTests._generatedFileSuffixes`;
- the four further test copies listed under *Premise*.

Only the Tooling copy is bound to the CLI's result by a stated contract. Under *Internal choices* 1, the test copies are a cleanup the lead may leave to the deferred register (`findings.md`, *Cleanups are not follow-up issues*).

## Follow-up candidates

- **Self-hosting helper counts directories above the repository root.**
  - **Facts.** `RepositoryRoot.IsInBuildOutputPath` (`tests/Reihitsu.SelfHosting.Test/Utilities/RepositoryRoot.cs:71`) is applied to full paths in four places:
    - `SelfHostingSolution.DiscoverProjects` (`SelfHostingSolution.cs:157`, on `*.csproj`);
    - `LineCountSelfHostingTests.ProjectModelMarksExactlyTheTestProjectsAsTestProjects` (:85);
    - `BuildConfigurationTests` (:604, :660).
  - **Effect.** A checkout below any directory named `bin` or `obj`, in any casing, makes these skip every project or file. Read from the code (`string.Contains("/bin/")` on the full path); not run:
    - discovery finds no project;
    - the test-project test fails with an empty list;
    - the command-file scans pass vacuously.

    The architecture tests' `BuildOutputDirectories` deliberately excludes ancestors (`BuildOutputDirectoryAboveRootIsIgnored`). This copy does not.
  - **Filter facts.** It does not damage user code. It is test tooling, not shipped behavior. There is no corpus hit, because the shape is a checkout location, not code. CI's checkout path (`/home/runner/work/Reihitsu/Reihitsu`) does not hit it.
  - **Classification.** The lead decides whether test-tooling counts as unfiltered tooling or goes to the deferred register. It is also a cleanup of the same rule (the copies listed under *Premise*).
- **`Reihitsu.Formatter.Test`, `Reihitsu.SelfHosting.Test`, and `CodeFixMaximumLineLengthTests` copies of the rule.** These are cleanups for the deferred register if the run does not take them (`findings.md`, *Cleanups are not follow-up issues*).
