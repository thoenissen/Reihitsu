Role: auditor
Commit: 99c41a24d77d01fbfc4148b0f6266aa88536d10c
Verdict: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit of head `99c41a2` against `origin/main` `9d2887a4c4f863071ac494aba78564f4571a0fbb`.

- **State.** The checkout is at the head. `git ls-remote origin refs/heads/main` returns `9d2887a`. `git merge-base --is-ancestor` confirms that the branch contains it.
- **What the diff holds.** It matches `05-implementer.md` and `06-spec-author.md`:
  - `src/Reihitsu.Cli/FileSelection.cs` is added and `GeneratedFileUtilities.cs` is deleted.
  - `FormatCommandHandler` loses its private `IsInBuildOutputDirectory`.
  - `PipelineTraceCommand` is re-pointed.
  - `InternalsVisibleTo("Reihitsu.Tooling")` is added, along with the Tooling→Cli `ProjectReference`.
  - `TriviaFreeCommand` loses its copies.
  - The comment in `SelfReferentialTrackerReferenceTests` is updated.
  - Two code-owner cells change.
  - The new tests from `04-test-implementer.md` are added.
  - The change doc and handovers are added.
- **Issue.** thoenissen/Reihitsu#2187 (`agent-filed`) was read through `gh api`. Its only comment is triage text with the agent footer.

### Check 1 — the issue and the specs

The issue's "Done when" items:

- **"One definition, called by the CLI, Tooling, and the architecture tests."** Met for the CLI and Tooling, which both call `FileSelection`. The architecture-tests goal was dropped by lead decision 5. That goal belonged to the `agent-filed` issue, and no visible output depends on it. The change doc states the departure under *The architecture tests keep their own helper*.
- **"The restatements are gone."** Met for Tooling's restatement and the CLI's private method. The test-side copies are C2, the cleanup in the register.
- **"The CLI's existing tests pass unchanged."** The diff only adds code to `tests/Reihitsu.Cli.Test`; no existing test line changes.

CLI-006 and CLI-007 hold in `FileSelection`:

- The logic is moved byte-for-byte from the CLI's private method: split on `\` and `/`, `RemoveEmptyEntries`, last segment ignored, and `PathComparison.Comparer`.
- The three suffixes are kept, compared with `OrdinalIgnoreCase`.
- I traced every cell of the skeptic's two tables against the moved code, and each gives the same answer as before.
- Tooling's previous copy matches too:
  - `Path.GetRelativePath(root, file)` with `root` a full path (`TriviaFreeCommand.cs:161`);
  - `SkipLast(1)`, the same split;
  - the same comparer expression;
  - `EndsWith` on the full path.

  Moving it onto the owner therefore changes no answer.

### Executed checks

- **Lane check.** `scripts/lane-check.sh behavior-change` printed `LANE CHECK: confirmed — claimed behavior-change, diff needs behavior-change`.
- **`scripts/trivia-free.sh` end-to-end.** I ran it through its file-based app, which no test covers, on a temporary corpus:
  - kept: `A.cs`, `Sub/E.cs`;
  - left out: `Sub/bin/B.cs`, `obj/C.cs`, `D.g.cs`.

  Results:
  - The app builds with the new Tooling→Cli reference.
  - It reported `files: 2` and `measured: 2`, the CLI's selection.
  - The same corpus on a `main` worktree gave the identical report.
  - The two empty-class files were reported as `invalid output` on both trees. A file with a member passed. This behavior exists on `main` and is not in the run's scope.

