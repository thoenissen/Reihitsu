Role: validator
Commit: 99f94ce
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.101 at /root/.dotnet); nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 14629 passed; Formatter 9152 passed; Core 1009 passed; Cli 482 passed, 1 skipped; ArchitectureTests 282 passed; Tooling 336 passed; Playground 175 passed; 0 failed in every project |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to test files) |

## Failures
None.

## Log
/tmp/rh5109-validator/prepare.log, /tmp/rh5109-validator/build.log, /tmp/rh5109-validator/test.log, /tmp/rh5109-validator/linecount.log
