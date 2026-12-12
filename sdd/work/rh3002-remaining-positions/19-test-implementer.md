Role: test implementer
Commit: 3dbb8c3
Verdict: tests written

This round carries out decision 17, the architecture finding from audit 17, finding 3. It is not a repair round. I took the expected values from `sdd/specs/analyzer/RH3002.md` as of d6096ba: RH3002-013 and RH3002-014 as they now read, with RH3002-001, RH3002-002, and RH3002-006 for the positions they hand pairs back to. I used spec author 18's seeds as candidates and checked each one against the spec text. My prompt carried no intended fix or hoped-for verdict.

## Tests

All tests are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests.cs`. Every test now takes the chain length as `[DataRow(2)]` and `[DataRow(ChainLength)]` (100 000, unchanged). Each case therefore asserts the same output at ordinary depth and in a statement too deep to read again. That is the boundary spec author 18 asked for: each deep case agrees with the same case at 2 terms. The helper `AssertReportedPairsAsync` is unchanged: exact spans in document order, no other diagnostic, and a 60 s bound. The tests no longer say "InADeepStatement" in their names, and the class summary now names both depths.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PairAroundContentStartingWithAWithInvocationAsAnElementIsNotReportedAtAnyDepth` (`[(with(5)), 1, (with(5).ToString()), (with(5) + 1)]`, none). Widened from `…AWithInvocationAsAnElement…`: a later element, and content that starts with `with(` without being the invocation | RH3002-013 | `AssertReportedPairsAsync` | passes, both rows |
| `PairAroundARangeWithoutLeftOperandAsAnElementIsNotReportedAtAnyDepth` (`[(..a)]`, none) | RH3002-013 | same | passes, both rows |
| `PairAroundAWithInvocationAsTheReceiverAtTheStartOfAnElementIsNotReportedAtAnyDepth` (`[(with(5)).ToString(), (with(5)).ToString().Length]`, none) | RH3002-013 | same | passes, both rows |
| `PairAroundAWithInvocationAsTheOperandAtTheStartOfAnElementIsNotReportedAtAnyDepth` (`[(with(5)) + 1, (with(5)) + 1 + 2]`, none), new | RH3002-013 | same | passes, both rows |
| `PairDirectlyInsideAPairAtTheStartOfAnElementIsReportedAtAnyDepth` (`[((with(5))).ToString(), ((..a)), ((a))]` → `(with(5))`, `(..a)`, `((a))`, `(a)`), new | RH3002-013, RH3002-001 | same | 2: passes. 100 000: **fails**, the outer `((a))` is kept |
| `PairThatIsAnElementIsReportedAtAnyDepthWhenItsContentStartsWithNeitherARangeNorAWithInvocation` (`[(a), (a + b), (a..b), (with)]`, all four). Replaces `…NotReportedInADeepStatementWhateverItsContent` | RH3002-013, RH3002-001 | same | 2: passes. 100 000: **fails**, nothing is reported |
| `PairAsTheReceiverOrOperandAtTheStartOfAnElementIsReportedAtAnyDepthWhenItsContentDoesNotStartWithAWithInvocation` (`[(a).ToString(), (a) + b, (with).ToString()]`, all three), new. Finding 3's members `[(a).ToString()]` and `[(a) + b]` | RH3002-013, RH3002-002 | same | 2: passes. 100 000: **fails**, nothing is reported |
| `PairThatDoesNotStartAnElementIsReportedAtAnyDepth` (`[F((a)), 1 + (b), 1 + (with(5)), F((..a))]`, all four) | RH3002-013, RH3002-001, RH3002-002 | same | passes, both rows |
| `PairInFrontOfIntoAroundAQueryIsNotReportedAtAnyDepth` (a query in front of the `into` of `select`, `group … by`, and `join … equals`, none) | RH3002-014 | same | passes, both rows |
| `PairInFrontOfIntoAroundContentEndingInAQueryAlongTheRightEdgeIsNotReportedAtAnyDepth` (`(e ?? from…)`, `(c ? xs : from…)`, `(e = from…)`, `(f = y => from…)`, `(c ? xs : y => from…)`, none). Widened from `…AroundContentEndingInAQuery…`: one cell for each arm of the right edge | RH3002-014 | same | passes, both rows |
| `PairDirectlyInsideAPairInFrontOfIntoAroundAQueryIsReportedAtAnyDepth` (`select ((from q in ys select q)) into` → the inner pair), new | RH3002-014, RH3002-001 | same | passes, both rows |
| `PairInFrontOfIntoIsReportedAtAnyDepthWhenNoQueryEndsAtTheLastTokenOfItsContent` (`(p + 1)`, `group p by (p % 2)`, `equals (q)`, `(c ? from… : xs)`, `(a + (from…))`, `(a + F(from…))`, `(f = y => { return from…; })`, all seven). Replaces `…NotReportedInADeepStatementWhateverItsContent` | RH3002-014, RH3002-001 | same | 2: passes. 100 000: **fails**, nothing is reported |
| `PairAroundPrimaryContentAsAnOperandInFrontOfIntoIsReportedAtAnyDepth` (`select a + (p)`, `group p by b + (p)`, `equals b + (q)`, `-(p)`, `a * ((p))`, `a..(p)` → `(p)`, `(p)`, `(q)`, `(p)`, `((p))`, `(p)`, `(p)`), new. Finding 3's members in front of `into` | RH3002-014, RH3002-002 | same | 2: passes. 100 000: **fails**, only the inner `(p)` of `((p))` is reported |
| `PairAroundNonPrimaryContentAsAnOperandInFrontOfIntoIsNotReportedAtAnyDepth` (`select a * (p + b) into`, none), new. The RH3002-014 sentence that spec author 18 reworded | RH3002-014, RH3002-002 | same | passes, both rows |
| `PairInAQueryClauseThatNoIntoFollowsIsReportedAtAnyDepth` (unchanged input) | RH3002-014, RH3002-001 | same | passes, both rows |

