Role: validator
Commit: 1cb46acca784308f5c692f2e2517ab64def6a042
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 already present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13758/0 failed; Formatter 7978/0; Core 1001/0; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282/0; Tooling 288/0; Playground 132/0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to two test files) |

## Failures
None.

## Log
/tmp/rh5404-validator/build.log
/tmp/rh5404-validator/test.log
/tmp/rh5404-validator/linecount.log
