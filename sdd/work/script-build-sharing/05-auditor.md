Role: auditor
Commit: a3b780739cd761ac646c3e346156ad89abeca39e
Verdict: findings

## Scope

Full audit of `709b14e..a3b7807`. The checkout is the head SHA, `git ls-remote` gives 709b14e for `main`, it is merged, and the diff is what the handovers describe. `lane-check.sh tooling`: confirmed. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `scripts/README.md:58`, first limit | FC-016 | – | same requirement (#2421, third "Done when" item) | The README says that without `flock` scripts can fail "after a source change" and advises "Run one script first". Without a source change they fail too, and running one first does not help. Three `verify-text-only.sh` at once, app already built, sources unchanged, `flock` hidden from `PATH`, 8 rounds: 6 of 24 exited with 2, all on `…/runfile/verify-text-only-…/build-success.cache … being used by another process`. With `flock`: 0 of 24. The deleted paragraph described this collision, its remedy (run it again), and that `lane-check.sh` then continues without its proof and does not name the file; on macOS all of that still holds | Extend the first limit: without `flock`, scripts can also collide on the build record of a file-based app when nothing changed; run them one after the other, or run the loser again; `lane-check.sh` then continues without the proof |
| 2 | medium | `tests/Reihitsu.Tooling.Test/Unit/ScriptConcurrentBuildTests.cs:38`, `_patience` | FC-017 | – | PR-introduced | The tests start the scripts of the checkout itself, so they wait for its real lock and fail when anything else holds it for 60 s. With the lock held for 70 s, `TestScriptReportsEveryProjectWhoseBuildFails` failed: `test.sh still waited after 60 seconds.` Nothing was wrong with the code. A solution build took 43 to 51 s here (`timing.log`), so a cold one, a slower machine, or two queued builds exceed the limit. The README now says that scripts can run at the same time, and a `build.sh` next to the 5-minute tooling run is such a case. All tests of the class that use the limit share this. The other stand-in tests only wait longer | Give the tests a lock of their own, for example by running a copy of `scripts/` whose root is the fixture directory. `lane-check.sh` and `verify-text-only.sh` need a Git repository there. A much longer limit is the weaker alternative |
| 3 | medium | `scripts/test.sh:156` (the argument split); no test | FC-003, FC-017 | – | new mechanism | `test.sh` now decides for each extra argument whether the build gets it. The tests cover one build argument (`-p:Sample=1`), `--no-build`, and, with a real build, `--list-tests`. No test covers an option that must not reach the build, with a separate value or with `:`/`=`, or the arguments behind `--`. The stand-ins accept every build argument (that of `TimingLogFixture` does not record the build call), so deleting the `--logger`, `--collect`, or `--` branch leaves all tests green while real calls fail. The current split is right: a real run with `--logger <value>`, `-e <value>`, `--results-directory <value>`, `--blame`, `-d <value>`, `--nologo`, `-p:`, and `-- MSTest…` passed 144 tests and wrote the `.trx` | Test through `ReadCalls()` that the `build` call lacks, and the `test` call has, an option with a separate value, one with an attached value, a flag, and an argument behind `--` |
| 4 | low | `src/Reihitsu.Tooling/FixtureRunner.cs`, `RunAsync` and `CollectDiagnosticsAsync` | – | – | PR-introduced | Both public methods now have only test callers (19 calls in four test classes). `CodeFixRunCommand` calls the `…WithConfigurationAsync` methods, also without a configuration, so those names are wrong for the usual run. The two wrappers repeat signature and documentation only to keep the tests' calls short | Keep one method each, under the old name, with the `configurationText` parameter, and pass `null` in the tests. That also avoids the ambiguous `cref` the implementer names |

Class of #1, collisions without `flock`: project outputs after a source change (named in the README), the record of a file-based app without a source change (missing), the proof inside `lane-check.sh` (missing). The NuGet packages hold: no script writes them.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| What the build lock covers (`reihitsu_run_build`) | One `dotnet build`, restore included | Every other `dotnet` call of a script: `run` and `test`, all with `--no-build` | Yes: `build.sh`, `test.sh`, and the eight app scripts through `reihitsu_build_app`; no nested lock | ok |
| Which arguments the build of `test.sh` gets | Every argument up to `--`, except the listed options | The options of `dotnet test --help` of the installed SDK | Yes, every test-only option with its short form is listed; `--filter <value>` is taken earlier | ok; untested, #3 |
| Package written by a build | `GenerateNuGetPackagesOnBuild != false`, in both projects | `REIHITSU_BUILD_PROPERTIES`; `release.yml` runs `dotnet build -c Release` without it | Yes | ok |
| Path of a listed diagnostic | `LocationKind.ExternalFile` | The only additional file is the configuration file | Yes | ok |
| Option or position in `TryParseArgument` | `PositionalOnly`, or no leading `-` | The checks before the change, one per option | Same result for every argument | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Builds take turns | `reihitsu_run_build` in `scripts/lib/dotnet-env.sh` | ok, one owner |
| No package from a script | `REIHITSU_BUILD_PROPERTIES`, read by the two projects; no reference to `GenerateCliPackageOnBuild` is left | ok |
| Name of the configuration file | `ConfigurationManager.ConfigurationFileName`; copy in `FixtureRunner` | ok, justified (decision 6), and the `--config` tests prove parity |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ScriptsStartedAtOnceSucceed` | Builds never overlap | The stand-in build fails on overlap | `StandInDotnetFixture` | ok; time limit in #2 |
| `ScriptDoesNotWaitForTheRunningAppOfAnother`, `…ForAProcessAFinishedBuildLeft`, `…ForAKilledBuild` | Only a running build holds the lock | The second script exceeds the limit | same | ok; #2 |
| `ScriptSucceedsWithoutFlock` | Works without `flock` | Exit code or output differs | `HideExecutable` | ok; #2 |
| `TestScriptReportsEveryProjectWhoseBuildFails` | A failed build counts, and no test runs | Exit code, count, or app report | same | ok; #2 |
| `TestScriptBuildsWithTheConfigurationAndThePropertiesOfTheCaller`, `…DoesNotBuildWhenTheCallerPassesNoBuild` | The build gets the caller's arguments | Recorded calls | `ReadCalls` | one side only, #3 |
| `ScriptSucceedsWhileThePackageIsLocked` | A locked package does not fail a script | Real build under an exclusive handle | `RepositoryScriptRunner` | ok |
| `ReleaseWorkflowWritesThePackageWhereItPublishesItFrom` | The workflow still packs both projects | Evaluated properties | `PackageProjectProperties` | ok |
| `CodeFixRunCommandConfigurationTests` | `--config` reaches analyzer and fix; errors never read as `no-diagnostic` | Exact diff, location, message, error text, LF and CRLF | `ExecuteAsync` | ok |

## Failure classes dismissed

- FC-001, FC-002, FC-015, FC-044: checked in the two tables above.
- FC-004 to FC-014, FC-018 to FC-030, FC-036, FC-038 to FC-043, FC-045, FC-046, and every class matrix: no analyzer, code fix, or formatter code changes.
- FC-031: the changed script headers, XML summaries, and project comments describe the new code. The README is #1.
- FC-032: no result gathered before a compiled change is reused; the commits after the cleaner's full tooling run change Markdown files only, the merge of `main` included.
- FC-033, FC-034: the package lock is reproduced with a real build. The race uses a stand-in, backed by real measurements (below).
- FC-035: the expected header, positions, and messages come from the fixture and the rule's descriptor.
- FC-037: no text-only claim is made.

Real builds, which the implementer had not measured for `test.sh` and `build.sh`: a Core and a CLI source touched, two `test.sh --project core` and one `test.sh --project cli` at once, 3 rounds, with `build.sh` in the first: 0 of 10 failed. `apply-fix.sh RH8402 <dir> --config <file>` through the wrapper: fixed under LF and CRLF.

## Architecture findings

_None._

## Hints

- `test.sh -bl` hands the option to both commands, so the test run should overwrite the binary log of the build. Traced, not run.
- `squad/lead.md:85` still names `MSB3030` as the reason for separate worktrees (decision 5 keeps it).

## Follow-up candidates

_None._
