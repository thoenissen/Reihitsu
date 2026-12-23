Role: test implementer
Commit: d5949b45
Verdict: tests written

My prompt carried no intended fix, cause, or hoped-for verdict. 03-skeptic.md says how the analyzer decides today; no expected value is taken from it.

Classes, all under `tests/Reihitsu.Analyzer.Test/Formatting/RH5111AssignmentsMustHaveProperLineBreaks…`: **E** = `AssignmentExpressionTests` (new), **G** = `AssignmentExpressionFixGuardTests` (new), **C** = `ConditionalAccessTests` (two tests added); **F** = `Formatter/Formatting/…FormatterTests` (one test added). Every test runs under LF and CRLF, except `LineBreakBehindTheRefOfTheValueIsNotReported`, `WrappedEqualsSignOfAConstructThatIsNoAssignmentIsNotReported`, and the inherited Fix All test. No existing test was changed.

Counts for `RH5111` tests, data rows counted singly: 460 run, 136 fail, 324 pass; all 136 are in the new tests. Every failure is a missing diagnostic (RH5111 not reported for the nested simple or the compound assignment); none is a compile error of a fixture.

## thoenissen/Reihitsu#1155

### Tests

Tests that hold both groups in one document or one theory are listed here once and cover both issues.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| E `SpecExampleOperatorBelowItsTargetIsReported` | RH5111-001 | `Verify` | fail |
| E `SpecExampleAssignmentsOnOneLineAndAWrappedBinaryOperatorAreNotReported` | RH5111-001 | `Verify` | pass |
| E `SpecExampleValueBelowItsOperatorIsReported` | RH5111-002 | `Verify` | fail |
| E `SpecExampleDeclaratorAndTheAssignmentThatIsItsValueAreReportedAndFixedTogether` | RH5111-003 | own, one fix and one Fix All | fail |
| E `SpecExampleFixLeavesTheDeclarationAroundTheAssignmentAsWritten` | RH5111-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| E `EveryOperatorIsReportedAndJoined` (13 operators; break in front, behind, both; statement and declaration; one-line form) | RH5111-001, RH5111-002, RH5111-004; FC-003 | same | 13 fail |
| E `AssignmentInEveryPlaceOfAStatementIsReportedAndJoined` (51 places, `=` and a compound operator) | RH5111-001, RH5111-002, RH5111-004; FC-016, FC-027 | `VerifyCodeFixWithEndOfLine` | all fail |
| E `AssignmentInEveryPlaceOfAMemberIsReportedAndJoined` (12 places) | same | same | all fail |
| E `OuterFixCorrectsEveryNestedAssignment` (5 rows) | RH5111-003, SHARED-FIX-002; FC-008 | own | 4 fail; `Three simple assignments` passes |
| E `InnerFixLeavesTheWrappedConstructAroundItAsWritten` (2 rows) | RH5111-004, SHARED-FIX-006; FC-030 | `TryApplyCodeFixAtAsync`, which hands the location to the fix without running the analyzer | pass |
| E `FixLeavesTheCodeOnTheLineOfTheAssignmentAsWritten` | RH5111-004; FC-030 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| E `FixOfAMultiLineValueMatchesFormattingTheDocument` (10 values) | RH5111-004; FC-013, FC-022, FC-027 | `VerifyCodeFixMatchesFormatter` | 10 fail |
| E, G `FixAllCorrectsEveryDiagnostic` (inherited; also pins the message on compound assignments) | FC-008 | `GetFixAllScenario` | fail |
| G `SpecExampleCommentOrDirectiveInAGapKeepsTheReportAndWithholdsTheFix` | RH5111-005, SHARED-DIAG-010 | `VerifyNoCodeFixIsOffered` | fail |
| G `SpecExampleCommentInTheDeclarationAroundTheAssignmentDoesNotWithholdTheFix` | RH5111-005, SHARED-FIX-010; FC-043 | `VerifyCodeFixWithEndOfLine` | fail |
| G `TriviaInAWrappedGapKeepsTheReportAndWithholdsTheFix` (11 kinds of trivia, both gaps) | RH5111-005, SHARED-DIAG-010, SHARED-FIX-010; FC-004, FC-005, FC-019 to FC-021 | `VerifyNoCodeFixIsOffered` | 11 fail |
| G `CommentInAGapOfAnAssignmentOnOneLineIsNotReported` | RH5111-001, RH5111-002; FC-003 | `Verify` | pass |
| G `TriviaOutsideTheGapsAroundTheOperatorDoesNotWithholdTheFix` | RH5111-005 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| G `OuterFixIsOfferedWhileTheAssignmentWithACommentInFrontOfItsOperatorStaysReported` | RH5111-003, RH5111-005 | own | fail |
| G `InnerFixIsOfferedWhileTheDeclaratorWithACommentInFrontOfItsOperatorStaysReported`, `…WithACommentBehindItsOperatorStaysReported`, `InnerFixIsOfferedWhileThePropertyWithADirectiveInFrontOfItsOperatorStaysReported` | RH5111-003, RH5111-005, SHARED-FIX-010; FC-043 | own | fail |
| G `CommentBehindTheInnerOperatorWithholdsTheOuterFixAsWell` | RH5111-005, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | fail |
| C `SpecExampleFixLaysOutACompoundAssignmentAndAnAssignmentThatIsTheValueOfADeclaration` | RH5111-006 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| C `FixOfAnAssignmentThatStartsBehindAConditionalAccessKeepsItsFirstTokenInPlace` | RH5111-006 | same | fail |
| F `VerifyFormatterJoinsCompoundAssignmentsAndAssignmentsInDeclarations` | RH5111-001, RH5111-002, FMT-BREAK-016; FC-010, FC-013 | `VerifyFormatter` | fail |

