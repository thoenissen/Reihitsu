Role: validator
Commit: 23984d4d0988ff2c0398ae3991723e34f0b3840d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (DocumentationAnalysisUtilities.cs, RH8102/8103/8109/8110/8202 analyzers, 11 test files), plus non-Markdown paths (specs, requirement-ids.txt, change doc, work docs) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; the default run includes the Analyzer project's self-hosting tests |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | default set, see the per-project list below |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed |

Per-project results of the default run (`--no-build`, final tree 23984d4):
- Reihitsu.Analyzer.Test: 17955 passed, 0 failed, 0 skipped
- Reihitsu.Formatter.Test: 13360 passed, 0 failed, 0 skipped
- Reihitsu.Core.Test: 1126 passed, 0 failed, 0 skipped
- Reihitsu.Cli.Test: 703 passed, 0 failed, 1 skipped (`OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory`)
- Reihitsu.ArchitectureTests: 367 passed, 0 failed, 0 skipped
- Reihitsu.Tooling.Test: 629 passed, 0 failed, 0 skipped
- Reihitsu.Playground.Test: 179 passed, 0 failed, 0 skipped
- Exit code of the default run: 0

Note: a first default run was cut off by a usage limit during Reihitsu.Tooling.Test, with no result line. The whole default set was run again on the same tree; the results above are from that complete second run.

## Failures
None.

## Log
Build output: /tmp/validator-build.log
Default run (complete, exit 0): /tmp/validator-test2.log
Line-count rows (exit 0): /tmp/validator-linecount.log
Interrupted first run, superseded: /tmp/validator-test.log
Timing log: sdd/work/documentation-rules-every-declaration/timing.log (not staged)
