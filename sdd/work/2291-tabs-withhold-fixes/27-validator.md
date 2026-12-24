Role: validator
Commit: c05ee37de01b2c3b8839db134591ed36ffa5e81d
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 at /root/.dotnet already present; nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (for example src/Reihitsu.Analyzer/Rules/Layout/RH5601UseTabsCorrectlyAnalyzer.cs, tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs); the check printed no error. documentation/rules/general-notes.md is also changed, so the full run covered it |
| scripts/test.sh --project architecture | not run | not build-free; the default run covers the architecture project |
| Analyzer self-hosting tests | not run | not build-free; the default run includes them (the rule-page edit is covered by the full run) |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 18524/0 failed; Formatter 13477/0; Core 1126/0; Cli 703 passed, 1 skipped, 0 failed; ArchitectureTests 367/0; Tooling 629/0; Playground 179/0 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16 passed, 0 failed |

## Failures
None.

## Log
Default run: /tmp/validator-2291/test.log
Line-count rows: /tmp/validator-2291/linecount.log
Build: /tmp/validator-2291/build.log
Timing log: sdd/work/2291-tabs-withhold-fixes/timing.log (not staged)
