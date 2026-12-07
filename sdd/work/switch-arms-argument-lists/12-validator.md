Role: validator
Commit: 39a0a518acd5a9cb6cb9b0bcde489eb14aca1f07
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 already present in /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13948/13948; Formatter 9005/9005; Core 1003/1003; Cli 482 passed, 1 skipped (of 483); ArchitectureTests 282/282; Tooling 288/288; Playground 175/175. SelfHosting not in the default run. |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

The first default run was cut off by a shell time limit of mine after four projects had passed (exit 124); it was not a test result. The full default run was then repeated once on the same build and passed in every project. No rerun was done to change a result.

The one skipped Cli test is not a failure; the run reports it as skipped in the same way on every project log line.

## Failures
None.

## Log
- /tmp/v956-prepare.log (prepare)
- /tmp/v956-build.log (build)
- /tmp/v956-test2.log (default run, complete, exit 0)
- /tmp/v956-test.log (first default run, cut off by shell limit; superseded)
- /tmp/v956-linecount.log (line-count rows)
