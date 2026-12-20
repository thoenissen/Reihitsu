Role: test implementer
Commit: 93ed8c5
Verdict: tests written

Repair round 1, for audit findings #1 and #2 (`09-auditor.md`; decision 7 classifies #1 as PR-introduced). My prompt carried no intended fix, suspected cause, or hoped-for verdict. The auditor's suggested changes were treated as suggestions; the repair below is derived from the findings. No production code, script, or workflow changed.

## Repair

**#1 — the guard's span now equals the exclusion's span** (`tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs`):

- The cost assemblies are one array, `_costAssemblies` (Analyzer.Test, Formatter.Test). `EverySerialTestIsInTheCostCategory` and `EveryCostTestRunsSerially` take it through `[DynamicData]`, and `CostCategoryHoldsExactlyTheSerialCostClasses` reads it. Before, these were two `DataRow`s and a separate literal pair.
- New `CostAssembliesAreTheProjectsOfTheCostSelection`: the `cost)` branch of `scripts/test.sh`, mapped to assembly names, equals `_costAssemblies`. This links the guard's list to the `test.sh` list. The auditor's *Policy ownership* row noted that nothing linked them.
- New `NoTestOutsideTheCostSelectionIsInTheCostCategory`: every project in the `all)` branch of `scripts/test.sh` that is not in the cost selection is loaded by reflection, and none of its tests may be in `Cost`. Today that is Core.Test, Cli.Test, ArchitectureTests, Tooling.Test, and Playground.Test. The list is read from the script, not copied. `ShellAllIncludesEverySolutionTestProjectExceptSelfHosting` already ties the `all)` branch to the solution, so a new test project joins the guard on its own. The SonarCloud loop is a subset of `all)`. SelfHosting is outside the exclusion, so it is outside the guard.
- `IsCostTest` now also counts assembly-level categories (`[assembly: TestCategory("Cost")]`), which VSTest applies to every test. It applies to all three guards.
- `tests/Reihitsu.ArchitectureTests/Reihitsu.ArchitectureTests.csproj` gains a `ProjectReference` to `Reihitsu.Playground.Test`, so the guard can `Assembly.Load` it the same way it loads the other test assemblies, which the project already references. The build had no warnings. The whole architecture project passes (311).

**#2 — the pull-request trigger check** (`tests/Reihitsu.ArchitectureTests/General/TestScriptProjectSelectionTests.cs`): `TriggerBlock` plus the regex with the dead alternative is replaced by `RunsOnPullRequests`. It accepts either of two forms. The first is an inline `on:` value that is `pull_request` or a flow sequence holding it. The second is a `pull_request:` key at the top indentation of the block below `on:`. It no longer accepts any occurrence of the word, so a commented-out `# pull_request:` line, a deeper-nested key, or `pull_request_target` no longer counts.

## Watched failing (throwaway edits, all reverted; `git status` clean apart from the commit)

| Throwaway edit | Test | Result |
|---|---|---|
| `[TestCategory("Cost")]` on `Reihitsu.Cli.Test.Unit.ProgramTests.ParseArgumentsNoArgumentsReturnsEmptyPaths` and on `Reihitsu.Playground.Test.NullCharacterTests.NullCharacterTypedIntoTheInputIsKeptInTheCopy` | `NoTestOutsideTheCostSelectionIsInTheCostCategory` | failed, naming both tests |
| Core.Test added to the `cost)` branch of `scripts/test.sh` | `CostAssembliesAreTheProjectsOfTheCostSelection` | failed: "The cost selection of scripts/test.sh and the cost assemblies of this guard differ." |
| `  pull_request:` commented out in `CostTests.yml` | `CostWorkflowRunsTheCostSelectionOnEveryPullRequest` | failed: "CostTests.yml does not run on pull requests." The old pattern matches the commented-out block, checked with the same regex in Python, so the old check would have passed. |
| `on: [push, pull_request] # inline` | same | passed (the inline form is accepted) |
| `on: [push, pull_request_target]` | same | failed |

All three failures happened in one run with 13 passed and 3 failed. Every other guard of both classes stayed green.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CostTestCategoryTests.CostAssembliesAreTheProjectsOfTheCostSelection` (new) | FC-016 | reads `scripts/test.sh` | pass |
| `CostTestCategoryTests.NoTestOutsideTheCostSelectionIsInTheCostCategory` (new) | FC-001, FC-016 | reflection over the `all)` projects outside `cost)` | pass |
| `CostTestCategoryTests.EverySerialTestIsInTheCostCategory`, `EveryCostTestRunsSerially` (data source changed) | – | reflection | pass (2 rows each) |
| `CostTestCategoryTests.CostCategoryHoldsExactlyTheSerialCostClasses` (reads `_costAssemblies`) | – | reflection | pass |
| `TestScriptProjectSelectionTests.CostWorkflowRunsTheCostSelectionOnEveryPullRequest` (trigger check strengthened) | – | regex over the workflow | pass |

## Not covered, and why
- The auditor's alternative fix for #1, making `--project cost` select the category in every project, would change `scripts/test.sh`. That is outside the tests and was not needed, because the guard now covers the whole span.
- `Reihitsu.SelfHosting.Test` is not inspected. It is outside the default run and outside the SonarCloud exclusion, and its workflow runs it without a category filter, so a `Cost` test there would still run.
- A block-sequence trigger (`on:` followed by `- pull_request`) is not accepted. No workflow uses it, and it makes the check fail, so it cannot hide a missing trigger.

## Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-duration/timing.log scripts/test.sh --project architecture --filter "FullyQualifiedName~CostTestCategoryTests|FullyQualifiedName~TestScriptProjectSelectionTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-duration/timing.log scripts/test.sh --project architecture
```
Every run is recorded in `timing.log` (7 lines from this pass, from 11:17:54Z to 11:20:06Z; one throwaway run stopped at a build error, RH5514 on the throwaway attribute list).

## Follow-up candidates
_None._
