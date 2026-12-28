Role: validator
Commit: 50ff6ae57e7eae895b5a36fa034ce8bd3f94b04b
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Core/DocumentationCommentCodeFixUtilities.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8107VoidReturnValueMustNotBeDocumentedAnalyzerTests.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8202ValueTagMustNotBeUsedAnalyzerTests.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8204DoNotUsePlaceholderElementsAnalyzerTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; full default run covers them |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | see per-project totals below |
| line-count rows | ok | 16 passed, 0 failed, 0 skipped (diff adds lines to test files) |

Per-project totals, default run (`--no-build`), Release:
- Reihitsu.Analyzer.Test: 23717 passed, 0 failed, 0 skipped
- Reihitsu.Formatter.Test: 14913 passed, 0 failed, 0 skipped
- Reihitsu.Core.Test: 1234 passed, 0 failed, 0 skipped
- Reihitsu.Cli.Test: 930 passed, 0 failed, 4 skipped
- Reihitsu.ArchitectureTests: 368 passed, 0 failed, 0 skipped
- Reihitsu.Tooling.Test: 637 passed, 0 failed, 0 skipped
- Reihitsu.Playground.Test: 633 passed, 0 failed, 0 skipped

Line-count rows (`--project selfhosting --filter "Name~RH2008|Name~RH2111"`): 16 passed, 0 failed.

## Failures
None.

## Log
/tmp/validator-build.log
/tmp/validator-test.log
/tmp/validator-linecount.log
