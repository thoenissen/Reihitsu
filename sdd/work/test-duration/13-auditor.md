Role: auditor
Commit: 2ef1305892034ae8f48b19018dd01921b9642f93
Verdict: pass

## Scope

This audits only the delta of repair round 1, `0018863..2ef1305`. Head is `2ef1305`; `origin/main` is `6ad0a9e`, an ancestor of HEAD, so main is merged. The checkout is HEAD and the tree is clean. The repair diff matches handovers 10–12. Its code paths are `tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs`, `tests/Reihitsu.ArchitectureTests/General/TestScriptProjectSelectionTests.cs`, and one `ProjectReference` in `tests/Reihitsu.ArchitectureTests/Reihitsu.ArchitectureTests.csproj`. Everything else is under `sdd/work/`. `src/`, `scripts/`, the workflows, and `scripts/README.md` are unchanged by the repair, so scope did not grow and no spec changed. `scripts/lane-check.sh tooling` prints `LANE CHECK: confirmed — claimed tooling, diff needs tooling`. Only `sdd/work` changed after `4830fcf`, so the cleaner's Release build and focused run (16 passed) and the spec checker's architecture run (311 passed) were taken on the audited code. I reused them and ran no `build.sh` or `test.sh`, so I added no timing-log line.

I ran one check outside the repository, in a throwaway console in `/tmp` that reflects over `MSTest.TestFramework` 4.5.3. It shows that `TestCategoryAttribute` and `TestCategoryBaseAttribute` are `AttributeUsage(Assembly, Class, Method)`. The new assembly-level branch of `IsCostTest` is therefore live code, not a dead branch.

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Decision 7 classifies #1 as PR-introduced; that does not change the status of either finding.

Previous findings:
- **#1 — closed.** The exclusion covers every project of the `all)` branch (7 projects), the `analyzer)` and `formatter)` branches, and the SonarCloud loop. The loop is the solution's test projects minus the architecture and self-hosting projects, which `SonarCloudTestLoopRunsEverySolutionTestProjectExceptArchitecture` pins, so it is a subset of `all)`. The guard now covers this whole span:
  - The 2 cost assemblies get the serial-equals-`Cost` guards.
  - Every other `all)` project, read from the script, gets the none-in-`Cost` guard. Those are the 5 members the finding named: Core.Test, Cli.Test, Tooling.Test, Playground.Test, and ArchitectureTests.
  - `CostAssembliesAreTheProjectsOfTheCostSelection` ties the guard's list to `cost)`.
  - A project later added to `all)` joins the guard automatically. If ArchitectureTests does not reference it, `Assembly.Load` throws and the guard fails loudly instead of passing.
  - None of the 5 members still fails, and the assembly-level category is now covered as well.
