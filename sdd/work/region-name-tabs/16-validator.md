Role: validator
Commit: 962a65cbf8536ce7ddb4584c8a1f61e35db45056
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (Core, Formatter, Analyzer.Test, Formatter.Test); non-Markdown paths also changed. Full build and default run applied |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (run as part of the analyzer project below) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build (split by project, see Log) | ok | analyzer passed, formatter passed, tooling passed, architecture passed, core passed, cli passed (4 skipped), playground passed |
| line-count rows | ok | selfhosting filter RH2008\|RH2111: 16 passed, 0 failed |

Per project (from each project's own result line; no reruns):
- analyzer: passed, 22287 passed, 0 failed, 0 skipped
- formatter: passed, 14900 passed, 0 failed, 0 skipped
- tooling: passed, 637 passed, 0 failed, 0 skipped
- architecture: passed, 368 passed, 0 failed, 0 skipped
- core: passed, 1226 passed, 0 failed, 0 skipped
- cli: passed, 930 passed, 0 failed, 4 skipped
- playground: passed, 633 passed, 0 failed, 0 skipped

Split departure (decision 13 in 00-lead.md): the default run was executed as seven `--project` commands in two background lanes, not as one command. Lane A ran analyzer then formatter; lane B ran tooling, architecture, core, cli, playground. Both lanes exited 0. No `--filter` was used on the default set.

## Failures
None.

## Log
Per-project full output (outside the repository):
- /tmp/validator-region-name-tabs/build.log
- /tmp/validator-region-name-tabs/analyzer.log
- /tmp/validator-region-name-tabs/formatter.log
- /tmp/validator-region-name-tabs/tooling.log
- /tmp/validator-region-name-tabs/architecture.log
- /tmp/validator-region-name-tabs/core.log
- /tmp/validator-region-name-tabs/cli.log
- /tmp/validator-region-name-tabs/playground.log
- /tmp/validator-region-name-tabs/linecount.log
- Lane exit codes: /tmp/validator-region-name-tabs/laneA.exit, /tmp/validator-region-name-tabs/laneB.exit
Timing log: /home/user/Reihitsu/sdd/work/region-name-tabs/timing.log
