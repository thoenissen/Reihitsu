Role: validator
Commit: 69228c1
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13302 passed / 0 failed / 0 skipped; Formatter 7951 / 0 / 0; Core 1001 / 0 / 0; Cli 482 / 0 / 1 skipped; ArchitectureTests 282 / 0 / 0; Tooling 288 / 0 / 0; Playground 113 / 0 / 0 |
| line-count rows | ok | `selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed / 0 failed |
| self-hosting rows requested by skeptic | ok | `selfhosting --filter "Name~RH3002|Name~RH3003"`: 53 passed / 0 failed |

The diff adds lines to test files under tests/Reihitsu.Analyzer.Test, so the line-count rows ran.

## Failures
None.

## Log
/tmp/val-build.log (build), /tmp/val-test.log (default run), /tmp/val-linecount.log (line-count rows), /tmp/val-skeptic-rows.log (RH3002/RH3003 self-hosting rows)
