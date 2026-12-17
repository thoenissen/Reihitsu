Role: validator
Commit: 7395c15d2a786082d145d08b83aa05f4c5609deb
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16513/16513; Formatter 9673/9673; Core 1007/1007; Cli 501 passed, 1 skipped (of 502); ArchitectureTests 302/302; Tooling 365/365; Playground 175/175. 0 failed |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed (diff adds lines to test files) |

## Failures
None.

## Log
/tmp/val-test.log (default run), /tmp/val-linecount.log (line-count rows), /tmp/val-build.log (build), /tmp/val-prepare.log (prepare)