No `scripts/build.sh` or `scripts/test.sh` was run. The cleaner's build and the roles' focused results are trusted, and no finding turned on a test.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| File lies in `bin`/`obj` below the selection root (CLI-006), `FileSelection.IsInBuildOutputDirectory` | Segments of `Path.GetRelativePath(selectionRoot, filePath)` split on `\` and `/` with empty entries removed, all but the last | The deleted `FormatCommandHandler.IsInBuildOutputDirectory` and `TriviaFreeCommand.IsInBuildOutputDirectory`, which used the same span. CLI-006's "a directory named `bin` or `obj` inside it; the given directory itself is never excluded" | Same span and boundaries. The root is absent from the relative path, and the file name is excluded. Comparer: `PathComparison.Comparer` in all three, previously passed in by the CLI and restated by Tooling | holds |
| File name is generated (CLI-007), `FileSelection.IsGeneratedFile` | `EndsWith` on the full path, for three suffixes, with `OrdinalIgnoreCase` | Deleted `GeneratedFileUtilities.IsGeneratedFile` and `TriviaFreeCommand._generatedFileSuffixes`, which checked the same span and comparison | Identical. The full path, not the file name, is inspected exactly as before. The difference needs a directory ending in `.g` with a file named `.cs`, which `04-test-implementer.md` already dismisses as reached by no caller | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| `bin`/`obj` exclusion below a directory argument (CLI-006) | `rg -n "IsInBuildOutputDirectory\|\"bin\"\|\"obj\"" src`: only `src/Reihitsu.Cli/FileSelection.cs`. Callers: `FormatCommandHandler.CollectFiles` (:786) and `TriviaFreeCommand.SelectFiles` (:205) | one owner in `src/` |
| Generated-file names (CLI-007) | `rg -n "_generatedFileSuffixes\|\.g\.i\.cs" src`: only `FileSelection.cs:16`. Callers: `FormatCommandHandler` (:437, :710), `PipelineTraceCommand` (:120), and `TriviaFreeCommand` (:206). No document outside `sdd/work/` still names `GeneratedFileUtilities` | one owner in `src/` |
| Platform path case sensitivity | `rg -n "OperatingSystem.IsWindows\(\) \?" src`: only `PathComparison.Comparer`. Tooling's private comparer is gone | one owner |
| Test-side scan rule (`BuildOutputDirectories`, `SelfReferentialTrackerReferenceTests._generatedFileSuffixes`, `CodeFixMaximumLineLengthTests.IsBuildOutput`, `LayoutContributorOwnershipTests.IsBuildOutput`, `RepositoryRoot.IsInBuildOutputPath`/`IsGeneratedSourceFile`, `FormatterSelfHostingTests`) | Still present, as listed in `02-skeptic.md` | Kept deliberately (decision 5 and the change doc's *Decisions*). It is a different decision, the repository's convention scans, and already registered as cleanup C2 in `00-lead.md` |
| Not owned by an exclusion rule: `analyzer/PartialMemberUtilities.IsGeneratedFileName` | Different rule (compiler naming) | not a copy |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `FormatCommandHandlerTests.ExecuteAsyncSelectsFilesOfDirectoryTargetBelowBuildOutputDirectory` (3 rows) | A `bin`/`obj` above or at the root never excludes | `ReadFileAsync` of the direct or nested file is not received | substituted `IFileSystem`; `Received(1)` per file | adequate. The test implementer's full-path mutation turns it red |
| `…SelectsFilesBelowDirectoriesThatOnlyResembleBuildOutputNames` (4 rows) | Only exact `bin`/`obj` segments exclude | The look-alike file is not read, or the real `bin/Debug/file.cs` is read | `Received(1)` and `DidNotReceive` | adequate: both sides in one test (FC-003) |
| `…SkipsGeneratedFileNamesInOtherCasing` (5 rows) | The suffix comparison ignores case | The generated file is read, the normal file is not, or the summary line is missing | `DidNotReceive`, `Received(1)`, and the `Skipped 1 generated file(s).` line (CLI-007, spec example at line 169) | adequate |
| `…FormatsFileNamesThatOnlyResembleGeneratedNames` (4 rows) | The suffix needs its leading dot | The file is not read, or a "generated file(s)" line appears | `Received(1)` and `DoesNotContain` | adequate |
| `TriviaFreeCommandMeasurementTests.ExecuteAsyncMeasuresACorpusInsideABuildOutputDirectory` (4 rows) | The corpus root is never an exclusion; `obj` below it is | `files:`, `measured:`, or the TRIVIA-FREE line differs from 2 | Real temporary directory; substring match on report lines. No other report line contains `files: ` or `measured: N` (report checked above) | adequate |
| `…MeasuresFilesBelowDirectoriesThatOnlyResembleBuildOutputNames` | Look-alikes are measured | Count ≠ 5 | same | adequate |
| `…ComparesBuildOutputDirectoriesWithThePlatformCasing` | Platform casing (1 on Windows, 3 elsewhere) | Count differs from the platform's expectation | same | adequate |
| `…LeavesOutGeneratedFileNamesInOtherCasing` | Suffixes ignore case | Count ≠ 1 | same | adequate |
| `…MeasuresFileNamesThatOnlyResembleGeneratedNames` | Look-alike names are measured | Count ≠ 4 | same | adequate |

None of these tests can be satisfied by a constant answer, because each pins both selected and excluded files. The test implementer showed them failing against mutated copies (`04-test-implementer.md`), and their expected values come from CLI-006/007, not from patched code (FC-035).

## Failure classes dismissed

- **FC-001, FC-002.** The two predicates were moved without being narrowed. Their spans and qualifiers ("inside it", "the given directory itself is never excluded", "name ends with") are unchanged (see *Guard scope*).
- **FC-003.** Every condition is tested on both sides: the exact name vs a look-alike, root vs below, platform casing, the suffix with vs without its dot, and suffix casing. This holds for the CLI and Tooling, and the other sides are already pinned by existing tests.
- **FC-004, FC-005, FC-019, FC-020, FC-021, FC-038 to FC-043.** No token, trivia, gap, directive, or precheck is touched. The change is in file selection only.
- **FC-006, FC-022 to FC-027, FC-029, FC-036, FC-045.** No rewrite, Roslyn node, rename of a user symbol, or type read. Renaming the internal type `GeneratedFileUtilities` → `FileSelection` reaches no `nameof`, reflection, or serialization: rg finds no reference outside the re-pointed callers, the two spec cells, and one test comment.
- **FC-007 to FC-009, FC-018, FC-030, FC-043.** No code fix is involved.
- **FC-010 to FC-014.** No formatter phase or analyzer is involved.
- **FC-015, FC-016.** Checked under *Policy ownership*. One owner remains in `src/`. The sibling test copies are the recorded cleanup C2, a different decision kept by decision 5.
- **FC-017.** Checked under *Assertion adequacy*.
- **FC-028.** No formatter entry point is involved.
- **FC-031.** The changed summaries describe the new code:
  - `FileSelection` and its two methods;
  - `TriviaFreeCommand.SelectFiles`, whose "restate" wording is gone;
  - the arch-test comment, which names `FileSelection.IsGeneratedFile`. Its claim of "no `InternalsVisibleTo` to this project" still holds, since only `Reihitsu.Cli.Test`, `Reihitsu.Tooling`, `Reihitsu.Trace`, and `DynamicProxyGenAssembly2` are listed.

  rg for "restat", "own checks", and stale `bin`/`obj` wording in `src/Reihitsu.Tooling` and `src/Reihitsu.Cli` finds nothing.
- **FC-032.** No formatter or analyzer change, so no earlier project result is invalidated.
- **FC-033, FC-034.** Not a bug reproduction. The CLI tests go through `ExecuteAsync` and the Tooling tests through a real directory.
- **FC-035.** Expected values come from CLI-006/007 and the mutation runs.
- **FC-037.** The only comment-only edit, in `SelfReferentialTrackerReferenceTests.cs`, is read from the diff as a change inside a `///` summary. No text-only claim rests on it, since the run is a full behavior-change audit.
- **FC-044.** No computed result is modelled.
- **FC-046.** Not on the analyzer path. `PathComparison.Comparer` is now read once per file instead of once per `CollectFiles`. It returns a static `StringComparer` instance, so the cost is constant.

