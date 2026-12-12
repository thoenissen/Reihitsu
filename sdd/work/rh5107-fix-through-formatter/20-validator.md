Role: validator
Commit: 33d493e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present; nothing installed |
| scripts/build.sh | ok | Release build, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 15616 passed, 0 failed, 0 skipped; Formatter 9222 passed, 0 failed; Core 1013 passed; Cli 482 passed, 0 failed, 1 skipped; ArchitectureTests 282 passed; Tooling 336 passed; Playground 175 passed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to two test files) |

## Failures
None.

Note: the repair-round run on e0003fd failed in `Reihitsu.Analyzer.Test` (`RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixCostTests.ApplyingTheFixGrowsLinearlyWithTheNumberOfParameters`, ratio 20.56 against a bound of 20). On this tree the same project passed in full. This run is the one counted; the failing test was not rerun.

## Log
- Default run (full output): /tmp/val-test-default.log
- Line-count rows: /tmp/val-linecount.log
- Build: /tmp/val-build.log
- Prepare: /tmp/val-prepare.log
