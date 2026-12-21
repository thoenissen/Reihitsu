Role: validator
Commit: 6f33ee0
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present in $HOME/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed, plus non-Markdown files (sdd/specs, sdd/changes, sdd/work); full run |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (the rule page documentation/rules/RH5113.md is changed, but the full run covers it) |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17057/17057; Formatter 11745/11745; Core 1077/1077; Cli 652 passed, 1 skipped, 0 failed; ArchitectureTests 331/331; Tooling 495/495; Playground 175/175 |
| line-count rows | ok | SelfHosting 16/16 (filter Name~RH2008|Name~RH2111) |

## Failures
None.

## Log
/tmp/validator-build.log (build), /tmp/validator-test.log (default run, no build), /tmp/validator-linecount.log (line-count rows)
