Role: validator
Commit: 458ef55aa65259ab3833af24305e8b06b21ba539
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present under /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release build; 0 warnings, 0 errors |
| dotnet build-server shutdown | ok | MSBuild and VBCSCompiler servers shut down before the test run |
| scripts/test.sh --no-build | ok | Analyzer 14949 passed, 0 failed, 0 skipped; Formatter 9152 passed, 0 failed, 0 skipped; Core 1013 passed, 0 failed, 0 skipped; Cli 482 passed, 0 failed, 1 skipped; ArchitectureTests 282 passed, 0 failed, 0 skipped; Tooling 336 passed, 0 failed, 0 skipped; Playground 175 passed, 0 failed, 0 skipped |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed, 0 skipped. Run because the diff adds lines to test files |

## Failures
None.

## Log
/tmp/rh5113-validator17/01-prepare.log
/tmp/rh5113-validator17/02-build.log
/tmp/rh5113-validator17/03-test.log (default run, exit 0)
/tmp/rh5113-validator17/04-line-count.log (line-count rows, exit 0)
