Role: validator
Commit: d7ff1a41247a99c456ef2258185bc47ca43f2e8d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.100 at /root/.dotnet), nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13676/0 failed/0 skipped; Formatter 7978/0/0; Core 1001/0/0; Cli 482/0/1; ArchitectureTests 282/0/0; Tooling 288/0/0; Playground 175/0/0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed, 0 skipped. Run because the diff adds 520 lines to `tests/Reihitsu.Playground.Test/InputBurstTests.cs` (and 77 and 63 to two new test files) |

## Failures
None.

## Log
/tmp/validator-playground-keystroke/prepare.log
/tmp/validator-playground-keystroke/build.log
/tmp/validator-playground-keystroke/test.log
/tmp/validator-playground-keystroke/linecount.log
