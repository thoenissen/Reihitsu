Role: validator
Commit: 035c657
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present: 11.0.101 at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 14361/14361 passed; Formatter 9150/9150; Core 1003/1003; Cli 482 passed, 1 skipped (of 483); ArchitectureTests 282/282; Tooling 309/309; Playground 175/175; SelfHosting not in default set |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed |

## Failures
None.

## Log
Default run: /tmp/validator-test.log
Line-count rows: /tmp/validator-linecount.log
Build: /tmp/validator-build.log
Prepare: /tmp/validator-prepare.log
