Role: test implementer
Commit: c4e6410
Verdict: tests written

Repair round 2, for the validator's line-count failure (`15-validator.md`): `AnalyzerReportsNoViolationsOnOwnSourceCode` RH2008/RH2111 failed with "Project 'Reihitsu.ArchitectureTests' references undiscovered project '.../Reihitsu.Playground.Test.csproj'". My prompt carried no intended fix, suspected cause, or hoped-for verdict. All changes are under `tests/`. No production code, script, or workflow changed.

## Cause (observed)

The self-hosting scan (`SelfHostingSolution.DiscoverProjects`) leaves out every project that is not on the plain C# SDK. It also leaves out every project that *directly* references such a project. `Reihitsu.Playground.Test` references `Reihitsu.Playground` (`Microsoft.NET.Sdk.BlazorWebAssembly`), so it is left out. Repair round 1 gave `Reihitsu.ArchitectureTests` a compile `ProjectReference` to `Reihitsu.Playground.Test`. The architecture project stays in the scan, because its own reference is to a project left out only one level down. Building its compilation then reaches a reference the scan never discovered, and `GetTransitiveProjectReferences` fails. Every analyzer row builds the same shared `SelfHostingSolution`, so any of them can hit it, not only the line-count rows.

## Repair

- `tests/Reihitsu.ArchitectureTests/Reihitsu.ArchitectureTests.csproj`: the reference to `Reihitsu.Playground.Test` now has `ReferenceOutputAssembly="false"`, with a comment. It still makes the build put Playground.Test before ArchitectureTests, so an unbuilt `--project architecture` run and the default run still build it first. But it no longer copies the assembly into the architecture output or adds it to the deps file.
- `tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs`: the new `LoadTestAssembly` first tries `Assembly.Load(name)`, which works for the referenced test assemblies. If that throws `FileNotFoundException`, it loads `tests/<name>/<same relative output dir as this assembly>/<name>.dll` with `Assembly.LoadFrom`, so the configuration and TFM match. If that file is missing, the test fails and says to build first. The guards and their data are unchanged. `NoTestOutsideTheCostSelectionIsInTheCostCategory` still reads the `all)` branch and inspects every default-run project outside the cost selection, Playground.Test included.
- `tests/Reihitsu.SelfHosting.Test/Utilities/SelfHostingProject.cs`: `Load` now skips a `ProjectReference` whose `ReferenceOutputAssembly` (attribute or child element) is `false`. Such a reference gives the compilation no assembly, so the harness's model now matches MSBuild. `ArchitectureTests` stays in the scan, as it was before the run.

Alternatives not taken:
- Make the harness's exclusion transitive. That would drop `Reihitsu.ArchitectureTests` from every analyzer scan.
- Drop the reference entirely. Then a default run or `--project architecture` on an unbuilt tree would reach the guard before Playground.Test is built.

## Watched failing (throwaway, reverted; `git status` clean apart from the commit)

| Throwaway edit | Test | Result |
|---|---|---|
| `[TestCategory("Cost")]` on `Reihitsu.Playground.Test.NullCharacterTests.NullCharacterTypedIntoTheInputIsKeptInTheCopy` | `CostTestCategoryTests.NoTestOutsideTheCostSelectionIsInTheCostCategory` | failed (1 failed, 6 passed). This run was without `--no-build`, so it also showed that the build order makes `--project architecture` build Playground.Test first |

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CostTestCategoryTests.*` (7; Playground.Test now loaded from its own build output) | FC-001, FC-016 (as in 10) | reflection | pass |
| `AnalyzerSelfHostingTests.AnalyzerReportsNoViolationsOnOwnSourceCode` RH2008/RH2111 and the other line-count rows (unchanged; harness fixed) | – | self-hosting scan | pass |

## Results (Release)

- `scripts/build.sh`: 0 warnings, 0 errors (54 s).
- `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed.
- `scripts/test.sh --no-build --project architecture`: 311 passed.
- `scripts/test.sh --no-build --project selfhosting` (the whole project, for discovery): 6,799 passed, 1 failed. The failure is `WorkingDocumentsDirectoryContainsNoFiles`, which reports that `sdd/work/test-duration/` exists. That is expected until the run deletes its working docs before the PR is ready. No other row failed, so every analyzer row built the shared solution.

## Not covered, and why
- No test asserts directly that the harness skips `ReferenceOutputAssembly="false"`. The real case is `ArchitectureTests` → `Playground.Test`, and the whole self-hosting run exercises it: every analyzer row fails without the skip.

## Commands
```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-duration/timing.log scripts/build.sh
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-duration/timing.log scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-duration/timing.log scripts/test.sh --no-build --project architecture
```
Every build and test run of this pass is recorded in `timing.log`, from 11:48:47Z to 11:56:18Z: 2 builds and 5 test runs, 1 of them the throwaway failure. The log is git-ignored and is not committed.

## Follow-up candidates
_None._
