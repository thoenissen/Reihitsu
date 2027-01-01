Role: test implementer
Commit: de2839d (the tree this round started from)
Verdict: tests written

Repair round 3, worklist item 2. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Tests

Class names are shortened: `CodeFixTests`, `WithheldFixTests`, and `AnalysisCostTests` stand for `RH5309PatternCombinatorsShouldBeFormattedCorrectly…`. Every test but the cost tests checks LF and CRLF; the cost tests measure under both.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `WithheldFixTests.SpecExampleTestedExpressionTheFormatterWritesOnSeveralLinesWithholdsTheFix` | RH5309-008 | `VerifyNoCodeFixIsOffered` | red: a fix is offered |
| `WithheldFixTests.TestedExpressionTheFormatterWritesOnSeveralLinesWithholdsTheFix` (24 rows, each with a combinator that ends its line and one that starts a line in a wrong column) | RH5309-008 | `VerifyNoCodeFixIsOffered` | red, every row: a fix is offered |
| `WithheldFixTests.TestedExpressionTheFormatterWritesOnSeveralLinesWithholdsTheFixOfAJoinedChain` (tuple, `for` header; decision 17) | RH5309-008 | `VerifyNoCodeFixIsOffered` | red, both rows: a fix is offered |
| `WithheldFixTests.FixAllLeavesAChainWhoseFixIsWithheld` (a withheld chain between two offered ones) | RH5309-008, SHARED-FIX-002 | `Verify` with markup in the fixed state | red: the middle chain is changed |
| `WithheldFixTests.TestedExpressionTheFormatterLeavesOnItsLineDoesNotWithholdTheFix` (24 rows, each with both kinds of misplacement; one line is longer than 150 characters) | RH5309-008 | `VerifyFixAllInOneIterationWithEndOfLine` | green, the boundary |
| `CodeFixTests.SpecExampleFixIsOfferedBehindATestedExpressionThatStaysOnItsLine` | RH5309-008 | `VerifyFixAllInOneIterationWithEndOfLine` | green |
| `CodeFixTests.SpecExampleFixIsOfferedForAChainInParenthesesBehindAnIsThatWouldNotKeepItsColumn` | RH5309-008 | `VerifyFixAllInOneIterationWithEndOfLine` | green |
| `CodeFixTests.SpecExampleFixKeepsAnOpeningDelimiterOnTheLineOfTheIs` (decision 15) | RH5309-006 | `VerifyFixAllInOneIterationWithEndOfLine` | green |
| `CodeFixTests.FixKeepsAnOpeningDelimiterOnItsOwnLine` (brace, parenthesis; the sentence of RH5309-006 without an example) | RH5309-006 | `VerifyFixAllInOneIterationWithEndOfLine` | green |
| `AnalysisCostTests.WrappedChainsInOneConditionAreCheckedInLinearTime` (decision 14) | FC-046 | `LinearCostVerifier` | red in both of 2 runs: ratio 36, bound 20 |
| `AnalysisCostTests.ChainsNextToMultiLinePatternsInOneConditionInATupleAreCheckedInLinearTime` | FC-046 | `LinearCostVerifier` | red in both of 2 runs: ratio 33, bound 20 |

- The two spec-example tests for the offered fix replace `SpecExampleFixIsOfferedForAnIsOnTheLineItsTestedExpressionStartsOn`, whose two statements both stay covered; the spec now shows them in separate examples.
- The withheld rows hold every *Fail* member of finding 1, the offered rows with the spec example every *Hold* member. Added rows beyond that list, withheld: a member access on an object initializer, an object initializer in a collection expression, a `switch` expression in an interpolation, a query in a call chain. Offered: an object creation without an initializer, nested arrays, a property pattern or a chain on one line in parentheses.
- Which side a row belongs to was read from `scripts/format.sh` on the unchanged formatter, as RH5309-008 defines it by the formatter's layout. The expected text of an offered row is computed from RH5309-002: the combinator stands in the column of the `is`.
- The tuple input of the second cost test holds combinators that are not reported only because of the tuple, so the joined-construct fact decides there for every chain.
- `FixAllLeavesAChainWhoseFixIsWithheld` was checked once, temporarily, with an `is` below as written in the middle chain, which the code of today withholds: green. So its iteration counts and its markup are right.

## Not covered, and why

- The withheld example with the `is` below as written: unchanged, pinned by `WithheldFixTests.SpecExampleIsBelowTheStartOfItsTestedExpressionWithholdsTheFix`.
- A chain whose own pattern the formatter spreads while the `is` stays on its line (fix offered): pinned by `CodeFixTests.SpecExampleFixFormatsTheCodeInsideThePatterns` and `FixAllLaysOutNestedChainsAndTwoChainsOnOneLine`.
- Comments and directives in the tested expression: RH5309-007 and SHARED-FIX-017 decide them and are pinned in `WithheldFixTests`; no condition on them changes.
- The pair in the change doc's new entry for RH5309-008 repeats the spec's inputs, apart from the example with the `is` below as written, which is pinned.
- Formatter output: no formatter behavior changes.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5309"`: 30 failed (the red rows above), 273 passed; 0 warnings.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5309"`: 2 failed (the two new ones), 6 passed.
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.

## Follow-up candidates

_None._