The *Matrices for every change* do not apply: no token is removed, no gap, handled node, documentation comment, built token, positional pick, type read, analyzer-path walk, anchor column, or ordering move is involved.

### Checks 7 to 12

- **Check 7.**
  - `FileSelection` takes the comparer from the one owner instead of a parameter, so no caller can pass another one.
  - The XML docs are complete.
  - The type name fits both checks.
  - A library referencing an Exe project builds warning-free (cleaner).
  - The file-based apps run (above).
  - The new `InternalsVisibleTo` exposes CLI internals to Tooling only. No type name collides at the `using Reihitsu.Cli;` site: the Tooling build passes, and Tooling's own `ExitCodes` resolves from the enclosing namespace.
- **Check 8.** No `TODO`, no commented-out code, and no tracker numbers in the changed source.
- **Check 9.** Every edit is in the run's scope. The arch-test edit is a comment naming the renamed type.
- **Check 10.** The new CLI tests assert selection and the `Skipped 1 generated file(s).` line. CLI-006/007, unchanged, decide all of it, and the line is quoted in CLI-007's example. No rule page changed.
- **Check 11.** Not applicable. CLI file selection is outside the scope of *Special cases do not grow the source*, and no rare-class code is added. No new type: one type is renamed and the production line count drops (69+/82−).
- **Check 12.** No structural defect is introduced. The remaining test-side copies are the registered cleanup C2.

## Architecture findings

_None._

## Hints

- **The `*.cs` recursive enumeration is still written in two places.** CLI-006 also says "every `*.cs` file below it, recursively". Two places still write that enumeration:
  - `FormatCommandHandler.CollectFiles`, through `IFileSystem.EnumerateFiles(path, "*.cs", SearchOption.AllDirectories)`, which `DefaultFileSystem` forwards to `Directory.EnumerateFiles`;
  - `TriviaFreeCommand.SelectFiles`, through `Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories)`.

  The call and its arguments are identical today, so the two agree, and the issue and change doc define the rule as the two exclusions only. A later change to how the CLI enumerates (enumeration options, skipping hidden directories, `.gitignore`) would need Tooling's line changed too. This is not a defect and not a finding. If the maintainer ever changes CLI-006's enumeration, the owner could take it then, for example as a `FileSelection` member that receives the enumerated paths.

## Follow-up candidates

_None_ beyond C1 and C2 already in `00-lead.md`. The `invalid output` report for an empty class in the trivia-free measurement, seen above, also appears on `main`. It is the behavior `scripts/README.md` describes for an output that does not parse to F's tokens. It is not a follow-up of this run.
