Role: validator
Commit: ce69c02039fb932f2ebce9cfacbcd556dd5ebdf2
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer/Core/PartialMemberUtilities.cs, src/Reihitsu.Analyzer/Core/XmlDocumentationExpander.cs, src/Reihitsu.Analyzer/Rules/Documentation/RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer.cs, tests/Reihitsu.Analyzer.Test/Documentation/PartialMemberDocumentationTests.cs, tests/Reihitsu.Analyzer.Test/Documentation/PartialMemberDocumentationTestsBase.cs, tests/Reihitsu.Analyzer.Test/Documentation/PartialMemberInheritdocTests.cs, tests/Reihitsu.Analyzer.Test/Documentation/PartialMemberOpenDocumentationTests.cs |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (covered by the default run) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build | ok | Analyzer 18649/0 failed/0 skipped; Formatter 13468/0/0; Core 1126/0/0; Cli 703/0/1; ArchitectureTests 367/0/0; Tooling 629/0/0; Playground 179/0/0 |
| line-count rows | ok | SelfHosting 16/0 failed/0 skipped (filter Name~RH2008|Name~RH2111) |

Test counts are passed/failed/skipped per project. Total: 0 failed, 1 skipped (Cli).

## Failures
None.

## Log
/tmp/validator-build.txt (build), /tmp/validator-test.txt (default run, no-build), /tmp/validator-linecount.txt (line-count rows)
