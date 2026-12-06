Role: validator
Commit: 1be185cc3a1a2bf132b7a91f5825fb3d14b63865
Verdict: pass

## Whole run

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13941 passed; Formatter 8956 passed; Core 1003 passed; Cli 482 passed, 1 skipped; ArchitectureTests 282 passed; Tooling 288 passed; Playground 175 passed; 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds lines to test files (IndexerParameterListJoinTests.cs, RH5110/RH5417 analyzer tests, and others) |

## Failures
None.

## Log
- Default run: /tmp/validator/test-default.log
- Line-count rows: /tmp/validator/line-count.log
