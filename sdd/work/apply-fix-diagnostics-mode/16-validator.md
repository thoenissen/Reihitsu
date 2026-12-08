Role: validator
Commit: 4a5293709e52f2b91a3d34c55e79c18eb2fbb827
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.100 present at /root/.dotnet; nothing installed |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 13967/13967; Formatter 9091/9091; Core 1003/1003; Cli 482 passed, 1 skipped (483); ArchitectureTests 282/282; Tooling 309/309; Playground 175/175; no failures, no hang abort |
| line-count rows | ok | `scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"`: 18/18 passed (diff adds lines to tests/Reihitsu.Tooling.Test/Unit/CodeFixRunCommandDiagnosticsOnlyTests.cs and FixtureRunnerDiagnosticsTests.cs) |

## Failures
None.

## Log
- /tmp/validator-apply-fix/build.log
- /tmp/validator-apply-fix/test.log (default run)
- /tmp/validator-apply-fix/linecount.log (line-count rows)
