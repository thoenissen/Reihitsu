Role: test implementer
Commit: c37d09d
Verdict: tests written

One issue, thoenissen/Reihitsu#1278 (behavior change). The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from `sdd/specs/analyzer/RH3002.md`, `RH3003.md`, and the maintainer answers in `00-lead.md`.

**One output question is open (below).** It blocks 11 existing tests in `RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests`. I left them unchanged. Every other test is written.

On head 9592500, 47 tests fail and 355 pass across the RH3002 and RH3003 classes (`/tmp/ti/run1.txt`). Every failure is a diagnostic-count mismatch where the new diagnostics are missing, which is the change's own expected-versus-actual difference. No source state has a compiler error. Every fixture of the new and changed tests (source with the markup removed, and the fixed source) compiles with `scripts/compile-fixture.sh` (`/tmp/ti/fx`, 366 of 369). The 3 that do not compile are existing Receiver/AssignmentTarget fixtures that fail on purpose. `scripts/test.sh --project architecture` passes, 282 of 282, so `EveryRequirementOfAnEnforcedSpecIsCovered` now passes.

## Output question (blocks 11 existing tests)

The RH3002-004 example disagrees with the RH3002-002 text for the same input. RH3002-002 reports a pair around a literal that is either operand of a binary operator. The RH3002-004 example, unchanged by this run, leaves `(7)` in `M((G < A), (B > (7)))` unmarked. Here `(7)` is the right operand of `>` and holds a literal. Removing only that pair gives `M(G < A, (B > 7))`, which parses as written, so RH3002-004 does not keep it either. These are two readings of the spec with different output, so this is an output question (`squad/maintainer.md`).

**1 · RH3002 · Statement must not use unnecessary parentheses — a number compared inside an argument next to a generic-looking argument**

Input:
```csharp
class C
{
    int G;
    int A;
    int B;

    void M(bool x, bool y)
    {
    }

    void Run()
    {
        M((G < A), (B > (7)));
        M((G < A), B > (7));
    }
}
```

Before (`main`): only `(G < A)` on the first line is reported. The fix gives `M(G < A, (B > (7)));`, and the second line is not reported.

After, A: `(7)` is reported on both lines, like any other parenthesized number next to an operator. Once `(7)` is gone, `(G < A)` on the second line no longer reads as part of a generic call, so it is reported too and fixed on the next pass:
```csharp
        M({|RH3002:(G < A)|}, (B > {|RH3002:(7)|}));
        M((G < A), B > {|RH3002:(7)|});
```
Final result after the fixes:
```csharp
        M(G < A, (B > 7));
        M(G < A, B > 7);
```

After, B: `(7)` stays unreported in these argument lists, as before. Only `(G < A)` on the first line is reported, as on `main`.

Why: undecided. A follows the operand rule the maintainer chose, and B keeps the existing generic-name example as written. (`M(G < A, B > 7)` compiles as two comparisons, checked with `scripts/compile-fixture.sh`.)

Tests this answer decides, all in `RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs` and unchanged: `ArgumentsThatWouldJoinIntoAGenericNameKeepTheSecondPair` (RH3002-004 example), `ParenthesesAroundArgumentsJoiningIntoGenericInvocationKeepTheClosingPair`, `ParenthesesAroundArgumentsJoiningThroughAliasQualifiedMiddleKeepTheClosingPair`, `ParenthesesAroundClosingArgumentAfterBareOpeningArgumentAreNotReported`, `ParenthesesAroundLiteralMiddleArgumentAreReportedAndFixed`, `ParenthesesAroundMiddleArgumentWithParenthesizedReceiverKeepTheClosingPair`, `ParenthesesAroundNamedArgumentsJoiningIntoGenericInvocationAreReportedAndFixed`, `ParenthesesAroundOpeningArgumentBeforeBareClosingArgumentAreNotReported`, `ParenthesesAroundOpeningArgumentEndingInConditionalKeepTheClosingPair`, `ParenthesesAroundTupleElementsJoiningIntoGenericInvocationKeepTheClosingPair`, `ParenthesesAroundTypeShapedMiddleArgumentKeepTheClosingPair`. Under A, each gains a `(7)` diagnostic, its fixed source gains `B > 7`, and the RH3002-004 example in the spec needs its markup updated. Under B, the spec needs a sentence that exempts this shape, and the tests stay as they are. The skeptic's cell `F(a < (b), c > (d))` belongs to the same question.

## Tests

