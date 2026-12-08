Role: validator
Commit: 6318cdc4496b5429bb60228226061a4264c1a205
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 14018/14018 passed; Formatter 9091/9091; Core 1003/1003; Cli 482 passed, 1 skipped (of 483); ArchitectureTests 282/282; Tooling 309/309; Playground 175/175; SelfHosting not in default set |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed. Run because the diff adds 336 + 283 + 108 + other lines to test files |

## Failures
None.

## Log
- /tmp/val-prepare.log
- /tmp/val-build.log
- /tmp/val-test.log (default run, exit 0)
- /tmp/val-linecount.log (line-count rows, exit 0)
