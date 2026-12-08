Role: validator
Commit: d37a30dd81145a974da9d80d37036fd47d8d71f1
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 14055/0 failed; Formatter 9095/0; Core 1003/0; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282/0; Tooling 309/0; Playground 175/0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to test files) |

## Failures
None.

## Log
/tmp/validator-prepare.log, /tmp/validator-build.log, /tmp/validator-test.log (default run), /tmp/validator-linecount.log (line-count rows)
