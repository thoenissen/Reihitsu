Role: test implementer
Commit: 9d3c7e9
Verdict: tests written

Lane tooling; no spec, so no test carries a `[Requirement]` tag. The prompt carried no intended fix or verdict to ignore. Goals from `00-lead.md` *Decisions taken* rows 2 and 3.

## Contract the tests fix

Where the decisions left a detail open, the tests fix it as follows, so the implementer works against one contract (the lead may overrule any line; each is internal tooling, nothing visible):

- Category name: `Cost`, given by any `TestCategoryBaseAttribute` (for example `[TestCategory("Cost")]`) on the class or on each test method.
- `scripts/test.sh` passes `--filter "TestCategory!=Cost"` to every project of the default run (`all`) and to `--project analyzer` and `--project formatter`. Reason for the two named selections: the issue's measure is a full `Reihitsu.Analyzer.Test` run, and the profile's 414 s figure was taken with the cost tests left out.
- `scripts/test.sh --project cost` runs `Reihitsu.Analyzer.Test` and then `Reihitsu.Formatter.Test` with `--filter "TestCategory=Cost"`.
- A caller's `--filter X` is combined as `(X)&TestCategory!=Cost`, or as `(X)&TestCategory=Cost` under `cost`, exactly in that form.
- The filter stays in front of the `--` run-settings separator.
- A `cost` run without a caller filter is logged with scope `full`, one timing line per project.
- The SonarCloud loop's `dotnet test` call carries `--filter TestCategory!=Cost` (quoted or unquoted, escaped quotes allowed). The tests read this literal, not a shell variable.
- Exactly one workflow file under `.github/workflows/` runs `scripts/test.sh … --project cost`. It is neither `SonarCloud.yml` nor `SelfHosting.yml`, its `on:` names `pull_request`, and it builds before the test call when that call has `--no-build`.
- `HostMetadataReferences.Create()` returns the same reference instances on every call. A caller who writes into the returned set leaves the next call's set unchanged. Either type works: an immutable type, where a write throws `NotSupportedException`, or a fresh copy per call.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Reihitsu.ArchitectureTests.General.CostTestCategoryTests.EverySerialTestIsInTheCostCategory` (Analyzer, Formatter rows) | — (goal b) | reflection over the test assemblies | fails: 33 analyzer and 26 formatter serial tests are not in `Cost` |
| `…CostTestCategoryTests.EveryCostTestRunsSerially` (2 rows) | — (guard: the cost tests stay serial) | reflection | passes; no test is in `Cost` yet. It is a guard, so it was not watched failing |
| `…CostTestCategoryTests.CostCategoryHoldsExactlyTheSerialCostClasses` | — (goal b: the 11 classes; the precheck classes stay) | reflection | fails: 11 classes missing |
| `Reihitsu.ArchitectureTests.General.TestScriptProjectSelectionTests.SonarCloudTestLoopLeavesOutTheCostCategory` | — (goal b) | workflow text | fails: the loop's `dotnet test` call has no filter |
| `…TestScriptProjectSelectionTests.CostWorkflowRunsTheCostSelectionOnEveryPullRequest` | — (goal b) | workflow text | fails: no workflow runs `--project cost` |
| `Reihitsu.Tooling.Test.Unit.TestScriptCostSelectionTests.DefaultRunLeavesTheCostCategoryOutOfEveryProject` | — (goal b) | `TimingLogFixture` + recorded stand-in arguments | fails: no `--filter` |
| `…TestScriptCostSelectionTests.ProjectSelectionHoldingCostTestsLeavesThemOut` (analyzer, formatter) | — (goal b) | same | fails: no `--filter` |
| `…TestScriptCostSelectionTests.CallerFilterIsCombinedWithTheCostExclusion` | — (FC-003: both sides, with and without a caller filter) | same | fails: the caller filter is passed alone |
| `…TestScriptCostSelectionTests.CostSelectionRunsOnlyTheCostCategory` | — (goal b) | same | fails: `unknown --project value 'cost'` |
| `…TestScriptCostSelectionTests.CallerFilterIsCombinedWithTheCostSelection` | — (FC-003) | same | fails: unknown `cost` |
| `…TestScriptCostSelectionTests.FilterPrecedesTheRunSettingsSeparator` (analyzer, cost) | — | same | fails: no filter, or unknown `cost` |
| `…TestScriptCostSelectionTests.CostSelectionIsRecordedAsAFullRunPerProject` | — | `TimingLogFixture` | fails: unknown `cost` |
| `Reihitsu.Formatter.Test.Unit.HostMetadataReferencesTests.CreateReturnsTheSameReferenceInstancesOnEveryCall` | — (goal a) | direct call | fails: reference 0 is created anew |
| `…HostMetadataReferencesTests.WriteIntoTheReturnedSetLeavesTheNextCallUnchanged` | — (goal a: no shared mutable state) | direct call | passes now, because every call creates a fresh array. I watched it fail for the right reason on a throwaway edit, not committed and restored (`git diff` empty), that returns one shared `MetadataReference[]`: a write reached the next caller. On that edit the sharing test passed |
| `…HostMetadataReferencesTests.CreateReturnsOneFileReferencePerTrustedPlatformAssembly` | — (goal a: the shared set stays correct) | direct call | passes; it must keep passing |

