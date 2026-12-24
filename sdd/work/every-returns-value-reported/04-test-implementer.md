Role: test implementer
Commit: cf7214f
Verdict: tests written

## Tests

`8107` is `RH8107VoidReturnValueMustNotBeDocumentedAnalyzerTests`, `8202` is `RH8202ValueTagMustNotBeUsedAnalyzerTests`, `Cost` is `DocumentationElementRemovalRulesAnalysisCostTests` (new). "One iteration" is `VerifyFixAllInOneIterationWithEndOfLine`: one Fix All application, the exact number of single fixes, and the raw text after these single fixes.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| 8107 `VerifyEveryOneOfSeveralReturnsElementsIsReported` (rewritten from `VerifyOnlyTheFirstOfSeveral...`) | RH8107-001, RH8107-005, RH8107-006 | one iteration, LF and CRLF | fails |
| 8202 `VerifySpecificationExampleFixAllRemovesSeveralValueElementsInOneApplication` (rewritten) | RH8202-001, RH8202-003 | one iteration, LF | fails |
| 8202 `...FixAllRemovesSeveralValueElementsInCarriageReturnLineFeedDocument` (rewritten) | RH8202-003 | one iteration, CRLF | fails |
| 8202 `VerifyFixAllRemovesTwoTopLevelValueElementsInOneApplication` (rewritten) | RH8202-003 | one iteration, LF | fails |
| 8202 `VerifyFixAllRemovesValueElementsNestedInDifferentElementsInOneApplication` (rewritten) | RH8202-001, RH8202-003 | one iteration, LF | fails |
| 8202 `VerifyFixAllRemovesNestedAndTopLevelValueElementsInOneApplication` (rewritten) | RH8202-001, RH8202-003 | one iteration, LF | fails |
| 8202 `VerifyEachValueElementOnMethodIsReportedOutsideSamples` (rewritten from `VerifyValueElementOnMethodIsJudgedByItsPlace`) | RH8202-001 | `Verify` | fails |
| 8202 `VerifySpecificationExampleSingleFixRemovesOnlyItsOwnElement` | RH8202-003, SHARED-DOC-018 | `TryApplyCodeFixAtAsync`, LF and CRLF | fails |
| 8107 `VerifySpecificationExampleReportsNestedElementsNextToTopLevelOnes` | RH8107-001, RH8107-003 | one iteration, LF and CRLF | fails |
| 8202, same name | RH8202-001, RH8202-002 | one iteration, LF and CRLF | fails |
| 8107 `VerifyCodeFixRemovesOnlyItsOwnOfSeveralElements` (first, middle, last of three) | RH8107-006, SHARED-DOC-018 | `TryApplyCodeFixAtAsync`, LF and CRLF | passes (the single fix stays) |
| 8202, same name | RH8202-003, SHARED-DOC-018 | same | fails |
| 8107 `VerifySpecificationExampleFixAllRemovesElementsSharingALineOrNested` | RH8107-006, SHARED-DOC-018, SHARED-FIX-002 | one iteration, LF and CRLF | fails |
| 8202, same name | RH8202-003, SHARED-DOC-018, SHARED-FIX-002 | same | fails |
| 8107 `VerifySpecificationExampleSingleFixKeepsOtherElements` | RH8107-006, SHARED-DOC-018 | `TryApplyCodeFixAtAsync`, LF and CRLF | passes (the single fix stays) |
| 8202, same name | RH8202-003, SHARED-DOC-018 | same | fails |
| 8107 (12 rows) and 8202 (13 rows) `VerifyFixAllRemovesSeveralElementsOfOneComment` | SHARED-DOC-018, SHARED-FIX-002 | one iteration, LF and CRLF in each row | fails |
| 8107 `VerifySpecificationExampleFixesOnlyTheClosedElementInsideAnUnclosedOne` | RH8107-001, RH8107-007, SHARED-DOC-017, SHARED-DOC-018 | `Verify`, `GetCodeFixActionsAsync`, LF and CRLF | fails |
| 8202, same name | RH8202-001, RH8202-004, SHARED-DOC-017, SHARED-DOC-018 | same | fails |
| 8107 `VerifyCodeFixForClosedElementInsideTwoUnclosedOnes` | RH8107-001, RH8107-007 | same | fails |
| 8202, same name | RH8202-001, RH8202-004 | same | fails |
| 8107 `VerifyCodeFixForEmptyElementBehindElementsWithoutEndTagsOfTheirOwn` | RH8107-003, RH8107-007 | same | fails |
| 8107 `VerifyCodeFixOfOuterElementRemovesInnerOneWithoutFix` | RH8107-003, RH8107-007 | one iteration, `GetCodeFixActionsAsync`, LF and CRLF | fails |
| 8107 `VerifySampleTagInUpperCaseIsKeptNextToReportedElements` | RH8107-003 | one iteration, LF | fails |
| Cost: 4 tests, elements in a row (1000 and 8000) and nested (1000 and 8000 deep), for each rule | no requirement; FC-046 | `AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync` | fails, on the count |

Changed next to them: an overload of `VerifyFixAllInOneIterationWithEndOfLine` in `AnalyzerTestsBase<TAnalyzer, TCodeFix>` with the number of single fixes, because the fix of an outer element also corrects the inner one; and the new cost class in the expected list of `CostTestCategoryTests`.

On cf7214f with these tests: 60 of 131 cases of the two rule classes fail and 71 pass; 4 of 4 cost tests fail. All of the 60 fail on the number of diagnostics, except the six single-fix cases of 8202, which fail on the removed text. Architecture tests: 368 passed.

That the tests can all pass was checked in a throwaway worktree, now deleted, on a probe that reported every element, removed only the marked one, and used `DocumentOrderFixAllProvider`: 131 of 131 passed, the RH8202 Fix All inputs included. No expected value was taken from it. On the same probe, the two nested cost tests failed with the ancestor walk per element that `02-skeptic.md` describes (ratio 41 for RH8202 and 87 for RH8107, bound 20) and passed without such a walk (ratio 4.5 to 9).

## Not covered, and why

- RH8107-001 example with several elements, RH8107-005: `VerifyEveryOneOfSeveralReturnsElementsIsReported` holds the same shape.
- Change 5 of the change doc: `Stop` is the first and `Run` the second row of the 8202 `VerifyFixAllRemovesSeveralElementsOfOneComment`.
- An element closed by an end tag of another name next to other ones, and upper-case tag names, for RH8202: outside the inputs RH8202-001 covers. The single element is pinned by `VerifyNoCodeFixForValueElementClosedByEndTagOfTheEnclosingElement` and `...DifferingOnlyInCase`.
- Several elements on every kind of declaration: each analyzer has one registration and one `OnDeclaration`, so the kind does not reach the count. The kinds are pinned with one element each.
- Documentation mode `None`: pinned by `VerifyNoDiagnosticsWhenDocumentationModeIsNone` of both classes.
- Cost of Fix All on many elements: not measured. The single fix of either rule gets no new walk.
- *Both sides of a removed token*, *Trivia in a gap*, *Documentation-comment ownership*: do not apply, as `02-skeptic.md` states. No formatter phase is involved, so no idempotency test.
- A second documentation comment of one declaration: a register candidate in `00-lead.md`, not specified for a change here.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8107Void|FullyQualifiedName~RH8202Value"`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~DocumentationElementRemovalRules"`
- `scripts/test.sh --project architecture`

## Follow-up candidates

_None._
