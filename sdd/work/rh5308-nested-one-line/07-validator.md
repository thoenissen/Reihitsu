Role: validator
Commit: ce61043
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet, nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 13921/0 failed/0 skipped; Formatter 8782/0/0; Core 1003/0/0; Cli 482/0/1 (skipped OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory); ArchitectureTests 282/0/0; Tooling 288/0/0; Playground 175/0/0 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/0 failed; the diff adds lines to test files |

Note: the first default run was cut short by a 590-second wrapper timeout of the validator's own shell (exit 124) after three projects had passed. The complete default run was then started again from scratch on the same tree and built with --no-build; the handover reports only that completed run.

## Failures
None.

## Log
Captured outside the repository: /tmp/rh5308-val/prepare.log, /tmp/rh5308-val/build.log, /tmp/rh5308-val/test.log (complete default run), /tmp/rh5308-val/linecount.log.
