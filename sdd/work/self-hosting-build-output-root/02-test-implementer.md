Role: test implementer
Commit: 857d3fb3f8be9264e721c4ab39db9925bf230933
Verdict: tests written

The run has no implementer, so this handover also covers the change to the shared test helper and its callers. Nothing under `src/`, `squad/deferred/`, or any project file changed.

## Change

- `RepositoryRoot.IsInBuildOutputPath(repositoryRoot, path)` judges the names of the directories between the root and the file, `bin` and `obj` in any casing. All seven callers pass the root and the full path.
- `RepositoryRoot.IsInGitDirectory(repositoryRoot, path)` replaces the inline `.git` test in `FindNestedEditorConfigEntries` on the same directory names, case-sensitively as before.
- `SelfHostingSolution.EnumerateSourceFiles` passes the full path to `IsGeneratedSourceFile`, which reads only the end of the path; the local that held the relative path is gone.

## Tests

No spec covers the helper, so no test carries a requirement tag.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RepositoryRootTests.BuildOutputNameAboveTheRootExcludesNothing` (4 rows: `bin`, `obj`, `Bin`, `OBJ`) | reproduction | direct call | pass; failed before the change |
| `RepositoryRootTests.BuildOutputBelowTheRootIsExcluded` (9 rows; directly below the root and below a project, plain root and root below `bin` or `obj`) | FC-003 | direct call | pass, as before the change |
| `RepositoryRootTests.PathWithoutBuildOutputDirectoryIsNotExcluded` (5 rows; `cabin`, `binaries`, `_obj`, a file named `bin`) | FC-002, FC-003 | direct call | pass, as before the change |
| `BuildConfigurationTests.NestedEditorConfigIsReadWhenTheRootLiesBelowASkippedDirectoryName` (3 rows: `bin`, `obj`, `.git`) | reproduction, FC-016 | the real scan on a temporary root | pass; failed before the change |
| `BuildConfigurationTests.NestedEditorConfigInSkippedDirectoryIsNotRead` (7 rows; directly below the root and deeper) | FC-003 | the real scan on a temporary root | pass, as before the change |

**Watched failing.** The tests first ran against the two-argument signatures with the old substring bodies: 7 failed, 21 passed. The 7 are the rows of the two reproduction tests: `Assert.IsFalse(isBuildOutput)`, and "expected count: 1, actual count: 0" for the scan.

**The rows that passed from the start can fail.** With the substring test kept and only the path made relative (the skeptic's trap), 9 of 28 failed: every row with `bin`, `obj`, or `.git` directly below the root. That body was then discarded.

## Scenarios (bug fix)

Three worktrees of the commit above, each built with `scripts/build.sh` (0 errors): `/tmp/ti-bo/plain/Reihitsu`, `/tmp/ti-bo/bin/Reihitsu`, `/tmp/ti-bo/.git/Reihitsu`. They are removed. The results of the three were the same in every row. "Skeptic" is `01-skeptic.md`, before the change. Line endings do not matter here.

| Scenario | Surface | Result in all three | Observed before (skeptic) |
|---|---|---|---|
| Clean checkout, everything but the formatter rows, plus `SourceFileRowsCoverEveryScannedDirectoryAndSkipBuildOutput` | whole project | 443 passed, 1 failed: `WorkingDocumentsDirectoryContainsNoFiles`, expected while `sdd/work/` exists | below `bin`: 363 failed |
| The skeptic's planted violations (`.editorconfig`, `Probe.ruleset`, two `Probe.props`) | `BuildConfigurationTests` | 8 failed, as they should: the skeptic's seven silent passes and `ProjectBuildFilesLeaveCodeStyleEnforcementAndDocumentationToTheRoot`, which also reports the planted `EnforceCodeStyleInBuild` | below `bin`: the seven passed; below `.git`: three passed |
| **Bold row:** `Probe/` with `.editorconfig` (`root = true`), `Probe.csproj`, `Probe.cs`, in `bin/` and in `obj/` directly below the root | `BuildConfigurationTests`, `LineCountSelfHostingTests` | 38 passed | plain: passed; 6 failed with only the path made relative |
| `--list-tests` | whole project | the same list, compared with `cmp` | the same list |

Also run: the formatter rows of the changed files in the worktree below `bin` (18 passed, three per file), `scripts/test.sh --project architecture` (331 passed), `scripts/build.sh` in the main tree (0 warnings), `scripts/lane-check.sh tests` (confirmed).

## Not covered, and why

- One test per caller of the helper. All seven call `RepositoryRoot.IsInBuildOutputPath` (`rg -n "IsInBuildOutputPath\(" tests/Reihitsu.SelfHosting.Test`), and the signature no longer admits a path without its root. The scan that also has the `.git` test is tested itself; the others are shown only by the worktree runs above, not by a permanent test.
- The remaining formatter rows were not run below `bin`; the skeptic found them unaffected before the change, and the row list is identical.
- `BuildOutputDirectoriesTests` in `Reihitsu.ArchitectureTests` pins the same values for its own helper, not for this one.
- `IsGeneratedSourceFile` is unchanged.
- Windows was not run. The code splits what `Path.GetRelativePath` returns at the platform's separator.
- No matrix of *Matrices for every change* applies: no token, trivia, node rule, or analyzer path changes.

## Commands

```shell
scripts/test.sh --project selfhosting --filter 'FullyQualifiedName~RepositoryRootTests|FullyQualifiedName~NestedEditorConfig'
# after scripts/build.sh, which the project scans need
scripts/test.sh --no-build --project selfhosting --filter 'FullyQualifiedName!~FormatterSelfHostingTests'
```

## Follow-up candidates

_None._
