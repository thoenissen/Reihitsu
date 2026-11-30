Role: test implementer
Commit: 8c2b0ce
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from RH3106-003 as amended at db5b277, from the change doc `sdd/changes/2026-11/rh3106-array-elements.md`, and from the maintainer answers 1A, 2A, and 3A in `00-lead.md`. None comes from a patched copy of the code.

## Where the tests are

- New class `tests/Reihitsu.Analyzer.Test/Design/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests.cs`. It derives from `BatchCodeFixTestsBase` because the provider has Fix All. Its `GetFixAllScenario` is the spec's reported-pair example: 4 diagnostics, all fixed in one document.
- Why a new class: with the tests added to the existing class, `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzerTests` reached 3268 lines and the Release build failed on RH2111 (limit 3000). So every array-element test of that class from the old deliberate-gap block (old lines 2526–2957) moved into the new class.
- `tests/Reihitsu.Analyzer.Test/Design/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzerTests.cs`: that block is deleted, and the file has no other change.

### Existing tests that asserted a changed output

I searched the test projects (`rg "RH3106"`, `rg "new\[\] \{ delegate"`). The only tests that assert a changed output are in the old RH3106 class:

- **Rewritten from `VerifyNoCodeFixIsOffered` with `{|RH3106:()|}` to `Verify` without markup, and renamed from `…IsReportedWithoutACodeFix` to `…IsNotReported`:**
  - `…WhoseElementIsInvokedInTheSameExpression…`
  - `…WhoseElementResultIsAssigned…`
  - `…InvokedAsAStatement…`
  - `…ThroughInvoke…`
  - `…ThroughBeginInvoke…`
  - `…InitializesADelegateTypedLocal…`
  - `…InitializesAFuncTypedLocal…`
  - `…AssignedToADelegateTypedLocal…`
  - `…PassedAsADelegateArgument…`
  - `…InitializesADelegateArrayLocal…`
  - `…InitializesADelegateCollectionLocal…`
- **Replaced:** `AnonymousMethodsInImplicitlyTypedArraysOfTheDeliberateGapAreReportedWithoutACodeFix` became `AnonymousMethodsInImplicitlyTypedArraysOfTheSpecificationExampleOfUsesAreNotReported`, the spec's full uses block.
- **Removed:** `AnonymousMethodsInImplicitlyTypedArraysOfTheNotReportedShapesAreNotReported`. Every line of it is in the new uses-block test.
- **Moved verbatim** into the new class, because they already pass and still hold:
  - `AnonymousMethodsInImplicitlyTypedArraysUsedWithoutInvokingAnElementAreNotReported`
  - `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsInvokedThroughDynamicInvokeIsNotReported`
  - `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementInitializesAnObjectLocalIsNotReported`
  - `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementInitializesADelegateLocalIsNotReported`
- **Left alone, because they still hold:**
  - `AnonymousMethodInAnImplicitlyTypedArrayCreationIsNotReported`
  - `AnonymousMethodsThatTakeTheirNaturalTypeAreNotReported`
  - `AnonymousMethodsWithADelegateTypedOtherBranchArmOrElementUnderVarAreReported`
  - `AnonymousMethodInAnImplicitlyTypedArrayWithADelegateTypedOtherElementUnderVarIsReportedAndFixed`
  - `AnonymousMethodWhoseOtherBranchArmOrElementIsNotOfADelegateTypeIsNotReported`
  - `AnonymousMethodWithADelegateTargetThroughParenthesesAnArrayOrALambdaIsReported` (`new Action[] { … }` reported)
  - the `for` and `foreach` array tests
  - `AnonymousMethodPassedToAConstructorInitializerOrAnInferredGenericMethodIsReportedWithoutACodeFix`: the direct `Run<T>(delegate () { })` boundary of answer 3 stays reported, with no fix
- `tests/Reihitsu.Core.Test/RewriteBindingUtilitiesTests.cs` asserts no RH3106 report outcome for arrays (`rg "new\[\]"` there: none), so it is unaffected.

## Tests

