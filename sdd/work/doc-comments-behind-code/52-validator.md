Role: validator
Commit: b2e18023e05a337b551cfb037b1108746fb3315a
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at $HOME/.dotnet; nothing installed |
| build-free check | not build-free | src/ paths changed (for example src/Reihitsu.Formatter/Pipeline/FormattingPipeline.cs, src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs) and tests/ paths changed |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | Release build, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | see per-project counts below |
| line-count rows | ok | `--no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed, 0 skipped |

Default run, per project (all Failed: 0, Skipped as shown):
- Reihitsu.Analyzer.Test: Passed 20695, Skipped 0, Total 20695
- Reihitsu.Formatter.Test: Passed 14278, Skipped 0, Total 14278
- Reihitsu.Core.Test: Passed 1151, Skipped 0, Total 1151
- Reihitsu.Cli.Test: Passed 703, Skipped 1, Total 704
- Reihitsu.ArchitectureTests: Passed 368, Skipped 0, Total 368
- Reihitsu.Tooling.Test: Passed 636, Skipped 0, Total 636
- Reihitsu.Playground.Test: Passed 179, Skipped 0, Total 179

Default run exit code: 0. Line-count rows exit code: 0.

Note on the timing log: the prefix `SQUAD_ROLE=validator REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/doc-comments-behind-code/timing.log` was used on every build.sh and test.sh call. The timing log is not staged.

## Failures
None.

## Log
/tmp/validator-doc/build.log (build), /tmp/validator-doc/default.log (default run, `test.sh --no-build`), /tmp/validator-doc/linecount.log (line-count rows)
