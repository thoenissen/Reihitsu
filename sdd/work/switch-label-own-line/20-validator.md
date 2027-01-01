Role: validator
Commit: 354e028
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet |
| build-free check | not build-free | src/ and tests/ paths changed (analyzers, code fixes, resources, README.MD, tests, sdd/specs/requirement-ids.txt, .editorconfig, Reihitsu.sln) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | covered by the default run, which includes them |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 27915/27915 (0 failed, 0 skipped); Formatter 15513/15513; Core 1292/1292; Cli 934 passed, 4 skipped, 0 failed; ArchitectureTests 375/375; Tooling 653/653; Playground 332/332 |
| line-count rows | ok | SelfHosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

## Failures
None.

## Log
/tmp/validator-out/build.log (build), /tmp/validator-out/test.log (default run), /tmp/validator-out/linecount.log (line-count rows)
