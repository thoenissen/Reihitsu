Role: validator
Commit: b51473efe80b6245e285c60505894651f17ec42e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.100 already present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13967 passed / 0 failed; Formatter 9091 / 0; Core 1003 / 0; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282 / 0; Tooling 288 / 0; Playground 175 / 0 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed / 0 failed. Run because the diff adds lines to test files (CaseKeywordSpacingTests.cs +843, RH5205 test +52, two spacing tests changed) |

## Failures
None.

## Log
/tmp/validator-case-literal-spacing/build.log
/tmp/validator-case-literal-spacing/test.log
/tmp/validator-case-literal-spacing/linecount.log
