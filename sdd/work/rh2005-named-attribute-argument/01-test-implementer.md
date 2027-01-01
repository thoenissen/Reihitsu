Role: test implementer
Commit: 4416b97
Verdict: tests written

CI repair: no new test and no changed assertion. The five methods the `Finding` of `00-lead.md` lists take their cases from a private static property through `[DynamicData]` instead of `[DataRow]`. Names, parameters, bodies, and requirement tags of the methods are unchanged; no suppression was added.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH2005FieldsMustBePrivateConditionalDirectiveTests.VerifyNoFixIsOfferedForAConditionalDirectiveAnywhereInsideTheDeclaration` (26 cases: 13 inputs, LF and CRLF) | RH2005-008 | `VerifyNoCodeFixIsOffered` | passes |
| `RH2005FieldsMustBePrivateNamedAttributeArgumentTests.VerifyNoFixIsOfferedWhateverTheAttributeWithTheNamedArgumentBelongsTo` (46: 23 inputs) | RH2005-007 | `VerifyNoCodeFixIsOffered` | passes |
| `….VerifyNoFixIsOfferedForAnySpellingOfTheNamedArgument` (18: 9 inputs) | RH2005-007 | `VerifyNoCodeFixIsOffered` | passes |
| `….VerifyNoFixIsOfferedForAnExcludedNamedArgument` (16: 8 inputs) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | passes |
| `….VerifyFixIsOfferedForExcludedCodeThatHoldsNoNameInFrontOfAnEqualsSign` (12: 6 inputs) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |

Nothing was lost:

- The filter `FullyQualifiedName~RH2005` executed 407 tests before the change and 407 after it, all passed.
- The literals were moved by a script that stopped unless every row was one of an LF/CRLF pair with the same literal and no input occurred twice; it copied each literal unchanged and in order. Each property yields every input once with `"\n"` and once with `"\r\n"`.

## Scenarios (bug fix)
None: this repair changes how cases are supplied.

## Not covered, and why
No new test: `AnalyzerReportsNoViolationsOnOwnSourceCode` pins the repaired finding.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2005"`: 407 of 407 passed
- `scripts/test.sh --project selfhosting --filter "Name~AnalyzerReportsNoViolationsOnOwnSourceCode"`: 379 of 379 passed, the RH2010, RH2111, and RH2008 rows among them
- `scripts/test.sh --project architecture`: 375 of 375 passed, at the same time as the self-hosting rows

## Follow-up candidates
_None._
