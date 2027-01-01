Role: validator
Commit: 3b9c7c26d406c586dabcc539179118af8a44a7ae
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present in /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (Analyzer, CodeFixes, Core, Package README, tests, architecture test, documentation/rules/RH3108.md) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free; the default run covers them |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 27657/27657; Formatter 15513/15513; Core 1292/1292; Cli 934 passed, 4 skipped, 0 failed; ArchitectureTests 375/375; Tooling 653/653; Playground 332/332; SelfHosting (default run) passed |
| line-count rows | ok | SelfHosting 16/16 (--project selfhosting --filter "Name~RH2008|Name~RH2111") |

## Failures
None.

## Log
/tmp/validator-out/build.log (build), /tmp/validator-out/test.log (default run), /tmp/validator-out/linecount.log (line-count rows)
