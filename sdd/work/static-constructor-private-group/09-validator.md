Role: validator
Commit: f876588852cbedd15ec0a7349f9e4ef29fbf87af
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed: src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs, src/Reihitsu.Analyzer/Enumerations/DocumentationAccessibilityGroup.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8017NonPrivateConstructorsMustBeDocumentedAnalyzerTests.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8018PrivateConstructorsMustBeDocumentedAnalyzerTests.cs |
| scripts/test.sh --project architecture | not run | not build-free, so the default run applies; architecture also ran inside it |
| Analyzer self-hosting tests | not run | not build-free; covered by the default run's analyzer project |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release, 1m35s) |
| scripts/test.sh --no-build | ok | one run per project, see below |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed |

Default run, split per project as the lead's row 6 decided (`--no-build --project <name>`, two chains at a time, no filter). The project list is the complete `all)` branch of `scripts/test.sh`: analyzer, formatter, core, cli, architecture, tooling, playground (7 of 7 run, none skipped by the script).

| Project | Result | Passed | Failed | Skipped | Total |
|---|---|---|---|---|---|
| Reihitsu.Analyzer.Test | passed | 20260 | 0 | 0 | 20260 |
| Reihitsu.Formatter.Test | passed | 13743 | 0 | 0 | 13743 |
| Reihitsu.Core.Test | passed | 1122 | 0 | 0 | 1122 |
| Reihitsu.Cli.Test | passed | 703 | 0 | 1 | 704 |
| Reihitsu.ArchitectureTests | passed | 367 | 0 | 0 | 367 |
| Reihitsu.Tooling.Test | passed | 629 | 0 | 0 | 629 |
| Reihitsu.Playground.Test | passed | 179 | 0 | 0 | 179 |

Each project exited 0. No test was rerun.

## Failures
None.

## Log
Full output per project, outside the repository: /tmp/validator-logs/test-analyzer.log, test-formatter.log, test-core.log, test-cli.log, test-architecture.log, test-tooling.log, test-playground.log; build: /tmp/validator-logs/build.log; line-count rows: /tmp/validator-logs/linecount.log; timing: sdd/work/static-constructor-private-group/timing.log.
