Role: implementer
Commit: the commit that adds this file
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Cli/Reihitsu.Cli.csproj` | `GeneratePackageOnBuild` applies unless the build passes `GenerateCliPackageOnBuild=false` | issue, *Done when*, both halves |
| `scripts/lib/dotnet-env.sh` | New array `REIHITSU_BUILD_PROPERTIES`, which holds that argument once | first half |
| `scripts/apply-fix.sh`, `build.sh`, `compile-fixture.sh`, `format.sh`, `lane-check.sh`, `test.sh`, `trace.sh`, `trivia-free.sh` | Each `dotnet` command that builds the CLI project passes the array | first half |
| `scripts/README.md` | States that no script writes the package, how to get one locally, what a new script passes, and the collision that remains | documentation |

It is a command-line argument, not an exported variable: `test.sh` would pass a variable on to the tests, and `ReleaseWorkflowCliPackageTests` would then evaluate the project without its package.

`release.yml` is unchanged. After this change `build.sh` no longer leaves `Reihitsu.Cli.*.nupkg` under `bin/`; no script, workflow, or document in the repository reads it from there except `release.yml`, which runs `dotnet build` itself.

## Policy owners
`rg "GeneratePackageOnBuild|PackageOutputPath"`: the CLI project and `src/Reihitsu.Analyzer.Package` (unchanged) are the only project files. `scripts/lib/dotnet-env.sh` is the only place that sets the new property.

## Production diff size
`src`: 1 file changed, 5 insertions(+), 1 deletion(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change: `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~CliPackageTests"`: 8 failed, 1 passed, as handed over.
- After it, the same command: 9 passed.
- `scripts/test.sh --configuration Debug --project architecture`: 331 passed.

## Check 1: parallel runs
Run in a separate worktree (since removed) with all apps built once. Before each round every `.nupkg` of the CLI and of the analyzer package was deleted, then all scripts of the round started at once, each with `--no-install`.

| Scripts per round | Rounds | Failed runs |
|---|---|---|
| 3 `trace.sh src/Reihitsu.Cli/Program.cs` (the intake measurement) | 8 | 0 of 24 |
| `trace.sh`, `format.sh --check`, `compile-fixture.sh`, `apply-fix.sh --diagnostics-only RH3102`, `trivia-free.sh`, `lane-check.sh` | 6 | 0 of 36 |
| `build.sh` and `test.sh --project cli --list-tests` (Release), `trace.sh`, `format.sh --check` (Debug) | 4 | 0 of 16 |
| Control without the change: 3 `trace.sh` | 5 | 4 of 15, each with the issue's error |
| Control without the change: the six different scripts | 3 | 0 of 18 |

The control shows that the measurement still finds the defect with three `trace.sh`. The mixed control did not collide in 3 rounds, so the mixed row above is weak evidence by itself; the locked-package tests cover each of those scripts deterministically.

No CLI package existed after any round with the change. An earlier 5-round mixed series is not counted: my fixture ended with a newline, so `format.sh --check` correctly reported it as unformatted (exit code 1); the other 25 runs passed.

**Another collision, not the package.** With `src/Reihitsu.Cli/Program.cs` touched before each round, so that every script rebuilds the project:
- 3 `trace.sh`, 5 rounds: 1 of 15 failed with `error MSB3030: Could not copy the file ".../src/Reihitsu.Cli/bin/Debug/net11.0/Reihitsu.Cli.pdb" because it was not found.`
- `trace.sh`, `format.sh`, `compile-fixture.sh`, `apply-fix.sh`, 4 rounds: 0 of 16.

Builds that run at once share `bin/` and `obj/`; this is outside the issue's *Done when*, which names the locked `.nupkg`. I did not measure it without the change.

## Check 2: release build
`dotnet build -c Release`, the command of `release.yml`, with its `DOTNET_ROLL_FORWARD=LatestMajor`, in a new worktree that held no `.nupkg`: succeeded, 0 warnings. The globs that `release.yml` pushes match exactly:
- `src/Reihitsu.Cli/bin/Release/Reihitsu.Cli.1.8.0.nupkg` (9,181,322 bytes, with the tool files and `DotnetToolSettings.xml`)
- `src/Reihitsu.Analyzer.Package/bin/Release/Reihitsu.Analyzer.1.8.0.nupkg` (605,934 bytes, with the four analyzer DLLs)

## Check 3: the package of `src/Reihitsu.Analyzer.Package`
Not changed. The failure is possible, but did not occur in parallel runs:
- With an outdated package locked (`flock <package> scripts/build.sh --no-install`), `build.sh` exits with 1: `error : The process cannot access the file '.../src/Reihitsu.Analyzer.Package/bin/Release/Reihitsu.Analyzer.1.8.0.nupkg' because it is being used by another process.`
- Two `build.sh` at once, package deleted before each round, 6 rounds: 0 of 12 failed. Three at once, 12 rounds: 0 of 36.
- Three `dotnet build src/Reihitsu.Analyzer.Package -c Release --no-restore` at once, 12 rounds: 0 of 36.

Of the scripts, only `build.sh` builds that project.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
- Scripts started at once after a source change can fail on shared build outputs (MSB3030, 1 of 15 above). `scripts/README.md` tells the user to run one script first.
- The analyzer package: facts in check 3, for the lead to decide.
