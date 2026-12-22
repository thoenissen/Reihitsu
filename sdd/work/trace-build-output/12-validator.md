Role: validator
Commit: 1840ed9e231934f9edae7e3e4aa55b8cce2841b7
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at $HOME/.dotnet |
| build-free check | not build-free | tests/Reihitsu.Tooling.Test/Unit/TraceScriptBuildOutputTests.cs, scripts/trace.sh, .github/dotnet-coverage.settings.xml |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17083/0 failed; Formatter 11746/0; Core 1071/0; Cli 668 passed, 1 skipped, 0 failed; ArchitectureTests 331/0; Tooling 511/0; Playground 175/0; SelfHosting 16/0 (line-count filter run) |
| line-count rows | ok | 16 passed, 0 failed |

## Failures
None.

## Log
/tmp/validator-build.log, /tmp/validator-test.log, /tmp/validator-linecount.log
