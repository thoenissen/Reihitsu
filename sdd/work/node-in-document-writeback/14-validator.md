Role: validator
Commit: 4d8ea7d74fdc4cdc56ee272e01daef5097498a54
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 14939 passed / 0 failed / 0 skipped; Formatter 9154 / 0 / 0; Core 1006 / 0 / 0; Cli 482 / 0 / 1 skipped (of 483); Architecture 282 / 0 / 0; Tooling 336 / 0 / 0; Playground 175 / 0 / 0. Exit 0. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds 1045 lines to RH5403StatementMustNotBeOnSingleLineAnalyzerTests.cs and 38 to ReihitsuFormatterDetachedRootTests.cs. |

## Failures
None.

## Log
- Default run, full output: `/tmp/validator-14/test-default.log`
- Line-count rows, full output: `/tmp/validator-14/line-count-rows.log`
- Prepare and build logs: `/tmp/validator-14/prepare.log`, `/tmp/validator-14/build.log`
