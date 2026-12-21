Role: validator
Commit: 903be7f
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present in /root/.dotnet, nothing installed |
| build-free check | not build-free | tests/Reihitsu.Formatter.Test/Regression/BlankLines/ClosingBracketBlankLineTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff touches no rule page under documentation/rules/ |
| scripts/build.sh | ok | 0 Warning(s), 0 Error(s) |
| scripts/test.sh --no-build | ok | Analyzer 17057/17057; Formatter 11746/11746; Core 1071/1071; Cli 668 passed, 1 skipped, 0 failed; ArchitectureTests 331/331; Tooling 506/506; Playground 175/175 |
| line-count rows | ok | SelfHosting 16/16 passed (filter Name~RH2008|Name~RH2111); the diff adds 27 lines to a test file |

## Failures
_None._

## Log
Build: /tmp/fmt019-val/build.txt
Default run: /tmp/fmt019-val/test.txt
Line-count rows: /tmp/fmt019-val/linecount.txt