New files:
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesWholeExpressionPositionTests.cs` (WEP)
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesOperandTests.cs` (OP)
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesDirectiveConditionTests.cs` (DIR)

Changed: `...AnalyzerTests.cs` (AN), `...ReceiverTests.cs` (RCV), `...AmbiguousShapeTests.cs` (AMB), `RH3003UseStringEmptyForEmptyStringsAnalyzerTests.cs` (R3).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| WEP `ParenthesesAroundAWholeExpressionAreReportedInStatementClauseLambdaArmAndAttributePositions` (spec example) | RH3002-001, RH3002-007 | `Verify(source, fixed)` | fails: 0 of 19 reported |
| WEP `ParenthesesAroundPositionalAndNamedAttributeArgumentsAreReportedAndFixed` | RH3002-001 | `Verify` | fails |
| WEP `ParenthesesAroundTheConditionOfAForStatementAreReportedAndFixed` | RH3002-001 | `Verify` | fails: 1 of 2 |
| WEP `ParenthesesAroundNonPrimaryContentInTheNewWholeExpressionPositionsAreReportedAndFixed` (incl. `else if`) | RH3002-001 | `Verify` | fails |
| WEP `ParenthesesAroundCastLambdaOrSwitchInTheNewWholeExpressionPositionsAreNotReported` | RH3002-003 | `Verify(source)` | passes, must stay |
| WEP `ParenthesesAroundTheBodyOfParenthesizedAndAsyncLambdasAreReportedAndFixed` | RH3002-001 | `Verify` | fails |
| WEP `ParenthesesAroundInterpolationBranchesAndInitializerElementsAreNotReported` (spec example) | RH3002-001 | `Verify(source)` | passes, must stay |
| WEP `ParenthesesAroundAMultiLineConditionAreReportedAndFixed` (LF, CRLF) | RH3002-001, RH3002-008 | `VerifyCodeFixWithEndOfLine` | fails |
| WEP `FixSeparatesTheContentFromAKeywordWrittenDirectlyInFrontOfTheParentheses` (LF, CRLF) | RH3002-008 | `VerifyCodeFixWithEndOfLine` | fails |
| WEP `FixKeepsTheCommentsAroundTheParenthesesOfAConditionAndAWhenClause` | RH3002-008 | `Verify` | fails |
| WEP `CommentInsideTheParenthesesOfAConditionWithholdsTheCodeFix` | RH3002-009 | `VerifyNoCodeFixIsOffered` | fails |
| WEP `ConditionalDirectiveInsideTheParenthesesOfAConditionIsReportedWithoutCodeFix` | RH3002-010 | `VerifyNoCodeFixIsOffered` | fails |
| WEP `FixAllCorrectsEveryDiagnostic` (`GetFixAllScenario`, two conditions) | FC-008 | batch base | fails |
| OP `ParenthesesAroundPrimaryOperandsAreReportedAndFixed` (spec example) | RH3002-002, RH3002-007 | `Verify` | fails |
| OP `ParenthesesAroundFurtherPrimaryReceiversAndConditionalAccessReceiversAreReportedAndFixed` (spec example) | RH3002-002 | `Verify` | fails |
| OP `ParenthesesAroundTheOperandOfACastAreNotReported` (spec example) | RH3002-002 | `Verify(source)` | passes, must stay |
| OP `ParenthesesAroundBothOperandsOfArithmeticOperatorsAreReportedAndFixed` | RH3002-002 | `Verify` | fails |
| OP `ParenthesesAroundBothOperandsOfShiftOperatorsAreReportedAndFixed` | RH3002-002 | `Verify` | fails |
| OP `ParenthesesAroundBothOperandsOfRelationalAndEqualityOperatorsAreReportedAndFixed` | RH3002-002 | `Verify` | fails |
| OP `ParenthesesAroundBothOperandsOfLogicalAndCoalescingOperatorsAreReportedAndFixed` | RH3002-002 | `Verify` | fails |
| OP `ParenthesesAroundEachPrimaryContentAsAnOperandAreReportedAndFixed` | RH3002-002 | `Verify` | fails |
| OP `ParenthesesAroundNonPrimaryContentAsABinaryOperandAreNotReported` | RH3002-002 | `Verify(source)` | passes, must stay |
| OP `ParenthesesAroundNonPrimaryContentAsThePrefixOperandAreNotReported` | RH3002-002 | `Verify(source)` | passes, must stay |
| OP `ParenthesesAroundNonPrimaryContentBeforeIsAsAndAConditionalAccessAreNotReported` | RH3002-002 | `Verify(source)` | passes, must stay |
| OP `ParenthesizedPatternBehindIsIsNotReported` | RH3002-002 | `Verify` | fails (the left operand is new); the pattern stays |
| OP `NestedParenthesesAroundAPrimaryOperandAreAllReportedAndFixed` | RH3002-002 | `Verify`, Fix All 1 iteration | fails: 4 of 8 |
| OP `ParenthesesAroundTheSameOperandThreeTimesOnOneLineAreReportedAndFixed` | RH3002-002 | `Verify` | fails |
| OP `FixSeparatesTheContentFromAKeywordWrittenDirectlyBehindTheParentheses` (LF, CRLF) | RH3002-008 | `VerifyCodeFixWithEndOfLine` | fails |
| OP `FixKeepsTheCommentsAroundTheParenthesesOfAnOperand` | RH3002-008 | `Verify` | fails |
| OP `FixKeepsTheDirectivesInFrontOfTheParenthesesOfAnOperand` (LF, CRLF; `#pragma`, `#if` with disabled text) | RH3002-008 | `VerifyCodeFixWithEndOfLine` | fails |
| OP `CommentInsideTheParenthesesOfAnOperandWithholdsTheCodeFix` | RH3002-009 | `VerifyNoCodeFixIsOffered` | fails |
| OP `ConditionalDirectiveInsideTheParenthesesOfAnOperandIsReportedWithoutCodeFix` | RH3002-010 | `VerifyNoCodeFixIsOffered` | fails |
| OP `ConditionalDirectiveInsideTheParenthesesOfAnOperandAroundActiveBinaryCodeIsNotReported` (`DEBUG` defined) | RH3002-010 | `VerifyWithPreprocessorSymbols` | passes, must stay |
| OP `ParenthesesThatKeepTheNegatedLiteral2147483648ALongAreNotReported` (spec example) | RH3002-012 | `Verify(source)` | passes, must stay |
| OP `ParenthesesAroundOtherNegatedLiteralsAndOtherOperatorsAreReportedAndFixed` (spec example) | RH3002-012, RH3002-006 | `Verify` | fails: 1 of 6 |
| OP `ParenthesesAroundFurtherNotationsOfTheNegatedLiteral2147483648AreNotReported` | RH3002-012 | `Verify(source)` | passes, must stay |
| OP `ParenthesesAroundNegatedLiteralsNextTo2147483648AreReportedAndFixed` (2147483647, 2147483649, `.0`, `D`, `u`, hex `L`/`U`) | RH3002-012 | `Verify` | fails |
| OP `NestedParenthesesAroundTheNegatedLiteral2147483648KeepTheOutermostPair` | RH3002-012, RH3002-006 | `Verify`, Fix All 1 iteration | passes, must stay |
| OP `FixAllCorrectsEveryDiagnostic` (`is`, `!`, `+` operands in one expression) | FC-008 | batch base | fails |
| DIR `ParenthesesAroundOperandsInADirectiveConditionAreReportedWithoutCodeFix` (spec example) | RH3002-011 | `VerifyNoCodeFixIsOffered` | fails: 1 of 6 |
| DIR `ParenthesesAroundABinaryOperandInADirectiveConditionAreNotReported` (spec example) | RH3002-011 | `Verify(source)` | passes, must stay |
| DIR `ParenthesesAroundOperandsOfEqualityOperatorsAndBooleanLiteralsInADirectiveConditionAreReportedWithoutCodeFix` | RH3002-011 | `VerifyNoCodeFixIsOffered` | fails |
| DIR `NestedParenthesesAroundAnOperandInADirectiveConditionAreReportedWithoutCodeFix` | RH3002-011 | `VerifyNoCodeFixIsOffered` | fails: 2 of 3 |
| DIR `ParenthesesAroundTheWholeConditionOfAnElifDirectiveAreNotReported` | RH3002-011 | `VerifyNoCodeFixIsOffered` | passes, must stay |
| DIR `ParenthesesInAnElifConditionBehindATakenBranchAreReportedWithoutCodeFix` (`DEBUG` defined) | RH3002-011 | `VerifyNoCodeFixIsOffered(…, "DEBUG")` | fails |
| DIR `FixAllLeavesTheReportedParenthesesOfADirectiveConditionUnchanged` | RH3002-011 | `Verify`, `MarkupMode.Allow` | fails |
| DIR `FixAllCorrectsEveryDiagnostic` (two operands in a document with a directive) | FC-008 | batch base | fails |
| AMB `ParenthesesAroundTheOperandAtTheDeepEndOfABinaryChainAreReported` (20000 operands) | RH3002-002 | `AssertAnalyzedWithinBoundAsync` | fails: 0 of 1 |
| AN `RedundantParenthesesInConditionsLambdaBodiesArmsAttributesOperandsAndTypeofReceiversAreReportedAndFixed` (was the characterization test `RedundantParenthesesOutsideTheListedPositionsAreNotReported`; the issue's seven instances) | RH3002-001, RH3002-002 | `Verify` | fails: 0 of 7 |
| AN `NestedParenthesesAroundInterpolatedStringReceiverAddNoSpace` (outer pair now reported, fixed `$"x{_i}".Length`) | RH3002-002 | `Verify`, Fix All 1 iteration | fails: 1 of 2 |
| RCV `ParenthesesAroundNonPrimaryReceiversAreNotReported` (now the full spec negative block) | RH3002-002 | `Verify(source)` | passes, must stay |
| RCV `NestedPairsKeepOnePairAroundCastLambdaAndBinaryReceiverOrOperand` (renamed; spec example with `p` and `q`) | RH3002-006 | `Verify` | fails: 6 of 7 |
| R3 `RegularAndVerbatimEmptyLiteralsAreReportedOnTheLiteral` (now the spec example with the `case … when`) | RH3003-001, RH3003-003 | `Verify` | fails: 4 of 5 |
| R3 `EmptyLiteralsWhereAConstantIsRequiredAreNotReported` (spec example gains `case "y" when s is "":`) | RH3003-002, SHARED-DIAG-011 | `Verify(source)` | passes, must stay |
| R3 `EmptyLiteralInCaseLabelWhenClauseIsReportedAndFixed` (was `EmptyLiteralInCaseLabelWhenClauseIsNotReported`) | RH3003-001 | `Verify` | fails: 1 of 2 |
| R3 `EmptyLiteralsInsideACaseLabelWhenClauseAndACatchFilterAreReportedAndFixed` | RH3003-001 | `Verify` | fails: 1 of 3 (the catch filter passes today) |
| R3 `EmptyLiteralsInPatternsInsideACaseLabelWhenClauseAreNotReported` | RH3003-002 | `Verify(source)` | passes, must stay |
| R3 `OnlyTheEmptyLiteralOutsideAPatternOfACaseLabelWhenClauseIsReported` | RH3003-001, RH3003-002 | `Verify` | fails |

## Scenarios (bug fix)

_N/A._ This is a behavior change.

## Not covered, and why

- **The `(7)` / `F(a < (b), c > (d))` cells:** blocked by the output question above.
- **RH3002-001 throw-operand negative example:** already pinned by `ConditionalOperandOfThrowExpressionInExpressionBodyIsNotReported` (AN), so no new test.
- **Generic-name content as an operand:** a bare generic name is only a method group or a type, so it has no compiling binary or prefix operand. It is also the generic-reading territory of RH3002-004. Not written.
- **`base` content and `new()` as an operand:** `(base)` alone never compiles, and target-typed `new()` has no type next to an operator. Their receiver forms are covered by the existing receiver tests.
- **Unspecified positions** (postfix operand, `?:` condition, `using`, `checked(…)`, query clauses, collection-expression elements, array sizes, `goto case`, anonymous-object member value, prefix `& * ^`, range, before `switch`/`with`): both coverage sentences leave them unspecified, so no test asserts either way. The existing receiver test that keeps the outer query-`in` pair (`NestedParenthesesBeforeQueryKeywordAreReportedAndFixed`, RCV) is unchanged.
- **Trivia matrix for every new parent:** `CreateReplacement` and `IsFixable` take only the pair (`src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` lines 67 and 81, no parent read). Every cell is pinned for the existing positions (skeptic's list). I added one statement-keyword cell and one operator cell of each kind (comment before and after, comment inside, conditional directive inside, `#pragma` and `#if` with disabled text in front, end-of-line comment) instead of the full matrix per parent. `/** */` in the gap is the same trivia kind for these helpers.
- **CRLF for the directive-condition tests:** they assert diagnostics only, no layout and no fix, so there is no line-ending dimension.
- **A nested `#if` inside a disabled region:** the spec does not single it out, and no case of the issue reaches it.
- **Formatter parity, idempotency, combined pipeline:** not involved. Neither fix calls `ReihitsuFormatter`, and RH3002 and RH3003 are not layout rules (skeptic, *Surfaces*).
- **Failure classes that cannot reach the change:** FC-010 to FC-014 and FC-028/FC-029 (no formatter phase), FC-018/FC-036 (no rename), FC-024/FC-025 (no member rewrite), FC-038 to FC-043 (no shape declared unsupported), FC-009 (the fix registration does not change), and FC-031/FC-037 (no production code here).
- **Self-hosting:** not run. `Reihitsu.SelfHosting.Test` needs the implementation. Run `scripts/test.sh --project selfhosting --filter "Name~RH3002|Name~RH3003"` after the implementer.
- **Other existing tests that may flip:** a grep of all five RH3002 classes for the new parent shapes found only the tests changed above and the 11 blocked ones. The grep cannot see every multi-line shape, so the implementer should run all RH3002 classes; any other flip goes back through the lead.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002|FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3003"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesWholeExpressionPositionTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesOperandTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDirectiveConditionTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
