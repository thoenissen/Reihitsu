Role: implementer
Commit: 1233a9d
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict to ignore. Goals from `00-lead.md` decisions 2, 3, and 5, and the contract in `02-test-implementer.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `tests/Reihitsu.Formatter.Test/Helpers/HostMetadataReferences.cs` | A `Lazy<MetadataReference[]>` field (thread-safe default mode) reads the trusted platform assemblies once per test host; `Create()` returns `[.. _references.Value]`, a fresh array holding the same instances. The signature stays `MetadataReference[]`, so none of the 27 call sites changes. Summary rewritten for the new behavior (FC-031) | decision 2a |
| 11 test classes (10 in `tests/Reihitsu.Analyzer.Test/{Base,Clarity,Formatting}/*CostTests.cs`, `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs`) | `[TestCategory("Cost")]` added under `[DoNotParallelize]`; nothing else | decisions 2b, 3 |
| `scripts/test.sh` | New `cost` selection (Analyzer then Formatter, `TestCategory=Cost`); `all`, `analyzer`, `formatter` carry `TestCategory!=Cost`; a caller filter combines as `(X)&<category>`; other named selections pass the caller filter unchanged; scope stays `full`/`focused` by the caller's filter only; header usage and messages name `cost` | decision 5 |
| `.github/workflows/SonarCloud.yml` | The loop's `dotnet test` carries `--filter TestCategory!=Cost`; the job comment names `CostTests.yml`. The fork path already calls `scripts/test.sh`, which now excludes the category | decision 2b |
| `.github/workflows/CostTests.yml` (new) | Same shape as `SelfHosting.yml` (push to main, pull_request to main): build, then `scripts/test.sh --no-install --no-build --project cost` | decision 2b |
| `scripts/README.md` | *The default test run* now states that the run leaves out the `Cost` category; new subsection *The cost tests* (what they are, the filters, caller-filter combination, focused runs through `--project cost`, the workflow and the SonarCloud filter); example `scripts/test.sh --project cost`; *Hang timeout* now names the build, self-hosting, and cost workflows as running `test.sh` | doc kept true |

`AGENTS.md` and `CONTRIBUTING.md` only link to *The default test run*; they stay true.

## Policy owners
- Host reference set: `rg -n "TRUSTED_PLATFORM_ASSEMBLIES" tests src scripts` → `HostMetadataReferences` (owner), plus `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs:777` (one test, private copy) and `src/Reihitsu.Tooling/FixtureRunner.cs:594` (production tool, out of lane). Neither changed.
- Cost category filter: `rg -n "TestCategory" -g '*.sh' -g '*.yml'` → `scripts/test.sh` (owner of the default run's filter) and the SonarCloud literal that `SonarCloudTestLoopLeavesOutTheCostCategory` requires.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty. No new type.

## Deleted special cases
_N/A._

## Tests run
All with `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-duration/timing.log`.

Focused, Debug, after `scripts/build.sh --configuration Debug` (0 errors):
- `scripts/test.sh --configuration Debug --no-build --project architecture --filter "FullyQualifiedName~CostTestCategoryTests|FullyQualifiedName~TestScriptProjectSelectionTests"` → Passed 14
- `scripts/test.sh --configuration Debug --no-build --project tooling --filter "FullyQualifiedName~TestScriptCostSelectionTests|FullyQualifiedName~TestScriptTimingLogTests"` → Passed 29
- `scripts/test.sh --configuration Debug --no-build --project formatter --filter "FullyQualifiedName~HostMetadataReferencesTests"` → Passed 3
- Whole projects, Debug: architecture Passed 309; tooling Passed 413.

The step-1 "fails first" state was established by the test implementer at 0b269c1; I did not re-run it before changing the code.

Release measurement, run the same way as the baseline in `01-implementer-profile.md` (TRX logger, results in `/tmp/td-after/`, wall clock by `date`, one run each, back to back after `scripts/build.sh`: 45 s, 0 warnings, 0 errors, incremental after the Debug build):

| Run | Before (94789eb) | After (1233a9d) | Tests before → after |
|---|---|---|---|
| `scripts/test.sh --project analyzer --no-build` | 739 s | 370 s (dotnet: 6 m 4 s) | 16,920 → 16,887 |
| `scripts/test.sh --project formatter --no-build` | 118 s; 121 s; 129 s | 51 s (dotnet: 48 s) | 10,434 → 10,411 (−26 cost, +3 new `HostMetadataReferencesTests`) |
| `scripts/test.sh --project cost --no-build` | – | 204 s (analyzer 159 s, 33 tests; formatter 45 s, 26 tests) | – → 59 |

All passed. The counts match the open check in `00-lead.md` (33 + 26; 16,887). One run per figure; the profile notes how much one run varies in this sandbox. The CI figures are not measured here.

## Disputed tests or scope
None about the tests.

Scope note for the lead: after this change, `--project analyzer|formatter --filter X` can no longer reach a cost test; a focused run of one goes through `--project cost --filter X` (stated in `scripts/README.md`, *The cost tests*). Squad files that tell a role to run a changed rule's tests (`squad/roles/implementer.md` step 7, `squad/roles/validator.md`) do not mention this; they are outside this lane, so I left them.

## Architecture findings
_None._

## Follow-up candidates
- Tooling (not filtered): `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs:777` builds its own reference set from `TRUSTED_PLATFORM_ASSEMBLIES` instead of `HostMetadataReferences`; one test, so the duration effect is small, and `Reihitsu.Core.Test` does not reference `Reihitsu.Formatter.Test`, so reusing the owner would add a project reference. Small.
