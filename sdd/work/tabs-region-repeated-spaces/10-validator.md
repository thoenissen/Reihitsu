Role: validator
Commit: 7fa4fba
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed, and non-Markdown files changed |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 22017 passed; Formatter 14838 passed; Core 1195 passed; Cli 704 passed, 1 skipped; ArchitectureTests 368 passed; Tooling 636 passed; Playground 627 passed; 0 failed |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

## Failures
None.

## Log
/tmp/val/build.log (build), /tmp/val/test.log (default run), /tmp/val/linecount.log (line-count rows)
