Role: validator
Commit: 35ea46d615728836748cc2c0034228e211e494bc
Verdict: pass

## Issue thoenissen/Reihitsu#1552

The validator runs one build and one test pass over the whole tree at HEAD, not per issue. The results below therefore cover this issue together with the others in the run; see `## Whole run`.

## Issue thoenissen/Reihitsu#2059

Covered by the same whole-tree run as above; see `## Whole run`.

## Whole run

Role: validator
Commit: 35ea46d615728836748cc2c0034228e211e494bc
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16743 passed / 0 failed / 0 skipped; Formatter 10328 / 0 / 0; Core 1007 / 0 / 0; Cli 509 / 0 / 1; ArchitectureTests 302 / 0 / 0; Tooling 404 / 0 / 0; Playground 175 / 0 / 0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed / 0 failed / 0 skipped. The diff adds lines to test files, so these rows were required. |

Timing: the build and the default test run were recorded in `sdd/work/attributed-accessor-list/timing.log` with `SQUAD_ROLE=validator`; the line-count run was recorded the same way.

## Failures
None.

## Log
- Default run: /tmp/validator-test.log
- Build: /tmp/validator-build.log
- Line-count rows: /tmp/validator-linecount.log