All tests are in `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests`. The failure classes behind them are listed after the table.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AnonymousMethodsInImplicitlyTypedArraysWhoseElementIsInvokedInTheSameExpressionAreNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementResultIsAssignedIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsInvokedAsAStatementIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsInvokedThroughInvokeIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsInvokedThroughBeginInvokeIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementInitializesADelegateTypedLocalIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementInitializesAFuncTypedLocalIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsAssignedToADelegateTypedLocalIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsPassedAsADelegateArgumentIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayThatInitializesADelegateArrayLocalIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayThatInitializesADelegateCollectionLocalIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodsInImplicitlyTypedArraysUsedWithoutInvokingAnElementAreNotReported` (moved) | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsInvokedThroughDynamicInvokeIsNotReported` (moved) | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementInitializesAnObjectLocalIsNotReported` (moved) | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementInitializesADelegateLocalIsNotReported` (moved) | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayPassedToAListConstructorIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayWhoseElementIsTakenThroughFirstIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodsInImplicitlyTypedArraysOfTheSpecificationExampleOfUsesAreNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInAFieldInitializerIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInAPropertyArrowBodyIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInAReturnStatementIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAMultiLineImplicitlyTypedArrayInAReturnStatementIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInAYieldReturnStatementIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInTheBodyOfALambdaWithADelegateTargetIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInACastIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInABranchOfAConditionalIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInATupleElementIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInACollectionInitializerElementIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInASpreadOfACollectionExpressionIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInAnArmOfASwitchExpressionIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInAnOperandOfACoalesceIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayPassedAsAParamsArgumentIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayPassedToAGenericMethodIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayPassedToOverloadedMethodsIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayIteratedByAForeachWithATypedVariableIsNotReported` | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayIteratedByAForeachWithAnImplicitlyTypedVariableIsNotReported` | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayInAnInterpolationIsNotReported` | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodsInImplicitlyTypedArraysOfTheSpecificationExampleOfFurtherPositionsAreNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayWithANullOtherElementIsNotReported` | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWithADefaultOtherElementIsNotReported` | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWithAnOtherElementOfTypeDelegateIsNotReported` | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWithAnOverloadedMethodGroupAsOtherElementIsNotReported` | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayBetweenANullAndADefaultElementIsNotReported` | RH3106-003 | Verify(source) | passes |
| `ParenthesizedAnonymousMethodInAnImplicitlyTypedArrayIsNotReported` | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayInsideAnotherImplicitlyTypedArrayIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayInsideAnArrayCreationThatNamesItsElementTypeIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodReturnedByALambdaThatIsAnElementOfAnImplicitlyTypedArrayIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodReturnedByAnAnonymousMethodThatIsAnElementOfAnImplicitlyTypedArrayIsNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodInAnImplicitlyTypedArrayOfAHigherRankIsNotReported` | RH3106-003 | Verify(source) | passes |
| `AnonymousMethodsInImplicitlyTypedArraysWhoseOtherElementsGiveNoDelegateTypeAreNotReported` | RH3106-003 | Verify(source) | fails (RH3106 reported) |
| `AnonymousMethodsInImplicitlyTypedArraysWhoseOtherElementGivesADelegateTypeAreReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWithALambdaAsOtherElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWithAMethodGroupAsOtherElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWithACustomDelegateTypedOtherElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWithADelegateTypedOtherElementUnderADelegateTypedLocalIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWithALambdaAsOtherElementUnderADelegateArrayLocalIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayWithADelegateTypedOtherElementPassedToAGenericMethodIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes |
| `AnonymousMethodReturnedByALambdaElementWithALambdaSiblingIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes |
| `AnonymousMethodInAnImplicitlyTypedArrayBetweenANullAndADelegateTypedElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes |
| `TwoAnonymousMethodsInAnImplicitlyTypedArrayUnderVarAreReportedAndTheFirstIsFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes |
| `TwoAnonymousMethodsInAnImplicitlyTypedArrayUnderADelegateArrayLocalAreReportedAndTheFirstIsFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (RH3106 reported) |
| `TwoAnonymousMethodsInImplicitlyTypedArraysOfTheSpecificationExampleAreReportedAndTheFirstIsFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (RH3106 reported) |

Failure classes behind the rows:

- FC-003 (both sides of "another element gives the array a delegate type"):
  - the `null`, `default`, `Delegate`, and overloaded-method-group rows, next to the lambda, method-group, custom-delegate, and `Action` rows;
  - the three-element pair: `null, delegate () { }, default` is not reported, and `null, delegate () { }, someAction` is reported and fixed. The anonymous method is the middle element in both.
- FC-016 and FC-027 (the parent, nesting, and form axes of the skeptic's matrix):
  - p01–p16, p22–p24, and p27, each as its own test;
  - the inner `new[]` and `new Action[][]` rows, p10, and p28;
  - the multi-line form (`AnonymousMethodInAMultiLineImplicitlyTypedArrayInAReturnStatementIsNotReported`);
  - higher rank.
- FC-034: the issue's four examples are tested literally:
  - `var u` (`TwoAnonymousMethodsInAnImplicitlyTypedArrayUnderVarAreReportedAndTheFirstIsFixed`);
  - `new[] { delegate () { } }[0]();` (`…InvokedAsAStatementIsNotReported`);
  - `Action[] arr = …` (`…DelegateArrayLocalIsNotReported`);
  - `IEnumerable<Action> e = …` (`…DelegateCollectionLocalIsNotReported`).
- FC-007 and FC-008: the two-anonymous-method rows (`var u`, q04, and the spec pair) go through `Verify(source, fixedSource)`. It runs the single fix iteratively, re-analyzes, and runs Fix All on both diagnostics of the original document; the fixed state must have no diagnostic left. The four-diagnostic spec pair and `GetFixAllScenario` cover Fix All across several arrays in one document.

Run at 8c2b0ce (production code unchanged): 140 tests in the two RH3106 classes, 102 passed and 38 failed. These are the tests marked `fails` above. Every failure is the right one, a diagnostic-count mismatch on RH3106 alone. No compiler diagnostic occurs in any fixture: `grep -oE "CS[0-9]{4}"` on the run output found none.

- Not-reported tests: `expected "0" actual "1"`. The uses block gives `actual "13"` and the issue's three-line invoke test `actual "3"`. The p28 and either-block counts include the double report of p28.
- q04 and the spec two-anonymous-methods pair: `Context: Diagnostics of fixed state … expected "0" actual "1"`, on the second list (for example `(7,53)`).

The 24 tests of the new class that pass now are the cells the change leaves unchanged. They pass as the skeptic's table states.

## Scenarios (bug fix)

_Not applicable_ (behavior-change lane).

## Not covered, and why

- **Trivia matrices** ("Both sides of a removed token", "Trivia in a gap") and FC-004, FC-005, FC-019, FC-020, FC-021: not reached. The fix's rewrite is unchanged, and its trivia handling is pinned in the main class (`CommentInsideTheParameterList…`, `DirectiveInsideTheParameterList…`, `CommentInFrontOfTheParameterList…`, `FixLeavesOneSpace…`).
- **CRLF:** no layout is involved. The removal's CRLF behavior is pinned by `FixLeavesOneSpaceBetweenDelegateAndTheBodyWithCarriageReturnLineFeed` and `FixLeavesOneSpaceBetweenTheKeywordAndTheBlock` in the main class. The skeptic found LF and CRLF agreeing in every arm.
- **FC-010 to FC-014, the formatter, and FC-038 to FC-043:** the formatter is not involved, and no shape is declared unsupported.
- **FC-018, FC-036:** not a naming fix. **FC-022 to FC-026:** RH3106 does not touch literals, identifiers, partial members, or expression-bodied member kinds. **FC-028, FC-029:** formatter only. **FC-030:** the fix's formatting is unchanged. **FC-009:** no new action. **FC-037:** not a text-only change.
- **FC-031** (the stale summary of `TakesNaturalType`) and **FC-044** (modeling the binder): these are properties of the implementation, not testable values. The auditor and spec checker check them. The `default`, `Delegate`, and overloaded-method-group rows are the inputs a syntax-kind model would miss.
- **The "Picking the last element" matrix:** RH3106 does not pick an element by its position. The three-element pair is included anyway, as FC-003 cells.
- **Attribute argument parent:** an anonymous method cannot be an attribute argument (not a constant), so the cell does not exist.
- **Direct generic or overloaded argument without an array** (the boundary of answer 3): pinned by `AnonymousMethodPassedToAConstructorInitializerOrAnInferredGenericMethodIsReportedWithoutACodeFix` and `AnonymousMethodPassedToOverloadsIsReportedWithoutACodeFix`.
- **Delegate-typed sibling under `var`:** `var z = new[] { delegate () { }, someAction }` is pinned by `AnonymousMethodInAnImplicitlyTypedArrayWithADelegateTypedOtherElementUnderVarIsReportedAndFixed`. **`new object()` sibling:** pinned by `AnonymousMethodWhoseOtherBranchArmOrElementIsNotOfADelegateTypeIsNotReported`. **`new Action[] { delegate () { } }` reported:** pinned by `AnonymousMethodWithADelegateTargetThroughParenthesesAnArrayOrALambdaIsReported`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3106UnnecessaryDelegateParenthesesShouldBeRemoved"
scripts/test.sh --project architecture
```

The architecture run passed (281 of 281) with the new files.

## Follow-up candidates

_None._

Verdict: tests written
