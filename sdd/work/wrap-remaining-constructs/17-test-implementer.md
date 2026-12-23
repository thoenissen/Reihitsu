Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

One matrix for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230: both share the mechanism. The prompt named no intended fix.

## Tests

`WrapByWidthIndexTests` is new; `WrapByWidthOperatorTests` changed. Helper everywhere: `AssertRuleResult`, which covers LF and CRLF, the second pass, and every phase run alone. The maximum is 80 for the spec examples and 40 otherwise.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `WrapByWidthIndexTests.SpecExampleOperatorsInAnIndexStayAndACallInItBreaks` | FMT-BREAK-101 | `AssertRuleResult` | red |
| `WrapByWidthIndexTests.SpecExampleOperatorsInAnArgumentOrABlockInsideAnIndexBreak` | FMT-BREAK-101 | `AssertRuleResult` | red |
| `WrapByWidthIndexTests.OperatorDirectlyInAnIndexStays` (22 rows: operator kinds, `?[`, parentheses, unary, `^`, cast, range, `checked`, lambda without braces, nested index, comment, directive) | FMT-BREAK-101; FC-003, FC-016, FC-019, FC-020 | `AssertRuleResult` | 22 red |
| `WrapByWidthIndexTests.OperatorBetweenDelimitersInsideAnIndexBreaks` (7 rows) | FMT-BREAK-101; FC-003 | `AssertRuleResult` | green: the other side of the boundary |
| `WrapByWidthIndexTests.AnotherBreakPointInAnIndexBreaks` (argument list, method chain) | FMT-BREAK-101 | `AssertRuleResult` | 2 red |
| `WrapByWidthIndexTests.ConstructAroundAnIndexBreaks` (5 rows) | FMT-BREAK-101; FC-003 | `AssertRuleResult` | 2 red (the index is still too long), 3 green |
| `WrapByWidthIndexTests.OperatorChainTheAuthorBrokeInAnIndexIsNotCompleted` (3 rows) | FMT-BREAK-101, FMT-BREAK-017 | `AssertRuleResult` | 3 red |
| `WrapByWidthIndexTests.ConditionalExpressionTheAuthorBrokeInAnIndexHasOneBranchPerLine` | FMT-BREAK-101, FMT-BREAK-018 | `AssertRuleResult` | green |
| `WrapByWidthIndexTests.PatternChainTheAuthorBrokeInAnIndexBreaksAtEveryCombinator` | FMT-BREAK-101, FMT-BREAK-017 | `AssertRuleResult` | green |
| `WrapByWidthIndexTests.CallInAConditionalExpressionInAnIndexBreaks` (6 rows, decision 18) | FMT-BREAK-101, FMT-BREAK-018 | `AssertRuleResult` | 5 red; `Second branch` green, as today's code reaches the same output |
| `WrapByWidthOperatorTests.OperatorWithANumberOnTheRightBreaks` (6 rows, answer 13B) | FMT-BREAK-089 | `AssertRuleResult` | green: existing behavior, no test had it |

Focused run: 161 tests, 36 failed, 125 passed. Every failure is a missing exception for the index: the code breaks in front of an operator directly in an index, or breaks that operator instead of the call.

Existing tests that asserted the opposite of FMT-BREAK-101, both rows of `WrapByWidthOperatorTests.OperatorChainBreaksWhereverItStands`:

- `Index with one element`: removed; the same input now stands in `OperatorDirectlyInAnIndexStays` (`One element`).
- `Index with two elements`: removed; the same input now stands there as `Two elements`.

Left as it is: the row `Size of an array` of the same test asserts today's output (`new int[aaaaaaaa⏎+ bbbbbbbbb]`). The question about an array size is open; with answer A this row has to change.

A search of the test projects for an operator behind a line break in an index found no other expectation.

After the first run I corrected four expected values that were my mistakes, each against a requirement and not against the output: the column of `or` in three rows (FMT-INDENT-019: under the `is`), and the brackets of a collection expression over several lines (FMT-BREAK-022: on lines of their own).

## Not covered, and why

- Operators in an array size, a `stackalloc` size, and a fixed buffer's size: the question is open.
- A dictionary initializer's index: pinned by the second spec example.
- A comparison with a number: pinned by `ComparisonWithALiteralOnTheRightStaysBehindItsLeftOperand`.
- A tuple or an interpolated string in an index: nothing in either ever breaks (FMT-BREAK-100, FMT-BREAK-085), whatever stands around them.
- An operator in an element of a list or positional pattern in an index: `16-spec-author.md` derives it from the same cause as a collection expression, which has a row. No separate test.
- The combination of FMT-BREAK-101 with each statement kind and with the `for` header: `WidthConstruct.Create` is the one statement of which constructs break (`sdd/formatter-architecture.md`), so the statement around the index makes no difference.
- Cost (FC-046): the new condition adds no break and no run of the phases. `LongExpressionCostTests.OperatorChainWrappedByWidthGrowsLinearly` and `WrapByWidthNestingCostTests` keep watching operator chains and nesting outside an index; there is no cost test for a long operator chain inside one.
- Code-fix, naming, and unsupported-shape classes: no code fix, symbol, or refused shape is touched.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~WrapByWidthIndexTests|FullyQualifiedName~WrapByWidthOperatorTests"
scripts/test.sh --project architecture
```

The architecture tests pass (367), `EveryRequirementOfAnEnforcedSpecIsCovered` included. `scripts/format.sh` changes neither file.

## Follow-up candidates

_None._
