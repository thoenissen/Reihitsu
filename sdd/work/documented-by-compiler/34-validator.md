Role: validator
Commit: 9e5bd410cb1793939ec56faf48875fcce21bc0fc
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (including src/Reihitsu.Analyzer, src/Reihitsu.Analyzer.CodeFixes, src/Reihitsu.Core, tests/Reihitsu.Analyzer.Test, tests/Reihitsu.Core.Test); the check printed the changed paths and no error |
| scripts/test.sh --project architecture | not run | not build-free, so the build-free route does not apply |
| Analyzer self-hosting tests | not run | not build-free; covered by the default run |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 22810 passed / 0 failed / 0 skipped; Formatter 14896 / 0 / 0; Core 1226 / 0 / 0; Cli 930 / 0 / 4; ArchitectureTests 368 / 0 / 0; Tooling 637 / 0 / 0; Playground 633 / 0 / 0; exit 0 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

## Failures
None.

## Log
- Build output: /tmp/validator-build.log
- Default test run (all projects): /tmp/validator-test.log
- Line-count rows: /tmp/validator-linecount.log
- Timing log: /home/user/Reihitsu/sdd/work/documented-by-compiler/timing.log

Notes: the handover validates HEAD 9e5bd41 (the tree the build and tests ran on). The Analyzer project run took 8 min 19 s, within the hang timeout; no test was rerun.
