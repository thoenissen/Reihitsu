Role: test implementer
Commit: ef658a0
Verdict: reproduced; tests written

## Tests

All in `tests/Reihitsu.Analyzer.Test/Design/RH2005FieldsMustBePrivateNamedAttributeArgumentTests.cs`, a new class: in the existing `RH2005FieldsMustBePrivateAnalyzerTests` they would exceed the line limit of RH2111. Every test runs under LF and CRLF. `VerifyNoFixIsOfferedInEitherBuild` is a private helper of the class that runs `VerifyNoCodeFixIsOffered` without and with `NEVER` defined.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyNoFixIsOfferedForAFieldThatANamedAttributeArgumentSets` (2 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForANamedArgumentOfADerivedAttributeInANestedTypeOfAnotherPart` (2 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedWhateverTheAttributeWithTheNamedArgumentBelongsTo` (46 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForANamedArgumentOnTheReportedFieldItself` (2 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAnySpellingOfTheNamedArgument` (18 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForANamedArgumentOfAGenericAttribute` (2 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForANamedArgumentOfAnIndirectlyDerivedNestedAttribute` (2 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForANamedArgumentOfAnAttributeClassNestedInAnotherType` (2 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedWhenANamedArgumentSetsAnyFieldOfTheDeclaration` (2 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForANamedArgumentInAnotherPartInAnotherDocument` (2 rows) | RH2005-007 |  | fails: the fix is offered |
| `VerifyFixAllSkipsTheFieldThatANamedAttributeArgumentSets` (2 rows) | RH2005-007, SHARED-FIX-002 | `ApplyCodeFixesAtInOrderAsync`, `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyFixAllCorrectsAFieldOfAnotherTypeWithTheNameOfTheArgument` (2 rows) | RH2005-007, SHARED-FIX-002 | `VerifyFixAllKeepsWithheldDiagnosticsWithEndOfLine` | fails: the fix is offered |
| `VerifyFixIsOfferedForAFieldInTheValueOfAnArgumentAndForAConstructorParameterOfItsName` (2 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForAFieldInTheValueOfANamedArgument` (2 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForANamedArgumentOfAnotherAttributeClass` (2 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForANamedArgumentOfAnotherAttributeClassNextToOtherDirectives` (2 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForAssignmentsInsideTheAttributeClass` (2 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyNoFixIsOfferedForANamedArgumentWhoseAttributeClassAnotherBuildChooses` (8 rows) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForANamedArgumentWhoseAttributeNameIsInAConditionalGroup` (2 rows) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAnActiveNameWhoseEqualsSignOnlyAnotherBuildWrites` (2 rows) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForANamedArgumentOfAnotherAttributeClassInAFileWithAConditionalDirective` (2 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAFieldInTheValueOfAnArgumentInFrontOfAConditionalDirective` (2 rows) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | fails: the fix is offered |
| `VerifyFixIsOfferedForAFieldInTheValueOfAnArgumentInFrontOfAnotherDirective` (2 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForAConstructorParameterOfItsNameInAFileWithAConditionalDirective` (2 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForAnActiveReadOutsideAnAttributeInFrontOfAConditionalDirective` (2 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForANamedArgumentOfItsNameOutsideItsType` (2 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyNoFixIsOfferedForANamedArgumentInAnotherFileThatHoldsAConditionalDirective` (2 rows) | RH2005-007 |  | fails: the fix is offered |
| `VerifyFixIsOfferedForANamedArgumentInAnotherFileWithoutAConditionalDirective` (2 rows) | RH2005-007 |  | passes |
| `VerifyNoFixIsOfferedForAnExcludedNamedArgument` (16 rows) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForANamedArgumentExcludedInsideItsAttribute` (2 rows) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAnExcludedNameInFrontOfAnActiveEqualsSign` (2 rows) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAnExcludedNamedArgumentOfAnyFieldOfTheDeclaration` (2 rows) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAnExcludedNamedArgumentInATypeThatIsAnAttributeClassOnlyInAnotherBuild` (8 rows) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAnExcludedNamedArgumentOfAFieldThatIsReadonlyInTheAnalyzedBuild` (2 rows) | RH2005-007 | `VerifyNoFixIsOfferedInEitherBuild` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAnExcludedNamedArgumentInAnotherPartInAnotherDocument` (2 rows) | RH2005-007 |  | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAnExcludedAssignment` (2 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyNoFixIsOfferedForAnExcludedDeclarationWithAnInitializer` (2 rows) | RH2005-007 | `VerifyNoCodeFixIsOffered` | fails: the fix is offered |
| `VerifyFixIsOfferedForMentionsThatNeitherAnEqualsSignNorADirectiveFollows` (2 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |
| `VerifyFixIsOfferedForExcludedCodeThatHoldsNoNameInFrontOfAnEqualsSign` (12 rows) | RH2005-007 | `VerifyCodeFixWithEndOfLine` | passes |

Run of both RH2005 classes on the unchanged code: 140 rows fail, 205 pass. All failures are in the new class, and each of its no-fix and Fix All tests fails in every row. Each reports an offered fix ("No code fix may be offered", or an iteration of the fix where none is expected in the two-document and Fix All tests). No failure is a compile error.

The `NEVER` half of the helper was also run alone, with the other half removed for that run: the same rows fail with the same message, so those fixtures compile in both builds.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| `VerifyNoFixIsOfferedForAFieldThatANamedAttributeArgumentSets`, the issue's input | LF, CRLF | code fix | reproduced | fix offered; expected none |

## Not covered, and why

- No existing test was changed: RH2005-007 reverses no output an existing test asserts. All tests of `RH2005FieldsMustBePrivateAnalyzerTests` pass.
- `[My(Value = 1)]` on the attribute class itself or on a type around it: outside the body, decided by RH2005-004. `VerifyNoFixIsOfferedForAFieldNamedInAnAttributeOfItsType` pins an attribute of the type itself.
- Excluded `return Value;` alone: pinned by `VerifyFixIsOfferedForAFieldReadInsideItsTypeInExcludedCode`. Name in excluded code outside the type: `VerifyNoFixIsOfferedForAFieldReadOutsideItsTypeInExcludedCode`.
- *Cost on the analyzer path* (FC-046): no test. Whether the change adds a walk over the bodies is not known before the change exists, and the fix already walks the whole file per diagnostic. Open for the auditor to check against the diff.
- FC-015: no test of `ExcludedCodeUtilities` for RH2001 and the casing renames. Whether the shared helper changes is not known yet; their own code-fix tests pin their results.
- FC-004, FC-006, FC-007, FC-021, FC-022, FC-030 and the formatter classes: the rewrite is not touched. The remaining matrices do not apply for the same reason.
- FC-031 (documentation comments of `IsReferencedOutsideContainingTypeAsync`) cannot be tested.
- The three follow-up shapes of `00-lead.md` and `02-spec-author.md`: outside the run.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2005"`
- `scripts/test.sh --project architecture`: 375 passed

## Follow-up candidates

_None._
