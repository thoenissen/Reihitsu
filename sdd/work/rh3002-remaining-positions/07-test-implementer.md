Role: test implementer
Commit: 7163408
Verdict: tests written

This round covers decisions 9 and 10 of `00-lead.md`. It is not a repair round. My prompt carried no intended fix, suspected cause, or verdict beyond those two decisions, which the lead took from the spec text. I re-derived both outputs from RH3002-013, RH3002-014, and RH3002-001, and from no production code.

Files:
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests.cs`
- `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests.cs`

## Tests

K = `…AnalysisCostTests`, D = `…DelimitedPositionTests`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| K.KeptPairInFrontOfIntoAroundAQueryBehindNestedRightOperandsIsAnalyzedInLinearTime, **rewritten**: `select (e ?? e ?? … from b in ys select b) into g`. `??` nests to the right without a pair, so the query ends at the content's last token at depth n. The pair is kept, 0 diagnostics | FC-046 (depth of RH3002-014's follow along right operands of a binary operator) | `AssertAnalysisGrowsLinearlyAsync`, 0 diagnostics | passes |
| K.PairInFrontOfIntoAroundAQueryClosedByNestedKeptPairsIsReportedInLinearTime, **new**: the former input of the test above, `select (s + (s + … from b in ys select b)) into g`. RH3002-014: the content's last token closes a pair after the query, so the pair is reported under RH3002-001. 1 diagnostic per size | FC-046 (the other side of RH3002-014's condition at depth, FC-003) | same, 1 diagnostic | passes |
| D.PairAroundABinaryExpressionStartingWithAKeptPairAroundARangeIsReportedAsAnElement, **new**: `List<string> s = [((..a) + b)];` with `string b` becomes `[(..a) + b]` | RH3002-013, RH3002-001 | `Verify(source, fixed)` | passes |

Derivations:
- **Decision 9.** RH3002-014 says: "Other content in front of `into` MUST be reported under RH3002-001, a content whose last token closes a pair … after the query included". Its *Why* says: "A query that a `)` … closes ends there".
  - The old input's content ends with the `)` of the kept pair `(s + … select b)`, so the outer pair is reported. Every inner pair is the right operand of `+` around binary content, and RH3002-002 keeps it, so the total is exactly 1.
  - The old assertion, 0, contradicted the spec, so I changed it.
  - The test name says *kept* and *behind nested right operands*, so I gave it a chain whose right operands carry no pair. The test still measures how deep RH3002-014's check follows. Without the outer pair the query would take in `into`, so the pair stays.
  - The old input, now with 1 diagnostic, moved to its own test, so both sides of the "closes a pair" condition stay measured at depth.
- **Decision 10.** The inner `(..a)` is the left operand of `+` around a range, so RH3002-002 keeps it. Its `(` is not the element's first token, so RH3002-013 does not apply to it.
  - The outer pair's content is a binary expression whose first token is `(`, not `..`, so RH3002-013 does not keep the outer pair. RH3002-001 reports it as an element.
  - `b` is a `string`, so `(..a) + b` compiles as a string concatenation in both the source and the fixed source.

State on this head plus the two changed files: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"` gives 517 passed and 0 failed. `scripts/test.sh --project architecture` gives 282 passed. `scripts/format.sh` formatted 0 of 2 files.

Watching the tests fail:
- The D test would fail on the tree before the implementer's change, because a collection element was not a reported position there. On this head it passes: the implementer's change is already in, and the test pins its output.
- The two K tests are cost guards on this head. Each also asserts its diagnostic count, so a guard that kept the reported pair, or reported the kept one, fails them.

## Not covered, and why

- **A conditional false-branch chain for the K kept-pair test** (`c ? e : c ? e : … query`): the existing assignment-and-lambda K test and the `??` chain already measure the depth of the follow. Every arm of RH3002-014's follow reaches one call site, the whole-root re-parse `ParsesAsWrittenWithoutParentheses` (06-implementer.md, *Policy owners*). One more arm adds no condition.
- **`[((..a) + b)]` with deeper nesting or a CRLF variant:** RH3002 is not a layout rule. Nesting of the reported pair is RH3002-006, which `OnlyPairsWhoseContentStartsWithASpreadOrAWithElementAreKeptAtTheStartOfAnElement` already covers.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002StatementMustNotUseUnnecessaryParenthesesDelimitedPositionTests.PairAroundABinaryExpressionStartingWithAKeptPairAroundARangeIsReportedAsAnElement"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"
```

## Follow-up candidates

_None._
