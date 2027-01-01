Role: validator
Commit: ad874fc6b1e528eaf9271acd5aaac0a21e916478
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed, plus non-Markdown files (.editorconfig, Reihitsu.sln, sdd/specs/requirement-ids.txt, .cs, .resx) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (covered by the default run) |
| scripts/build.sh | ok | Release; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 26611/26611; Formatter 15462/15462; Core 1292/1292; Cli 934 passed, 4 skipped, 0 failed of 938; ArchitectureTests 375/375; Tooling 653/653; Playground 332/332 |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed |

## Failures
None.

## Log
/home/user/validator-test-full.log (default run)
/home/user/validator-linecount.log (line-count rows)
/home/user/Reihitsu/sdd/work/test-temp-directory/timing.log (timing)
