Role: validator
Commit: 2efc45d7ba68fa1ad120d95fc6b266d49b5999ba
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release build succeeded, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16190/16190; Formatter 9334/9334; Core 1007/1007; Cli 482 passed, 1 skipped (483 total); ArchitectureTests 295/295; Tooling 351/351; Playground 175/175. 0 failed in every project |
| line-count rows (`scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`) | ok | 18/18 passed, 0 failed, run after the default run because the diff adds lines to test files (RH5404 lines-above-members, RH5404 code-fix cost, RH5417, RH5403, RH5303/5304/5305/5308 and RH3005 test classes) |

## Failures
None.

## Log
Default run: /tmp/kplc/test.log (exit 0, marker TEST_EXIT=0)
Build: /tmp/kplc/build.log (BUILD_EXIT=0)
Prepare: /tmp/kplc/prepare.log
Line-count rows: /tmp/kplc/linecount.log (LC_EXIT=0)
