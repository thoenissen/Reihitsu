Role: validator
Commit: 6c0c5115b9d45c651020ed641ce9eb93007f529d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (including src/Reihitsu.Analyzer.Package/README.MD and documentation/rules/RH5310.md); the check printed no error |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | run as part of the default set (see test run below) |
| scripts/build.sh | ok | Release build, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 27854/27854; Formatter 15519/15519; Core 1292/1292; Cli 934 passed, 4 skipped, 0 failed (938 total); ArchitectureTests 375/375; Tooling 653/653; Playground 332/332. No failures. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111|Name~RH2010"`: 27 passed, 0 failed, 0 skipped |

## Failures
None.

## Log
/tmp/validator-build.log (build)
/tmp/validator-test.log (default test run)
/tmp/validator-linecount.log (line-count rows)
