Role: validator
Commit: c8c937c3c7ce822005bdb6016a465fc8da84e60c
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/ and tests/ paths changed (RH8402 analyzer, code fix, CopyrightHeaderTemplateResolver, analyzer tests); non-Markdown files also changed |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 22214 passed; Formatter 14896 passed; Core 1226 passed; Cli 930 passed, 4 skipped; ArchitectureTests 368 passed; Tooling 637 passed; Playground 633 passed; 0 failed in every project |
| line-count rows | ok | selfhosting filter Name~RH2008|Name~RH2111: 16 passed, 0 failed (diff adds lines to a test file) |

## Failures
None.

## Log
/tmp/rh8402-test.log (default run, --no-build)
/tmp/rh8402-linecount.log (line-count rows)
/tmp/rh8402-build.log (build)
