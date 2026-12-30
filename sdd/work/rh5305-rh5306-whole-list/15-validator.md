Role: validator
Commit: 696722dc91bdce88ddf73bd6bc0ffb4e0ccc0a3b
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; no install needed |
| build-free check | not build-free | src/ and tests/ paths changed (analyzers, code fixes, tests, architecture test); the check printed the changed paths and non-Markdown paths |
| scripts/test.sh --project architecture | not run | not build-free, so the default run applies |
| Analyzer self-hosting tests | not run | covered by the default run, which includes Reihitsu.SelfHosting.Test only through the line-count rows; the default set does not include the self-hosting scans |
| scripts/build.sh | ok | Release, Reihitsu.sln: 0 warning(s), 0 error(s) |
| scripts/test.sh --no-build | ok | Analyzer.Test 24658 passed / 0 failed / 0 skipped; Formatter.Test 15169 / 0 / 0; Core.Test 1236 / 0 / 0; Cli.Test 930 / 0 / 4; ArchitectureTests 368 / 0 / 0; Tooling.Test 637 / 0 / 0; Playground.Test 633 / 0 / 0. Total 43631 passed, 0 failed, 4 skipped |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed / 0 failed / 0 skipped. Run because the diff adds lines to test files |

Build and test ran on the same tree (HEAD 696722dc). The default run and the line-count rows were each run once, unsplit; nothing was rerun.

## Failures
None.

## Log
Build output: /tmp/rh-build.log
Default test run: /tmp/rh-test-default.log
Line-count rows: /tmp/rh-linecount.log
Timing log: /home/user/Reihitsu/sdd/work/rh5305-rh5306-whole-list/timing.log
