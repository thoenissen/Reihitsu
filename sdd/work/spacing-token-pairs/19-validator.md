Role: validator
Commit: 65d07033bc895b5bc0c45bf59370a5a2465d22cf
Verdict: fail

## Steps
| Step | Result | Notes |
|---|---|---|
| scripts/prepare.sh | ok | SDK 11.0.101 present at /root/.dotnet |
| build-free check | not build-free | src/ and tests/ paths changed |
| scripts/test.sh --project architecture | not run | diff is not build-free |
| Analyzer self-hosting tests | not run | diff is not build-free |
| scripts/build.sh | ok | 0 warnings, 0 errors (Release) |
| scripts/test.sh --no-build (split by project) | failed | analyzer 26946 passed / 0 failed / 0 skipped (exit 0); tooling 653/0/0 (exit 0); formatter 15493/0/0 (exit 0); core 1292/0/0 (exit 0); cli 934 passed / 0 failed / 4 skipped (exit 0); playground 332/0/0 (exit 0); architecture 375/0/0 (exit 0); selfhosting filtered to RH2008|RH2111|RH2010: 26 passed / 1 failed / 0 skipped (exit 1) |
| line-count rows | ok | RH2008|RH2111 filter: 16 passed / 0 failed / 0 skipped (exit 0) |

Note: the selfhosting run was filtered by the validator prompt to "Name~RH2008|Name~RH2111|Name~RH2010" (27 tests). The unfiltered default self-hosting project was not run in this split.

## Failures
Reihitsu.SelfHosting.Test: AnalyzerReportsNoViolationsOnOwnSourceCode ("RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer")
Error Message:
  Assertion failed.
RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer reported 13 violation(s):
tests/Reihitsu.Analyzer.Test/Formatting/RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzerTests.cs:358 [RH2010] This test method has 17 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Formatting/RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzerTests.cs:396 [RH2010] This test method has 23 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Formatting/RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzerTests.cs:520 [RH2010] This test method has 16 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Formatting/RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzerTests.cs:303 [RH2010] This test method has 24 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Formatting/RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzerTests.cs:547 [RH2010] This test method has 34 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Formatting/RH6026KeywordsMustBePrecededBySpaceAnalyzerTests.cs:145 [RH2010] This test method has 19 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Formatting/RH6026KeywordsMustBePrecededBySpaceAnalyzerTests.cs:182 [RH2010] This test method has 22 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Formatting/RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzerTests.cs:177 [RH2010] This test method has 13 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Shared/SpacingNextToCommentsTests.cs:187 [RH2010] This test method has 18 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Shared/SpacingNextToCommentsTests.cs:215 [RH2010] This test method has 12 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Shared/SpacingNextToCommentsTests.cs:262 [RH2010] This test method has 13 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Analyzer.Test/Shared/SpacingNextToCommentsTests.cs:290 [RH2010] This test method has 14 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
tests/Reihitsu.Formatter.Test/Regression/Spacing/OpeningBraceSpacingTests.cs:473 [RH2010] This test method has 14 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
Stack: at Reihitsu.SelfHosting.Test.Analyzers.AnalyzerSelfHostingTests.AnalyzerReportsNoViolationsOnOwnSourceCode(String analyzerName) in tests/Reihitsu.SelfHosting.Test/Analyzers/AnalyzerSelfHostingTests.cs:line 70

## Log
/tmp/validate/run.sh (script); /tmp/validate/{analyzer,tooling,formatter,core,cli,playground,architecture}.txt; /tmp/validate/selfhosting.txt; /tmp/validate/linecount.txt; /tmp/validate/exit-codes.txt; /tmp/validate-build.txt
