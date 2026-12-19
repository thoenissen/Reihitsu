Role: validator
Commit: 1b4469e1bb2ab1af3b769aa3a25801e7cb14386c
Verdict: pass

## thoenissen/Reihitsu#1557

Steps and results are the whole run's (see `## Whole run`); the tests of this issue (`ParamAndTypevarListOnOtherOwnerPlacementTests`, the RH5523/RH5513 parity tests, the tag changes in `AttributedAccessorListInsideJoinTests` and `AttributeListStructuralFinalOutputTests`) ran inside the default run: Formatter 10402/10402 passed, Analyzer 16828/16828 passed.

## thoenissen/Reihitsu#1131

No compiled change of its own (spec text and `Uses` rows). Covered by the architecture project in the default run: 302/302 passed.

## Whole run

| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11 SDK 11.0.101 already present under /root/.dotnet |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16828 passed, 0 failed, 0 skipped; Formatter 10402 passed, 0 failed; Core 1007 passed; Cli 509 passed, 0 failed, 1 skipped; ArchitectureTests 302 passed; Tooling 404 passed; Playground 175 passed. Exit 0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed, 0 failed (the diff adds 1032 lines to `ParamAndTypevarListOnOtherOwnerPlacementTests.cs`, 27 to RH5513 and 84 to RH5523 test files) |

Notes:
- A first default run was started in the foreground and stopped by the shell wrapper at 590 s, before it finished; it reported nothing. The complete default run is the second attempt, started in the background and waited on to exit 0. No filter, no project narrowing.
- The Cli project's one skipped test is reported by the runner as skipped; not diagnosed here.

## Failures

None.

## Log

Default run: `/tmp/val/test2.log`. Build: `/tmp/val/build.log`. Prepare: `/tmp/val/prepare.log`. Line-count rows: `/tmp/val/linecount.log`. Timing entries: `sdd/work/param-typevar-list-placement/timing.log`.
