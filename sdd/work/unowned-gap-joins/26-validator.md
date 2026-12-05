Role: validator
Commit: 9409f04d947b77bff143156ed404eecf4383e762
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present (11.0.100 at /root/.dotnet), nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13869/13869; Formatter 8581/8581; Core 1003/1003; Cli 482 passed, 1 skipped of 483; ArchitectureTests 282/282; Tooling 288/288; Playground 175/175. 0 failed in every project. The one skip is OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory (Cli, platform-specific, existing). Exit 0. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed. Run because the diff adds lines to test files. |

Notes on the run: the first default run was stopped by the background time limit after four projects, so it was not counted. The full default run was then repeated from the start on the same tree and completed with exit 0. No test was rerun to change a result.

The self-hosting scan (`Reihitsu.SelfHosting.Test`) outside the line-count rows was not run; the default run excludes it. The expected `WorkingDocumentsDirectoryContainsNoFiles` failure, caused by sdd/work/unowned-gap-joins/ still existing, is therefore not observed here and is not part of this result.

## Failures
None.

## Log
/tmp/validator-unowned/test-full.log (full default run, exit 0)
/tmp/validator-unowned/linecount.log (line-count rows)
/tmp/validator-unowned/build.log, /tmp/validator-unowned/prepare.log
(The earlier interrupted run is at /tmp/validator-unowned/test.log.)
