Role: validator
Commit: b3f2d3213df135f67c45757d97096c4dec9eafc9
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 13693 passed; Formatter 7978 passed; Core 1001 passed; Cli 482 passed, 1 skipped (OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory); ArchitectureTests 282 passed; Tooling 288 passed; Playground 132 passed; 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds 598 lines to a test file (RH1002 builder conversion tests) |

## Failures
None.

## Log
/tmp/rh1002-validator/test.log (default run), /tmp/rh1002-validator/linecount.log (line-count rows), /tmp/rh1002-validator/build.log, /tmp/rh1002-validator/prepare.log
