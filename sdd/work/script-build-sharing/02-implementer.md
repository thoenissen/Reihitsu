Role: implementer
Commit: b5c5a2b
Verdict: tests pass

# thoenissen/Reihitsu#2421

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/lib/dotnet-env.sh` | New `reihitsu_run_build`: runs a build under `flock -o` on the repository root directory, or without a lock where `flock` is missing. `reihitsu_build_app` uses it. `REIHITSU_BUILD_PROPERTIES` passes `GenerateNuGetPackagesOnBuild=false` (was `GenerateCliPackageOnBuild`) | Done-when 1 and 2, decisions 2 and 3 |
| `scripts/build.sh` | Builds through `reihitsu_run_build` | Done-when 1 |
| `scripts/test.sh` | Builds each project under the lock, then runs `dotnet test --no-build`. The extra arguments go to both, except the options that only `dotnet test` knows and everything after `--` | Done-when 1 |
| `src/Reihitsu.Analyzer.Package/*.csproj`, `src/Reihitsu.Cli/*.csproj` | Both read the one property; a direct `dotnet build` still writes the packages | Done-when 2 |
| `scripts/README.md` | New section *Scripts that run at the same time* with the limits; the two notes about collisions are gone; `seconds` in the timing log includes the build and the wait | Done-when 3 |

## Measurements with real builds
| Measurement | Before (intake) | After |
|---|---|---|
| `src/Reihitsu.Cli/Program.cs` touched, three `trace.sh` at once | 1 of 12 failed | 0 of 60 failed (20 rounds, 178 s). At 1 in 12, 60 clean runs have a chance of about 0.5 % |
| `flock <package> scripts/build.sh --no-install`, package dated 2020-01-01 | exit code 1 | exit code 0, 0 warnings, package untouched |

Also run: `trace.sh`, `format.sh`, `compile-fixture.sh`, `apply-fix.sh`, and two `verify-text-only.sh` at once, sources touched, 4 rounds: 0 of 24 failed. `dotnet build src/Reihitsu.Analyzer.Package -c Release --no-restore` afterwards wrote the package again.

Not measured with real builds: several `build.sh` or `test.sh` at once (stand-in tests only), and macOS.

## Policy owners
`rg "dotnet (build|test|run)" scripts/*.sh scripts/lib`: every build goes through `reihitsu_run_build` (`build.sh`, `test.sh`, `reihitsu_build_app`). `dotnet run` and `dotnet test` build nothing themselves (`--no-build`).

# thoenissen/Reihitsu#2164

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Tooling/CodeFixRunCommand.cs` | `--config <file>` in both modes: parsing, missing-file error, usage text; a diagnostic in an additional file is listed under that file's name. `TryParseArgument` handles positional arguments first, because the new option put it over the RH2009 limit | Decisions 1 and 4 |
| `src/Reihitsu.Tooling/FixtureRunner.cs` | `RunWithConfigurationAsync` and `CollectDiagnosticsWithConfigurationAsync` take the configuration text; the project carries it as `reihitsu.json`. `RunAsync` and `CollectDiagnosticsAsync` call them without one | Decision 1 |
| `scripts/apply-fix.sh`, `scripts/README.md` | The option, and the limits that remain (RH2109, RH0002) | Decision 1 |

`scripts/apply-fix.sh RH8402 <dir> --config <file>`, run through the wrapper: `fixed (1 action(s), 1 iteration(s))` under LF and CRLF.

## Policy owners
`rg '"reihitsu.json"' src`: `ConfigurationManager.ConfigurationFileName` owns the name. `FixtureRunner` holds a copy, because the constant is internal to `Reihitsu.Analyzer`; opening it changes a shipped project and leaves the tooling lane. The `--config` tests fail when the two differ.

# Both issues

## Production diff size
`src`: 4 files changed, 189 insertions(+), 52 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
All 32 tests failed before the change, as handed over.

- `--project tooling`, Debug, the filters of the test implementer plus `FixtureRunner`: 234 passed.
- After the last C# change, `CodeFixRunCommand` and `FixtureRunner` again: 121 passed. The scripts did not change after the first run.
- `--project architecture`: 331 passed.
- `--project selfhosting`, rows of RH2008, RH2009, RH2111: 27 passed.

## Disputed tests or scope
- **The stand-in tests take the real lock of the checkout.** `ScriptConcurrentBuildTests` gives a script 60 seconds, so it fails when a real build of the same checkout runs longer than that next to it. Do not start `build.sh` or a building `test.sh` next to the tooling tests in one worktree. A build of the solution took 43 s here; a cold one takes longer.
- **`squad/lead.md`, line 85 (`MSB3030`),** says that role agents building in one tree collide. For the scripts that no longer holds on Linux; separate worktrees stay useful because roles also edit sources. I did not change it: adjacent-fix candidate, one sentence.
- Two new public methods in `FixtureRunner` instead of overloads: overloads make the `cref`s in two test files ambiguous (CS0419).

## Architecture findings
_None._

## Follow-up candidates
_None._
