# Run rh2005-named-attribute-argument, CI repair (repair round 3 of 3)

- Issue: thoenissen/Reihitsu#2582; pull request: thoenissen/Reihitsu#2584 (published); lane: bug-fix
- Failing check: `selfhosting` on 2ed34c5, caused by the pull request (`main` is green)
- Every other finished check is green. No output question is open; no compiled production change is asked for.

## Finding

`AnalyzerReportsNoViolationsOnOwnSourceCode ("RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer")` reports 5 violations of the limit of 10 data rows per test method:

- tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateConditionalDirectiveTests.cs:261: This test method has 26 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
- tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateNamedAttributeArgumentTests.cs:182: This test method has 46 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
- tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateNamedAttributeArgumentTests.cs:250: This test method has 18 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
- tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateNamedAttributeArgumentTests.cs:1416: This test method has 16 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].
- tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateNamedAttributeArgumentTests.cs:1794: This test method has 12 data rows, which exceeds the limit of 10. Split the test method, or supply its cases with [DynamicData].

Routed to the test implementer, then cleaner and validator. Every input the tests cover today stays covered.

## Maintainer answers

None.

## Decisions taken

| # | Stage | Question | Decision | Why | Why nothing visible is in question | Commit |
|---|---|---|---|---|---|---|
| 14 | CI | Which self-hosting rows run locally for this repair? | Besides the line-count rows, every `AnalyzerReportsNoViolationsOnOwnSourceCode` row | The failing row is none of the line-count rows, and the analyzer rows share one pass | Checks only | - |

## Follow-up candidates

None.
