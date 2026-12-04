Role: test implementer
Commit: 970ed659e044091be01eaec3908cf3d3c9918e05
Verdict: reproduced

All tests are in the new class `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedLambdaReturnTests` in `tests/Reihitsu.Analyzer.Test/Design/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedLambdaReturnTests.cs` (derives from `BatchCodeFixTestsBase`; its `GetFixAllScenario` is the run's one Fix All test, per lead decision 2). Every test is tagged `[Requirement("RH3106-003")]`, except the inherited Fix All test, which is untagged. Expected values come from RH3106-003 (the report) and RH3106-002 together with SHARED-PARENS-002 (the fix removes the list when the binding stays the same; the skeptic established that it does in every row). Each row's name gives the skeptic's row ID.

The issue text suggests a fix (reuse the code fix's outcome-based check in the analyzer). This handover does not take it up, as the role requires.

## Tests

Helper is `Verify(source, fixedSource)` unless noted. "Fails" means it fails today with `Mismatch between number of diagnostics returned, expected "1" actual "0"`: no compile error, the expected diagnostic is simply missing.

### Failing members — must be reported and fixed (fail today)

| Test | Skeptic row | Requirement / failure class | Helper | Expected now |
|---|---|---|---|---|
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed | c01 (reproduction) | RH3106-003 / FC-034 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixedUnderEachLineEnding | c01, LF and CRLF | RH3106-003 / FC-033 | VerifyCodeFixWithEndOfLine ×2 | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderDelegateIsReportedAndFixed | c03 | RH3106-003 / FC-016 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderMulticastDelegateIsReportedAndFixed | f05 | RH3106-003 / FC-016 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderAnInterfaceIsReportedAndFixed | c21 | RH3106-003 / FC-016 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInACastToObjectIsReportedAndFixed | c04 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchAsAnObjectArgumentIsReportedAndFixed | c05 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnObjectArrayIsReportedAndFixed | c06 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed | c07 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnImplicitlyTypedArrayWithAnInterfaceElementIsReportedAndFixed | c15 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnObjectCollectionExpressionIsReportedAndFixed | f01 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInATupleElementIsReportedAndFixed | f02 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchAsAnArgumentWithAnExplicitTypeArgumentIsReportedAndFixed | f10 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedFirstBranchUnderObjectIsReportedAndFixed | c08 | RH3106-003 / FC-016 | Verify | fails |
| LambdaReturnInASwitchArmWithAFuncTypedOtherArmUnderObjectIsReportedAndFixed | c09 | RH3106-003 / FC-016 | Verify | fails |
| LambdaReturnInTheLastSwitchArmWithAFuncTypedFirstArmUnderObjectIsReportedAndFixed | f11 | RH3106-003 / FC-016 | Verify | fails |
| ReturnStatementOfABlockBodiedLambdaInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed | c10 | RH3106-003 / FC-016 | Verify | fails |
| ReturnStatementOfABlockBodiedLambdaInASwitchArmWithAFuncTypedOtherArmUnderObjectIsReportedAndFixed | f07 | RH3106-003 / FC-016 | Verify | fails |
| LambdaReturnOfANestedLambdaInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed | c11 | RH3106-003 / FC-027 | Verify | fails |
| ReturnOfAnAnonymousMethodWithAParameterInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed | c12 | RH3106-003 / FC-016 | Verify | fails |
| ParenthesizedLambdaInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed | c23 | RH3106-003 / FC-016 | Verify | fails |
| ParenthesizedLambdaBodyInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed | c24 | RH3106-003 / FC-016 | Verify | fails |
| StaticLambdaReturnInAConditionalWithACastOtherBranchUnderObjectIsReportedAndFixed | f13 | RH3106-003 / FC-016 | Verify | fails |
| LambdaReturnInAConditionalWithACastLambdaOtherBranchUnderObjectIsReportedAndFixed | g05 | RH3106-003 / FC-016 | Verify | fails |
| LambdaReturnInAConditionalNestedInAConditionalUnderObjectIsReportedAndFixed | f06 | RH3106-003 / FC-027 | Verify | fails |
| AsyncAnonymousMethodReturnedByALambdaInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed | f14 | RH3106-003 / FC-016 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInALocalFunctionArrowBodyIsReportedAndFixed | c22 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchAssignedToAnObjectLocalIsReportedAndFixed | h04 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAReturnStatementIsReportedAndFixed | h05 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAYieldReturnStatementIsReportedAndFixed | h02 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnExpressionBodiedMethodIsReportedAndFixed | h08 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInTheBodyOfAnObjectReturningLambdaIsReportedAndFixed | h03 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAnInterpolationHoleIsReportedAndFixed | h01 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithACastOtherBranchInAFieldInitializerIsReportedAndFixed | f09 | RH3106-003 / FC-027 | Verify | fails |
| LambdaReturnInAConditionalWithACastOtherBranchInAPropertyInitializerIsReportedAndFixed | h07 | RH3106-003 / FC-027 | Verify | fails |
| MultiLineLambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixed | h06 | RH3106-003 / FC-027 | Verify | fails |
| MultiLineLambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderObjectIsReportedAndFixedUnderEachLineEnding | h06, LF and CRLF | RH3106-003 / FC-033 | VerifyCodeFixWithEndOfLine ×2 | fails |
| FixAllCorrectsEveryDiagnostic (inherited; `GetFixAllScenario`: the skeptic's Fix All cell, a conditional nested in the other branch, plus a switch arm; 3 diagnostics) | Fix All cell | — / FC-008, SHARED-FIX-002 | BatchCodeFixTestsBase | fails (`expected "3" actual "0"`) |

### Holding boundary cells — reported and fixed (pass today)

| Test | Skeptic row | Requirement / failure class | Helper | Expected now |
|---|---|---|---|---|
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderVarIsReportedAndFixed | c02 | RH3106-003 / FC-003 | Verify | passes |
| LambdaReturnInAConditionalWithAFuncTypedFirstBranchUnderVarIsReportedAndFixed | c16 | RH3106-003 / FC-003 | Verify | passes |
| LambdaReturnInASwitchArmWithAFuncTypedOtherArmUnderVarIsReportedAndFixed | c17 | RH3106-003 / FC-003 | Verify | passes |
| LambdaReturnOfANestedLambdaInAConditionalWithAFuncTypedOtherBranchUnderVarIsReportedAndFixed | c18 | RH3106-003 / FC-003 | Verify | passes |
| ReturnOfAnAnonymousMethodWithAParameterInAConditionalWithAFuncTypedOtherBranchUnderVarIsReportedAndFixed | c19 | RH3106-003 / FC-003 | Verify | passes |
| ReturnStatementOfABlockBodiedLambdaInAConditionalWithAFuncTypedOtherBranchUnderVarIsReportedAndFixed | c20 | RH3106-003 / FC-003 | Verify | passes |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInAOneElementImplicitlyTypedArrayIsReportedAndFixed | c13 | RH3106-003 / FC-003 | Verify | passes |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchUnderTheFuncTypeIsReportedAndFixed | c14 | RH3106-003 / FC-003 | Verify | passes |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchAsAnInferredGenericArgumentIsReportedAndFixed | f03 | RH3106-003 / FC-003 | Verify | passes |
| LambdaReturnInAConditionalWithAFuncTypedOtherBranchInATypeTestIsReportedAndFixed | f04 | RH3106-003 / FC-003 | Verify | passes |
| LambdaReturnInACoalesceWithAFuncTypedLeftOperandUnderObjectIsReportedAndFixed | f12 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodReturnedNextToADelegateTypedReturnUnderObjectIsReportedAndFixed | e01 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodReturnedNextToADelegateTypedReturnUnderVarIsReportedAndFixed | e02 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodReturnedNextToADelegateTypedReturnUnderDelegateIsReportedAndFixed | e03 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodReturnedNextToADelegateTypedReturnAsAnObjectArgumentIsReportedAndFixed | e04 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInAConditionalReturnedByALambdaUnderObjectIsReportedAndFixed | e05 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInAConditionalReturnedByALambdaUnderVarIsReportedAndFixed | e06 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInAConditionalReturnedByALambdaInAConditionalUnderObjectIsReportedAndFixed | e07 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodReturnedNextToADelegateTypedReturnByAnAnonymousMethodUnderVarIsReportedAndFixed | e08 (outer list stays unreported) | RH3106-003 / FC-003 | Verify | passes |
| LambdaReturnNextToAFuncTypedReturnByALambdaUnderObjectIsReportedAndFixed | g01 | RH3106-003 / FC-003 | Verify | passes |
| LambdaReturnInAnImplicitlyTypedArrayWithAFuncTypedElementUnderObjectIsReportedAndFixed | g02 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInAConditionalWithADelegateTypedOtherBranchUnderDelegateIsReportedAndFixed | d02 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInAConditionalWithADelegateTypedOtherBranchUnderAnInterfaceIsReportedAndFixed | d03 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnObjectArrayIsReportedAndFixed | d04 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInAConditionalWithADelegateTypedOtherBranchAsAnObjectArgumentIsReportedAndFixed | d06 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInASwitchArmWithADelegateTypedOtherArmUnderObjectIsReportedAndFixed | d07 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnObjectCollectionExpressionIsReportedAndFixed | d08 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInATupleElementIsReportedAndFixed | d09 | RH3106-003 / FC-003 | Verify | passes |
| AnonymousMethodInACoalesceWithADelegateTypedLeftOperandUnderObjectIsReportedAndFixed | d10 | RH3106-003 / FC-003 | Verify | passes |

### Negatives — the removal gives CS8917, must stay unreported (pass today)

| Test | Skeptic row | Requirement / failure class | Helper | Expected now |
|---|---|---|---|---|
| LambdaReturnInAConditionalWithANullOtherBranchUnderObjectIsNotReported | g03 | RH3106-003 / FC-003 | Verify(source) | passes |
| LambdaReturnInASwitchArmWithAThrowOtherArmUnderObjectIsNotReported | g04 | RH3106-003 / FC-003 | Verify(source) | passes |
| LambdaReturnInAConditionalWithAMethodGroupOtherBranchUnderObjectIsNotReported | g06 | RH3106-003 / FC-003 | Verify(source) | passes |
| LambdaReturnInAConditionalWithALambdaOtherBranchUnderObjectIsNotReported | f08 | RH3106-003 / FC-003 | Verify(source) | passes |
| LambdaReturnsInBothBranchesOfAConditionalUnderObjectAreNotReported | both branches anonymous | RH3106-003 / FC-003 | Verify(source) | passes |

Run on this head: 73 total, 38 failed (the 37 failing-member tests plus Fix All, each with the missing-diagnostic mismatch and no compiler diagnostic), 35 passed (34 boundary and negative tests plus the inherited base-match test).

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| The issue's input `object x = b ? () => delegate () { } : fs;` | LF | analyzer + code fix | reproduced | no RH3106 diagnostic vs one on `()`, fixed to `delegate { }` |
| same | CRLF | analyzer + code fix | reproduced | same |
| Code-fix path / Fix All: nested conditional + switch arm | LF | Fix All | reproduced | 0 diagnostics vs 3, all removed |
| Nearest sibling shapes: switch arm, block-bodied return, nested lambda, conditional nested one level deeper, multi-line form | LF (and CRLF for the multi-line form) | analyzer + code fix | reproduced | no diagnostic vs one, fixed |
| Counterpart surface (formatter) | — | formatter | not applicable | no formatter phase owns RH3106: `rg "RH3106" src/Reihitsu.Formatter sdd/specs/formatter` finds nothing, and the formatter never removes an anonymous method's parameter list |

## Not covered, and why

- d01 is already pinned by `AnonymousMethodInAConditionalWithADelegateTypedOtherBranchUnderObjectIsReportedAndFixed`. d05 is pinned by the array-element tests at lines 1812 (conditional) and 2046 (switch) of `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests.cs`. No new tests for them.
- No existing test asserts an output that this change alters: `rg` over both existing RH3106 test files found no lambda or anonymous method returned inside a conditional or switch with a `Func<…>` sibling. No existing test needed a change.
- Trivia in a gap and both sides of a removed token (FC-004, FC-005, FC-019 to FC-021): the change is only the analyzer's reporting condition. The fix's rewrite is already pinned by `CommentInsideTheParameterListIsReportedWithoutACodeFix`, `DirectiveInsideTheParameterListIsReportedWithoutACodeFix`, `CommentInFrontOfTheParameterListDoesNotWithholdTheFix`, and `FixAllLeavesAParameterListWithACommentInsideReported` in `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzerTests.cs`.
- Formatter classes FC-010 to FC-014, FC-028, FC-029, and FC-038 to FC-043: no formatter surface is involved and no shape is declared unsupported.
- Naming, rename, and literal classes FC-018, FC-022 to FC-026, and FC-036: they do not reach an analyzer reporting condition on anonymous methods.
- Picking an element by position: does not apply, because the rule picks nothing by its position.
- Fix All is tested once for the whole class, not once per family (lead decision 2).
- One-pass convergence (FC-007) is covered by `Verify`. It runs the fix and then checks that the fixed code raises no diagnostic. Every fixed source is expected to carry no remaining RH3106 diagnostic.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH3106UnnecessaryDelegateParenthesesShouldBeRemovedLambdaReturnTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH3106"
```

## Follow-up candidates

_None._
