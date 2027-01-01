Role: validator
Commit: 7a7afe81c4299543695924e8491c07da4cdc69bc
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (full list in the diff against origin/main) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; full default run covers them |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 27508 passed; Formatter 15501 passed; Core 1292 passed; Cli 934 passed, 4 skipped; ArchitectureTests 375 passed; Tooling 653 passed; Playground 332 passed. 0 failed in every project |
| line-count rows | ok | 16 passed, 0 failed (SelfHosting, filter Name~RH2008|Name~RH2111) |

## Failures
None.

## Log
/tmp/validator-build.log (build)
/tmp/validator-test.log (default run, --no-build)
/tmp/validator-linecount.log (line-count rows)
