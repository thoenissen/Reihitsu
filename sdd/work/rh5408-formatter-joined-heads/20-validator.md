Role: validator
Commit: 1d9601833b457b65ba7dd3ff3b058f7cba388ee9
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet, nothing installed |
| build-free check | not build-free | 60+ changed paths under src/ and tests/ (for example src/Reihitsu.Analyzer/Rules/Layout/RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer.cs, src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs), plus non-Markdown files such as sdd/specs/requirement-ids.txt and squad/deferred/*.md; the check printed no error |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; the default run covers them |
| scripts/build.sh | ok | Release build succeeded, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 18574/18574; Formatter 13590/13590; Core 1122/1122; Cli 703 passed, 1 skipped (OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory), 0 failed; ArchitectureTests 367/367; Tooling 629/629; Playground 179/179. Exit 0 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed, exit 0. Run because the diff adds lines to test files |

## Failures
None.

## Log
/tmp/validator-build.log (build output)
/tmp/validator-test.log (default run, --no-build)
/tmp/validator-linecount.log (line-count rows)
Timing log: /home/user/Reihitsu/sdd/work/rh5408-formatter-joined-heads/timing.log
