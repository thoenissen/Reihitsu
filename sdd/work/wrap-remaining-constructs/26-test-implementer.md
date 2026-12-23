Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

Repair round 1, finding 1 of `24-auditor.md`, for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230 together. Expected values come from answer 15A and from FMT-BREAK-099 as committed in 3dfad7d. The prompt named no intended fix.

## Tests

`ForHeaderStackedConstructTests` is new; `ReihitsuFormatterNodeJoinedConstructTests` has 8 more rows. `AssertRuleResult` covers LF and CRLF, the second pass, and every phase run alone. "Two layouts" means that the header is written once on one line and once with the construct joined around the laid-out braces, which is what the second run writes today; the second pass covers the stacked layout as an input.

| Test (`ForHeaderStackedConstructTests` unless named) | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ExampleIsStackedWhateverLayoutItIsWrittenIn` (the three inputs of 15A, each on one line and stacked in part) | FMT-BREAK-099, FMT-BREAK-077, FMT-PIPE-004; FC-010 | `AssertRuleResult`, 80 | 6 red |
| `ChainsAroundAStatementOverTheDefaultMaximumAreStacked` (counterexample A, two layouts) | FMT-BREAK-099, FMT-PIPE-004; FC-010 | same, 150 | 2 red |
| `SpecExampleAMethodChainAndAnArrayAroundABlockAreStacked` | FMT-BREAK-099 | same, 80 | red |
| `SpecExampleOnlyBreakPointsOfAForHeaderAreStacked` | FMT-BREAK-099, FMT-BREAK-090, FMT-BREAK-100, FMT-BREAK-101 | same, 80 | red |
| `SpecExampleALineBreakNextToACommentLaysTheHeaderOutAgain` (also with the break behind the comment written by the author) | FMT-BREAK-099, FMT-BREAK-077; FC-010 | same, 80 | red |
| `HeaderIsLaidOutAgainAfterALineBreakNextToAComment` (3 rows: a later list that fits after the break, in two parts, and one that does not) | FMT-BREAK-099, FMT-PIPE-042; FC-003, FC-010 | same, 60 | 2 red, 1 green |
| `OperatorChainAroundCodeBetweenBracesIsStacked` (3 parts × 8 kinds of code, one with a statement that is too long; two layouts) | FMT-BREAK-099, FMT-BREAK-089; FC-016, FC-027 | same | 24 red |
| `MethodChainAroundCodeBetweenBracesIsStacked` (same) | FMT-BREAK-099, FMT-BREAK-082 | same | 24 red |
| `ArrayInitializerAroundCodeBetweenBracesIsStacked` (same) | FMT-BREAK-099, FMT-BREAK-095 | same | 24 red |
| `AnotherConstructAroundCodeBetweenBracesIsStacked` (argument list, collection expression, `? :`, tuple; 3 parts) | FMT-BREAK-099 | same | green: they hold already |
| `ConstructWithACommentThatKeepsALineBreakIsStacked` (3 parts × 13 constructs and gaps) | FMT-BREAK-099, FMT-BREAK-001; FC-019, FC-021 | same | 33 red; the 6 of the method chain with a comment in front of a link are green (SHARED-CHAIN-005) |
| `ConstructWithACommentOnALineThatIsTooLongIsStacked` (3 parts × 8) | FMT-BREAK-099, FMT-BREAK-077, FMT-PIPE-004; FC-010 | same, 40 | 10 red; 14 green: the rest of the line is too long as well, or the construct holds already |
| `AnotherConstructWithACommentThatKeepsALineBreakIsStacked` (5 constructs, 3 parts) | FMT-BREAK-099, FMT-BREAK-001 | same | green |
| `ConstructWithACommentOnItsLineStaysOnOneLine` (3 constructs, 3 parts) | FMT-BREAK-099; FC-003 | same | green |
| `ConstructAroundAnotherLineBreakThatStaysIsStacked` (6 rows: disabled text, a string in an operator chain, a method chain, a pattern chain, and an array, a comment over two lines) | FMT-BREAK-099, FMT-BREAK-092; FC-020, FC-022 | same | 6 red |
| `OperatorChainOfEveryRankIsStacked` (10 rows, `a < Get(…{ }…)` and `Get(…{ }…) - 1` among them) | FMT-BREAK-099, FMT-BREAK-089 | same | 10 red |
| `NestedConstructAroundCodeBetweenBracesIsStacked` (21 rows: in the lists of other constructs, in each other, in a tuple, in an interpolation, behind an initializer in the root, around a nested `? :`) | FMT-BREAK-099; FC-027 | same | 20 red; `Constructs beside the code between braces` green: the other side |
| `ArrayInitializerOfADeclarationIsStacked` | FMT-BREAK-099, FMT-BREAK-046 | same | red |
| `GapThatIsNoBreakPointStaysOnItsLine` (10 rows: 12A, 14A, a comparison with `0`, a chain with one call; the constructs around them) | FMT-BREAK-099, FMT-BREAK-101, FMT-BREAK-090, FMT-BREAK-082; FC-003 | same | 4 red (what is stacked beside such a gap), 6 green |
| `ConstructThatIsNoBreakPointKeepsTheLineBreakOfItsComment` (index, size, chain with one call) | FMT-BREAK-099, FMT-BREAK-101, SHARED-CHAIN-005 | same | green |
| `OperatorChainInAnInterpolationWithoutLineBreaksIsNotStacked` (C# 10) | FMT-BREAK-099, FMT-BREAK-044 | same | green |
| `ConstructThatCanStandOnOneLineIsJoinedBesideAnotherPart`, `CommentBehindAConstructDoesNotStackIt` | FMT-BREAK-099; FC-003 | same | green |
| `ConstructBetweenTheBracesKeepsItsLineBreaks` (4 rows) | FMT-BREAK-099; FC-003 | same | green |
| `ConstructIsStackedWithoutAMaximumLineLength` | FMT-BREAK-099 | same, no maximum | 2 red |
| `ConstructOutsideAForHeaderIsNotStacked` (10 rows: `if`, `while`, `foreach`, the body of a `for`) | FMT-BREAK-099, FMT-BREAK-077; FC-003 | same | green |
| `ReihitsuFormatterNodeJoinedConstructTests.TargetInAForHeaderOrATupleIsJoined` (5 new rows: the three constructs, a chain in a tuple in a header, a chain in an argument in an index) | FMT-PIPE-024, FMT-BREAK-099, FMT-BREAK-100; FC-028 | `FormatNodeInDocumentAsync` | 5 red |
| `ReihitsuFormatterNodeJoinedConstructTests.TargetBehindBracesOrInAnotherConstructKeepsItsWrap` (3 new rows: a chain in a tuple outside a header, directly in an index, directly in a size) | FMT-PIPE-024; FC-003 | same | green |

Focused run, with `ForHeaderLayoutTests`: 322 tests, 176 failed, 146 passed. Each of the 172 failures that print both texts differs from the expected text in whitespace alone, and the failing tests are the ones marked red above. `ForHeaderLayoutTests` stays green, so no existing test asserts the opposite of the new text.

Two expected values were wrong at first and corrected: a comment on a line of its own needs a blank line in front of it (FMT-BLANK-011). As a check of my columns, I formatted most of the expected layouts as the value of a declaration or in an `if` header, where an authored wrap stays; none of them changed.

**What rests on which decision.** The rows with a string, a nested `? :`, a directive, a pattern chain, or a tuple rest on decision 20, those of the break next to a comment on decision 21, the others on answer 15A.

## Not covered, and why

- A comment between `new[]` and the `{` of an array initializer in a header: it keeps a line break inside the creation, but not inside the initializer. FMT-BREAK-099 speaks of the line breaks between the first and the last token of the break point, which FMT-BREAK-095 calls the initializer, so the array would stay on one line below the comment; I found no requirement that says so for this gap, and wrote no test.
- A `/* */` that starts a line in front of an operator (`a⏎/* c */ && b && d`): FMT-BREAK-001 keeps the line break, but I did not find which column the operator behind the comment gets.
- An array whose elements are array creations over several lines, in a header (`25-spec-author.md` names FMT-BREAK-046 against FMT-BREAK-099): the rule for every element is the one the other array rows check.
- Base lists and constructs in attributes: neither can stand in a header.
- Cost (FC-046): a header with many comments repeats the layout once per comment at most (FMT-PIPE-042). There is no code yet to measure, so whether that needs a cost test is open for the implementer and the auditor.
- Code-fix, naming, and unsupported-shape classes: the change touches no fix of its own, symbol, or refused shape; a fix that formats part of a header is covered by the node-level rows.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ForHeaderStackedConstructTests|FullyQualifiedName~ReihitsuFormatterNodeJoinedConstructTests|FullyQualifiedName~ForHeaderLayoutTests"
scripts/test.sh --project architecture
```

The architecture tests pass (367). The build servers my runs started are stopped; those of the spec author (`SQUAD_ROLE=spec-author`) still run, and I left them.

## Follow-up candidates

_None._
