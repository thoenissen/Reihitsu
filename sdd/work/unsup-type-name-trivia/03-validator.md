Role: validator
Commit: c55ad8b983afc283477f821724dcd17de9b3b91d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK present; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16008/16008 passed; Formatter 9596/9596; Core 1007/1007; Cli 495 passed, 1 skipped (496 total); ArchitectureTests 295/295; Tooling 351/351; Playground 175/175. 0 failed. |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed. The diff adds lines to test files, so these ran. |

## Failures
None.

## Log
/tmp/val-unsup/test.log (default run), /tmp/val-unsup/linecount.log (line-count rows), /tmp/val-unsup/build.log, /tmp/val-unsup/prepare.log
