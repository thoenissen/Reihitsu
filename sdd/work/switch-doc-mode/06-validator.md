Role: validator
Commit: 6f1ee98
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet, nothing installed |
| build-free check | build-free | the check printed nothing; every changed path is Markdown outside src/ and tests/ |
| scripts/test.sh --project architecture | ok | Passed 331, Failed 0, Skipped 0 |
| Analyzer self-hosting tests | not run | diff touches no file under documentation/rules/ |
| scripts/build.sh | not run | build-free diff |
| scripts/test.sh --no-build | not run | build-free diff |
| line-count rows | not run | diff adds no lines to a C# file of a test project |

## Failures
None.

## Log
/tmp/validator-switch-doc-mode-arch.log
