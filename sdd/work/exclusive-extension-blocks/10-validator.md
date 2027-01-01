Role: validator
Commit: 1e1b51a441fb5009961ca8ea893f50dd522d3c90
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet (no install) |
| build-free check | not build-free | src/Reihitsu.Analyzer.Package/README.MD, src/Reihitsu.Analyzer/AnalyzerResources.resx, src/Reihitsu.Analyzer/Rules/Design/RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer.cs, tests/Reihitsu.Analyzer.Test/Design/RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalysisCostTests.cs, tests/Reihitsu.Analyzer.Test/Design/RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzerTests.cs, tests/Reihitsu.Analyzer.Test/Design/RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsPartsTests.cs, tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs |
| scripts/test.sh --project architecture | not run | not build-free |
| Analyzer self-hosting tests | not run | not build-free (run as part of default set) |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release, 1m 03s) |
| scripts/test.sh --no-build | ok | Analyzer 27548/27548; Formatter 15501/15501; Core 1292/1292; Cli 934 passed, 0 failed, 4 skipped; ArchitectureTests 375/375; Tooling 653/653; Playground 332/332 |
| line-count rows | ok | SelfHosting --filter "Name~RH2008|Name~RH2111": 16/16 passed |

## Failures
None.

## Log
/tmp/val/build.log, /tmp/val/test.log, /tmp/val/linecount.log (outside the repository); timing log at sdd/work/exclusive-extension-blocks/timing.log
