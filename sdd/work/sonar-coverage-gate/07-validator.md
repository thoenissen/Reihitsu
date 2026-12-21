Role: validator
Commit: b73c94c
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | `.github/dotnet-coverage.settings.xml`, `.github/workflows/SonarCloud.yml` (non-Markdown, outside `src/` and `tests/`) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17047/17047; Formatter 10722/10722; Core 1077/1077; Cli 639 passed, 1 skipped, 0 failed (640); ArchitectureTests 331/331; Tooling 485/485; Playground 175/175 |
| line-count rows | not run | diff adds no lines to a C# file of a test project (numstat: 0 lines under `tests/`) |

## Failures
None.

## Log
/tmp/validator-test.log (full `scripts/test.sh --no-build` output); build output at /tmp/validator-build.log. Both outside the repository.
