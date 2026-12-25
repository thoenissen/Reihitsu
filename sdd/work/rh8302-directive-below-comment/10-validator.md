Role: validator
Commit: b8a8ff99d62a013c089d536997f8cdbace54966c
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider.cs; tests/Reihitsu.Analyzer.Test/Formatting/RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineKeptBlankLineTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff touches no rule page under documentation/rules/ and is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | split per project, all seven default-set projects (the split covers exactly the default set per scripts/README.md and the all) branch of test.sh): analyzer 20990/20990 passed, formatter 14292/14292, core 1151/1151, cli 703 passed + 1 skipped of 704, architecture 368/368, tooling 636/636, playground 627/627. Zero failed in every project. |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed |

Rerun: none. No failure occurred, so no rerun was needed.

## Failures
None.

## Log
Per-project output files (outside the repository): /tmp/validator-rh8302/test-analyzer.log, test-formatter.log, test-core.log, test-cli.log, test-architecture.log, test-tooling.log, test-playground.log; build output /tmp/validator-rh8302/build.log; line-count rows /tmp/validator-rh8302/linecount.log; prepare /tmp/validator-rh8302/prepare.log.
Timing log: sdd/work/rh8302-directive-below-comment/timing.log (ignored by .gitignore, not staged).
