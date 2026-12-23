Role: validator
Commit: be8213d4c02e60f7005379e19407a18d5c25d5f2
Verdict: pass

Note: the audited SHA 6b25403c1e2b1505abe70554c3a53b1ed5716f81 is an ancestor of this head; the commits between them (d2f9c4a, be8213d) change only files under sdd/work/rh8107-owns-void-members/, so the code validated is the audited code.

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 present at /root/.dotnet; nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer/Rules/Documentation/RH8106ElementReturnValueDocumentationMustHaveTextAnalyzer.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8106ElementReturnValueDocumentationMustHaveTextAnalyzerTests.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8107VoidReturnValueMustNotBeDocumentedAnalyzerTests.cs, sdd/specs/requirement-ids.txt (non-Markdown) |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (the full default run includes them) |
| scripts/build.sh | ok | Release; 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17867 passed; Formatter 13360 passed; Core 1126 passed; Cli 703 passed, 1 skipped (pre-existing skip); ArchitectureTests 367 passed; Tooling 629 passed; Playground 179 passed. Total 34231 passed, 0 failed, 1 skipped (34232) |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16 passed, 0 failed. Run because the diff adds 151 lines to C# test files |

## Failures
None.

## Log
/tmp/validator-build.log, /tmp/validator-test.log, /tmp/validator-linecount.log (outside the repository)
Timing log: sdd/work/rh8107-owns-void-members/timing.log (not staged)
