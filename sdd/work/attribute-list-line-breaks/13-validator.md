Role: validator
Commit: 85be83b
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16825 passed, 0 failed, 0 skipped; Formatter 10382 passed, 0 failed; Core 1007 passed, 0 failed; Cli 509 passed, 0 failed, 1 skipped; ArchitectureTests 302 passed, 0 failed; Tooling 404 passed, 0 failed; Playground 175 passed, 0 failed |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed |

Whole run: the diff adds lines to test files, so the line-count rows ran (this covers both issues; the run is shared).

## Issue thoenissen/Reihitsu#1549
No failures. Covered by the whole-run steps above.

## Issue thoenissen/Reihitsu#2237
No failures. Covered by the whole-run steps above.

## Whole run
The default run and the line-count rows are green on 85be83b. Timing entries for this run are in `sdd/work/attribute-list-line-breaks/timing.log` (role=validator).

## Failures
None.

## Log
- Build: /tmp/validator-build.log
- Default run (partial capture, the full per-project record is in timing.log): /tmp/validator-test.log
- Line-count rows: /tmp/validator-linecount.log