Test infrastructure change: the stand-in `dotnet` of `tests/Reihitsu.Tooling.Test/Helpers/TimingLogFixture.cs` now records its arguments when `FAKE_DOTNET_ARGUMENTS` is set. The new members are `RecordDotnetArguments` and `ReadDotnetInvocationsAsync`. All existing timing-log tests still pass (Tooling: 404 passed, only the 9 new cases fail).

## Existing tests that pin the default run (coverage-first)

- `TestScriptProjectSelectionTests.ShellAllIncludesEverySolutionTestProjectExceptSelfHosting`, `ShellAllLeavesOutTheSelfHostingProject`, `SonarCloudTestLoopRunsEverySolutionTestProjectExceptArchitecture`, `SonarCloudTestLoopLeavesOutTheSelfHostingProject`, `NamedArchitectureAndToolingSelectionsRemainNarrow`, `NamedSelfHostingSelectionSelectsOnlyTheSelfHostingProject`: left unchanged. The run changes neither the project set nor its order; they still pin it, and they pass.
- `TestScriptTimingLogTests.DefaultRunAppendsOneLinePerTestProject` already pins that the default run is logged with scope `full`. The added filter must not turn the scope into `focused`. No new test was written for that.
- `TestScriptTimingLogTests.FilteredRunIsRecordedAsFocused` pins `focused` for a caller filter. It is left unchanged.

## Not covered, and why

- Whether MSTest's filter actually matches a class-level `TestCategory` is not proved by the reflection tests. Only a real run shows it. Expected counts from the profile (`01-implementer-profile.md`): `scripts/test.sh --project cost` runs 33 analyzer and 26 formatter tests, and `--project analyzer` runs 16,887 instead of 16,920. The implementer or the validator should check these counts.
- Concurrent first use of the shared references (a race on lazy initialization) gets no test. Inside one test process, another test has usually initialized the set already, so the test could not fail reliably.
- `scripts/README.md` *The default test run* wording and the header usage of `scripts/test.sh` get no test. The auditor and the spec checker read the docs.
- The `selfhosting`, `core`, `cli`, `architecture`, `tooling`, and `playground` named selections hold no cost tests. Whether they pass the exclusion is left free.
- Failure classes: FC-003 is covered (both sides of the new condition: with and without a caller filter, exclusion and selection). FC-017 is covered (exact filter strings, separator position, and reference identity rather than count). FC-032 is covered (every run above followed a fresh build). The formatter, code-fix, trivia, unsupported-shape, and analyzer-cost classes and matrices cannot reach this change: no production code or rule changes. FC-046 is about the code under the cost tests, not about where they run.

## Commands

```shell
SQUAD_ROLE=… REIHITSU_TIMING_LOG=… scripts/test.sh --project architecture --filter "FullyQualifiedName~CostTestCategoryTests|FullyQualifiedName~TestScriptProjectSelectionTests"
SQUAD_ROLE=… REIHITSU_TIMING_LOG=… scripts/test.sh --project tooling --filter "FullyQualifiedName~TestScriptCostSelectionTests|FullyQualifiedName~TestScriptTimingLogTests"
SQUAD_ROLE=… REIHITSU_TIMING_LOG=… scripts/test.sh --project formatter --filter "FullyQualifiedName~HostMetadataReferencesTests"
```

## Follow-up candidates

_None._
