Role: validator
Commit: ee1f3acf4958d9d80703fd26decc61f025c807fd
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16920/0 failed; Formatter 10434/0; Core 1007/0; Cli 509 passed, 0 failed, 1 skipped; ArchitectureTests 302/0; Tooling 404/0; Playground 175/0. Default set, no `--filter` or `--project` |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: SelfHosting.Test 16 passed, 0 failed. Run because the diff adds lines to test files (27 test files) |

## Failures
None.

## Log
- Default run: /tmp/val-test.log
- Build: /tmp/val-build.log
- Line-count rows: /tmp/val-linecount.log
- Timing log: sdd/work/attribute-list-interior-comment/timing.log
