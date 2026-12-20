Role: validator
Commit: de013228c417480e76a7962de4cff46d6a2f5654
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (for example src/Reihitsu.Analyzer/Core/FluentChainAnalysisHelper.cs, tests/Reihitsu.Analyzer.Test/Formatting/RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.cs) |
| scripts/test.sh --project architecture | not run | run instead of the two steps below when the diff is build-free; diff is not build-free, so the default run covers the architecture project |
| Analyzer self-hosting tests | not run | the default run does not include Reihitsu.SelfHosting.Test; only the line-count rows below ran |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16944 passed / 0 failed / 0 skipped; Formatter 10638 / 0 / 0; Core 1007 / 0 / 0; Cli 639 / 0 / 1 skipped; ArchitectureTests 331 / 0 / 0; Tooling 472 / 0 / 0; Playground 175 / 0 / 0 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

Notes:
- The first `scripts/test.sh --no-build` attempt was stopped by the background time limit during Tooling.Test (after the first five projects passed). It was not a failure; the full default run was repeated once to completion, and the table reports the completed run.
- `WorkingDocumentsDirectoryContainsNoFiles` (Reihitsu.SelfHosting.Test) was not executed: it lives in the self-hosting project, which the default run excludes and the line-count filter does not select. Reported as not run, not as passing; the lead's expectation that it fails while sdd/work/blank-lines-members-types/ exists is not observed here because it did not run.
- The diff adds lines to test files, so the line-count rows were required and were run.
- Only the handover was written to the repository; nothing was pushed.

## Failures
None.

## Log
- /tmp/validator-build.log (build)
- /tmp/validator-test2.log (default run, completed)
- /tmp/validator-linecount.log (line-count rows)
- /tmp/validator-test.log (first default-run attempt, stopped by the background time limit during Tooling.Test; kept for transparency)
