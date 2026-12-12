Role: validator
Commit: 2e3c11548f6e89a0aa07950f1d90208c7b6a5b3d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 15778/15778; Formatter 9297/9297; Core 1007/1007; Cli 482 passed, 1 skipped, 483 total; ArchitectureTests 295/295; Tooling 351/351; Playground 175/175. No failures. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed. Run because the diff adds lines to test files (RH3208 moved-statement tests, RH5002, RH5011, RH5029, RH5103, SyntaxIndentationUtilitiesTests, and others). |

## Failures
None.

## Log
Captured outside the repository:
- /tmp/val/prepare.log
- /tmp/val/build.log
- /tmp/val/test.log (default run)
- /tmp/val/linecount.log (line-count rows)
