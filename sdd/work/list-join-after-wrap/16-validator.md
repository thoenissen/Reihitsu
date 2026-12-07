Role: validator
Commit: fa941b2c836bdbae487402909e120566423d588b
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.100 in $HOME/.dotnet); nothing installed by this run |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 13964/0 failed; Formatter 9060/0; Core 1003/0; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282/0; Tooling 288/0; Playground 175/0 |
| line-count rows | ok | 18 passed, 0 failed (`--project selfhosting --filter "Name~RH2008|Name~RH2111"`); run because the diff adds lines to test files |

## Failures
None.

## Log
/tmp/validator-list-join/prepare.log
/tmp/validator-list-join/build.log
/tmp/validator-list-join/test.log
/tmp/validator-list-join/linecount.log
