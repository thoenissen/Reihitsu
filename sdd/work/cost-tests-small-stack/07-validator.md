Role: validator
Commit: 38aa4b0
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed: tests/Reihitsu.Analyzer.Test/Documentation/RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixCostTests.cs, tests/Reihitsu.Formatter.Test/Helpers/DeepSourceParser.cs, tests/Reihitsu.Formatter.Test/Helpers/LargeStackThread.cs, tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (the full default run includes them) |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | see per-project totals below |
| line-count rows | ok | 16 passed, 0 failed, 0 skipped (RH2008/RH2111 rows, Reihitsu.SelfHosting.Test) |

Per-project totals of `scripts/test.sh --no-build` (passed/failed/skipped):
- Reihitsu.Analyzer.Test: 22183 / 0 / 0
- Reihitsu.Formatter.Test: 14896 / 0 / 0
- Reihitsu.Core.Test: 1226 / 0 / 0
- Reihitsu.Cli.Test: 930 / 0 / 4
- Reihitsu.ArchitectureTests: 368 / 0 / 0
- Reihitsu.Tooling.Test: 637 / 0 / 0
- Reihitsu.Playground.Test: 633 / 0 / 0
- Script exit code: 0

Notes: the default run covers the projects listed above; the Analyzer project includes the self-hosting tests. The line-count rows ran with `--no-build` after the Release build. Both the build and the test run were the first runs on this tree; no rerun was made.

## Failures
None.

## Log
/tmp/validator-build.log (build), /tmp/validator-test.log (default run, `--no-build`), /tmp/validator-linecount.log (line-count rows)
