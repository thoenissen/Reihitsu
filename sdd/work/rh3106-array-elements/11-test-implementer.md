Role: test implementer
Commit: 8c8d51e
Verdict: tests written

This is repair round 2. My prompt carried no intended fix, suspected cause, or hoped-for verdict. The prompt asked for the missing tests of finding #1 in `10-auditor.md`. The auditor's suggested production change is not mine to act on, and I did not use it. Expected values come from RH3106-003 as it stands, which this repair does not change:

- "a conditional expression with another branch and a switch expression with another arm … whose type is a delegate type take that delegate type … MUST then be reported";
- the lambda "whose return type the lambda declares … is reported".

They also match the base's output, which the auditor observed with `apply-fix`. None comes from a patched copy of the code.

## Where the tests are

All 20 new tests are in `tests/Reihitsu.Analyzer.Test/Design/RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests.cs`, in front of `#endregion // Tests`. The file now has 2555 lines, under the RH2111 limit. No existing test was changed. The repair restores the base's output, so no existing test asserts a changed value: `rg "new\[\] \{ b \?|new\[\] \{ \(b|new\[\] \{ i switch|Action \(\) =>"` over the RH3106 test classes found no array-element test of these shapes.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayWithADelegateElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayWithAnInterfaceElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodInAParenthesizedConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayWhoseElementInitializesAnObjectLocalIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodInAConditionalWithADelegateTypedOtherBranchInAnImplicitlyTypedArrayOfOneElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes (neighbour that holds) |
| `AnonymousMethodInASwitchArmWithADelegateTypedOtherArmInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodInASwitchArmWithADelegateTypedOtherArmInAnImplicitlyTypedArrayWithADelegateElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodInASwitchArmWithADelegateTypedOtherArmInAnImplicitlyTypedArrayOfOneElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | passes (neighbour that holds) |
| `AnonymousMethodReturnedByALambdaWithADeclaredReturnTypeInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodReturnedByALambdaWithADeclaredReturnTypeInAnImplicitlyTypedArrayWithADelegateElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodReturnedByABlockBodiedLambdaWithADeclaredReturnTypeInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodReturnedByALambdaWithADelegateTypedOtherReturnInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodReturnedByALambdaWithADelegateTypedOtherReturnInAnImplicitlyTypedArrayWithADelegateElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodInAConditionalReturnedByALambdaInAnImplicitlyTypedArrayWithAnObjectElementIsReportedAndFixed` | RH3106-001, RH3106-003 | Verify(source, fixedSource) | fails (expected 1, actual 0) |
| `AnonymousMethodInAConditionalWithANullOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported` | RH3106-003 | Verify(source) | passes (boundary, FC-003) |
| `AnonymousMethodInTheOnlySwitchArmInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported` | RH3106-003 | Verify(source) | passes (boundary, FC-003) |
| `AnonymousMethodReturnedByALambdaWithoutADeclaredReturnTypeInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported` | RH3106-003 | Verify(source) | passes (boundary, FC-003) |
| `AnonymousMethodReturnedByALambdaWithANullOtherReturnInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported` | RH3106-003 | Verify(source) | passes (boundary, FC-003) |
| `AnonymousMethodReturnedByALambdaInAConditionalWithAFuncTypedOtherBranchInAnImplicitlyTypedArrayWithAnObjectElementIsNotReported` | RH3106-003 | Verify(source) | passes (boundary, FC-003) |

The failure classes behind the rows:

- FC-001, FC-016, FC-044: these are the 13 failing members, one test per member of the auditor's enumerated class. The families are conditional (`object`, `Delegate`, `ICloneable` sibling; parenthesized; element taken into an `object` local), switch (`object` and `Delegate` sibling), declared return (expression body with `object` or `Delegate`; block body with `object`), other `return` (`object` and `Delegate`), and conditional in a lambda's expression body.
- FC-003, both sides of "something around the anonymous method gives it a delegate type". Each family has its non-delegate counterpart, and each passes now:
  - a `null` other branch;
  - a single-arm switch;
  - a lambda without a declared return type;
  - a `null` other `return`;
  - a `Func<Action>` branch that holds the lambda rather than the anonymous method.
- The one-element conditional and switch arrays, whose element type is `Action`, are the neighbouring shapes that hold. The existing probe decides them, and they are reported and fixed now.

On this head, before the repair, the 13 failures are all `Context: Diagnostics of test state … Mismatch between number of diagnostics returned, expected "1" actual "0"`. That is the right reason. No compiler diagnostic occurs in any fixture: `grep -oE "CS[0-9]{4}"` on the run output found none. Each `Verify(source, fixedSource)` also checks the fixed source with no diagnostic left (one-pass convergence) and Fix All on the document.

Run: 84 tests in the class, 71 passed and 13 failed. The 13 are exactly the rows marked `fails`.

## Scenarios (bug fix)

_Not applicable_ (behavior-change lane, repair round).

## Not covered, and why

- **Interface sibling for the switch and lambda families:** the interface is one more non-delegate element type. The `object` and `Delegate` cells of those families already reach the same condition, the array's element type not being a delegate type. The conditional family carries the interface cell (`ICloneable`).
- **CRLF and the trivia matrices** (FC-004, FC-005, FC-019 to FC-021, FC-033): no layout is involved. The fix's rewrite is unchanged, and the auditor found LF and CRLF agreeing in every probe.
- **Several diagnostics in one document:** Fix All is pinned by `GetFixAllScenario`. Every `Verify(source, fixedSource)` row also runs Fix All on its own document.
- **Formatter, unsupported shapes, naming** (FC-010 to FC-014, FC-018, FC-028, FC-029, FC-038 to FC-043): not reached.
- **The base's output:** I did not re-run these fixtures on `2857c20`. The auditor's `apply-fix` runs on the base cover the same members (`10-auditor.md`, *Finding 1*).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Design.RH3106UnnecessaryDelegateParenthesesShouldBeRemovedArrayElementTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3106UnnecessaryDelegateParenthesesShouldBeRemoved"
scripts/test.sh --project architecture
```

The architecture run passed (281 of 281). `scripts/format.sh` changed nothing in the test file.

## Follow-up candidates

_None._

Verdict: tests written
