Role: validator
Commit: e545f1d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | 11.0.101 already present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 16352/0 failed; Formatter 9596/0; Core 1007/0; Cli 495 passed, 1 skipped, 0 failed; ArchitectureTests 302/0; Tooling 365/0; Playground 175/0 |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: SelfHosting 18 passed, 0 failed. Run because the diff adds lines to test files (SquadDeferredReferenceTests.cs, DeferredRegister.cs, SquadFolderReferences.cs, LaneCheckCommandTests.cs, LaneClassifierTests.cs, SquadNoteReferenceTests.cs edited) |

## Failures
_None._

## Log
Default run: /tmp/val-deferred/test.log
Line-count rows: /tmp/val-deferred/linecount.log
Build: /tmp/val-deferred/build.log
Prepare: /tmp/val-deferred/prepare.log
