Role: validator
Commit: 62b96ab0b77abc362a401b72b4759d0916dc79c7
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present in /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (Analyzer, Playground, Playground.Test) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 20943/20943; Formatter 14292/14292; Core 1151/1151; Cli 703 passed, 1 skipped, 0 failed (704 total); ArchitectureTests 368/368; Tooling 636/636; Playground 627/627. Total 38212 passed, 0 failed |
| line-count rows | ok | SelfHosting filter Name~RH2008|Name~RH2111: 16/16 passed |

## Failures
None.

## Log
/tmp/val/test.txt (default run), /tmp/val/build.txt (build), /tmp/val/linecount.txt (line-count rows), /tmp/val/prepare.txt (prepare)
