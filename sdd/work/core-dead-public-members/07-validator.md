Role: validator
Commit: 6d6bcdf
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Core/{FluentChain,LineEndingUtilities,RegionDirectiveBlankLineUtilities,SyntaxNodeUtilities,SyntaxTriviaUtilities,TokenGapAnalysis}.cs and tests/Reihitsu.Core.Test/{FluentChainTests,SyntaxTriviaUtilitiesTests,TokenGapAnalysisTests}.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free; the default run covers it |
| Analyzer self-hosting tests | not run | covered by the default run (Analyzer project) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17047/17047; Formatter 10723/10723; Core 1067/1067; Cli 639 passed, 1 skipped, 0 failed; ArchitectureTests 331/331; Tooling 495/495; Playground 175/175 |
| line-count rows | ok | selfhosting filter `Name~RH2008|Name~RH2111`: 16 passed, 0 failed |

Note: the first default run was stopped by my own background time limit (10 minutes) before it finished; it was not a test result. The default run was then repeated in full, and the repeat is the result above. No test was filtered or skipped by me.

## Failures
None.

## Log
Full default-run output: /tmp/val-test2.log (outside the repository). Build output: /tmp/val-build.log. Line-count rows: /tmp/val-linecount.log.
Timing log: /home/user/Reihitsu/sdd/work/core-dead-public-members/timing.log
