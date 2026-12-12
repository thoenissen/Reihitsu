Role: test implementer
Commit: 6c114b6
Verdict: tests written

Tests derived from the spec `sdd/specs/analyzer/RH3002.md` and the change doc `sdd/changes/2026-12/rh3002-remaining-positions.md` (Accepted), with the candidates of `03-skeptic.md`. My prompt carried no intended fix, suspected cause, or verdict. I did not read the production code for expected values. I read the analyzer only to find which conditions the change touches, and the code fix only for the call-site proof below.

Files:
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests.cs` (new): RH3002-001's new positions, and RH3002-013, -014, and -015.
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesOperatorPositionTests.cs` (new): RH3002-002's new positions.
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesReceiverTests.cs`: five existing tests rewritten to the changed outputs.
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs`: two cost tests added.

State on this head (unchanged analyzer): `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"` gives 34 failed and 481 passed.
- Every failure is a diagnostic-count mismatch, or no fixable diagnostic for the pass-1 test. No test fails on a compiler error (`error CS` count 0).
- `scripts/test.sh --project architecture`: 282 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` now finds RH3002-013, -014, and -015 tagged.
- Every expected fixed source except the two unsafe ones was compiled with `scripts/compile-fixture.sh`: 23 of 23 compile. The unsafe sources compile inside the tests, with unsafe code allowed.

## Tests

D = `…DelimitedPositionTests`, O = `…OperatorPositionTests`, R = `…ReceiverTests`, K = `…AnalysisCostTests`. "Fails" means it fails now on a diagnostic mismatch and must pass after the change.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| D.ParenthesesInTheRemainingWholeExpressionPositionsAreReportedAndFixed (spec example) | RH3002-001 | `Verify(source, fixed)` | fails (22 expected, 0) |
| D.ParenthesesAfterInOfEveryFromClauseAreReportedAndFixed (second `from`, `from` after `into`, query as source) | RH3002-001; FC-027 | `Verify` | fails |
| D.ParenthesesInNestedCollectionExpressionsArraySizesAndCheckedExpressionsAreReportedAndFixed | RH3002-001; FC-027 nesting | `Verify` | fails |
| D.NestedParenthesesInTheRemainingWholeExpressionPositionsAreAllReportedAndFixed (one Fix All iteration) | RH3002-001; FC-007, FC-008 | `Verify` with `NumberOfFixAllIterations = 1` | fails (8, 4) |
| D.ParenthesesAroundCastLambdaOrSwitchInTheRemainingWholeExpressionPositionsAreNotReported | RH3002-003 | `Verify(source)` | passes |
| D.ParenthesesThatKeepAnElementFromBecomingASpreadAreNotReported (spec example) | RH3002-013, RH3002-006 | `Verify` | fails (3, 1) |
| D.ParenthesesThatKeepAnElementFromBecomingAWithElementAreNotReported (spec example) | RH3002-013, RH3002-002 | `Verify` | passes (output equals `main`) |
| D.OnlyPairsWhoseContentStartsWithASpreadOrAWithElementAreKeptAtTheStartOfAnElement | RH3002-013, RH3002-006; FC-003 | `Verify` | fails (3, 2) |
| D.ParenthesesThatKeepAQueryFromTakingInTheContinuationAreNotReported (spec example) | RH3002-014 | `Verify(source)` | passes |
| D.ParenthesesInFrontOfIntoAroundContentEndingInAQueryAreNotReported (`??`, `+`, nested, `join … into`) | RH3002-014 | `Verify(source)` | passes |
| D.OtherParenthesesInFrontOfIntoAreReportedAndFixed (spec example) | RH3002-014, RH3002-006 | `Verify` | fails (4, 1) |
| D.ParenthesesAroundAQueryClosedBeforeIntoOrFollowedByAnotherClauseAreReportedAndFixed | RH3002-014, RH3002-001; FC-003 | `Verify` | fails |
| D.ParenthesesAroundASimpleNameInSelectOrGroupAreNotReported (spec example) | RH3002-015 | `Verify(source)` | passes |
| D.OtherParenthesesInSelectAndGroupAreReportedAndFixed (spec example) | RH3002-015, RH3002-006 | `Verify` | fails (5, 1) |
| D.OnlyASimpleNameKeepsItsParenthesesInSelectOrGroup (`@x`, `into g select (g)`, key, `this`, nested source) | RH3002-015; FC-003, FC-023 | `Verify` | fails |
| D.FixSeparatesTheContentFromKeywordsWrittenDirectlyAroundTheParenthesesInTheRemainingPositions (LF, CRLF) | RH3002-008 | `VerifyEachCodeFixWithEndOfLine` | fails |
| D.FixKeepsTheCommentsAroundTheParenthesesInTheRemainingPositions | RH3002-008; FC-004, FC-021 | `Verify` | fails |
| D.CommentInsideTheParenthesesInTheRemainingPositionsWithholdsTheCodeFix | RH3002-009 | `VerifyNoCodeFixIsOffered` | fails (2, 0) |
| D.ConditionalDirectiveInsideTheParenthesesOfACollectionElementIsReportedWithoutCodeFix | RH3002-010; FC-005, FC-020 | `VerifyNoCodeFixIsOffered` | fails (1, 0) |
| D.MultiLineParenthesesInTheRemainingPositionsAreReportedAndFixed (LF, CRLF) | RH3002-001, RH3002-008; FC-027 form | `VerifyEachCodeFixWithEndOfLine` | fails |
| D.FixAllCorrectsEveryDiagnostic (three identical elements `[(a), (a), (a)]`) | FC-008, FC-026 | `GetFixAllScenario` | fails |
| O.ParenthesesAroundAPrimaryExpressionInTheRemainingOperatorPositionsAreReportedAndFixed (spec example) | RH3002-002 | `Verify`, nullable annotations | fails (14, 0) |
| O.ParenthesesAroundTheOperandOfAddressOfAndIndirectionAreReportedAndFixed (spec example) | RH3002-002 | `Verify`, unsafe allowed | fails |
| O.ParenthesesAroundAMethodGroupAsTheOperandOfAddressOfAreReportedAndFixed (`&(N)` for a function pointer) | RH3002-002 | `Verify`, unsafe allowed | fails |
| O.ParenthesesAroundOtherContentAsTheOperandOfIndirectionAreNotReported | RH3002-002; FC-003 | `Verify(source)`, unsafe allowed | passes |
| O.ParenthesesAroundOtherContentInTheRemainingOperatorPositionsAreNotReported (spec example) | RH3002-002 | `Verify(source)` | passes |
| O.ParenthesesAroundOtherContentInFrontOfAPostfixOperatorAndBehindARangeAreNotReported | RH3002-002; FC-003 | `Verify(source)`, nullable annotations | passes |
| O.OnlyTheConditionOfAConditionalExpressionIsReportedAndFixed (`(c) ? (a) : (b)`) | RH3002-002, RH3002-001; FC-003 | `Verify` | fails |
| O.ParenthesesInsideAnOperatorPositionOfTheSameKindAreReportedAndFixed (`?:` in a condition, `switch` in front of `switch`, `arr[(i)++]`) | RH3002-002; FC-027 nesting | `Verify` | fails |
| O.NestedParenthesesAroundAPrimaryExpressionInTheRemainingOperatorPositionsAreAllReportedAndFixed (one Fix All iteration) | RH3002-002; FC-007 | `Verify` with `NumberOfFixAllIterations = 1` | fails (4, 2) |
| O.NestedParenthesesAroundOtherContentInTheRemainingOperatorPositionsKeepTheOutermostPair | RH3002-002, RH3002-006 | `Verify` | fails |
| O.TwoPairsAroundANameInFrontOfWithAndOfASuppressionAreNotReported (spec example) | RH3002-004 | `Verify(source)`, nullable annotations | passes |
| O.ParenthesesAroundAMemberAccessOfAPairInFrontOfWithAndOfASuppressionAreReportedInTwoPasses (spec example) | RH3002-002, RH3002-004 | `Verify` with 4 incremental and 2 Fix All iterations | fails |
| O.TheFirstPassOverAMemberAccessOfAPairLeavesTheInnerPairToTheSecondPass (spec example, middle stage) | RH3002-002, RH3002-004 | `ApplyCodeFixAsync`, `TryApplyCodeFixAtAsync`, then `Verify` | fails (no fixable diagnostic) |
| O.MultiLineParenthesesInTheRemainingOperatorPositionsAreReportedAndFixed (LF, CRLF) | RH3002-002, RH3002-008; FC-027 form | `VerifyEachCodeFixWithEndOfLine` | fails |
| O.FixAllCorrectsEveryDiagnostic (three postfix operands) | FC-008 | `GetFixAllScenario` | fails |
| R.NestedParenthesesAroundThisMemberBeforeSuppressionAreReportedAndFixed — **rewritten**: both pairs, `this._s!.Length` | RH3002-002 | `Verify` with `NumberOfFixAllIterations = 1` | fails (2, 1) |
| R.NestedParenthesesBeforeQueryKeywordAreReportedAndFixed — **rewritten**: both pairs, `from x in _seq select x` | RH3002-001 | same | fails (2, 1) |
| R.NestedParenthesesBeforeSwitchExpressionAreReportedAndFixed — **rewritten**: both pairs, `_i switch` | RH3002-002 | same | fails (2, 1) |
| R.InnerParenthesesInsideSuppressedReceiverChainAreReportedAfterTheOuterPair — **rewritten and renamed** (was `…AreNotReported`): `_t._s!.Length` in two passes | RH3002-002, RH3002-004 | `Verify` with 2 incremental and 2 Fix All iterations | fails (1, 0) |
| R.InnerParenthesesInsideWithExpressionReceiverChainAreReportedAfterTheOuterPair — **rewritten and renamed**: `_t._v with { P = 1 }` in two passes | RH3002-002, RH3002-004 | same | fails (1, 0) |
| K.KeptPairInFrontOfIntoAroundAQueryBehindNestedRightOperandsIsAnalyzedInLinearTime | FC-046 (depth of RH3002-014's follow, through kept pairs) | `AssertAnalysisGrowsLinearlyAsync`, 0 diagnostics | passes (a guard for the new condition) |
| K.KeptPairInFrontOfIntoAroundAQueryBehindAChainOfAssignmentsAndLambdasIsAnalyzedInLinearTime | FC-046 (length of the follow, without pairs) | same | passes (a guard) |

Notes on the harness:
- Fixtures that use `string?` (the RH3002-002 spec examples) run in a nullable annotations context, through a private `ApplyNullableAnnotationsToTestProject` transform in `OperatorPositionTests`. Without it, the test compilation reports CS8632 as an error. The spec text of the examples is unchanged.
- The unsafe fixtures use the existing `ApplyAllowUnsafeToTestProject`.

Readings I took from the spec text:
- RH3002-013 `[((with(5)).ToString())]`, written in D as `[({|RH3002:(with(5))|}.ToString())]`. The inner pair's `(` is not the element's first token, so RH3002-002 reports it. The outer pair's content, through that reported pair, starts with `with (`, so RH3002-013 keeps it. Fixed: `[(with(5).ToString())]`.
- RH3002-013 `[((..a).ToString())]`. The inner pair stays: its content is a range, which is not primary. So the outer pair's content starts with `(`, not `..`, and the outer pair is reported. Fixed: `[(..a).ToString()]`. On today's code, the receiver `(with(5))` above is already reported (span (10,48)), which agrees with the first reading.
- RH3002-008 spacing. `select(x + a)into` gives `select x + a into`. I used `a`, not `1`, in front of `into`: whether `1into` lexes as one token is not something the spec decides.

## Not covered, and why

- **Existing tests that pin values, so no new test:**
  - Interpolation, conditional branches, and initializer elements stay: `WholeExpressionPositionTests.ParenthesesAroundInterpolationBranchesAndInitializerElementsAreNotReported`. O.OnlyTheConditionOfAConditionalExpressionIsReportedAndFixed adds the boundary next to it.
  - `((_s))!.Length`, `((_s))!`, `((_v)) with`, `await ((_task)) with`: `ReceiverTests.ParenthesesAroundSuppressedReceiverAreNotReported`, `…SuppressedIdentifierAreNotReported`, `…WithExpressionReceiverAreNotReported`, `…AwaitedWithExpressionReceiverAreNotReported`. They pass unchanged.
  - `(((_s)))!.Length`, `(((_i, _i)))!`, `(((_i), _i))!`: `TripleParenthesesAroundSuppressedReceiverKeepTwoPairs`, `ParenthesesAroundTupleOfNamesBeforeSuppressionAreNotReported`, `InnerParenthesesInsideSuppressedTupleAreNotReported`. They pass unchanged.
  - Pairs in collection elements between `<` and `>` (`[(s).Length]`, `[(a) < b, (c) > (d + 1)]`): `BetweenOperatorsTests` and `TypeArgumentListSpanTests`/`TypeArgumentListJoinTests`, under RH3002-004. They pass unchanged.
- **Searched for other existing tests whose output the change alters:**
  - `rg` over every RH3002 test file for each new position shape: `using ((`, `checked((`, query keywords followed by `(`, `[(`, `new T[(`, `stackalloc T[(`, `goto case (`, `) switch`, `) with`, `)!`, `)++`, `)--`, `^(`, `..(`, `)..`, `) ?`, `&(`, `*(`, and anonymous members `= (`.
  - Only the five rewritten tests assert a changed output.
  - Outside the RH3002 test files, `tests/` uses RH3002 only in `Verifiers/CodeFixWarningWaveCheckTests.cs`. Its pairs (`throw (from … select exception)`, `=> (1)`) are not in a new position.
- **Unspecified positions (`case (1):`, `ref (a)`):** the coverage sentence leaves them unspecified, so no test.
- **An anonymous member without a name, `new { (a) }`:** does not compile (CS0746), so no caller produces it.
- **Cost cells on list length (many reported pairs, or many pairs kept by the parse check):**
  - Examples: `[(a), (a), …]`, `[(..a), (..a), …]`, many `select (from …) into g`.
  - Every such pair goes through the whole-root re-parse (`ParsesAsWrittenWithoutParentheses`). Its growth on `main` is the follow-up FC-046 in `00-lead.md` (decision 7), so a ratio test here would measure that pre-existing cost.
  - Deep nesting of pairs at an element start (`[((((..a))))]`) has the same cause, because the inner pairs are reported.
  - Covered instead: the depth of RH3002-014's follow, where only guard-kept pairs or no pairs occur (two K tests).
- **Comment and directive cells beyond one per side (*Trivia in a gap*, *Both sides of a removed token*):**
  - The code fix removes every pair through the one call site `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.CreateReplacement`. Found with `rg "CreateReplacement|IsFixable" src`: `RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider.cs` lines 58 and 96 for the single fix and Fix All, and line 39 for `IsFixable`.
  - It does not consult the parent, so the position arms reach one call site. The existing RH3002-008, -009, and -010 tests pin the trivia matrix.
  - One new-position cell each for comments outside the pair, a comment inside, a directive inside, and keyword joins under LF and CRLF.
- **FC-013 and FC-014:** do not apply. RH3002 is not a layout rule, and no formatter phase adds or removes parentheses.
- **FC-018 and FC-036:** no rename.
- **FC-038 to FC-043:** no unsupported shape.
- **FC-045:** no type read.
- **Matrices that do not apply:**
  - *Picking the last element*: the rule picks no element by its list position.
  - RH3002-013 picks by the element's first token. Its fixtures hold the kept pair at the first, middle, and last element and in a nested collection.
  - *Tokens that touch once elastic trivia is removed*: the fix builds no node with `SyntaxFactory` except the space RH3002-008 adds, which the join test covers.
  - *Documentation-comment ownership* and *A directive in the span an ordering fix moves*: no declaration moves.
  - *What stands in front of an anchor token*: no column.
  - *Converted type and declared type*: no type.
- **Formatter parity, idempotency, CRLF of a phase:** no formatter change.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesOperatorPositionTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesReceiverTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.KeptPairInFrontOfInto"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._ The cost of reported and parse-kept pairs on list length is already recorded as FC-046 in `00-lead.md`.
