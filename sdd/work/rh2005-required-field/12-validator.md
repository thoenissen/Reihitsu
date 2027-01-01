Role: validator
Commit: f1263071a84fa9d80a54d6a3d8e1455ebc640a09
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Design/RH2005FieldsMustBePrivateCodeFixProvider.cs, tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateAnalyzerTests.cs, sdd/specs/requirement-ids.txt (the two source files are listed again by the second call) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; the default run covers them |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | split by project in two lanes (lead decision 10); see counts below |
| line-count rows | ok | diff adds 1101 lines to a test file; run as `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008\|Name~RH2111"`: 16 passed |

Default run, per project (`scripts/test.sh --no-build --project <name>`, exit code 0 for each):

| Project | Passed | Failed | Skipped |
|---|---|---|---|
| Reihitsu.Analyzer.Test | 28098 | 0 | 0 |
| Reihitsu.Formatter.Test | 15519 | 0 | 0 |
| Reihitsu.Core.Test | 1292 | 0 | 0 |
| Reihitsu.Cli.Test | 934 | 0 | 4 |
| Reihitsu.ArchitectureTests | 375 | 0 | 0 |
| Reihitsu.Tooling.Test | 653 | 0 | 0 |
| Reihitsu.Playground.Test | 332 | 0 | 0 |
| Reihitsu.SelfHosting.Test (line-count rows, filter) | 16 | 0 | 0 |

Lanes: lane 1 ran analyzer, then the line-count rows; lane 2 ran formatter, core, cli, architecture, tooling, playground, one after another. Both lanes covered exactly the `all)` projects of scripts/test.sh. Every project exited 0.

## Failures
None.

## Log
Captured outside the repository: /tmp/rh2005-validator/build.log (build), /tmp/rh2005-validator/lane1.out (analyzer and line-count rows), /tmp/rh2005-validator/lane2.out (the other projects); exit codes in /tmp/rh2005-validator/codes-lane1.txt and codes-lane2.txt. Timing entries are in sdd/work/rh2005-required-field/timing.log.
