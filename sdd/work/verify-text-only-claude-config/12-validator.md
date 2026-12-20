Role: validator
Commit: 23d78eb
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16920/0 failed; Formatter 10434/0; Core 1007/0; Cli 509 passed, 1 skipped, 0 failed; ArchitectureTests 302/0; Tooling 417/0; Playground 175/0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed (diff adds lines to tests/Reihitsu.Tooling.Test) |

## Failures
None.

## Log
/tmp/vt-prepare.log, /tmp/vt-build.log, /tmp/vt-test.log, /tmp/vt-linecount.log
