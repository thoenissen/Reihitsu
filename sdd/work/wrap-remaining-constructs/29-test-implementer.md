Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

Repair round 1, decisions 22 and 23, for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230 together. The production code is 5f0bbed; the prompt named no intended fix. The cases for decision 23 are the two shapes `27-implementer.md` names.

## Tests

All in `ForHeaderStackedConstructTests`. `AssertRuleResult` covers LF and CRLF, the second pass, and every phase run alone. "Before" is the production code of bcff810, the parent of 5f0bbed, run in a separate worktree with this test file.

| Test | Requirement / failure class | Helper | Now | Before 5f0bbed |
|---|---|---|---|---|
| `ConstructThatEndsWithAStringOverSeveralLinesIsStackedForAnInterpolatedOne`, interpolated: comparison, comparison with a hole in the string, comparison in an `&&` chain, pattern chain | FMT-BREAK-099; FC-003, FC-022 | `AssertRuleResult` | green | 4 red: the construct stayed on its line |
| Same, interpolated: conditional expression | FMT-BREAK-099 | same | green | green |
| Same, plain string: comparison, comparison in an `&&` chain, pattern chain | FMT-BREAK-099; FC-003 | same | green | green |
| `ConditionalExpressionThatEndsWithAPlainStringOverSeveralLinesIsSpread` | FMT-BREAK-018 | same | green | green |
| `HeaderIsLaidOutAgainAfterAPhaseStartsALineBehindAComment`, `new[] /* c */ { … }`: the initializer fits below the comment; a list in the next initializer fits | FMT-BREAK-099, FMT-PIPE-042; FC-010 | same, 60 | green | 2 red: the array and the list stayed stacked |
| Same, `is ( /* c */ … or … )`: the chain fits below the comment | FMT-BREAK-099, FMT-PIPE-042; FC-010 | same, 60 | green | red: the chain stayed stacked |
| Same, the other side: the array, and the chain, still too long below the comment | FMT-BREAK-099, FMT-PIPE-042; FC-003 | same, 60 | green | 2 green |

Each row of the last test runs twice, with the header on one line and with the line break behind the comment written by the author; both give the same output.

Expected values were written before the first run. One was wrong and is corrected: I expected `a ? d : @"b⏎c"` to stay on its line like the other constructs that end with a plain string. The code puts `?` and `:` on lines of their own, before 5f0bbed too, and FMT-BREAK-018 demands it: a conditional expression that spans several lines is spread. It has a test of its own under that requirement.

The array that fits stays on one line below its comment because the break stands in front of the initializer, not inside it, and FMT-BREAK-046 breaks nothing inside an initializer on one line. This closes the first gap of `26-test-implementer.md`.

## For the spec author

The uncommitted text of FMT-BREAK-099 I read in the tree says that a construct that ends with a plain string over several lines "is not stacked because of it". For a conditional expression FMT-BREAK-018 spreads it nonetheless. The two do not contradict each other when the sentence is read as being about FMT-BREAK-099 alone, but the text does not name this case.

## Not covered, and why

- Raw strings, plain and interpolated: decision 22 rests on the number of tokens, which is the same as for the verbatim forms; no new cell of the change.
- The three parts of a header for each case: the existing tests of the class cover the parts.
- Method chains and array initializers: they end with `)`, a name, or `}`, never with a string.
- A comment between `new int[…]` or `stackalloc` forms and `{`: the prompt and decision 23 name `new[]`; not tested.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ForHeaderStackedConstructTests"
scripts/test.sh --project architecture
```

Results: 247 passed; 367 passed. On the production code before 5f0bbed, the 14 new cases give 7 failed and 7 passed.

## Follow-up candidates

_None._
