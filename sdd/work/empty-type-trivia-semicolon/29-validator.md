Role: validator
Commit: 8ae2bff9dff11b72a44745ea9ffc4d0b05bf8c2b
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 15046/15046; Formatter 9152/9152; Core 1006/1006; Cli 482 passed, 1 skipped (483); ArchitectureTests 282/282; Tooling 336/336; Playground 175/175. 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed (the diff adds lines to RH5412 analyzer test file) |

## Failures
None.

## Log
/tmp/v2066-build.log (build), /tmp/v2066-test.log (default run), /tmp/v2066-linecount.log (line-count rows)
