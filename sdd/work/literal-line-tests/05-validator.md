Role: validator
Commit: 5554896
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | `tests/Reihitsu.Core.Test/FormattingTextAnalysisUtilitiesTests.cs` (under tests/) |
| scripts/test.sh --project architecture | not run | not a build-free diff |
| Analyzer self-hosting tests | not run | not a build-free diff |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17047/17047; Formatter 10723/10723; Core 1081/1081; Cli 639 passed, 1 skipped (640); ArchitectureTests 331/331; Tooling 495/495; Playground 175/175. 0 failed |
| line-count rows | ok | `--project selfhosting --filter "Name~RH2008|Name~RH2111"`: 16/16 passed |

Notes on the default run: the first attempt was interrupted by the harness at its background time limit, after the Analyzer, Formatter, Core and Cli projects had passed and before ArchitectureTests reported, so it proved nothing for that project. The run was repeated once in full, to the same command, and that second run is the one reported above.

## Failures
None.

## Log
- /tmp/validator-test2.log (default run, exit 0)
- /tmp/validator-lc.log (line-count rows, exit 0)
- /tmp/validator-build.log (build, 0 warnings, 0 errors)
- /tmp/validator-test.log (interrupted first attempt, kept for reference only; not the result)
