Role: validator
Commit: 92a930bd15a47f467734d76a0e20b07e05f22c43
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (RH5111 and RH6023 sources, tests, resx, AssignmentExpressionUtilities.cs) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | covered by the default run |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 18167/0 failed; Formatter 13382/0; Core 1126/0; Cli 703 passed, 0 failed, 1 skipped; ArchitectureTests 367/0; Tooling 629/0; Playground.Test 179/0 |
| line-count rows | ok | selfhosting filter Name~RH2008\|Name~RH2111: 16 passed, 0 failed |

## Failures
None.

## Log
/tmp/rh5111-build.log (build)
/tmp/rh5111-test.log (default run, --no-build)
/tmp/rh5111-linecount.log (line-count rows)
