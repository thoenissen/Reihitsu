Role: validator
Commit: ae59b36
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.101 at /root/.dotnet), nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer.Test 14894 passed; Formatter.Test 9152 passed; Core.Test 1009 passed; Cli.Test 482 passed, 1 skipped; ArchitectureTests 282 passed; Tooling.Test 336 passed; Playground.Test 175 passed. 0 failed |
| line-count rows | ok | SelfHosting.Test `Name~RH2008\|Name~RH2111`: 18 passed, 0 failed (the diff adds lines to test files) |

## Failures
None.

## Log
- Default run: /tmp/validator-host-reference-set-owner/test.log
- Build: /tmp/validator-host-reference-set-owner/build.log
- Prepare: /tmp/validator-host-reference-set-owner/prepare.log
- Line-count rows: /tmp/validator-host-reference-set-owner/linecount.log
