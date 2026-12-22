Role: implementer
Commit: 2a764fa
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/lib/dotnet-env.sh` | New `reihitsu_build_app`: builds an app with the output on standard error, returns `2` on failure. `reihitsu_ensure_dotnet` sends the installation announcement and the installer's output to standard error | none (tooling); both "Done when" items |
| `scripts/apply-fix.sh`, `compile-fixture.sh`, `trivia-free.sh`, `benchmark.sh` | Build through the helper, then `dotnet run --no-build`; a failed build exits with `2` | first item |
| `scripts/lane-check.sh` | The same; one build serves both classifier runs, so `--exclude` gets only wording paths | first item |
| `scripts/verify-text-only.sh` | The same; a failed build now exits with `2` as its header documents | first item, decision 1 |
| `scripts/format.sh` | The same; a failed build exits with `2`, and the header states the exit codes | first item, decision 2 |
| `scripts/trace.sh` | Its own build line replaced by the helper; same behavior | one owner of the policy |
| `scripts/README.md` | One statement of the streams for all wrappers, replacing the outdated `trace.sh` paragraph; `format.sh` exit codes; the parallel-run limit below | documentation |

## Policy owners
`rg "dotnet (run|build)" scripts --glob '*.sh'`: the build of a started app is only in `reihitsu_build_app`; `build.sh` builds the solution, whose output is its own report. The eight `dotnet run` wrappers all pass `--no-build`.

`reihitsu_install_dotnet_runtime` is unchanged: its one caller, `benchmark.cs`, already redirects it.

## Production diff size
No file under `src` changed; no new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change: `scripts/test.sh --configuration Debug --project tooling --filter "FullyQualifiedName~ScriptOutputStreamTests"` — 23 failed of 23, as handed over. `ScriptBuildWarningTests` was not run red here.
- After: `ScriptOutputStreamTests`, `ScriptBuildWarningTests`, and `TraceScriptBuildOutputTests` in one filter — 33 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture` — 331 passed, 0 failed.
- After those two runs only README wording and one comment in `dotnet-env.sh` changed; `ScriptOutputStreamTests` ran again.
- Bash 3.2 was not available here. The change uses no newer construct, but it was not run under 3.2.

## Disputed tests or scope
No test disputed. Two side effects of building on every run, for the lead to accept or not:

1. **Parallel `verify-text-only.sh` runs can now fail.** `dotnet run` skipped the build of this app when it was cached; `dotnet build` always runs and writes `build-success.cache` exclusively. With two runs at a time, 2 of 24 exited with `2` ("The process cannot access the file ... build-success.cache"); before the change 0 of 24. In the same comparison `compile-fixture.sh`, `trace.sh`, and `lane-check.sh` had 0 of 24 before and after. When `lane-check.sh` loses this race in its proof, it prints `TEXT-ONLY PROOF: not available (exit code 2)` and classifies C# files by path, so the lane can come out too wide. The failure is loud and a rerun works. I documented it in `scripts/README.md` instead of adding a lock: `flock` is missing on macOS, and a hand-written lock needs handling of stale locks.
2. **Cost and noise.** A cached `verify-text-only.sh` run takes about 1.6 s instead of 0.1 s. `format.sh` now prints MSBuild's "Build succeeded" summary on standard error on every run, and names each warning twice; `-consoleLoggerParameters:NoSummary` does not suppress it, and the logger switch that does is refused for file-based apps.

## Architecture findings
_None._

## Follow-up candidates
_None._
