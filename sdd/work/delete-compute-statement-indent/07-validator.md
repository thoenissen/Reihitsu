Role: validator
Commit: f660177
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Core/SyntaxIndentationUtilities.cs, tests/Reihitsu.Core.Test/SyntaxIndentationUtilitiesTests.cs; no rule page under documentation/rules changed |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16944/0 failed; Formatter 10638/0; Core 1007/0; Cli 639 passed, 1 skipped, 0 failed; ArchitectureTests 331/0; Tooling 472/0; Playground 175/0 |
| line-count rows | ok | diff adds 4 lines to a test file; selfhosting filter RH2008|RH2111: 16 passed, 0 failed |

## Failures
None.

## Log
/home/user/validator-out/build.log
/home/user/validator-out/test.log
/home/user/validator-out/linecount.log
