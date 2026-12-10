Role: validator
Commit: de0590183221ce8d84c75791c18f3ebca9a6c6b1
Verdict: #1475: pass; #1740: pass

## thoenissen/Reihitsu#1475

The validator ran once on the final tree for the whole run; the results are in `## Whole run`. No failures attributed to this issue.

### Failures
None.

## thoenissen/Reihitsu#1740

The validator ran once on the final tree for the whole run; the results are in `## Whole run`. No failures attributed to this issue.

### Failures
None.

## Whole run

### Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 14894 passed; Formatter 9152 passed; Core 1006 passed; Cli 482 passed, 1 skipped; ArchitectureTests 282 passed; Tooling 336 passed; Playground 175 passed. 0 failed in every project |
| line-count rows (`scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`) | ok | SelfHosting.Test 18 passed, 0 failed. Run because the diff adds 3 lines to `tests/Reihitsu.Core.Test/UsingDirectiveOrderingUtilitiesTests.cs` (and 13 deletions in a second test file) |

### Failures
None.

### Log
- Default run: /tmp/val-test.log
- Line-count rows: /tmp/val-linecount.log
- Build: /tmp/val-build.log
- Prepare: /tmp/val-prepare.log
