Role: validator
Commit: 94f4f3f
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13967/0 failed; Formatter 9091/0; Core 1003/0; Cli 482 passed, 1 skipped, 0 failed; ArchitectureTests 282/0; Tooling 288/0; Playground 175/0 |
| line-count rows | not run | `git diff --numstat origin/main...HEAD` adds no line to a C# file; the diff is Markdown only |

## Failures
None.

## Log
/tmp/validator-build.log (build), /tmp/validator-test.log (default test run)

## thoenissen/Reihitsu#2157
Validated as part of the run on 94f4f3f. Both issues share one tree; the build and the default test run passed with no failing test. No test file changed, so no test was added or run for this issue specifically. Verdict: pass.

## thoenissen/Reihitsu#2158
Validated as part of the run on 94f4f3f. Both issues share one tree; the build and the default test run passed with no failing test. No test file changed, so no test was added or run for this issue specifically. Verdict: pass.

## Whole run
Verdict: pass. Build succeeded with 0 warnings and 0 errors; the default test set passed in all seven projects (0 failed; one Cli test skipped, as in the test log). The line-count rows were not run because the diff adds no lines to a C# file. Nothing was pushed.
