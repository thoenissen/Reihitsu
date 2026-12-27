Role: validator
Commit: 2a37c88849f1816e73cf9ee41536fae451574ef8
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Core/RegionDirectiveUtilities.cs and nine test files under tests/ (Analyzer, Core, Formatter) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (default run covers them) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 22892/22892; Formatter 14912/14912; Core 1234/1234; Cli 930 passed, 4 skipped, 0 failed; ArchitectureTests 368/368; Tooling 637/637; Playground 633/633; SelfHosting covered in the line-count run. No failures. |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16/16 passed |

## Failures
None.

## Log
Full captured output (outside the repository):
- /tmp/validator-build.log (build)
- /tmp/validator-test.log (default run, --no-build)
- /tmp/validator-linecount.log (line-count rows)
Timing log: /home/user/Reihitsu/sdd/work/region-description-slashes/timing.log
