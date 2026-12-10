Role: validator
Commit: 984c853e80cf18911ac607c2a1c4e3c4e9056147
Verdict: pass

## #2077

Covered by the whole run below: the Release build and the default test run are green on this tree, and the line-count rows pass. No per-issue failures.

## #2092

Covered by the whole run below: the Release build and the default test run are green on this tree, and the line-count rows pass. No per-issue failures.

## #2093

Covered by the whole run below: the Release build and the default test run are green on this tree, and the line-count rows pass. No per-issue failures.

## Whole run

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.101 at /root/.dotnet) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 14600/14600; Formatter 9150/9150; Core 1009/1009; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282/282; Tooling 336/336; Playground 175/175 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed |

## Failures
None.

## Log
- Default run: /tmp/val-test.log
- Build: /tmp/val-build.log
- Line-count rows: /tmp/val-linecount.log
