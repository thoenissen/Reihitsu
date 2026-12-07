Role: validator
Commit: 9edb821
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 13967/13967; Formatter 9091/9091; Core 1003/1003; Cli 482 passed, 1 skipped (483 total); ArchitectureTests 282/282; Tooling 288/288; Playground 175/175. 0 failed |
| line-count rows | not run | `git diff --numstat origin/main...HEAD` shows no C# file in any test project |

## Failures
none

## Log
/tmp/validator-gh-api-route/test.log (build log: /tmp/validator-gh-api-route/build.log; prepare log: /tmp/validator-gh-api-route/prepare.log)
