Role: validator
Commit: 9d568875f68301e70dfb31e5f934e43b0c8881f2
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present in /root/.dotnet; nothing installed |
| build-free check | not build-free | changed paths under src/ and tests/ (for example src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakBlockRewriter.cs); the check printed no error |
| scripts/test.sh --project architecture | not run | not build-free, so the full run applies |
| Analyzer self-hosting tests | not run | not build-free; the default run covers the analyzer self-hosting rows |
| scripts/build.sh | ok | Release, 0 warning(s), 0 error(s), Build succeeded |
| scripts/test.sh --no-build | ok | Analyzer 25089/25089; Formatter 15235/15235; Core 1236/1236; Cli 930 passed, 4 skipped, 0 failed; ArchitectureTests 368/368; Tooling 642/642; Playground 332/332; no failed project |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed |

## Failures
None.

## Log
/tmp/val/build.log (Release build)
/tmp/val/test.log (default test run, all projects)
/tmp/val/linecount.log (line-count rows)
Timing log: /home/user/Reihitsu/sdd/work/attribute-list-in-front/timing.log
