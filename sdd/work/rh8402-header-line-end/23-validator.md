Role: validator
Commit: 86e56a106bc167b3b7515dc8e07b2ce5aafaf837
Verdict: pass

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 already present at /root/.dotnet, nothing installed |
| build-free check | not build-free | changed paths under src/ and tests/: src/Reihitsu.Analyzer.CodeFixes/Rules/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider.cs, src/Reihitsu.Analyzer/Data/ConfigurationManager.cs, src/Reihitsu.Analyzer/Data/CopyrightHeaderTemplateResolver.cs, src/Reihitsu.Analyzer/Rules/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer.cs, tests/Reihitsu.Analyzer.Test/Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs, tests/Reihitsu.Analyzer.Test/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.cs; non-Markdown paths also present |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free (the full default run includes them) |
| scripts/build.sh | ok | Release, 0 warnings, 0 errors |
| scripts/test.sh --no-build | ok | Analyzer 21996/0 failed; Formatter 14824/0; Core 1195/0; Cli 704 passed, 1 skipped, 0 failed; ArchitectureTests 368/0; Tooling 636/0; Playground 627/0; no project failed |
| line-count rows | ok | diff adds 52 lines to tests/Reihitsu.Analyzer.Test/Analyzer/RH0001ConfigurationFileMustBeValidAnalyzerTests.cs and 519 to tests/Reihitsu.Analyzer.Test/Documentation/RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzerTests.cs; `--no-build --project selfhosting --filter "Name~RH2008|Name~RH2111"` passed 16/16 |

## Failures
None.

## Log
Build: /tmp/validator-build.log
Default run: /tmp/validator-test.log
Line-count rows: /tmp/validator-linecount.log
