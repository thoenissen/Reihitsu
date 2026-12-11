Role: validator
Commit: d217eb1de084942332f8ff7b5f0671ebd4a0a465
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 15404 passed / 0 failed / 0 skipped; Formatter 9186 / 0 / 0; Core 1013 / 0 / 0; Cli 482 / 0 / 1 skipped; ArchitectureTests 282 / 0 / 0; Tooling 336 / 0 / 0; Playground 175 / 0 / 0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds 780 lines to `tests/Reihitsu.Analyzer.Test/Clarity/RH3103UseShorthandForNullableTypesTriviaTests.cs` |

## Failures
None.

## Log
/tmp/validator-run/test.log (default run), /tmp/validator-run/linecount.log (line-count rows), /tmp/validator-run/build.log, /tmp/validator-run/prepare.log
