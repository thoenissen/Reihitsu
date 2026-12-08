Role: validator
Commit: 3b2900b40725924edf77403113e20dc3ab8a5bb3
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | analyzer 14011/14011; formatter 9091/9091; core 1003/1003; cli 482 passed, 1 skipped, 0 failed; architecture 282/282; tooling 309/309; playground 175/175; selfhosting 18/18 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to two test files, RH5002 and RH5008 test classes) |

## Failures
None.

Note: the one skipped Cli test is outside this change's files; the run does not name it in the summary line, so it is reported as found.

## Log
/tmp/validator-out/test.log (default run), /tmp/validator-out/build.log, /tmp/validator-out/prepare.log, /tmp/validator-out/linecount.log
