Role: skeptic
Commit: 4910f419298895d262d945765a8fc046502a01fb
Verdict: proceed

## Premise

**Real, reproduced by running.** `RepositoryRoot.IsInBuildOutputPath` tests the whole string for `/bin/` or `/obj/`, and five callers pass a full path. Two worktrees of the same commit, both built with `scripts/build.sh`, differed only in their location. Command: `scripts/test.sh --no-build --project selfhosting --filter 'FullyQualifiedName!~FormatterSelfHostingTests'`.

| Checkout | Result |
|---|---|
| `/tmp/skeptic-bo/plain/Reihitsu` | 414 passed, 1 failed |
| `/tmp/skeptic-bo/bin/Reihitsu` | 52 passed, 363 failed |

The one failure both share is `WorkingDocumentsDirectoryContainsNoFiles`, caused by this run's `sdd/work/` folder and unrelated to the issue. So the location causes 362 failures.

**Each reported result:**

| Issue's claim | Observed below `bin` |
|---|---|
| Project discovery fails | Confirmed: "No C# projects with source files were discovered. Check project discovery logic." It fails all 354 `AnalyzerReportsNoViolationsOnOwnSourceCode` rows and 5 `LineCountSelfHostingTests` (the four `ScanJudges...` tests and `RepositoryConfigurationIsPassedAndValid`) |
| `ProjectModelMarksExactlyTheTestProjectsAsTestProjects` compares against an empty list | Confirmed: "Sequences have different lengths (expected: 8, actual: 0)" |
| The nested `.editorconfig` checks pass without checking anything | Confirmed with planted violations (below): 3 tests |
| Scans through `FindRepositoryFiles` see only the root files, and those that need no nested file pass | Confirmed with planted violations: 4 tests pass silently. `ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot` fails instead: "No MSBuild property setting found below src or tests." |
| Relative callers are not affected | Confirmed for `FormatterSourceCatalog`: every `FormatterSelfHostingTests` row passes below `bin`, and `--list-tests` gives the same 6541 lines for both checkouts. For `SelfHostingSolution.EnumerateSourceFiles` read only, because discovery fails before it |

**Not named by the issue:** `NoBuildCommandNamesAListedSwitchOfTheUnusedUsingDirectiveCheck` fails too ("No build command file found."). It is the fifth full-path call site, `BuildConfigurationTests.cs:604`, in a file the issue lists.

**Silent passes.** Planted: `src/Reihitsu.Core/.editorconfig` (`root = true`; under `[*.cs]`, `dotnet_diagnostic.IDE0005.severity = none` and `csharp_style_expression_bodied_local_functions = true`), `src/Reihitsu.Core/Probe.ruleset`, and `Probe.props` in `src/Reihitsu.Core/` and `scripts/trace/` (`NoWarn` IDE0005, `RunAnalyzersDuringBuild` false, `EnforceCodeStyleInBuild` false, a `CodeAnalysisRuleSet`). These seven tests fail in the plain checkout and pass below `bin`: `NoEditorConfigBelowTheRootOverridesTheUnusedUsingDirectiveSeverity`, `NoEditorConfigBelowTheRootStopsTheLookupAtItsDirectory`, `NoEditorConfigBelowTheRootPrefersExpressionBodiedLocalFunctions`, `ScriptAppsLeaveCodeStyleEnforcementToTheSharedFile`, `NoBuildFileSuppressesTheUnusedUsingDirectiveDiagnostic`, `NoBuildFileSwitchesAnalyzersOffDuringTheBuild`, `NoRuleSetIsUsed`.

**Other test projects are not affected.** The default run (`scripts/test.sh`) from the checkout below `bin` passed: 7 projects, 0 failures.

**Caller and severity.** The caller is `scripts/test.sh --project selfhosting` run from a checkout below such a directory. No script and no workflow of the repository creates one, so CI is not affected. The severity is low: a run of the whole project fails loudly, and the seven silent passes mislead only somebody who filters to them. No shipped code is involved.

## Mechanism and candidates

A scan that decides on the segments of a file's full path also judges the directories above its scan root; any call that passes a path not made relative to the root is a member.

Defining code: `RepositoryRoot.IsInBuildOutputPath` and its callers, plus every other full-path segment test in `tests/Reihitsu.SelfHosting.Test`.

