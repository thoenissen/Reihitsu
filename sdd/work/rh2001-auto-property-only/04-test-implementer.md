Role: test implementer
Commit: 2ddb9c7
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside. Expected values come from `sdd/specs/analyzer/RH2001.md` (RH2001-002, -013, -014 as amended in 353f84d), SHARED-DIAG-008, and the maintainer answers 1A and 2A in `00-lead.md`; none were taken from code.

Files: `tests/Reihitsu.Analyzer.Test/Design/RH2001PrivateAutoPropertiesShouldNotBeUsedFieldKeywordTests.cs` (new), `tests/Reihitsu.Analyzer.Test/Design/RH2001PrivateAutoPropertiesShouldNotBeUsedAttributeListTests.cs` (new), `tests/Reihitsu.Analyzer.Test/Design/RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzerTests.cs` (three existing tests changed). Both new classes derive from `BatchCodeFixTestsBase`; their `GetFixAllScenario` places a property the change exempts (a `field` property with logic, a `[field: NonSerialized]` property) between the two auto-properties Fix All replaces, so the inherited `FixAllCorrectsEveryDiagnostic` fails today on the extra diagnostic.

On 2ddb9c7 (no production change): the RH2001 filter runs 390 tests, 27 fail, each on `Mismatch between number of diagnostics returned` with only RH2001 diagnostics listed — no compiler error, no other ID. `scripts/test.sh --project architecture` passes (281), so `RequirementCoverageTests` now finds covering tests for RH2001-013 and RH2001-014.

## Tests

