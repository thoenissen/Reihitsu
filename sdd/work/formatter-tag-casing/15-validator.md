Role: validator
Commit: aa0e2e0d4f423f75b792eb1905727ef4df8cbc96
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | 22 changed paths under src/ and tests/ (listed by the check); the check printed no error |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | run as seven per-project runs, `--no-build --project <name>`, three at a time; same seven projects as the `all` branch of test.sh, each with the cost-category exclusion it applies |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed |

Per-project counts of the default set (passed / failed / skipped):

| Project | Passed | Failed | Skipped | Total |
|---|---|---|---|---|
| Reihitsu.Analyzer.Test | 21926 | 0 | 0 | 21926 |
| Reihitsu.Formatter.Test | 14847 | 0 | 0 | 14847 |
| Reihitsu.Core.Test | 1226 | 0 | 0 | 1226 |
| Reihitsu.Cli.Test | 704 | 0 | 1 | 705 |
| Reihitsu.ArchitectureTests | 368 | 0 | 0 | 368 |
| Reihitsu.Tooling.Test | 636 | 0 | 0 | 636 |
| Reihitsu.Playground.Test | 627 | 0 | 0 | 627 |

Line-count rows (Reihitsu.SelfHosting.Test, filtered): 16 / 0 / 0.

Each project's exit code was 0. No test was rerun, so no rerun result is reported.

## Failures
None.

## Log
Build: /tmp/validator-build.log
Per project: /tmp/validator-out/analyzer.log, formatter.log, core.log, cli.log, architecture.log, tooling.log, playground.log
Line-count rows: /tmp/validator-out/linecount.log
Timing log: /home/user/Reihitsu/sdd/work/formatter-tag-casing/timing.log
