Role: validator
Commit: 6661b40c6beb9f6f18a9e1d6b9abc67fb753ece2
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (RH5119 analyzer, code fix, Core utilities, tests), plus non-Markdown files (.editorconfig, Reihitsu.sln, sdd/specs/requirement-ids.txt) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 25171 passed; Formatter 15235 passed; Core 1236 passed; Cli 930 passed, 4 skipped; ArchitectureTests 368 passed; Tooling 642 passed; Playground 332 passed; SelfHosting included in run and passed. 0 failed in every project |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed |

## Failures
None.

## Log
/tmp/validator-17/build.log (build)
/tmp/validator-17/test.log (default run, ends with TEST EXIT 0)
/tmp/validator-17/linecount.log (line-count rows)
