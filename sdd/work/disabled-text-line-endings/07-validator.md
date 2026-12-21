Role: validator
Commit: 30eb127
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs, tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineLineEndingTests.cs, tests/Reihitsu.Analyzer.Test/Formatting/RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests.cs, tests/Reihitsu.Analyzer.Test/Naming/RH4106PrivateFieldCasingAnalyzerTests.cs, tests/Reihitsu.Analyzer.Test/Ordering/RH7107PropertyAccessorsMustFollowOrderAnalyzerTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; no rule page under documentation/rules/ changed |
| scripts/build.sh | ok | Release build succeeded, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17079/17079; Formatter 11745/11745; Core 1071/1071; Cli 668 passed, 1 skipped, 0 failed; ArchitectureTests 331/331; Tooling 506/506; Playground 175/175 |
| line-count rows | ok | SelfHosting 16/16 (scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111") |

## Failures
None.

Note: the one skipped Cli test is a skip reported by the run, not a failure. It is not diagnosed here.

## Log
Default run: /tmp/validator-test.log
Build: /tmp/validator-build.log
Line-count rows: /tmp/validator-linecount.log
Timing: /home/user/Reihitsu/sdd/work/disabled-text-line-endings/timing.log
