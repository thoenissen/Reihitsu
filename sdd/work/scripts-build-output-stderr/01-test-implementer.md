Role: test implementer
Commit: 1973933 (production tree the tests ran against; the tests are in the commit that adds this file)
Verdict: reproduced

## Tests

No test carries a requirement tag: the scripts are tools without a spec. All files are in `tests/Reihitsu.Tooling.Test`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ScriptBuildWarningTests.BuildWarningsAreOnStandardErrorOnly` (7 rows, one per wrapper) | none; reproduction of the issue's table with real builds | `InjectedBuildDiagnostic`, `RepositoryScriptRunner` | red, 7 of 7 |
| `ScriptOutputStreamTests.BuildWarningIsOnStandardErrorOnly` (7 rows) | none; whole standard output and exit code equal those of a run without a warning | `StandInDotnetFixture` | red, 7 of 7 |
| `ScriptOutputStreamTests.LaneCheckExcludesOnlyWordingPathsWhenTheBuildWarns` | none; build output read as `--exclude` arguments | `StandInDotnetFixture` | red |
| `ScriptOutputStreamTests.BuildErrorIsOnStandardErrorOnly` (6 rows) | FC-003, the failing-build side of the build | `StandInDotnetFixture` | red, 6 of 6 |
| `ScriptOutputStreamTests.FormatScriptReportsABuildErrorOnStandardErrorOnly` | FC-003, as above | `StandInDotnetFixture` | red |
| `ScriptOutputStreamTests.SdkInstallationIsOnStandardErrorOnly` (7 wrappers and `trace.sh`) | none; second "Done when" item | `StandInDotnetFixture` | red, 8 of 8 |
| `TraceScriptBuildOutputTests` (existing, 3 cases) | none; assertions unchanged, its targets file moved to the shared `InjectedBuildDiagnostic` | `InjectedBuildDiagnostic` | green |

- The stand-in `dotnet` writes build output to standard output, builds on `run` unless `--no-build` is passed, and refuses to start an app that was not built. It does not check that build and run pass the same properties; the real builds do.
- `BuildErrorIsOnStandardErrorOnly` expects exit code `2`, which each of the six script headers documents for a command that could not run. `verify-text-only.sh` exits with `1` ("not proven") on a failed build today. `format.sh` documents no exit code, so its test only requires a failure.
- `ScriptBuildWarningTests` is `[DoNotParallelize]`, like the other classes that build the shared projects. `ScriptOutputStreamTests` builds nothing and writes only to its own temporary directory, so it runs in parallel.
- `benchmark.sh` and `verify-text-only.sh` build only without a cached app, so their real-build rows use an empty `XDG_DATA_HOME`. On macOS `dotnet` keeps the apps elsewhere; there, a run that builds nothing fails on the "reported no warning" assertion instead of passing.
- Runtime, measured in this sandbox on the current tree: `ScriptBuildWarningTests` about 31 s, `ScriptOutputStreamTests` under 0.3 s per case. The shared helper dates its targets file in the past, so a build no longer recompiles every project because of it; that cut the two `trace.sh` warning cases from 32 s to 15 s. The net addition to the default run is about 15 s.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| Real build with one warning per project, seven wrappers | not applicable | script streams | reproduced | warnings on standard output; expected on standard error only |
| Lane check whose classifier build warns | not applicable | arguments of the text-only proof | reproduced | `--exclude /stand-in/App.cs(1,1): warning ...` passed; expected only wording paths |
| SDK missing, installation allowed | not applicable | script streams | reproduced | announcement and installer output on standard output; expected on standard error |

## Not covered, and why

- The real-build test does not compare whole outputs: that needs a second run per script, about 24 s more. It checks the start of the output, the absence of the warning, and the exit code; the stand-in test compares whole outputs.
- `lane-check.sh` captures both streams of the proof it runs and prints only the verdict line, so a warning of the proof's own build is dropped. The real-build test does not require it on standard error.
- `build.sh`, `test.sh`, and `prepare.sh` in the installation test: they reach the same `reihitsu_ensure_dotnet` branch as the eight tested scripts, and their own standard output is build, test, or setup output.
- `reihitsu_install_dotnet_runtime`: its one caller, `scripts/benchmark/benchmark.cs`, already redirects it to standard error.
- A warning in front of `ComputeRunArguments`: the issue states that no target of the repository warns there.
- The other failure classes concern analyzers, fixes, formatter phases, and trivia, which the scripts do not reach.

## Commands

```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptOutputStreamTests"
scripts/test.sh --project tooling --filter "FullyQualifiedName~ScriptBuildWarningTests|FullyQualifiedName~TraceScriptBuildOutputTests"
```

`scripts/test.sh --project architecture` passed with these files (331 tests). In a discarded worktree with a throwaway change of the scripts, all 33 cases of the three classes passed, so the tests can be satisfied together; no expected value was taken from it.

## Follow-up candidates

_None._
