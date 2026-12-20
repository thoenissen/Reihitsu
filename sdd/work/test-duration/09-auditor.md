Role: auditor
Commit: 001886353ab51961cc239419a23eb54dfb741f23
Verdict: findings

## Scope

Full audit of head `0018863` against `origin/main` `6ad0a9e` (`git ls-remote origin refs/heads/main` gives `6ad0a9e8c889542facbfe5c5b53b2d8c615bfc68`; it is an ancestor of HEAD, so it is merged). The checkout is HEAD with a clean tree. The diff is what handovers 01–08 describe: `scripts/test.sh`, `scripts/README.md`, `.github/workflows/SonarCloud.yml`, the new `.github/workflows/CostTests.yml`, `HostMetadataReferences.cs`, `TimingLogFixture.cs`, `[TestCategory("Cost")]` added to 11 classes and nothing else in them (checked with `git diff`), and the new tests `CostTestCategoryTests`, `TestScriptProjectSelectionTests` (2 tests), `HostMetadataReferencesTests`, and `TestScriptCostSelectionTests`. `src/` is unchanged. `scripts/lane-check.sh tooling` says `LANE CHECK: confirmed — claimed tooling, diff needs tooling`.

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

Issue thoenissen/Reihitsu#2342 (`agent-filed`, no comments). Check 1, step by step:
- step 1, profile: `01-implementer-profile.md`;
- step 2, share what can be shared: `HostMetadataReferences` (decision 2a);
- step 3, move tests out of the default run: the `Cost` category, `--project cost`, `CostTests.yml`, the SonarCloud filter (decisions 2b, 3, 5). `scripts/README.md`, *The default test run*, is still the one statement of the default run.
- step 4, figures before and after in the PR: this is the lead's job at publishing (decision 2c). It is still open on the worklist and cannot be checked yet.
- The issue's CI target (≤ 11 min) is not measured locally. The PR's CI shows it.

