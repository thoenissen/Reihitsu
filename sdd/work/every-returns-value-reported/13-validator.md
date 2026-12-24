Role: validator
Commit: 924f5acc3d52799a34a463f8260dfaee9579505d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ paths changed (RH8107, RH8202 analyzers and code fixes, DirectDocumentationSyntaxChecker.cs) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; covered by the analyzer project run |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | per project below; run as two parallel streams (stream A: six projects, stream B: tooling in a temporary worktree, since removed) |
| line-count rows | ok | 16 passed, 0 failed, 0 skipped (diff adds lines to test C# files: AnalyzerTestsBase, DocumentationElementRemovalRulesAnalysisCostTests, RH8107 and RH8202 analyzer tests, CostTestCategoryTests) |

## Per project (default set, `all` branch of scripts/test.sh)
| Project | Result | Passed | Failed | Skipped |
|---|---|---|---|---|
| Reihitsu.Analyzer.Test | exit 0 | 20681 | 0 | 0 |
| Reihitsu.Formatter.Test | exit 0 | 13743 | 0 | 0 |
| Reihitsu.Core.Test | exit 0 | 1151 | 0 | 0 |
| Reihitsu.Cli.Test | exit 0 | 703 | 0 | 1 |
| Reihitsu.ArchitectureTests | exit 0 | 368 | 0 | 0 |
| Reihitsu.Tooling.Test | exit 0 | 636 | 0 | 0 |
| Reihitsu.Playground.Test | exit 0 | 179 | 0 | 0 |

Every project of the default set has a result line. No failures.

## Failures
None.

## Log
- Build: /tmp/vlog/build.log
- Stream A (--no-build, six projects): /tmp/vlog/streamA.log
- Stream B (tooling, in worktree): /tmp/vlog/streamB.log
- Line-count rows: /tmp/vlog/linecount.log
- Timing log: sdd/work/every-returns-value-reported/timing.log
