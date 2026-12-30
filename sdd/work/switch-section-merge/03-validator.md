Role: validator
Commit: b9f8d78b3a2f607e3f233767dd2bae604c39fedf
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Core/SyntaxTriviaUtilities.cs, src/Reihitsu.Formatter/Pipeline/SwitchCaseBraces/Rewriter/SwitchCaseBraceRewriter.cs, tests/Reihitsu.Analyzer.Test/Formatting/RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.cs, tests/Reihitsu.Formatter.Test/Regression/SwitchCaseBraces/SwitchSectionConditionalDirectiveTests.cs |
| scripts/test.sh --project architecture | not run | not build-free; architecture ran in the default set (368 passed) |
| Analyzer self-hosting tests | not run | not build-free and no rule page touched; the default run skips the selfhosting project, the line-count rows below cover RH2008/RH2111 |
| scripts/build.sh | ok | Release: 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | see per-project counts below; 0 failed in every project |
| line-count rows | ok | 16 passed, 0 failed (diff adds 75 lines to RH5205 test file and 3192 lines to SwitchSectionConditionalDirectiveTests.cs) |

## Per-project counts (default set, Release, --no-build)
| Project | Passed | Failed | Skipped | Total |
|---|---|---|---|---|
| analyzer | 25489 | 0 | 0 | 25489 |
| formatter | 15334 | 0 | 0 | 15334 |
| core | 1265 | 0 | 0 | 1265 |
| cli | 930 | 0 | 4 | 934 |
| architecture | 368 | 0 | 0 | 368 |
| tooling | 642 | 0 | 0 | 642 |
| playground | 332 | 0 | 0 | 332 |
| selfhosting, line-count rows only | 16 | 0 | 0 | 16 |

The default set is the seven projects of `scripts/test.sh` `all)`; `selfhosting` is outside it and was run only for the line-count rows.
Run in three parallel groups: analyzer; formatter then core; cli, architecture, tooling, playground. No timing-sensitive failure occurred, so no re-run was needed.

## Failures
None.

## Log
Captured outputs, outside the repository: /tmp/validator-build.log, /tmp/validator-g1-analyzer.log, /tmp/validator-g2-formatter.log, /tmp/validator-g2-core.log, /tmp/validator-g3-cli.log, /tmp/validator-g3-architecture.log, /tmp/validator-g3-tooling.log, /tmp/validator-g3-playground.log, /tmp/validator-linecount.log
Timing log: /home/user/Reihitsu/sdd/work/switch-section-merge/timing.log