Removed: `PairsAtTheStartOfAnElementAndInFrontOfIntoAreReportedInAShallowStatement`. Every case it held is now a `DataRow(2)` cell of the tests above.

Watched failures: five tests fail on the 100 000 row, and on that row only. Each fails on its assertion, and the missing spans are exactly the pairs that the position fallback keeps. None fails on a compile error, an AD0001, or the time bound. Every 2-term row passes, so the spec-derived values agree with the code at ordinary depth. The keep cells pass at 100 000 on the current code, as the position fallback keeps them. After the implementer's change, they are the side of the condition that must stay kept.

- Focused `…Clarity.RH3002`, Release: 544 passed, 5 failed, of 549.
- The deep class with `DOTNET_TieredCompilation=0`: the same 5 fail and 25 pass.
- Architecture tests: 282 passed.

Existing tests whose asserted output the spec change contradicts:
- Updated: `PairAtTheStartOfAnElementIsNotReportedInADeepStatementWhateverItsContent` and `PairInFrontOfIntoIsNotReportedInADeepStatementWhateverItsContent` (replaced, as above). `PairThatDoesNotStartAnElementIsReportedInADeepStatement` asserted the outer `((a))` as kept. Under RH3002-001, RH3002-006, and RH3002-013 it is reported, and that cell moved to `PairDirectlyInsideAPairAtTheStartOfAnElement…`.
- Left: the deep-chain tests in `…AmbiguousShapeTests` (`ParenthesesAtDeepEndOfBinaryChainAreReported` and its siblings). They hold no collection element and no `into`. Found with `rg "Repeat\(|Enumerable.Range|ChainLength|100000|WhateverItsContent|InsufficientExecution"` over the RH3002 test files.
- Left: the `into` cost tests in `…AnalysisCostTests`. At depth 800 the re-parse still runs (handover 12), so the first paragraph of RH3002-014 decides them, and that paragraph's condition did not change.

## Scenarios (bug fix)

Not a bug-fix run.

## Not covered, and why

- **Lambda alone in front of `into`** (`select (y => from q in ys select q) into`): RH3002-003 keeps every pair around a lambda in any position, so this cell cannot tell RH3002-014's lambda arm apart. I test the arm behind an assignment and behind a conditional instead.
- **A range at the start of an element as receiver or operand** (`[(..a).ToString()]`): this is the same RH3002-013 condition as the `with (` receiver and operand cells, read from the content's first token. The `..` side is pinned as an element and through a nested pair.
- **Line endings, comments, and directives in the gap; the code-fix path at depth:** handover 12's reasons still hold. RH3002 is not a layout rule. This change only alters the analyzer's keep decision. Decision 14 dropped the deep code-fix abort.
- **Failure classes:**
  - FC-001 and FC-044: finding 3's members are covered.
  - FC-003: both sides of each new condition are covered at both depths:
    - first token `..` or `with (` against other content, `with` with and without `(`;
    - element start against a pair further in;
    - query at the last token against a query that is closed or in the true branch;
    - each arm of the right edge;
    - primary against non-primary operand content.
  - FC-017: exact span lists.
  - The formatter, rename, trivia, and unsupported-shape classes cannot reach a change in the analyzer's keep decision (as audit 17 also dismissed them).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests"
DOTNET_TieredCompilation=0 scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
```

## Follow-up candidates

_None._
