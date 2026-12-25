Role: validator
Commit: b7dcccb
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.101 at /root/.dotnet) |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3201CommentsMustContainTextCodeFixProvider.cs, tests/Reihitsu.Analyzer.Test/Clarity/RH3201CommentsMustContainTextCodeFixCostTests.cs, tests/Reihitsu.Analyzer.Test/Clarity/RH3201DirectiveBehindCommentTests.cs, tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs |
| scripts/test.sh --project architecture | not run | not build-free, so the full run applies |
| Analyzer self-hosting tests | not run | covered by the default run (Reihitsu.SelfHosting.Test passed) |
| scripts/build.sh | ok | 0 warning(s), 0 error(s) |
| scripts/test.sh --no-build | ok | Analyzer 21531/21531; Formatter 14526/14526; Core 1195/1195; Cli 703 passed, 1 skipped, 0 failed; ArchitectureTests 368/368; Tooling 636/636; Playground 627/627 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed |

## Failures
None.

## Log
/tmp/validator-out/test.log (default run), /tmp/validator-out/build.log (build), /tmp/validator-out/linecount.log (line-count rows)
