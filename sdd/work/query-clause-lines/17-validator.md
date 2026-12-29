Role: validator
Commit: HEAD (the commit that adds this file, on top of ddfb457)
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (formatter, analyzers, tests); the check printed them |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warning(s), 0 error(s), Release |
| scripts/test.sh --no-build | ok | Analyzer 24193 passed, 0 failed, 0 skipped; Formatter 15169 passed, 0 failed, 0 skipped; Core 1234 passed, 0 failed, 0 skipped; Cli 930 passed, 0 failed, 4 skipped; ArchitectureTests 368 passed, 0 failed, 0 skipped; Tooling 637 passed, 0 failed, 0 skipped; Playground 633 passed, 0 failed, 0 skipped |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed, 0 skipped |

Run: default set run once, not split, without --project filters. Cost tests are excluded by the default run itself.

## Failures
None.

## Log
/tmp/validator-out/build.log (build)
/tmp/validator-out/test.log (default set, all projects)
/tmp/validator-out/linecount.log (line-count rows)
Timing log: /home/user/Reihitsu/sdd/work/query-clause-lines/timing.log
