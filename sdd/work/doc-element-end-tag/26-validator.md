Role: validator
Commit: 6c964fb865887c11e4e21a4855303dd0cc3a2ec2
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | Changed paths under src/ and tests/ (including src/Reihitsu.Analyzer, src/Reihitsu.Analyzer.CodeFixes, src/Reihitsu.Core, src/Reihitsu.Formatter, and tests/ files listed in the diff) |
| scripts/test.sh --project architecture | not run | Not build-free, so the full run applies |
| Analyzer self-hosting tests | not run | Not build-free; the default run covers Reihitsu.Analyzer.Test, and the self-hosting project is excluded from the default set by design |
| scripts/build.sh | ok | Release build, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 20973 passed / 0 failed / 0 skipped; Formatter 14379 / 0 / 0; Core 1184 / 0 / 0; Cli 703 / 0 / 1 skipped; ArchitectureTests 368 / 0 / 0; Tooling 636 / 0 / 0; Playground.Test 627 / 0 / 0. Total 0 failed, 1 skipped |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed, 0 skipped. Run because the diff adds lines to test files |

## Failures
None.

## Log
Default run: /tmp/validator-test.log
Build: /tmp/validator-build.log
Line-count rows: /tmp/validator-linecount.log
Timing log: /home/user/Reihitsu/sdd/work/doc-element-end-tag/timing.log (not staged)

## Notes on the run
- The skipped test in Reihitsu.Cli.Test is reported as counted by the runner; its name is not in the summary line, and it is not diagnosed here.
- The validator ran on the tree at 6c964fb, the branch head at the time of this run.
