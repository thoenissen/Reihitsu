Role: test implementer
Commit: ea68f6e62
Verdict: tests written

This round carries out decision 18, as revised by decision 19 and the batch 3 answer (A). It is not a repair round. I took the expected values from `sdd/specs/analyzer/RH3002.md` as of 5e9f51f: RH3002-013 and RH3002-014 as they now read, with RH3002-001 and RH3002-002 for the pairs they hand back. I used audit 23's finding 5 (groups A, B, C) and the examples in `24-spec-author.md` as candidates, and checked each one against the spec text. My prompt carried no intended fix or hoped-for verdict.

## Tests

D = `RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests` (`Verify`, compiled, with fix). S = `RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests` (`AssertReportedPairsAsync`, `[DataRow(2)]` and `[DataRow(100000)]`). K = `RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests`. All in `tests/Reihitsu.Analyzer.Test/Clarity/`.

### Existing tests changed because the spec now contradicts them

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| D `ParenthesesThatKeepAnElementFromBecomingAWithElementAreNotReported`: the spec example gains `g` to `k`; tag RH3002-001 added for `j` | RH3002-013, RH3002-001, RH3002-002 | `Verify` | **fails**: 7 diagnostics instead of 5 (`h` and `i` reported) |
| D `PairsWhoseContentStartsWithASpreadOrAWithElementThroughLeadingPairsAreKeptAtTheStartOfAnElement`, renamed from `OnlyPairsWhoseContentStartsWith…`: `[((..a).ToString())]` is now kept | RH3002-013, RH3002-006 | `Verify` | **fails**: 3 instead of 2 |
| D `PairAroundABinaryExpressionStartingWithAKeptPairAroundARangeIsNotReportedAsAnElement`, was `…IsReportedAsAnElement` (decision 10, revised by decision 18): `[((..a) + b)]`, no diagnostic | RH3002-013 | `Verify` | **fails**: 1 instead of 0 |
| D `ParenthesesThatKeepAQueryFromTakingInTheContinuationAreNotReported`: the spec example gains `q7` and `q8` | RH3002-014 | `Verify` | **fails**: 2 instead of 0 |
| D `OtherParenthesesInFrontOfIntoAreReportedAndFixed`: the spec example gains `q9` (inner pair reported) and `r4` | RH3002-014, RH3002-006 | `Verify` | passes |
| D `ParenthesesInFrontOfIntoAroundContentEndingInAQueryAreNotReported`: gains `("x" + (from …))` and `(c ? xs : e ?? (from …))` | RH3002-014 | `Verify` | **fails**: 2 instead of 0 |
| S `PairInFrontOfIntoIsReportedAtAnyDepthWhenNoQueryEndsAtTheLastTokenOfItsContent`: `(a + (from …))` removed (now kept, moved below); gains `(xs.Concat(from …))` (r4), `(-F(from …))`, `(a..F(from …))`, and `(a + (F(from …)))`, which reports the outer pair and the operand `(F(from …))` | RH3002-014, RH3002-001 | `AssertReportedPairsAsync` | passes, both rows |
| K `KeptPairInFrontOfIntoAroundAQueryInsideNestedKeptPairsIsAnalyzedInLinearTime`, was `PairInFrontOfIntoAroundAQueryClosedByNestedKeptPairsIsReportedInLinearTime` (decision 9's cost test, revised by decision 19): 0 diagnostics instead of 1 | FC-046 (untagged, as before) | `AssertAnalysisGrowsLinearlyAsync` | **fails**: 1 instead of 0 |

### New tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| D `PairAroundAReceiverOrAnOperandStartingWithAKeptPairAtTheStartOfAnElementIsNotReported`: t1 to t3 of the batch 3 question, no diagnostic | RH3002-013 | `Verify` | **fails**: 3 instead of 0 |
| D `PairAroundAnOperandAroundAWithInvocationAtTheStartOfAnElementStaysAndTheOperandPairIsReportedAndFixed`: `[({\|RH3002:(with(5))\|} + 1)]` gives `[(with(5) + 1)]`, which stays (group C, ordinary depth) | RH3002-013, RH3002-002 | `Verify` | passes |
| D `PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsNotReported`: `with` as the element, a receiver, and an operand | RH3002-013, FC-023 | `Verify` | **fails**: 3 instead of 0 |
| D `PairAroundAVerbatimWithInvocationAtTheStartOfAnElementIsReportedAndFixed`: `@with` as the element, a receiver, an operand, and a nested pair (group B) | RH3002-013, RH3002-001, RH3002-002 | `Verify` | passes |
| D `ParenthesesInFrontOfIntoAroundContentEndingInAQueryBehindAPrefixOperatorOrARangeAreNotReported`: user-defined `-` and `!` in `select`, `group … by`, and `join … equals`, and `p..from …` through an implicit conversion to `Index` (group A, compiled) | RH3002-014 | `Verify` | passes |
| D `ParenthesesInFrontOfIntoAroundAPrefixOperatorOrARangeEndingInAnArgumentListAreReportedAndFixed`: `(-F(from …))` and `(p..F(from …))`, the other side of group A | RH3002-014, RH3002-001 | `Verify` | passes |
| D `ParenthesesAroundAQueryClosedBeforeIntoOrFollowedByAnotherClauseAreReportedAndFixed`, existing, gains `r4`: `(1 + (F(from …)))`. Both pairs are reported, so the trailing pair is read past only up to an argument list's `)` | RH3002-014, RH3002-001 | `Verify` | passes |
| S `PairAroundAWithInvocationWrittenWithAUnicodeEscapeAtTheStartOfAnElementIsNotReportedAtAnyDepth` | RH3002-013, FC-023 | `AssertReportedPairsAsync` | 2: **fails** (all three reported); 100 000: passes |
| S `PairAroundAVerbatimWithInvocationAtTheStartOfAnElementIsReportedAtAnyDepth` (group B) | RH3002-013, RH3002-001, RH3002-002 | same | 2: passes; 100 000: **fails** (nothing reported) |
| S `PairAroundAReceiverOrAnOperandAroundAWithInvocationAtTheStartOfAnElementIsNotReportedAtAnyDepthWhileTheInnerPairIs`: `[((with(5)).ToString()), ((with(5)) + 1)]`, the inner pairs only (group C) | RH3002-013, RH3002-002 | same | 2: passes; 100 000: **fails** (the outer pairs reported too) |
| S `PairAroundContentStartingWithAKeptPairAtTheStartOfAnElementIsNotReportedAtAnyDepth`: `[((..a) + b), t1, t2, t3]`, none | RH3002-013 | same | **fails** on both rows (all four reported) |
| S `PairAroundATupleStartingWithAWithInvocationAsAnElementIsReportedAtAnyDepth`: `[((with(5), 1))]` is reported, because only the `(` of a parenthesized expression is read past | RH3002-013, RH3002-001 | same | passes, both rows |
| S `PairInFrontOfIntoAroundContentEndingInAQueryBehindAPrefixOperatorOrARangeIsNotReportedAtAnyDepth`: prefix `-`, `!`, `+`, `~`, `^` in `select`; `-` in `group … by` and `join … equals`; `a..from …` (group A) | RH3002-014 | same | 2: passes; 100 000: **fails** (all eight reported) |
| S `PairInFrontOfIntoAroundContentEndingInAPairAroundAQueryIsNotReportedAtAnyDepth`: `(a + (from …))`, `(e ?? (from …))`, `(a..(from …))`, `(c ? xs : (from …))`, `(-(from …))`, `(a + (b + (from …)))` | RH3002-014 | same | **fails** on both rows (all six reported) |
| S `PairAroundAQueryAsTheRightSideOfAnAssignmentInsideAKeptPairInFrontOfIntoIsReportedAtAnyDepth`: q9 at both depths | RH3002-014, RH3002-001 | same | 2: passes; 100 000: **fails** (the outer pair reported too) |
| K `PairInFrontOfIntoAroundAQueryClosedByAnArgumentListInsideNestedKeptPairsIsReportedInLinearTime`: the same nesting as the changed cost test, with the innermost query closed by `F(…)`; 1 diagnostic | FC-046 | `AssertAnalysisGrowsLinearlyAsync` | passes |

Watched failures: 17 tests fail in the focused `…Clarity.RH3002` run (555 pass, 572 in total). Each one fails on its assertion. The extra or missing spans are exactly the pairs the spec now decides differently from head. No failure is a compile error, an AD0001, or the time bound. I also ran the deep class with `DOTNET_TieredCompilation=0`: the same nine rows fail (37 pass). Architecture tests: 282 passed.

Two observations on head (facts, not a diagnosis):
- At ordinary depth, head reports `[(with(5))]`, its receiver, and its operand. At 100 000 terms it keeps them. The spec keeps them at both depths.
- At ordinary depth, head keeps the group A, B, and C members as the spec requires. They fail only at 100 000, as audit 23 found.

Existing tests left unchanged after the search:
- I searched with `rg` over the RH3002 test files for `((..`, `((with`, `@with`, `u0077`, `+ (from`, `?? (from`, `: (from`, `= (from`, `-from`, `!from`, `..from`, `) into `, and element starts `[((`. Outside the files above, the only hits are casts and tuples in `…ReceiverTests`, `…BetweenOperatorsTests`, and `…WholeExpressionPositionTests`, none at a collection-element start or in front of `into`; and the two other `into` cost tests in K (`e ?? ` chain, `f = y => ` chain), whose content ends in a query with no trailing pair, so their output (0) does not change.
- The S cells of handover 19 that I did not list above keep their expected values under the new text, including `PairDirectlyInsideAPairAtTheStartOfAnElementIsReportedAtAnyDepth`: the outer pair of `((with(5))).ToString()` stays and both inner pairs are reported, which matches RH3002-013's "a pair directly inside such a pair (RH3002-001)".

## Scenarios (bug fix)

Not a bug-fix run.

## Not covered, and why

- **`[(with(5))]` and `[(@with(5))]` as fixes at ordinary depth:** covered by D. No fix test is needed for the escaped form, which is kept and offers no fix.
- **Line endings, comments, and directives in the gap; the code-fix path at depth:** the reasons of handovers 12 and 19 still hold. This change only alters the analyzer's keep decision, and decision 14 dropped the deep code-fix abort. The new fix cases (D `…VerbatimWith…`, `…OperandAroundAWithInvocation…`, `r4` and `q9` fixes) go through `Verify`, which checks the fixed state and re-analysis.
- **Lambda alone in front of `into`:** RH3002-003 keeps it, so the cell cannot tell RH3002-014 apart (handover 19).
- **A cast at the start of a leading pair (`[((object)with(5))]`):** the cast's `(` is not read past, as with the tuple. The tuple cell pins that boundary, and a cast would add RH3002-004's ambiguity rules, which this change does not touch.
- **Failure classes:**
  - FC-001, FC-044, FC-016: group A, B, and C members of finding 5 at both depths.
  - FC-003: both sides of each condition. `with` with and without `@`, and Unicode-escaped. A leading parenthesized-expression `(` against a tuple `(`. A trailing parenthesized-expression `)` against an argument-list `)`. The prefix and range arms against the same arms closed by `F(…)`.
  - FC-023: verbatim and escaped identifiers.
  - FC-017: exact span lists in S, exact markup in D.
  - FC-046: K, both the kept shape and the reported shape.
  - Formatter, rename, trivia, and unsupported-shape classes: they cannot reach a change in the analyzer's keep decision (audits 17 and 23 dismissed them too).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests"
DOTNET_TieredCompilation=0 scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests"
```

## Follow-up candidates

_None._
