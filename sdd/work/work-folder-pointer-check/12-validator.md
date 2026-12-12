Role: validator
Commit: aa24b92edd844936f35b692ff4ce09bd4107b930
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build --project core | ok | passed 1013, failed 0, skipped 0 |
| scripts/test.sh --no-build --project cli | ok | passed 482, failed 0, skipped 1 |
| scripts/test.sh --no-build --project architecture | ok | passed 295, failed 0, skipped 0 |
| scripts/test.sh --no-build --project tooling | ok | passed 336, failed 0, skipped 0 |
| scripts/test.sh --no-build --project playground | ok | passed 175, failed 0, skipped 0 |
| line-count rows | not run | Not requested in this pass; the analyzer and formatter results are in handovers 10 and 11 |

Analyzer and formatter are not re-run in this pass: they are covered by handovers 10 and 11 (formatter 1 failure, the timing row of LongExpressionCostTests; see decisions 9 and 10 in 00-lead.md). Those results are for the earlier tree; this pass ran the five remaining projects on aa24b92, which differs from 25ac880 only in lead and handover notes.

Note on method: the lead asked for one project at a time with --project, which the validator role otherwise reserves for the failure-on-main check. The five projects are exactly the default-run set minus analyzer and formatter, run in sequence with --no-build after one Release build.

## Failures
None in the five projects run.

## Log
/tmp/prep-12.log (prepare), /tmp/build-12.log (build), /tmp/validator-12-core.log, /tmp/validator-12-cli.log, /tmp/validator-12-architecture.log, /tmp/validator-12-tooling.log, /tmp/validator-12-playground.log (tests)