| Call site | Path passed | Fails |
|---|---|---|
| `Utilities/SelfHostingSolution.cs:157` (`DiscoverProjects`) | full | yes |
| `Analyzers/LineCountSelfHostingTests.cs:85` | full | yes |
| `Repository/BuildConfigurationTests.cs:604` (build command files) | full | yes |
| `Repository/BuildConfigurationTests.cs:660` (`FindRepositoryFiles`) | full | yes |
| `Repository/BuildConfigurationTests.cs:791` (`FindNestedEditorConfigEntries`) | full | yes |
| `Repository/BuildConfigurationTests.cs:792` — not the helper: an inline `/.git/` test on the same full path | full | yes, for a checkout below `.git` |
| `Utilities/SelfHostingSolution.cs:258` (`EnumerateSourceFiles`) | relative to the root | no |
| `Utilities/FormatterSourceCatalog.cs:56` | relative to the root | no |

`:792` was run too: below `/tmp/skeptic-bo/.git/Reihitsu` with the planted violations, the three `NoEditorConfigBelowTheRoot...` tests pass although they fail in the plain checkout; the other planted tests fail as they should.

## Breaking inputs

Classes that reach the change: FC-002, FC-003, FC-015, FC-016. No matrix of *Matrices for every change* has its condition met: the change touches no token, trivia, node rule, or analyzer path.

Axes: the name above the root, the call site (table above), and where the build output lies below the root. "None found" means no test of `Reihitsu.SelfHosting.Test` pins it; `BuildOutputDirectoriesTests` in `Reihitsu.ArchitectureTests` pins the same values, but for its own helper.

| Input | Today | Existing test |
|---|---|---|
| Root below `bin`; root below `obj`; file outside build output | excluded (run for both) | none found |
| Root below `Bin` (other casing) | excluded (run) | none found |
| Root below `bin`, file in `src/X/obj/` or `src/X/bin/` | excluded, and must stay excluded | none found |
| Plain root, file in `src/X/bin/` or `src/X/obj/` | excluded, must stay | for `.cs` files of the formatter scan: `SourceFileRowsCoverEveryScannedDirectoryAndSkipBuildOutput`; the helper itself: none found |
| **Plain root, file in `bin/` or `obj/` directly below the root** | excluded, must stay | none found |
| Directory whose name only contains the name (`cabin`) | not excluded | none found |
| Root below `.git`, nested `.editorconfig` (`:792`) | excluded (run) | none found |

**The row in bold is the trap of this change.** A relative path has no separator in front of its first segment, so `"bin/Probe/.editorconfig"` does not contain `/bin/`. Making the callers relative while the helper keeps its substring test loses an exclusion that works today. Run in the plain checkout with `bin/Probe/.editorconfig` (`root = true`), `bin/Probe/Probe.csproj`, and `bin/Probe/Probe.cs`, filter `FullyQualifiedName~BuildConfigurationTests|FullyQualifiedName~LineCountSelfHostingTests`:

- today: 28 passed;
- with only `:791` and `:157` changed to pass `Path.GetRelativePath(...)`: 6 failed — `bin/Probe/.editorconfig: root = true` is reported, and discovery stops with "Could not find project assets file for 'Probe'".

Only `DiscoverProjects` and `FindNestedEditorConfigEntries` enumerate from the root recursively, so only they reach that row. The same holds for `:792`: a repository's own `.git/` always lies directly below the root.

`Reihitsu.SelfHosting.Test` is not in the default run (`scripts/README.md`), so a test placed there runs only with `--project selfhosting` and in CI.

## Surfaces

| Surface | Must change / must stay / not involved |
|---|---|
| `RepositoryRoot.IsInBuildOutputPath` and its five full-path callers | must change |
| The two relative callers | result must stay |
| `FindNestedEditorConfigEntries`, the `.git` test | see *Internal choices* |
| `RepositoryRoot.IsGeneratedSourceFile` | not involved: it tests the end of the path only |
| Analyzers, code fixes, formatter, CLI, `Reihitsu.Core`, rule pages, specs | not involved; the CLI's `FileSelection.IsInBuildOutputDirectory` already works relative to its root |
| `Reihitsu.ArchitectureTests`, `Reihitsu.Formatter.Test`, other test projects | not involved in the defect: the default run passes below `bin` |

