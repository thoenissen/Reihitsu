Role: validator
Commit: 39f6386a764d7b1bf9f85ad664f6ca8fa84efefe
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 already present at /root/.dotnet |
| build-free check | not build-free | the check printed src/ and tests/ paths and non-Markdown paths (for example src/Reihitsu.Formatter/Pipeline/HorizontalSpacing/Rules/NoSpaceSpacingRule.cs, sdd/specs/requirement-ids.txt) |
| scripts/test.sh --project architecture | not run | not a build-free diff |
| Analyzer self-hosting tests | not run | not a build-free diff |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Run as two concurrent groups per the validator prompt; every project whole, no filter. See below. |
| line-count rows | ok | RH2008/RH2111 rows: 16 passed, 0 failed, 0 skipped |

Default run, per project (group 1 = analyzer alone; group 2 = the rest in sequence, continuing after failure):

| Project | Exit | Passed | Failed | Skipped | Total |
|---|---|---|---|---|---|
| analyzer (group 1) | 0 | 17260 | 0 | 0 | 17260 |
| formatter (group 2) | 0 | 12501 | 0 | 0 | 12501 |
| core (group 2) | 0 | 1071 | 0 | 0 | 1071 |
| cli (group 2) | 0 | 697 | 0 | 1 | 698 |
| architecture (group 2) | 0 | 367 | 0 | 0 | 367 |
| tooling (group 2) | 0 | 629 | 0 | 0 | 629 |
| playground (group 2) | 0 | 177 | 0 | 0 | 177 |
| selfhosting, filter Name~RH2008\|Name~RH2111 (line-count rows) | 0 | 16 | 0 | 0 | 16 |

## Failures
None.

## Log
Captured output (outside the repository): /tmp/validator-logs/build.log, /tmp/validator-logs/g1-analyzer.log, /tmp/validator-logs/g2-formatter.log, /tmp/validator-logs/g2-core.log, /tmp/validator-logs/g2-cli.log, /tmp/validator-logs/g2-architecture.log, /tmp/validator-logs/g2-tooling.log, /tmp/validator-logs/g2-playground.log, /tmp/validator-logs/linecount.log.
Timing log: sdd/work/space-behind-comment/timing.log
