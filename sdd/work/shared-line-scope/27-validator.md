Role: validator
Commit: bd53e539eae5e53a10d3b92e87ebf34ea833f9d7
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16615/16615; Formatter 9603/9603; Core 1007/1007; Cli 495 passed, 1 skipped (496 total); ArchitectureTests 302/302; Tooling 365/365; Playground 175/175; 0 failed in every project |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed |

The diff adds lines to test files (RH5417 test file alone +1374), so the line-count rows were run.

## Issue sections
- thoenissen/Reihitsu#1773 (SHARED-FIX-007 shared line for gap-only fixes): covered by the whole-run results above; no failure attributable to it.
- thoenissen/Reihitsu#1443 (RH5417 closing brace moved off the edited line): covered by the whole-run results above; no failure attributable to it.

## Whole run
Build: 0 warnings, 0 errors. Default run: all seven projects passed with 0 failures. Line-count rows: 18/18 passed.

## Failures
None.

## Log
/tmp/validator-shared-line-scope/test.log (default run), /tmp/validator-shared-line-scope/build.log, /tmp/validator-shared-line-scope/prepare.log, /tmp/validator-shared-line-scope/line-count.log