### Not covered, and why

See `## Whole run`.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1649

### Tests

The shared tests above, and:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| E `SpecExampleFixLaysOutCompoundAssignments` | RH5111-004 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| E `AssignmentWithoutACompoundFormIsReportedAndJoined` (`with` member, `ref` assignment, deconstruction) | RH5111-001, RH5111-002, RH5111-004 | `VerifyCodeFixWithEndOfLine` | pass |
| E `LineBreakBehindTheRefOfTheValueIsNotReported` | RH5111-002; FC-003 | `Verify` | pass |
| E `WrappedEqualsSignOfAConstructThatIsNoAssignmentIsNotReported` (anonymous-object member, `let`, using alias, attribute argument) | non-goals, untagged | `Verify` | pass |

### Not covered, and why

See `## Whole run`.

### Follow-up candidates

_None._

## Whole run

### Not covered, and why

- **Exact message wording.** A test may not quote a resource text (`ResourceTextLiteralTests`); the inherited Fix All tests of E and G assert the resource's message on compound assignments. Nothing pins that the resource says "assignment operator".
- **Change doc examples.** Each value is held by the spec examples and the theories above.
- **Places below another parent.** Operands of `??`, a binary or unary operator, a cast, `is`, `!`, a range, `await`, and an array's `++` hold an assignment only in parentheses or in an element access, so its parent is one a listed row covers. A direct `ref` operand takes an assignment only as a `ref` assignment. The `fixed` declarator has the same parent node as the other declarators.
- **Places without a compiling form**: enum member, parameter default, attribute argument, collection-initializer element, compound member of an object initializer. Constructor arguments of a base type have an argument as parent, as the listed rows do.
- **Unchanged examples** of RH5111-001 to RH5111-006: pinned by the existing `RH5111` classes. A simple member of an object initializer: `VerifyMemberInitializerWithEqualsOnNewLineIsDetectedAndFixed`.
- **Existing tests that assert a changed output**: none found by `rg` for the old message; 03-skeptic.md reports a full analyzer run with the wider rule that broke none.
- **FC-046**: no new walk. **FC-006, FC-038 to FC-042**: no token changes and no newly declared shape.

### Fixture check

To see that no fixture has a second reason to fail, I ran the `RH5111` filter in a throwaway clone (`/tmp/wt`, not in this tree) whose analyzer reports every assignment expression: 461 passed, 0 failed, before I removed one test that quoted the message. Two of my own fixtures were wrong there on formatter layout unrelated to assignments (expression-bodied helper members, a blank line in front of a declaration) and were corrected from the formatter's existing rules, and two others had not compiled (a duplicate range variable, a `ref` with a narrower scope); no expected value of a reported assignment was changed after a run.

### Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111"`
- `scripts/test.sh --project architecture`: 367 passed.

### Follow-up candidates

_None._
