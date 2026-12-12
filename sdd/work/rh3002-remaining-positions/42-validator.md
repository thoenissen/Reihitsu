Role: validator
Commit: 670cf845c7efda0af45762aad5fbeaa707e54c5e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present; nothing installed |
| scripts/build.sh | ok | Release: 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 15647 passed, 0 failed, 0 skipped; Formatter 9219 passed, 0 failed; Core 1013 passed; Cli 482 passed, 0 failed, 1 skipped; ArchitectureTests 282 passed; Tooling 336 passed; Playground 175 passed. Exit 0, every project of the default set ran. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to test files) |

## Failures
None.

## Log
/tmp/rh3002-validator2/test.log (default run), /tmp/rh3002-validator2/linecount.log (line-count rows), /tmp/rh3002-validator2/build.log, /tmp/rh3002-validator2/prepare.log
