Role: validator
Commit: e181b39828caad13869cc89aca345b11fbd4c04d (ac3b398c was the head when the run started; the cleaner's commit e181b398 only adds `02-cleaner.md`, so the tested code is the same)
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 already present at /root/.dotnet |
| build-free check | not build-free | the diff changes `src/` and `tests/` paths, so the full run applies |
| scripts/test.sh --project architecture | not run | not a build-free diff |
| Analyzer self-hosting tests (rule pages) | not run | not a build-free diff |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --project analyzer | ok | 26554 passed, 0 failed, 0 skipped |
| scripts/test.sh --project formatter | ok | 15462 passed, 0 failed, 0 skipped |
| scripts/test.sh --project core | ok | 1292 passed, 0 failed, 0 skipped |
| scripts/test.sh --project cli | ok | 934 passed, 0 failed, 4 skipped |
| scripts/test.sh --project architecture | ok | 375 passed, 0 failed, 0 skipped |
| scripts/test.sh --project tooling | ok | 642 passed, 0 failed, 0 skipped |
| scripts/test.sh --project playground | ok | 332 passed, 0 failed, 0 skipped |
| scripts/test.sh --project selfhosting | failed | 8041 passed, 1 failed, 0 skipped (the whole self-hosting project, run as the CI job) |
| scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111" (line-count rows) | ok | 16 passed, 0 failed |

Default run projects, from the `all)` branch of `scripts/test.sh` (7): analyzer, formatter, core, cli, architecture, tooling, playground. All seven ran and were compared against that list. The selfhosting project is outside the default run and was run as requested.

The RH2010 failure of CI (the four test methods over the row limit) does not reappear: the self-hosting run passes every RH2010 row. The one failure is a process-state assertion, not an analyzer or formatter result.

## Failures
- `Reihitsu.SelfHosting.Test`: `WorkingDocumentsDirectoryContainsNoFiles`
  Error message, verbatim:
  ```
  Assertion failed. Expected collection to be empty.
  sdd/work/ must be deleted before a pull request is ready, but contains: header-blank-lines-ci/00-lead.md, header-blank-lines-ci/01-test-implementer.md, header-blank-lines-ci/timing.log

  expected count: 0
  actual count:   3

  Assert.IsEmpty(files)
  ```
  Note for the lead: this test fails while the run's own working documents exist under `sdd/work/`. It is expected to pass only once those files are removed before the pull request is ready (the run's cleanup step), and it does not check any code behavior.

## Log
/tmp/validator-logs/selfhosting.log (failing project), /tmp/validator-logs/analyzer.log, formatter.log, core.log, cli.log, architecture.log, tooling.log, playground.log, linecount.log, and the build output /tmp/validator-build.log
