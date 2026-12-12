Role: validator
Commit: 2508950
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, no install needed |
| scripts/build.sh | ok | Release build succeeded; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | analyzer 16008 passed; formatter 9596 passed; core 1007 passed; cli 495 passed, 1 skipped (of 496); architecture 295 passed; tooling 351 passed; playground 175 passed; 0 failed in every project |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to test files) |

## Failures
None.

## Log
/tmp/validator-unsup/prepare.log, /tmp/validator-unsup/build.log, /tmp/validator-unsup/test.log, /tmp/validator-unsup/linecount.log
