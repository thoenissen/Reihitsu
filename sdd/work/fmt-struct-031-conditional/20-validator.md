Role: validator
Commit: 85135def3b2625adb302e7caf7bc0eae2acfc765
Verdict: pass

Note: HEAD (e3837ee) differs from the audited tree only in `sdd/work/` files, so the run covers the audited tree.

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 15750/15750; Formatter 9297/9297; Core 1013/1013; Cli 482 passed, 1 skipped, 0 failed (of 483); ArchitectureTests 295/295; Tooling 351/351; Playground 175/175 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed |

## Failures
_None._

## Log
- Build: /tmp/val-build.log
- Default run: /tmp/val-test.log
- Line-count rows: /tmp/val-linecount.log
