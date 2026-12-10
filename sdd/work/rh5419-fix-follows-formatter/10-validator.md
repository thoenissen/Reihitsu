Role: validator
Commit: 09f8aab4e3ebd5211dec7d650e3bcd11c90d3472
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 14600/14600; Formatter 9150/9150; Core 1009/1009; Cli 482 passed, 1 skipped (of 483); ArchitectureTests 282/282; Tooling 336/336; Playground 175/175. 0 failed |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed (diff adds lines to RH5419 analyzer test file) |

## Failures
None.

## Log
/tmp/rh5419-validator/test.log (default run), /tmp/rh5419-validator/linecount.log (line-count rows), /tmp/rh5419-validator/build.log, /tmp/rh5419-validator/prepare.log
