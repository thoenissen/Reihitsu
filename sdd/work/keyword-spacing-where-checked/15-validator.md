Role: validator
Commit: c3287917
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13910 passed; Formatter 8837 passed; Core 1003 passed; Cli 482 passed, 1 skipped (of 483); ArchitectureTests 282 passed; Tooling 288 passed; Playground 175 passed. 0 failed. A first attempt was cut off by my own shell timeout before finishing (no failure); the run was repeated once from the start in full. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds lines to test files (CheckedOperatorSpacingTests.cs, VerbatimIdentifierKeywordSpacingTests.cs, RH3205/RH3206/RH5110 analyzer tests, and two LineBreaks regression tests). |

## Failures
None.

## Log
/tmp/validator-keyword/test.log (default run, exit 0)
/tmp/validator-keyword/linecount.log (line-count rows, exit 0)
/tmp/validator-keyword/build.log (build, 0 warnings, 0 errors)
/tmp/validator-keyword/prepare.log (prepare, exit 0)
