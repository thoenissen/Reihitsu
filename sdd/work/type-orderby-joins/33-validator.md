Role: validator
Commit: 4d5644029695b6b4b738c756b9006917cf206f4e
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at $HOME/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (formatter, analyzer tests, CLI tests, formatter tests) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17165/17165; Formatter 12051/12051; Core 1071/1071; Cli 672 passed, 1 skipped, 0 failed (673); Architecture 331/331; Tooling 508/508; Playground 175/175 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed |

## Failures
None.

## Log
/tmp/validator-test.log (default run, no-build)
/tmp/validator-linecount.log (line-count rows)
/tmp/validator-build.log (build)
