Role: validator
Commit: 14bbd113dcf03a91a70f8c94159cc839a54bbcd1
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | .NET 11.0.101 present at /root/.dotnet, nothing installed |
| build-free check | not build-free | src/Reihitsu.Analyzer/Core/ConstructorSignatureUtilities.cs, src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorCostTests.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8203InheritdocMustBeUsedWithInheritingClassBaseConstructorTests.cs, tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs |
| scripts/test.sh --project architecture | not run | not build-free, so the full run applies |
| Analyzer self-hosting tests | not run | covered by the default run |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 17994/17994 passed; Formatter 13360/13360; Core 1126/1126; Cli 703 passed, 1 skipped (704 total); ArchitectureTests 367/367; Tooling 629/629; Playground 179/179. 0 failed in every project |
| line-count rows | ok | scripts/test.sh --no-build --project selfhosting --filter "Name~RH2008|Name~RH2111": 16/16 passed, 0 failed |

## Failures
None.

## Log
/tmp/val-build.log (build), /tmp/val-test.log (default run), /tmp/val-linecount.log (line-count rows)
