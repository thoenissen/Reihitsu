Role: validator
Commit: 73b95385972ae56b94c04919db89c834678c88e6
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | Printed `scripts/test.sh` (a non-Markdown path outside src/ and tests/); no src/tests path, no error |
| scripts/test.sh --project architecture | not run | Not build-free, so the full run applies |
| Analyzer self-hosting tests | not run | Not build-free; the default run includes them. `git diff ... -- documentation/rules` printed nothing |
| scripts/build.sh | ok | Build succeeded; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 16944 passed; Formatter 10638 passed; Core 1007 passed; Cli 639 passed, 1 skipped; ArchitectureTests 331 passed; Tooling 472 passed; Playground 175 passed. 0 failed in every project |
| line-count rows | not run | The numstat adds no lines to any path under tests/ |

## Failures
None.

## Log
/tmp/validator-test.log (default run output, 43 lines); /tmp/validator-build.log (build output)

VSTEST_ARTIFACTS_DIRECTORY lines in the default run output: 0.
