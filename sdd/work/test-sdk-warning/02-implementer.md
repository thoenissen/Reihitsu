Role: implementer
Commit: (this commit; see `git log -1 -- sdd/work/test-sdk-warning/02-implementer.md`)
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `scripts/test.sh` | On Linux, when the caller has not set `VSTEST_ARTIFACTS_BASE_DIRECTORY` and `/run/user/$(id -u)` does not exist, create a private base directory with `mktemp -d -t reihitsu-vstest-XXXXXX`, export it as `VSTEST_ARTIFACTS_BASE_DIRECTORY`, and remove it in an `EXIT` trap. | Issue #2356, *Done when* |
| `scripts/README.md` | New section *Test artifacts directory*: the cause, the fallback, the caller override, and that the package version is not the cause. | Issue #2356 |

No `*.csproj` changes: the `Microsoft.NET.Test.Sdk` version is not the cause (evidence below).

## Cause (evidence)

The warning is misleading. It is printed by the SDK's own vstest.console (`Microsoft.TestPlatform.CrossPlatEngine.dll` in `sdk/11.0.101`) when `VSTEST_ARTIFACTS_DIRECTORY` is not in its environment. That variable is set by the SDK's `dotnet test` command (`dotnet.dll`, decompiled with `ilspycmd`: `TestCommand.FromParseResult` sets it only when `VSTestArtifactsDirectory.GetOrCreate()` returns a path). On Linux, `VSTestArtifactsDirectory.GetBaseDirectory()` uses `VSTEST_ARTIFACTS_BASE_DIRECTORY` if set, otherwise `/run/user/<euid>`, and throws when that directory does not exist; `GetOrCreate` catches the `IOException`, sets no variable, and vstest.console then warns.

- `/run/user/0` does not exist in this sandbox (`ls: cannot access '/run/user/0'`).
- With the CLI trace on (`DOTNET_CLI_VSTEST_TRACE=1 dotnet test tests/Reihitsu.Core.Test/Reihitsu.Core.Test.csproj -c Release --no-build --verbosity minimal --filter "FullyQualifiedName~CasingUtilitiesTests.ToCamelCaseTest"`):
  ```
  Could not create an artifacts directory, vstest.console will choose one:
  System.IO.IOException: Could not use a private base directory: '/run/user/0' does not exist. This is common in containers and CI agents that have no systemd-logind session. Set the VSTEST_ARTIFACTS_BASE_DIRECTORY environment variable to override the base directory used for the artifacts directory.
  ```
- The same plain call with `VSTEST_ARTIFACTS_BASE_DIRECTORY=$(mktemp -d)` prints no warning.
- A package bump does not help: with `tests/Reihitsu.Core.Test` temporarily on `Microsoft.NET.Test.Sdk` 18.13.0 (restored `testhost/18.13.0`), the same run still printed the warning; the change was reverted. The `build/` targets of 18.12.0 and 18.13.0 are identical, and neither package contains the string.

## Before and after

Command: `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/test-sdk-warning/timing.log scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.CasingUtilitiesTests.ToCamelCaseTest"`

Before (3a734cf state of `scripts/test.sh`):
```
Passed!  - Failed:     0, Passed:    15, Skipped:     0, Total:    15, Duration: 72 ms - Reihitsu.Core.Test.dll (net11.0)
VSTEST_ARTIFACTS_DIRECTORY environment variable was not found, falling back to a user-private temporary directory. This is most likely caused by an outdated Microsoft.NET.Test.Sdk package reference in the test project.
```

After: exit 0, `grep -c VSTEST_ARTIFACTS_DIRECTORY` on the output gives `0`; the last line is the `Passed!` summary. No `/tmp/reihitsu-vstest-*` directory remains afterwards. With a caller-set `VSTEST_ARTIFACTS_BASE_DIRECTORY`, the run passes without the warning, the caller's directory is kept, and the script creates none.

## Policy owners
`rg -n "VSTEST_|mktemp|trap" scripts/` — the only environment setup of test hosts in `scripts/test.sh` is the `GLIBC_TUNABLES` block (a run setting, a different mechanism and target: test hosts, not `dotnet test`); `mktemp` elsewhere only in `scripts/lib/dotnet-env.sh` (installer download). No existing owner of this policy; the new block follows the `GLIBC_TUNABLES` block's shape (Linux only, caller's value wins).

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: empty (no `src` change). Change: `scripts/test.sh` +14 lines, `scripts/README.md` +4 lines. No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.CasingUtilitiesTests.ToCamelCaseTest"` — `Passed! - Failed: 0, Passed: 15`, no warning.
- `scripts/test.sh --project tooling --filter "FullyQualifiedName~TestScript"` — `Passed! - Failed: 0, Passed: 46`.
- `scripts/test.sh --project architecture` — `Passed! - Failed: 0, Passed: 331`.
- `shellcheck` is not installed in the sandbox; not run.

## Disputed tests or scope
_None._ The issue's goals are proposals; of its three candidates, the variable set by `scripts/test.sh` is the one that removes the warning, the package version is not.

## Architecture findings
_None._

## Follow-up candidates
- The SonarCloud workflow calls `dotnet test` itself (`scripts/README.md`, *Hang timeout*), not `scripts/test.sh`, so it would still print the warning if its runner has no `/run/user/<uid>`. Whether GitHub-hosted runners have it was not checked here. Small (set `VSTEST_ARTIFACTS_BASE_DIRECTORY` in that job); left to the lead, it is noise only.
