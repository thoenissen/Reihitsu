Role: validator
Commit: ca84f403865a181ce456639a833491911274d4d0
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | analyzer 13906 passed; formatter 8764 passed; core 1003 passed; cli 482 passed, 1 skipped; architecture 282 passed; tooling 288 passed; playground 175 passed; 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to test files) |

## Failures
None.

## Log
/tmp/val-accessor/test.log (default run), /tmp/val-accessor/build.log, /tmp/val-accessor/prepare.log, /tmp/val-accessor/linecount.log
