Role: validator
Commit: 02bfeb23dc3cb30e06b5c299f5e72bcd9d2b24c7
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 15075/15075; Formatter 9152/9152; Core 1006/1006; Cli 482 passed, 1 skipped (483); ArchitectureTests 282/282; Tooling 336/336; Playground 175/175. 0 failed |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds lines to test files (RH3004 and RH7004 test files, `git diff --numstat origin/main...HEAD`) |

## Failures
None.

## Log
Full output outside the repository:
- /tmp/rh7004-prepare.log
- /tmp/rh7004-build.log
- /tmp/rh7004-test.log (default run)
- /tmp/rh7004-linecount.log (line-count rows)