Run for one suspicion, which bears on the README's focused-run statement: `SQUAD_ROLE=auditor REIHITSU_TIMING_LOG=… scripts/test.sh --no-install --no-build --project cost --filter "FullyQualifiedName~TargetAttributePlacementCodeFixProviderBaseCostTests"`. It exited 0. The analyzer project passed 1 test. The formatter project printed `No test matches the given testcase filter` and still exited 0, and its timing line reads `result=success passed=-`. So a filter that matches no test in one project does not fail a `cost` run, as `scripts/README.md`, *The cost tests*, states.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `scripts/test.sh` (the `all)` branch's `category_filter`), `.github/workflows/SonarCloud.yml` (the loop's `--filter TestCategory!=Cost`), `tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs` (`[DataRow]`s and `CostCategoryHoldsExactlyTheSerialCostClasses`, which read only two assemblies) | FC-001, FC-016 | – | new mechanism | Three places use the category, and each covers a different set of projects. The exclusion covers all 7 projects of the default run and all 6 of the SonarCloud loop. The `cost` selection covers only `Reihitsu.Analyzer.Test` and `Reihitsu.Formatter.Test`. The guard that keeps the category correct inspects only those same two assemblies. So a `[TestCategory("Cost")]` test in `Reihitsu.Core.Test`, `Reihitsu.Cli.Test`, `Reihitsu.Tooling.Test`, `Reihitsu.Playground.Test`, or `Reihitsu.ArchitectureTests` runs nowhere in CI, and nothing reports it: the default run and SonarCloud drop it, `--project cost` never loads its project, and `build.yml` runs only the architecture project. Only a local `--project core` (or `cli`, …) would still run it. Example: `[TestMethod, TestCategory("Cost")] public void X()` in `Reihitsu.Cli.Test`, where `[DoNotParallelize]` end-to-end tests already exist (`AGENTS.md`). No such test exists today, so this is a gap in the new mechanism, not a current loss. The two cost projects themselves are covered correctly: the default run excludes the category there, `cost` selects it, and the guard covers both. | Make the guard cover the same span as the exclusion. For example, add a test to `CostTestCategoryTests` asserting that no test of the other solution test assemblies is in the `Cost` category. The alternative is to make `cost` select from every project the exclusion applies to. |
| 2 | low | `tests/Reihitsu.ArchitectureTests/General/TestScriptProjectSelectionTests.cs`, `CostWorkflowRunsTheCostSelectionOnEveryPullRequest`, pattern `(?m)(^\s+pull_request\s*:|\bpull_request\b)` | – | – | PR-introduced | The first alternative is dead: every text it matches is also matched by `\bpull_request\b`, so the assertion is exactly "the trigger block contains the word `pull_request`" | Keep one alternative. If the intent was a `pull_request` key, keep the key form `^\s+pull_request\s*:` and add the inline form of `on: [push, pull_request]` explicitly |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which tests the default run, `analyzer`, and `formatter` leave out | `TestCategory!=Cost` on all 7 projects of `all)` and on the `analyzer)` and `formatter)` branches | `cost)` selects `TestCategory=Cost` in 2 projects; `CostTestCategoryTests` inspects 2 assemblies; SonarCloud excludes in 6 projects | The exclusion covers more projects than the selection and the guard | finding #1 |
| A caller filter combined with the category | `(X)&<category>` when both are set; either one alone otherwise | VSTest gives `&` higher precedence than `\|`, so the parentheses keep `A\|B` whole; `CallerFilterIsCombinedWith*` tests exactly that shape | agree | holds |
| Timing scope `full`/`focused` | the caller's `--filter` only | `TestScriptTimingLogTests.DefaultRunAppendsOneLinePerTestProject`, `FilteredRunIsRecordedAsFocused`, `CostSelectionIsRecordedAsAFullRunPerProject` | agree | holds |
| Where the filter goes relative to the run-settings separator `--` | `filter_arguments` come before `test_arguments`, including the `--` that `test.sh` adds itself for `GLIBC_TUNABLES` | `FilterPrecedesTheRunSettingsSeparator` (analyzer, cost) | agree | holds |
| "Runs serially" in `CostTestCategoryTests.RunsSerially` | `[DoNotParallelize]` on the method or its reflected class, inherited | MSTest's scheduling honors the same two places; no assembly-level `DoNotParallelize` exists (`rg`) | agree | holds |
| "Is a cost test" in `IsCostTest` | `TestCategoryBaseAttribute` on the method or its reflected class (this includes `RequirementAttribute`, whose IDs never equal `Cost`) | VSTest's `TestCategory` property, which MSTest also fills from assembly-level categories; none exist (`rg TestCategory`) | agree on the current tree | holds |
| The cost workflow runs on pull requests | the `on:` block, via `TriggerBlock` | the workflow's own `on:` | agree; dead alternative, see #2 | low |
| SonarCloud loop leaves the category out | every `dotnet test` line inside the `for … done` body | the fork path, `scripts/test.sh --no-install --no-build`, which is covered by `DefaultRunLeavesTheCostCategoryOutOfEveryProject` | agree | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| The default run's category exclusion | `scripts/test.sh` (`cost_exclusion`) and the literal in `.github/workflows/SonarCloud.yml`; the test constants in `TestScriptCostSelectionTests` and `TestScriptProjectSelectionTests` | Two owners. That fits the pattern already on `main`: the Sonar loop has its own project list, which `TestScriptProjectSelectionTests` pins. Parity is proven by `SonarCloudTestLoopLeavesOutTheCostCategory`. Holds. |
| The projects that hold cost tests | `test.sh` `cost)` branch; `CostTestCategoryTests` (the `DataRow`s and `CostCategoryHoldsExactlyTheSerialCostClasses`); `TestScriptCostSelectionTests._costProjects`; `scripts/README.md` | They agree with each other, and the tooling test pins `test.sh`. The `CostTestCategoryTests` list and the `test.sh` list are not tied together, which is part of finding #1. |
| The cost class list | `CostTestCategoryTests._expectedCostClasses` only | one owner |
| The host reference set | `HostMetadataReferences` (owner); private copies at `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs:777` and `src/Reihitsu.Tooling/FixtureRunner.cs:594` | Both copies are on `main` and the diff leaves them unchanged. They are recorded as a cleanup in `00-lead.md`. No new owner. |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `CostTestCategoryTests.EverySerialTestIsInTheCostCategory` (Analyzer, Formatter) | In these two assemblies, every serial test is in `Cost` | A `[DoNotParallelize]` test without the category | reflection | Strong for these two assemblies. The other assemblies are finding #1. |
| `CostTestCategoryTests.EveryCostTestRunsSerially` | A `Cost` test is serial | A `Cost` test without `[DoNotParallelize]` | reflection | adequate |
| `CostTestCategoryTests.CostCategoryHoldsExactlyTheSerialCostClasses` | The category holds exactly the 11 classes, and all of their tests | A missing or extra class; one test of a class left out | reflection, `AreSequenceEqual` in any order | adequate |
| `TestScriptProjectSelectionTests.SonarCloudTestLoopLeavesOutTheCostCategory` | Every `dotnet test` call of the loop carries the exclusion | A call without `--filter TestCategory!=Cost` | regex over the workflow text | Adequate. It asserts that at least one call exists, so an empty match cannot pass. |
| `TestScriptProjectSelectionTests.CostWorkflowRunsTheCostSelectionOnEveryPullRequest` | Exactly one workflow runs `--project cost`; it is its own workflow, runs on `pull_request`, and builds before `--no-build` | A second workflow, the selection inside SonarCloud or SelfHosting, no `pull_request`, no build step | regex | adequate; the trigger regex has a dead alternative (#2) |
| `TestScriptCostSelectionTests.DefaultRunLeavesTheCostCategoryOutOfEveryProject` | 7 projects in order, each with exactly `TestCategory!=Cost` | A missing filter, a changed project order, two `--filter`s | recorded stand-in arguments, exact string | adequate |
| `…ProjectSelectionHoldingCostTestsLeavesThemOut` (analyzer, formatter) | One invocation with the exclusion | no filter | same | adequate |
| `…CallerFilterIsCombinedWithTheCostExclusion` / `…WithTheCostSelection` | `(A\|B)&<category>` exactly | A combination without parentheses, or the caller filter alone | same; the caller filter has an alternative, so missing parentheses would show | adequate (FC-003: covers both with and without a caller filter) |
| `…CostSelectionRunsOnlyTheCostCategory` | Analyzer then Formatter, each with `TestCategory=Cost` | wrong projects, order, or filter | same | adequate |
| `…FilterPrecedesTheRunSettingsSeparator` (analyzer, cost) | The `--filter` index is below the `--` index, and the run setting stays after `--` | the filter after `--` | same | adequate |
| `…CostSelectionIsRecordedAsAFullRunPerProject` | One `full` timing line per cost project | `focused`, or one line | timing log | adequate |
| `HostMetadataReferencesTests.CreateReturnsTheSameReferenceInstancesOnEveryCall` | Same instances, in the same order | A new instance at any index | `AreSame` per index | adequate |
| `HostMetadataReferencesTests.WriteIntoTheReturnedSetLeavesTheNextCallUnchanged` | A write into one caller's array does not reach the next caller | The next call's index 0 holds the replacement | `Display` comparison; the replacement's `Display` is the last path, which differs from the first | Adequate. The handover records that it was watched failing on a shared-array edit. |
| `HostMetadataReferencesTests.CreateReturnsOneFileReferencePerTrustedPlatformAssembly` | One file reference per path, in order | a missing, extra, or reordered reference | `AreSequenceEqual` on `FilePath` | adequate |

## Failure classes dismissed
- FC-004, FC-005, FC-019, FC-020, FC-021 (trivia and directives); FC-006, FC-022–FC-029, FC-036, FC-045 (rewrites and semantics); FC-007–FC-009, FC-018, FC-030 (code fixes); FC-010–FC-014 (formatter stability); FC-038–FC-043 (unsupported shapes); FC-044: no production code changes (`git diff --shortstat 6ad0a9e HEAD -- src` is empty). The 11 cost classes gain only an attribute line.
- FC-002: the change has no requirement qualifier. The categories `!=`/`=` are explicit conditions.
- FC-003: both sides are tested, with and without a caller filter and with exclusion and selection. The other named selections, which take no category, are untested; see *Hints*.
- FC-015: see *Policy ownership*. The second owner of the exclusion is pinned by a test.
- FC-017: see *Assertion adequacy*.
- FC-031: every changed summary and comment matches its code. I checked the `HostMetadataReferences.Create` summary and the field summary, the `FakeDotnetScript` summary against the script, the `test.sh` header and the scope comment, and the `SonarCloud.yml` and `CostTests.yml` comments. The class summary of `HostMetadataReferences` ("one owner of the host reference set") still holds.
- FC-032: the cleaner's Release build is from the merged tree (6a3fa38). Only `sdd/work` changed after it. My focused `cost` run ran against that build, after the merge, and shows that the merged `test.sh` runs both projects with the category filter.
- FC-033, FC-034, FC-035: the stand-in records the real argument vector. The expected filter strings are the contract of `02-test-implementer.md`, written before `test.sh` changed (they failed at 0b269c1), not copied from the code.
- FC-037: not text-only. This is a full audit, so no proof is claimed.
- FC-046: no code on the analyzer path changes. The shared references take a per-call constant (about 115 ms) out of both input sizes a cost ratio compares, so the ratio can only move toward the true value. In `ParameterListLayoutCodeFixCostTests`, `HostMetadataReferences.Create()` runs in `CreateInputAsync`, while the input is prepared. All 33 + 26 cost tests passed after the change (03, 04).
- The race on first use of `Lazy<T>`: the default mode is `ExecutionAndPublication`, which is thread-safe, and an exception is cached as before, when every call threw.

## Architecture findings
_None._ Finding #1 is a narrower guard than the decision it protects, inside one new mechanism. It is not two components owning one decision, and it does not repeat an earlier audit.

## Hints
- `scripts/README.md`, *The cost tests*, says "The other named selections pass a caller's filter unchanged". No test pins that (the test implementer left it open, 02). A `--project core --filter X` row in `TestScriptCostSelectionTests` would pin it.
- `TimingLogFixture.ReadDotnetInvocationsAsync` uses `TrimEnd(ArgumentSeparator)`, which removes every trailing separator. An invocation whose last argument is the empty string would lose that argument. No test passes one.
- Until now, the cost tests also ran under SonarCloud's coverage instrumentation. `sdd/changes/2026-12/squad-intake-and-failure-class-matrices.md` records a quadratic path that failed a time-bounded test only under CI coverage. In `CostTests.yml` they run uninstrumented, on a runner of their own. The issue accepts the move (its *Risk* section), but the lead may want to say in the PR that the instrumented load is gone.
- Whether `CostTests` has to become a required status check depends on branch protection, which the repository does not show. This is for the lead or the maintainer.
- A focused `--project analyzer|formatter --filter` run that matches only a cost test exits 0 and logs `passed=-`, without failing. Decision 6 already took this into account. `scripts/README.md` states it.

## Follow-up candidates
_None._ The private copies of the host reference set are already in `00-lead.md` as a cleanup.
