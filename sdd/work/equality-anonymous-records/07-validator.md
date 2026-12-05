Role: validator
Commit: aad262f
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 13834 passed; Formatter 7978 passed; Core 1003 passed; Cli 482 passed, 1 skipped; ArchitectureTests 282 passed; Tooling 288 passed; Playground 175 passed. 0 failed |
| line-count rows | ok | selfhosting `Name~RH2008\|Name~RH2111`: 18 passed, 0 failed (the diff adds lines to two analyzer test files) |

## Failures
None.

## Log
/tmp/validator-equality/prepare.log, /tmp/validator-equality/build.log, /tmp/validator-equality/test.log, /tmp/validator-equality/line-count.log