"Fails" means it fails today on the expected difference and must pass after the change; "passes" means it pins a value the change must keep.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AnalyzerTests.VerifyPropertyUsingFieldKeywordWithLogicIsNotReported` (was `…IsReportedWithoutFix`, flipped) | RH2001-013 | `Verify(source)` | fails: 1 diagnostic, 0 expected |
| `AnalyzerTests.VerifyPropertiesUsingFieldKeywordWithoutLogicAreReportedWithoutFix` (retagged, summary rewritten, assertion unchanged) | RH2001-013, RH2001-014 | `VerifyNoCodeFixIsOffered` | passes |
| `AnalyzerTests.VerifyPropertiesWithFieldTargetedOrAccessorAttributeAreNotReported` (was `…AreReportedWithoutFix`, flipped) | RH2001-002 | `Verify(source)` | fails: 2 diagnostics, 0 expected |
| `FieldKeywordTests.VerifySpecificationExampleOfPropertiesWithoutLogicIsReportedWithoutFix` (RH2001-013 positive example) | RH2001-013, RH2001-014 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifySpecificationExampleOfPropertiesWithLogicIsNotReported` (Value, Text, Ignored, Guarded, Shared) | RH2001-013 | `Verify(source)` | fails: 5 |
| `FieldKeywordTests.VerifySpecificationExampleOfOtherFormsIsNotReported` (Wrapped, Forgiven, Escaped; answer 1A) | RH2001-013 | `Verify(source)` | fails: 3 |
| `FieldKeywordTests.VerifySpecificationExampleOfTheWithheldFixIsReportedWithoutFix` | RH2001-014 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyExpressionBodiedGetterAndSetterWithoutLogicAreReported` | RH2001-013, RH2001-014 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyGetterWithoutLogicNextToBodilessSetterIsReported` (expression and block getter; FC-003 combination axis) | RH2001-013 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyGetOnlyBlockGetterWithoutLogicIsReported` | RH2001-013 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyBlockSetterWithoutLogicNextToBodilessGetterIsReported` | RH2001-013 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyInitAccessorWithoutLogicIsReported` (expression and block `init`) | RH2001-013 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifySetOnlyPropertyWithoutLogicIsReported` | RH2001-013 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyMultiLinePropertiesWithoutLogicAreReported` (FC-027 form) | RH2001-013 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyStaticImplicitlyPrivateAndInitializedPropertiesWithoutLogicAreReported` | RH2001-013 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyPropertiesWithoutLogicAreReportedInEveryKindOfType` (class, nested, struct, record, record struct, interface `private static`; matrix *Parents*) | RH2001-013 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyReadonlyGetterWithoutLogicIsReported` (L14) | RH2001-013 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyCommentsInAccessorBodiesAreNotLogic` (`/* */`, `/** */` inline; `//` own line; end-of-line `//`; matrix *Trivia in a gap*, L15) | RH2001-013 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyPragmaInsideAccessorBodyWithoutLogicIsReported` (L17, FC-020) | RH2001-013, SHARED-DIAG-008 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyDisabledTextInsideAccessorBodyWithoutLogicIsReported` (`#if false` with disabled text, FC-020) | RH2001-013, SHARED-DIAG-008 | `VerifyNoCodeFixIsOffered` | passes |
| `FieldKeywordTests.VerifyConditionalAccessorBodyIsReportedInTheBuildWithoutLogic` (L16, `DEBUG` defined) | RH2001-013, SHARED-DIAG-008 | `VerifyNoCodeFixIsOffered(…, DocumentationMode.Parse, "DEBUG")` | passes |
| `FieldKeywordTests.VerifyConditionalAccessorBodyIsNotReportedInTheBuildWithLogic` (L16, no symbol) | RH2001-013, SHARED-DIAG-008 | `VerifyWithPreprocessorSymbols` | fails: 1 |
| `FieldKeywordTests.VerifyGetterExpressionsOtherThanFieldAreNotReported` (`field + 1`, `field.Trim()`, another member, lambda L10, `field ??= …` L6, `=> (field)`) | RH2001-013 | `Verify(source)` | fails: 6 |
| `FieldKeywordTests.VerifyAccessorBlocksOtherThanOneStatementAreNotReported` (two statements in get and set, nested blocks L8, L9, empty `set { }`) | RH2001-013 | `Verify(source)` | fails: 5 |
| `FieldKeywordTests.VerifySetterExpressionsOtherThanFieldAssignedValueAreNotReported` (`+=`, other value, other target, `value!`, `init` with operator) | RH2001-013 | `Verify(source)` | fails: 5 |
| `FieldKeywordTests.VerifyAccessorWithLogicIsNotReportedInEveryPosition` (setter written first, getter with logic, logic next to a bodiless getter and setter; FC-001) | RH2001-013 | `Verify(source)` | fails: 4 |
| `FieldKeywordTests.VerifyGetterReadingAMemberNamedFieldIsNotReported` (`@field` L11, `this.field` L12; FC-023) | RH2001-013 | `Verify(source)` | fails: 2 |
| `FieldKeywordTests.VerifyFieldIdentifierUnderCSharp13IsNotReported` (V1) | RH2001-002 | `Verify` + `CreateLanguageVersionTransform(CSharp13)` | passes |
| `FieldKeywordTests.VerifyFieldKeywordNextToAMemberNamedFieldIsReported` (V2) | RH2001-013 | `VerifyNoCodeFixIsOffered(…, LanguageVersion.CSharp14)` | passes |
| `FieldKeywordTests.VerifyNonPrivateExplicitAndExternPropertiesAreNotReported` (X1–X3; FC-016, FC-024) | RH2001-002 | `Verify(source)` | passes |
| `FieldKeywordTests.VerifySpecificationExampleOfPartialPropertiesIsNotReported` (answer 2A; P1, P2) | RH2001-002 | `Verify(source)` | fails: 2 |
| `FieldKeywordTests.VerifyPartialPropertyInTwoDocumentsIsNotReported` (FC-024) | RH2001-002 | `Verify` + second document | fails: 1 |
| `FieldKeywordTests.VerifyAttributedPartialPropertiesAreNotReported` (P3, P4, P5) | RH2001-002 | `Verify(source)` | fails: 1 (P5) |
| `FieldKeywordTests.VerifyPropertyOfAPartialTypeIsReportedNextToAPartialProperty` (partial member vs partial type) | RH2001-002, RH2001-013 | `VerifyNoCodeFixIsOffered` | fails: 2, 1 expected |
| `FieldKeywordTests.VerifyFixAllSkipsThePropertiesWithAnAccessorBody` | RH2001-014, SHARED-FIX-002 | `Verify(source, fixed)` with `MarkupMode.Allow` | fails: 4, 3 expected (the `Logic` property) |
| `FieldKeywordTests.FixAllCorrectsEveryDiagnostic` (inherited; scenario with a `field` property with logic) | SHARED-FIX-001, SHARED-FIX-002 (base tags) | `GetFixAllScenario` | fails: 3, 2 expected |
| `AttributeListTests.VerifySpecificationExampleOfFieldAndAccessorAttributesIsNotReported` | RH2001-002 | `Verify(source)` | fails: 5 |
| `AttributeListTests.VerifyPropertyTargetedAttributeExemptsTheProperty` (A2, next to a reported plain property) | RH2001-002 | `Verify(source)` | passes |
| `AttributeListTests.VerifyFieldTargetedAttributeExemptsTheProperty` (A3) | RH2001-002 | `Verify(source)` | fails: 2, 1 expected |
| `AttributeListTests.VerifyUntargetedGetterAttributeExemptsTheProperty` (A4) | RH2001-002 | `Verify(source)` | fails: 2, 1 expected |
| `AttributeListTests.VerifyMethodTargetedGetterAttributeExemptsTheProperty` (A5) | RH2001-002 | `Verify(source)` | fails: 2, 1 expected |
| `AttributeListTests.VerifyReturnTargetedGetterAttributeExemptsTheProperty` (A6) | RH2001-002 | `Verify(source)` | fails: 2, 1 expected |
| `AttributeListTests.VerifyParamTargetedSetterAttributeExemptsTheProperty` (A7, second accessor only; FC-001) | RH2001-002 | `Verify(source)` | fails: 2, 1 expected |
| `AttributeListTests.VerifyInitAccessorAttributeExemptsTheProperty` (A8) | RH2001-002 | `Verify(source)` | fails: 2, 1 expected |
| `AttributeListTests.VerifyAttributeExemptsAPropertyUsingFieldKeyword` (A9, attribute on a bodied accessor, `property:` on `=> field`) | RH2001-002, RH2001-013 | `Verify(source)` | fails: 3, 1 expected |
| `AttributeListTests.VerifyConditionalFieldTargetedAttributeExemptsThePropertyInTheBuildThatCompilesIt` (A10, `DEBUG`) | RH2001-002, SHARED-DIAG-008 | `VerifyWithPreprocessorSymbols(…, "DEBUG")` | fails: 1 |
| `AttributeListTests.VerifyConditionalFieldTargetedAttributeDoesNotExemptThePropertyInTheBuildThatExcludesIt` (A10, no symbol) | RH2001-002, SHARED-DIAG-008 | `VerifyWithPreprocessorSymbols` | passes |
| `AttributeListTests.VerifyConditionalAccessorAttributeExemptsThePropertyOnlyInTheBuildThatCompilesIt` (DataRow `"DEBUG"`/not reported, `null`/reported) | RH2001-002, SHARED-DIAG-008 | `VerifyWithPreprocessorSymbols` | `DEBUG` row fails: 1; `null` row passes |
| `AttributeListTests.FixAllCorrectsEveryDiagnostic` (inherited; scenario with a `[field: NonSerialized]` property) | SHARED-FIX-001, SHARED-FIX-002 (base tags) | `GetFixAllScenario` | fails: 3, 2 expected |

