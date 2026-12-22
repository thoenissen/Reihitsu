Role: validator
Commit: 7cca505786d09ac7679dce16746460c1d9ced733
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet |
| build-free check | not build-free | src/ and tests/ C# paths changed (FieldDeclarationSplitTransform.cs, four test files) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 17254/0 failed; Formatter 12406/0; Core 1071/0; Cli 697 passed, 1 skipped, 0 failed; ArchitectureTests 331/0; Tooling 577/0; Playground 177/0 |
| line-count rows | ok | SelfHosting filter Name~RH2008\|Name~RH2111: 16 passed, 0 failed |

## Failures
None.

## Log
Default run output: /tmp/validator-test.log
Line-count rows output: /tmp/validator-linecount.log
Build output: /tmp/validator-build.log
