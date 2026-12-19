Role: validator
Commit: 2f4f010
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16866 passed / 0 failed / 0 skipped; Formatter 10409 / 0 / 0; Core 1007 / 0 / 0; Cli 509 / 0 / 1 skipped (`OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory`, platform skip); ArchitectureTests 302 / 0 / 0; Tooling 404 / 0 / 0; Playground 175 / 0 / 0 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18 passed / 0 failed. Run because the diff adds lines to test files |

## Failures
None.

## Log
- Default run (full output): /tmp/val-test.log
- Build: /tmp/val-build.log
- Line-count rows: /tmp/val-linecount.log
- Prepare: /tmp/val-prepare.log
- Timing: sdd/work/param-typevar-list-placement/timing.log (build, default run, line-count rows; role `validator`)

## thoenissen/Reihitsu#1557

The validator run covers the whole tree; no per-issue result differs from the whole-tree result. The formatter tests of `ParamAndTypevarListOnOtherOwnerPlacementTests`, `AttributedAccessorListInsideJoinTests`, `AttributeListStructuralFinalOutputTests`, `AccessorAttributeMergeCommaTests`, `NoElasticPhaseOutputTests`, and `AttributeListStructuralTransformTests` pass, as do the RH5523/RH5524/RH5529 and code-fix (`AfterTheFix`) analyzer tests. Verdict for this issue: pass.

## thoenissen/Reihitsu#1131

No compiled behavior of its own. Covered by the whole-tree run above, including the architecture tests (`Uses`, ledger, requirement coverage): 302 passed. Verdict for this issue: pass.

## Whole run
- prepare: ok. build: ok, 0 warnings, 0 errors.
- default run (`scripts/test.sh --no-build`, exit 0): 0 failed in every project (Analyzer 16866, Formatter 10409, Core 1007, Cli 509 + 1 skipped, Architecture 302, Tooling 404, Playground 175).
- line-count rows: 18 passed, 0 failed.
- Verdict: pass.