- **#2 — closed.** `RunsOnPullRequests` replaces the dead alternative. I traced it against `CostTests.yml`: the block form has `pull_request:` at the block's top indentation, so it returns true. On the inputs I traced, its errors only fail the test and never pass it falsely:
  - A commented-out `# pull_request:` line, a key nested deeper, and `[push, pull_request_target]` are all rejected.
  - `[pull_request_target, pull_request]` is accepted, which is correct.
  - A block-sequence or flow-mapping trigger is rejected. That is a false negative, so it fails the test rather than hiding a missing trigger.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_N/A — no new finding in the repair._

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which projects may hold `Cost` tests | Guards: `_costAssemblies` (serial ⇔ `Cost`); `all)` minus `_costAssemblies` (no `Cost`) | Exclusion: `all)`, `analyzer)`, `formatter)`, SonarCloud loop (⊆ `all)`); selection: `cost)` | The union of the guard spans equals the exclusion span. `cost)` equals `_costAssemblies`, pinned. | holds (closes #1) |
| "Is a cost test" (`IsCostTest`) | Category on the method or its reflected class (inherited), plus assembly-level category of the reflected type's assembly | VSTest/MSTest category: method, class, and assembly (`AttributeUsage` checked) | agree | holds |
| The `cost)` / `all)` branch text (`BranchBody`) | `(?ms)^\s*<name>\)\s*\r?\n … ^\s*;;\s*$` | `test.sh` lines 116–130. `cost)` and `all)` occur once each at a line start (`grep`). | agree | holds |
| Project → assembly name (`AssemblyNames`) | The quoted `tests/<dir>/<name>.csproj`, mapped to the file name | No test csproj sets `<AssemblyName>` (`grep`) | agree | holds |
| The cost workflow runs on pull requests (`RunsOnPullRequests`) | Inline `on:` value without its comment, or a key at the first non-comment indentation of the block | `CostTests.yml` `on:` block | agree; every error traced is a false negative | holds (closes #2) |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The projects that hold cost tests | `test.sh` `cost)`; `CostTestCategoryTests._costAssemblies`; `TestScriptCostSelectionTests._costProjects` (Tooling.Test); `scripts/README.md` | `_costAssemblies` is now pinned to `cost)` by `CostAssembliesAreTheProjectsOfTheCostSelection`. The Tooling.Test copy pins the script's argument vector. The first audit's unlinked pair is now linked. Holds. |
| Parsing a project-selection branch of `test.sh` | `CostTestCategoryTests.BranchBody` / `AssemblyNames` (new); `TestScriptProjectSelectionTests.AllBranchBody` / `ProjectPaths` and the same regex inline in `ShellAllIncludesEverySolutionTestProjectExceptSelfHosting` | The repair adds a third copy of the branch regex and a second project-path extractor. They agree on the current tree. The extractors differ only in that `ProjectPaths` requires the `tests/Reihitsu.` prefix. Every structural change of `test.sh` makes both fail loudly. This is a duplicate without a defect, so it is a cleanup (*Follow-up candidates*), not a finding. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CostTestCategoryTests.NoTestOutsideTheCostSelectionIsInTheCostCategory` | No test of an `all)` project outside `cost)` is in `Cost` (method, class, or assembly category) | A `Cost` test in Core/Cli/Tooling/Playground/ArchitectureTests | Reflection over assemblies named by the script. `IsNotEmpty` on the project list, and `TestMethods` asserts non-empty per assembly, so an empty parse cannot pass. | Adequate. It was watched failing on Cli.Test and Playground.Test (10). |
| `CostTestCategoryTests.CostAssembliesAreTheProjectsOfTheCostSelection` | `cost)` selects exactly `_costAssemblies` | A project added to or removed from either side | `AreSequenceEqual` in any order; `AssemblyNames` asserts non-empty | Adequate. It was watched failing with Core.Test added to `cost)` (10). |
| `EverySerialTestIsInTheCostCategory`, `EveryCostTestRunsSerially` (data source now `[DynamicData]`) | Unchanged from audit 1 | Unchanged | 2 rows from `_costAssemblies` | Adequate; the same 2 rows as the former `DataRow`s |
| `CostCategoryHoldsExactlyTheSerialCostClasses` (reads `_costAssemblies`) | Unchanged | Unchanged | Unchanged | adequate |
| `TestScriptProjectSelectionTests.CostWorkflowRunsTheCostSelectionOnEveryPullRequest` (trigger check) | The cost workflow has a real `pull_request` trigger | The trigger commented out, nested, or replaced by `pull_request_target` | `RunsOnPullRequests` | Adequate. The commented-out case was watched failing; the old check passed it (10). |

## Failure classes dismissed
- FC-004–FC-014, FC-018–FC-030, FC-036, FC-038–FC-045 apply to production code, and the repair changes none. `src/` is untouched, as in audit 1.
- FC-046: no analyzer-path code changes. The new guards are reflection over test assemblies in the architecture project.
- FC-001, FC-002, FC-016: see *Guard scope*. #1's span mismatch is closed for every member, and the assembly-level category qualifier is now an explicit condition.
- FC-003: the trigger check is tested on both sides: an accepted inline form and a rejected `pull_request_target` (watched, 10). The category guards are tested by watched failures on each side.
- FC-015: see *Policy ownership*. The duplicate branch parse is a cleanup.
- FC-017: see *Assertion adequacy*.
- FC-031: I checked every changed summary and comment against its code: the class summary, `_costAssemblies`, `CostAssemblies`, both new tests, `IsCostTest`, `BranchBody`, `AssemblyNames`, and `RunsOnPullRequests`. All describe the new code. See *Hints* for one broad phrase. No `TODO`, no commented-out code, no tracker number.
- FC-032: the build and the test runs I reused are on the audited code (`4830fcf..HEAD` touches only `sdd/work`).
- FC-033, FC-034, FC-035: the guards read the real `test.sh` and real assemblies. The expected values are the script's own lists, not copied from a patched tree.
- FC-037: this is not a text-only shape. It is a delta audit of compiled test code.

## Architecture findings
_None._ #1 is closed, and the repair raises no new finding that could repeat its class.

## Hints
- `scripts/README.md`, *The cost tests*, says `CostTestCategoryTests` "keeps the category equal to the serial tests of the two projects". That still holds. It does not mention that the guard now also keeps the category out of every other default-run project. The statement is incomplete but not false, so it is not a finding.
- The summary of `CostAssembliesAreTheProjectsOfTheCostSelection` ends "so the guards above inspect every project whose cost tests run anywhere". A `Cost` test in `Reihitsu.SelfHosting.Test` would run, in the self-hosting workflow without a category filter, and no guard inspects it. The test implementer states this scope in 10. Whether the phrase overstates it depends on reading "cost tests" as the cost selection's tests.
- `Reihitsu.ArchitectureTests` now references `Reihitsu.Playground.Test` and through it the Blazor WebAssembly `Reihitsu.Playground`. A `scripts/test.sh --project architecture` run without a prior solution build therefore also builds the Playground; that is the validator's build-free case and a docs-lane run. CI is unaffected, because `build.yml` builds the solution first. I did not measure the added build time.
- Audit 1's hint stands: no test pins that `--project core --filter X` passes the caller filter unchanged. The repair did not address it, and it did not have to.

## Follow-up candidates
- Cleanup, for the deferred register (`squad/findings.md`, *Architecture findings*, *Cleanups are not follow-up issues*): the `test.sh` project-selection branch is parsed in three places with the same regex (`CostTestCategoryTests.BranchBody`, `TestScriptProjectSelectionTests.AllBranchBody`, and inline in `ShellAllIncludesEverySolutionTestProjectExceptSelfHosting`). Project paths are extracted in two places (`CostTestCategoryTests.AssemblyNames`, `TestScriptProjectSelectionTests.ProjectPaths`). Both classes are in `tests/Reihitsu.ArchitectureTests/General/`. The copies agree on the current tree; this is test tooling with no user-code effect.
