Role: validator
Commit: 86d8185bfd6453405e0d366d2dfdca3b6b5134cd
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present: /root/.dotnet/dotnet 11.0.101 |
| build-free check | not build-free | src/ paths (5 HorizontalSpacing files) and tests/ paths changed; .md-only check does not apply |
| scripts/test.sh --project architecture | ok | 331 passed, 0 failed, 0 skipped (run in the default set, group 2) |
| Analyzer self-hosting tests | ok | within the analyzer project run, 17236 passed, 0 failed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | analyzer 17236 passed / 0 failed / 0 skipped; core 1071 / 0 / 0; playground 175 / 0 / 0; tooling 542 / 0 / 0; cli 683 / 0 / 1; formatter 12237 / 0 / 0; architecture 331 / 0 / 0 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed (diff adds lines to test files) |
| formatter self-hosting rows, changed files | ok | --project selfhosting --filter FormatterSelfHostingTests with the five changed HorizontalSpacing rule/utility file names: 21 passed, 0 failed |

Runs were made as the prompt directed: the seven projects in two concurrent groups with --no-build. No project failed, so no rerun was made.

## Failures
None.

## Log
Per-project logs: /tmp/val-g1-analyzer.log, /tmp/val-g1-core.log, /tmp/val-g1-playground.log, /tmp/val-g2-tooling.log, /tmp/val-g2-cli.log, /tmp/val-g2-formatter.log, /tmp/val-g2-architecture.log. Build: /tmp/validator-build.log. Line-count rows: /tmp/val-linecount.log. Formatter self-hosting rows: /tmp/val-fsh.log. Timing log: /home/user/Reihitsu/sdd/work/declaration-spread-spacing/timing.log.