## Scenarios (bug fix)

_N/A_ — behavior change; the tests derive from the spec examples. The attribute part (Q5) is a bug against the rule page and is covered by the RH2001-002 rows above, which fail today on exactly the reported difference.

## Not covered, and why

- **A1 (`[Obsolete]` on the property)**: pinned by `AttributedPrivateAutoPropertyIsNotReported` and `VerifyOtherPropertiesAreNotReported`; no new test. The excluded no-target attribute list in front of the property is pinned by `TriviaTests.VerifyNoCodeFixIsOfferedForAConditionalAttributeListInFrontOfTheFirstModifier`; I added the `field:` and accessor variants because their included side was not pinned.
- **L1, L2, L3, L4, L5, L7**: covered by the spec-example tests and the retagged/flipped existing tests above.
- **Line endings (CRLF)**: no layout is involved — the change is an analyzer decision on syntax kinds and no fix or phase changes, so no CRLF variant was added.
- **Formatter parity, idempotency, combined pipeline (FC-010 to FC-014)**: RH2001 is a design rule that no formatter phase judges; no formatter change.
- **Code-fix convergence and Fix All on new shapes (FC-007, FC-008, FC-009, FC-030)**: the fix does not change; every RH2001-013 property is asserted with `VerifyNoCodeFixIsOffered`, and Fix All across exempt, withheld, and fixed properties is covered by `VerifyFixAllSkipsThePropertiesWithAnAccessorBody` and both scenarios.
- **Matrices *Both sides of a removed token*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element***: no token is removed, no declaration rewritten, no node built, no element picked by position. The "every accessor" condition is covered by FC-001 position cells instead.
- **`#region` inside an accessor body**: not added; SHARED-DIAG-008 treats it as `#pragma`, which is covered, and the decision reads the same directive trivia. Cheap to add if the auditor wants it.
- **FC-018, FC-036 (rename)**, **FC-022 (literals)**, **FC-038 to FC-043 (unsupported shapes)**: no rename, literal handling, or declared shape in this change.
- **FC-004, FC-005, FC-019, FC-021 for fixes**: no fix edit; comments and directives are covered only as non-logic inside the judged accessor bodies (rows above).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH2001"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH2001PrivateAutoPropertiesShouldNotBeUsedFieldKeywordTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH2001PrivateAutoPropertiesShouldNotBeUsedAttributeListTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
