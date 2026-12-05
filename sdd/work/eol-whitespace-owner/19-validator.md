Role: validator
Commit: 6e0279ab37ddd440e5497dc48fbbb6bbc20fc3f4
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11 SDK present, nothing installed |
| scripts/build.sh | ok | Release build, 0 warning(s), 0 error(s) |
| scripts/test.sh --no-build | ok | Analyzer 13870/13870, Formatter 8634/8634, Core 1003/1003, Cli 482 passed + 1 skipped of 483, ArchitectureTests 282/282, Tooling 288/288, Playground 175/175; 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed. Run because the diff adds lines to test files (e.g. EndOfLineWhitespaceOwnerTests.cs, +1499) |

## Failures
None.

## Log
/tmp/validator-19/prepare.log, /tmp/validator-19/build.log, /tmp/validator-19/test.log, /tmp/validator-19/linecount.log
