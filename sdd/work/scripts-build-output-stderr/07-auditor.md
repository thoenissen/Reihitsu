Role: auditor
Commit: a0c580dbad4d33cd5d1b912dd3de825c249e6902
Verdict: findings

## Scope
Full audit of a0c580dbad4d33cd5d1b912dd3de825c249e6902 against `origin/main` 1eda53ff624e2587230c6a841feecd1ea9356500 (merged into the head). The diff is what handovers 01 to 06 describe: `scripts/`, `scripts/README.md`, `tests/Reihitsu.Tooling.Test`, and this run's folder. `scripts/lane-check.sh tooling` exits with `0`.

Both "Done when" items of thoenissen/Reihitsu#2417 hold in the scripts. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `tests/Reihitsu.Tooling.Test/Unit/ScriptOutputStreamTests.cs`, `FormatScriptReportsABuildErrorOnStandardErrorOnly` | FC-017, FC-031 | – | PR-introduced | Decision 2 makes `format.sh` exit with `2` on a failed build, and its header and `scripts/README.md` now state that. The test only asserts `AreNotEqual(0, exitCode)`, and its summary says "The script documents no exit code of its own for this case", which is no longer true. Counterexample: with `\|\| exit 1` after `reihitsu_build_app` in `format.sh`, a failed build under `--check` again has the CLI's code for "needs formatting", the confusion decision 2 removes, and the test stays green. The other six scripts are pinned to `2` by `BuildErrorIsOnStandardErrorOnly`, `trace.sh` by `TraceScriptBuildOutputTests` | Make `format.sh` a row of `BuildErrorIsOnStandardErrorOnly` and delete the separate test with its summary |
| 2 | low | `tests/Reihitsu.Tooling.Test/Unit/ScriptBuildWarningTests.cs`, documentation of the parameter `isAppCacheEmpty` | FC-031 | – | PR-introduced | It says that an app without a project reference "is otherwise not built again, so its build could not report anything". That was true of the implicit build of `dotnet run`; the scripts now run `dotnet build` every time. Observed: `verify-text-only.sh` and `benchmark.sh`, with an injected warning per project and no emptied app directory, each print the warning on standard error; the proof app had been built by a run just before | Say what the empty directory is for now (a first build without a cached app), or drop the parameter and `DataDirectoryVariable` if that case is not wanted |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A failed build ends the script with `2` | `reihitsu_build_app ... \|\| exit 2` in all eight wrappers | The exit-code mapping after `dotnet run` | Agree; the mapping no longer sees build failures, and `format.sh` and `verify-text-only.sh` pass the app's code on unchanged | ok |
| Build and start use the same app and properties | Arguments of `reihitsu_build_app` | Arguments of `dotnet run --no-build` | Same path variable and same properties in every wrapper; `benchmark.sh` and `verify-text-only.sh` pass none in both | ok |
| Which lines become `--exclude` | Standard output of the classifier run | The build in front of it | The build is outside the command substitution | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Stream of an app's build | `reihitsu_build_app` in `scripts/lib/dotnet-env.sh`; no `dotnet run` without `--no-build` is left in `scripts/*.sh` | one owner |
| Stream of an SDK installation | `reihitsu_ensure_dotnet`; `reihitsu_install_dotnet_runtime` has one caller, `scripts/benchmark/benchmark.cs`, which redirects it | ok |
| Injected build diagnostic of the tests | `InjectedBuildDiagnostic`; the copy in `TraceScriptBuildOutputTests` is gone | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `BuildWarningIsOnStandardErrorOnly` | Same output and exit code with and without a warning | Any extra line on standard output, or another exit code | `StandInDotnetFixture`: builds on `run` without `--no-build`, prints builds to standard output | adequate |
| `BuildErrorIsOnStandardErrorOnly` | Exit code `2`, empty output, error shown | Another code or any output | as above | adequate |
| `FormatScriptReportsABuildErrorOnStandardErrorOnly` | Exit code `2`, empty output, error shown | Exit code `1` | as above | weaker than the guarantee, finding 1 |
| `LaneCheckExcludesOnlyWordingPathsWhenTheBuildWarns` | Only wording paths are excluded | The warning in the recorded calls | as above | adequate |
| `SdkInstallationIsOnStandardErrorOnly` | Same output with and without an installation | The announcement or the installer's line on standard output | stand-in `curl` and installer | adequate |
| `BuildWarningsAreOnStandardErrorOnly` | Real warnings reach standard error only | The code on standard output, or a reporting project missing on standard error | `InjectedBuildDiagnostic`, with a marker per project | adequate |
| `TraceScriptBuildOutputTests` | unchanged | unchanged | assertions equal to before the move | adequate |

## Failure classes dismissed
- FC-001, FC-002, FC-044: the diff adds no predicate over syntax; its only conditions are exit codes (*Guard scope*).
- FC-003: both sides of the build result are tested; the weak side is finding 1.
- FC-015, FC-016: one owner, and all eight wrappers changed (*Policy ownership*).
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-043, FC-045, FC-046, and all class matrices: no analyzer, code fix, formatter phase, or `src/` file changed.
- FC-032: no compiled production change. FC-033, FC-034: the reproduction runs the issue's seven scripts with real builds. FC-035: handover 01 states that no expected value came from the patched scripts.
- FC-037: no text-only claim is made.

## Architecture findings
_None._

## Hints
- Checked by running, no defect: `dotnet build` leaves MSBuild worker processes behind, but they do not hold the script's streams. With new worker processes, `format.sh ... 2>&1 | tail` and `verify-text-only.sh 2>&1 | tail` end as fast as on `main`, so the command substitution in `lane-check.sh` does not wait for them.
- Checked by running, no defect: with an injected warning per project, all eight wrappers had no warning line on standard output.
- Check 10: no visible surface changed; the scripts are not one. Decision 4 holds: every test class that starts a script with a real build is `[DoNotParallelize]`, in `Reihitsu.ArchitectureTests` too.

## Follow-up candidates
_None._
