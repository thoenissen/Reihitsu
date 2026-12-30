Role: validator
Commit: ea73ac18a79d47549c50e900f7788faf1140cfff
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths printed: BlockWrapTriviaUtilities.cs, ControlFlowBraceTransform.cs, SwitchCaseBraceRewriter.cs, RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.cs, SwitchSectionConditionalDirectiveTests.cs; non-Markdown paths printed too |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (full default run covers them) |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | see counts below |
| line-count rows | ok | selfhosting filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

Default run counts (passed/failed/skipped):
- Reihitsu.Analyzer.Test: 25184 / 0 / 0
- Reihitsu.Formatter.Test: 15334 / 0 / 0
- Reihitsu.Core.Test: 1236 / 0 / 0
- Reihitsu.Cli.Test: 930 / 0 / 4 (the skipped are platform-conditional, Windows-only tests and a Refused read / Section header case)
- Reihitsu.ArchitectureTests: 368 / 0 / 0
- Reihitsu.Tooling.Test: 642 / 0 / 0
- Reihitsu.Playground.Test: 332 / 0 / 0
- Reihitsu.SelfHosting.Test: included in the default run; the line-count rows above are 16 / 0 / 0

Note on the head: the auditor audited 1ae4829a. Since then, src/ and tests/ paths have not changed between 1ae4829a and HEAD ea73ac18 (the commits after it are handover and lead-state commits), so the audit covers the tree validated here. The validated tree is ea73ac18.

## Failures
None.

## Log
/tmp/validator/test-default.log (default run, outside the repository)
/tmp/validator/linecount.log (line-count rows)
/tmp/validator/build.log (build)
