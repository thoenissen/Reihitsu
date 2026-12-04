Role: validator
Commit: ecbe70c079dbcd020ec083f241528102b4b6590a
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13629/13629; Formatter 7978/7978; Core 1003/1003; Cli 482 passed, 1 skipped, 483 total; ArchitectureTests 282/282; Tooling 288/288; Playground 132/132. 0 failed in every project |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed. The diff adds lines to test files (RegionDirectiveUtilitiesTests.cs, the RH7303/RH7304/RH7305/RH7308/RH7310/RH7311 analyzer test files, and the RH7304 formatter test file) |

## Failures
(none)

## Log
/tmp/validator-typeregion/prepare.log
/tmp/validator-typeregion/build.log
/tmp/validator-typeregion/test.log
/tmp/validator-typeregion/linecount.log
