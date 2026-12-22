Role: auditor
Commit: bfccb17e93d148c0a9a4da3839c3d7120e1aff27
Verdict: pass, text cleanup

## Scope
Full audit of `bfccb17` against `origin/main` cbf45cd74522003103ca1dd8b9a46cebffa2b6fe.

`git ls-remote` gave cbf45cd at the start, and that base is merged. At the end of the audit it gave b5c9111ea72998f47b2c8db93790671a4ecf4732: one new commit (formatter, its tests and documents). It shares no changed path with this run, changes no script, workflow, project file, `src/Reihitsu.Cli`, or tooling-test file, and `git merge-tree` merges it without a conflict. So this is no state mismatch, but the branch is now one commit behind.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | low | `scripts/README.md:7` | FC-031 | – | PR-introduced | The new paragraph says that scripts that build `src/Reihitsu.Cli` "can run at the same time without failing on a package file another one is writing". `build.sh` builds that project and also `src/Reihitsu.Analyzer.Package`, whose package it still writes. With an outdated `Reihitsu.Analyzer.1.8.0.nupkg` held by `flock`, `build.sh` exits with 1: `The process cannot access the file '.../Reihitsu.Analyzer.1.8.0.nupkg' because it is being used by another process`. The paragraph names the shared compiled files as the only remaining collision. | Limit the sentence to the CLI package, and name the analyzer package, which only `build.sh` writes, as a remaining collision. |

Why this is text cleanup: finding 1 is one sentence in a Markdown file. It reaches no compiled behavior, diagnostic, or rule metadata.

The members of finding 1's class are the eight scripts: `build.sh` fails on the analyzer package; the other seven never build that project, so the sentence holds for them.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| `GeneratePackageOnBuild` in `Reihitsu.Cli.csproj` | `GenerateCliPackageOnBuild` is not `false`. Evaluated: unset and empty give `true`; `false` and `False` give `false` | `REIHITSU_BUILD_PROPERTIES` in `scripts/lib/dotnet-env.sh`; the plain `dotnet build -c Release` of `release.yml` | yes: all 10 `dotnet` commands of the eight scripts pass the array, the workflow passes nothing | ok |
| Which scripts pass the array | every `dotnet run`, `build`, and `test` under `scripts/` | the `#:project` lines of the apps | yes: `benchmark.sh` and `verify-text-only.sh` run apps without `#:project` | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Scripts write no CLI package | `scripts/lib/dotnet-env.sh` sets the property, `Reihitsu.Cli.csproj` reads it; no other place names it except `scripts/README.md` | one owner |
| Locating `dotnet` in the tooling tests | `RepositoryScriptRunner.FindDotnet`; the private copy in `TextOnlyProofFixture` is gone | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ScriptLockedCliPackageTests.ScriptSucceedsWhileTheCliPackageIsLocked` (8 rows) | no script writes the CLI package | a script that writes it meets the lock and exits with a nonzero code; all 8 rows failed before the change | `RepositoryScriptRunner`, real lock, real build | adequate; see hint 1 |
| `ReleaseWorkflowCliPackageTests.ReleaseWorkflowWritesTheCliPackageWhereItPublishesItFrom` | the workflow's own build command writes the package to a path every push pattern matches | the property off by default, passed as `false` in the workflow, or a changed output path or pattern; it failed with packing off | `CliProjectProperties` evaluates the real project | adequate; the real release build is check 2 of the implementer |

## Failure classes dismissed
- FC-001, FC-002, FC-003, FC-015: checked in the two tables above; both sides of the condition were evaluated.
- FC-016: the sibling hazard is the analyzer package. It is pre-existing, outside the issue's *Done when*, and recorded as a follow-up; see hint 2.
- FC-017, FC-033, FC-034, FC-035: see *Assertion adequacy*. The test locks the issue's own file, and no expected value comes from the changed code.
- FC-032: the project file change alters packing only, not compiled output.
- FC-031: the changed comments and XML documentation describe the new code; finding 1 is the one exception.
- FC-037: no text-only claim is made.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-046: no analyzer, code fix, formatter, CLI source, or syntax handling changes.

Checks 9 to 12: no edit outside the scope; no test of a visible surface or rule page changes; no special case and no structural cause.

Run for this audit, because `test.sh`, `build.sh`, and `trace.sh` changed their command lines and no earlier role ran the other script tests: `scripts/test.sh --project tooling --filter "FullyQualifiedName~Script&FullyQualifiedName!~ScriptLockedCliPackageTests"`: 77 passed, 0 failed.

## Architecture findings
_None._

## Hints
1. `ScriptLockedCliPackageTests` depends on the project taking `PackageOutputPath` from the environment. If a project or props file sets that property one day, all 8 rows pass without testing anything. An assertion that the evaluated output path is the fixture's directory would show it. Nothing sets it today.
2. Decision 2 in `00-lead.md` calls both collisions "another mechanism than the locked CLI package". That fits MSB3030, but the analyzer package has the same mechanism: `GeneratePackageOnBuild` and a locked `.nupkg`. The implementer saw no failure in 84 parallel runs. The decision can stand; its reason should be corrected in the follow-up's text.
3. `ReleaseWorkflowCliPackageTests` evaluates a `dotnet pack` command through `dotnet build`, whose default configuration is Debug, while `dotnet pack` defaults to Release. A workflow with `dotnet pack` and no `-c` would fail the test wrongly. Traced, not run; the workflow has no such command.
4. Two of the new rows build in Release inside the test run. In the SonarCloud workflow that happens under `dotnet-coverage`, which measures `bin/Release` modules. I expect no effect, since the builds are deterministic, but could not run it here; that check's first CI run shows it.

## Follow-up candidates
Both are already in `00-lead.md`. New fact for the analyzer package: I repeated the locked-package failure of `build.sh` (finding 1). Tooling, so not filtered.
