Role: validator
Commit: 115834401141ea836bc2497e5e1b9c52ca02326f
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 15899/0 failed; Formatter 9297/0; Core 1013/0; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 295/0; Tooling 351/0; Playground 175/0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds lines to test files under tests/Reihitsu.Analyzer.Test/Clarity/RH3005*) |

## Failures
None.

## Log
/tmp/rh3005-validate/test.log (default run), /tmp/rh3005-validate/build.log, /tmp/rh3005-validate/prepare.log, /tmp/rh3005-validate/linecount.log