## Refuse option

Leave the code and close the issue: no lines changed. The cost is that a contributor with a checkout below `~/bin` or similar gets 362 failures whose message points at project discovery, not at the location. The situation is rare, but the fix is one helper and its call sites in one test project, without a new type. Refusing saves little.

Existing helper with the same decision: `BuildOutputDirectories.Contains(rootDirectory, filePath)` in `Reihitsu.ArchitectureTests`, which compares segments and so handles the bold row. `Reihitsu.SelfHosting.Test` cannot call it today: neither project references the other, and the helper is internal. *Internal choices* 1 covers sharing it.

## Output questions

_None._

## Internal choices

1. **Where the decision lives.** (a) `RepositoryRoot` keeps its helper, which takes the root and judges segments below it; the change stays in one test project. (b) One shared owner for all test projects. Only `Reihitsu.Formatter.Test` is referenced by both `Reihitsu.SelfHosting.Test` and `Reihitsu.ArchitectureTests`, and its shared helpers are public classes under `Helpers/`. Moving the owner there touches the 51-line helper, its 176-line test, and the architecture tests' callers (13 files name the helper today). A new project reference or a linked `Compile` item is a `.csproj` change, which the `tests` lane does not admit. Recommendation: (a).
2. **Signature.** A helper that takes only a path, with callers told to pass a relative one, lets the next full-path caller bring the defect back unnoticed. One that takes the root and the file cannot be called that way. Recommendation: root and file, for all seven callers.
3. **The `.git` test at `BuildConfigurationTests.cs:792`.** Same mechanism, same method, next line. Taking it in is a one-line adjacent fix; leaving it keeps a known member of the class. Recommendation: take it in, with the bold row's trap in mind.
4. **Register copies.** The facts of *Scope* (`squad/findings.md`) per copy of `repository-scan-build-output-checks-in-test-projects.md`. For every copy, no visible output is in question and the lane check admits a change that touches only `tests/**/*.cs`.

| Copy | Touched by the change anyway | Same component | Defect today | Size and test |
|---|---|---|---|---|
| `RepositoryRoot.IsInBuildOutputPath` | yes, it is the issue | yes | yes | the issue's fix |
| `RepositoryRoot.IsGeneratedSourceFile` | no, only its file | yes | no; same three suffixes and comparison as the architecture tests' copy | removing the duplication needs choice 1 (b) |
| `BuildOutputDirectories` and `_generatedFileSuffixes` | no | no, `Reihitsu.ArchitectureTests` | no; it already ignores ancestors | needs choice 1 (b); not a few lines |
| `CodeFixMaximumLineLengthTests.IsBuildOutput` | no | no, `Reihitsu.ArchitectureTests` | no; relative to the project directory | a few lines: `BuildOutputDirectories.Contains` is in the same project and takes the same two arguments, and its tests exist |
| `LayoutContributorOwnershipTests.IsBuildOutput` | no | no, `Reihitsu.Formatter.Test` | no; relative to the project directory | no shared helper within reach without choice 1 (b) |
| `FormatterSelfHostingTests`, inline check | no | yes | no; the rows are root-relative | one expression, but it is the assertion that checks the catalog, which itself uses the helper; calling the helper there would make the test compare the helper with itself |

   The copies read the same files today: in a fully built tree, every `bin` or `obj` directory is the first segment below a project under `src` or `tests`, in lower case. Only the first row meets every condition of *Scope*; the others fail "touches anyway", "same component", or both. Recommendation: keep the register entry. Its sentence that `RepositoryRoot.IsInBuildOutputPath` matches ancestors of the repository becomes wrong with this run and needs a correction.

## Issue goals

- **"Judged only below the repository root at every call site"**: keep. It includes `BuildConfigurationTests.cs:604`, which the issue's text does not describe.
- **"A test shows that a root lying below a `bin` or `obj` directory excludes nothing"**: change. Taken literally it is wrong, because `bin` and `obj` below such a root must stay excluded. Read it as: the directories above the root exclude nothing, and build output below the root, directly below it included, stays excluded. No visible output changes.

## Architecture findings

_None for the run._ The duplicated decision across the test projects is the cleanup the register already holds; the defect lies in one copy and does not come from the copies disagreeing.

## Follow-up candidates

_None._
