Role: validator
Commit: dd6b232
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13546/13546; Formatter 7978/7978; Core 1001/1001; Cli 482 passed, 1 skipped (483 total); ArchitectureTests 282/282; Tooling 288/288; Playground 132/132; 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed. Run because the diff adds lines to test files (RH5111 FixGuard tests, ConditionalAccess tests, AssignmentsMustHaveProperLineBreaks tests) |

## Failures
None.

## Log
/tmp/rh5111-val/test.log (default run), /tmp/rh5111-val/build.log, /tmp/rh5111-val/prepare.log, /tmp/rh5111-val/linecount.log
