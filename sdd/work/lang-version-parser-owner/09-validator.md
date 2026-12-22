Role: validator
Commit: 408225b
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (Cli, Tooling, and their test projects) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17083/0 failed; Formatter 11746/0; Core 1071/0; Cli 679/0 (1 skipped); ArchitectureTests 331/0; Tooling 512/0; Playground 175/0; SelfHosting ran inside the default set and passed. Exit 0 |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16/0 failed, exit 0 |

## Failures
None.

## Log
/tmp/validator-test2.log (default run, full output), /tmp/validator-build.log (build), /tmp/validator-linecount.log (line-count rows)

Note: the first default-run attempt in a background shell was stopped at its time limit before the last projects finished; it was rerun in full with a longer limit and that complete rerun is the result above.
