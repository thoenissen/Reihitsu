Role: validator
Commit: 6709bac
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (/root/.dotnet, 11.0.101) |
| build-free check | not build-free | src/ and tests/ paths changed (Analyzer, Documentation tests, ArchitectureTests) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 23563/0 failed; Formatter 14913/0; Core 1234/0; Cli 930/0 (4 skipped); ArchitectureTests 368/0; Tooling 637/0; Playground 633/0 |
| line-count rows | ok | test files gained lines; SelfHosting RH2008/RH2111 filter 16/16 passed |

## Failures
None.

## Log
/tmp/validator-test.log (default run), /tmp/validator-build.log (build), /tmp/validator-linecount.log (line-count rows)
