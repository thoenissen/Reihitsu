Role: validator
Commit: eb75b66a620a1fac045a5a676ec093cdd0e04f6f
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | `scripts/lib/timing.sh`, `tests/Reihitsu.Tooling.Test/Unit/TestScriptTimingLogTests.cs` |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 20330/20330; Formatter 13743/13743; Core 1151/1151; Cli 703 passed, 1 skipped, 0 failed; ArchitectureTests 368/368; Tooling 636/636; Playground 179/179 (0 failed in all) |
| line-count rows | ok | SelfHosting 16/16 passed, 0 failed, 0 skipped |

## Failures
None.

## Log
/tmp/vtest.log (default run, `scripts/test.sh --no-build`); /tmp/vbuild.log (build); /tmp/vrows.log (line-count rows)
