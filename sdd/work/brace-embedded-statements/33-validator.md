Role: validator
Commit: e239f0f
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (for example src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/ControlFlowBraceTransform.cs); documentation/rules untouched |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 25100/0 failed/0 skipped; Formatter 15302/0/0; Core 1236/0/0; Cli 930/0/4; ArchitectureTests 368/0/0; Tooling 642/0/0; Playground 332/0/0. No project failed. |
| line-count rows | ok | SelfHosting, filter Name~RH2008|Name~RH2111: 16 passed, 0 failed |

## Failures
None.

## Log
Default run: /tmp/val-test.log (exit 0). Build: /tmp/val-build.log (exit 0). Line-count rows: /tmp/val-linecount.log (exit 0).
