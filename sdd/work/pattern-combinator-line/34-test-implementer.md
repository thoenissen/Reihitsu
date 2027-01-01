Role: test implementer
Commit: 9c88752 (the tree this round started from)
Verdict: tests written

Decision 22: the five methods RH2010 reported are split. Only the form of the tests changed. The prompt carried no intended fix, suspected cause, or hoped-for verdict about behavior.

## Tests

`CodeFixTests` and `WithheldFixTests` stand for `RH5309PatternCombinatorsShouldBeFormattedCorrectly…`. Every new method is green and carries all requirement tags of the old one.

| Old method (rows) | New methods (rows) | Requirement | Helper |
|---|---|---|---|
| `CodeFixTests.FixLaysOutAChainInsideAnotherConstruct` (14) | `FixLaysOutAChainInsideAnotherPattern` (4), `FixLaysOutAChainInACondition` (4), `FixLaysOutAChainInsideAnotherExpression` (4), `FixLaysOutAChainInABlockOrAnArmInsideATuple` (2) | RH5309-001, RH5309-006 | `VerifyFixOfAStatement` |
| `WithheldFixTests.TriviaBehindACombinatorAtTheEndOfItsLineWithholdsTheFix` (13) | `CommentOnTheLineOfACombinatorAtTheEndOfItsLineWithholdsTheFix` (4), `CommentBelowACombinatorAtTheEndOfItsLineWithholdsTheFix` (6), `DirectiveBelowACombinatorAtTheEndOfItsLineWithholdsTheFix` (3) | RH5309-001, RH5309-007 | `VerifyNoFixOfAStatement` |
| `WithheldFixTests.TriviaBehindALoneCombinatorWithholdsTheFix` (13) | `CommentOnTheLineOfALoneCombinatorWithholdsTheFix` (4), `CommentBelowALoneCombinatorWithholdsTheFix` (6), `DirectiveBelowALoneCombinatorWithholdsTheFix` (3) | RH5309-003, RH5309-007 | `VerifyNoFixOfAStatement` |
| `WithheldFixTests.TestedExpressionTheFormatterWritesOnSeveralLinesWithholdsTheFix` (24) | `ObjectInitializer…` (7), `CollectionInitializer…` (3), `AnonymousObjectOrWithExpression…` (3), `SwitchExpression…` (3), `AnonymousFunctionWithABlockBody…` (4), `Query…` (2), `NestedConditional…` (2), each ending in `InTheTestedExpressionWithholdsTheFix` | RH5309-008 | `VerifyNoFixBehindATestedExpression` (new) |
| `WithheldFixTests.TestedExpressionTheFormatterLeavesOnItsLineDoesNotWithholdTheFix` (24) | `TestedNameCallOrAccess…` (5), `TestedOperator…` (6), `TestedExpressionThatCreatesAValue…` (8), `TestedPatternInParentheses…` (3), `TestedExpressionWithIrregularSpacesOrExcessiveLength…` (2), each ending in `DoesNotWithholdTheFix` | RH5309-008 | `VerifyFixBehindATestedExpression` (new) |

- The two new private helpers hold the unchanged bodies of the two 24-row methods.
- The sorted `DataRow` lines of the two files are byte-identical before and after (169 lines).
- The documentation comment of `TestedExpressionTheFormatterWritesOnSeveralLinesWithholdsTheFixOfAJoinedChain` no longer refers to the method that stood above it.
- Other methods near the limit, left as they are because the rule does not report them: in `AnalyzerTests`, `CombinatorNextToACommentThatSpansLinesIsNotReportedInAChainThatIsNotWrapped` (10) and `CombinatorInTheMiddleOfALineIsReportedInAWrappedChain` (9); in `WithheldFixTests`, `TriviaInsideTheFormattedNodeWithholdsTheFix` (9).
- Earlier handovers name the old methods; this table maps them.

## Not covered, and why

Nothing was added or left out: no behavior changed.

## Commands

Release build from `scripts/build.sh`: 0 warnings, 0 errors. Then, with `--no-build`:

| Command | Result |
|---|---|
| `scripts/test.sh --project analyzer --no-build --filter "FullyQualifiedName~RH5309"` | 307 passed, 0 failed; 307 before the change too |
| `scripts/test.sh --project selfhosting --no-build --filter "Name~RH2010\|Name~RH2008\|Name~RH2111\|Name~RH5309"` | 49 passed, 0 failed |
| `scripts/test.sh --project architecture --no-build` | 375 passed, 0 failed |

## Follow-up candidates

_None._
