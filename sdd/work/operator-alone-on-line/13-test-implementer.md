Role: test implementer
Commit: 12c0677
Verdict: tests written

Repair round 2: the cases handover 12 names as stated by the spec and not covered by a test. No prompt or handover text named an intended fix. Expected values come from RH5308-004, RH5302-004, FMT-BREAK-017, FMT-BREAK-018, and FMT-PIPE-024; every row passed on its first run, and no expectation was changed.

Each claim was checked against the test projects:

- Branch that is a switch expression or an object initializer on one line, in a `for` header or a tuple: holds. No RH5308 test and no formatter test of the layout-only mode or the joined constructs has one.
- Lone operator of a conditional between braces in a tuple: holds for the input. The spread layout there was pinned only for a conditional in parentheses that is a branch, with its `?` at the end of a line (`…JoinedConstructTests.FixSpreadsABranchInParenthesesElsewhere`, rows for an object initializer, an anonymous object, and a switch arm in a tuple, and for a lambda's block in a header).
- The matching chain for RH5302: not covered. No RH5302 test has a chain between braces in a header or a tuple, lone operator or not.

## Tests

New rows only, in `tests/Reihitsu.Analyzer.Test/Formatting/`; the requirement tags of the methods are unchanged. `L8` = `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests`, `L2` = `RH5302LogicalExpressionsShouldBeFormattedCorrectlyLoneOperatorTests`. Every row runs under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `L8.FixJoinsALoneOperatorWithItsBranch`, row `In a for header, with a switch expression on one line in the true branch` | RH5308-003, RH5308-004, RH5308-008; FC-027 | `VerifyCodeFixWithEndOfLine` | pass |
| same, row `In a for header, with an object initializer on one line in the false branch` | RH5308-003, RH5308-004, RH5308-008; FC-027 | `VerifyCodeFixWithEndOfLine` | pass |
| same, row `In a tuple, with a switch expression on one line in the true branch` | RH5308-003, RH5308-004, RH5308-008; FC-027 | `VerifyCodeFixWithEndOfLine` | pass |
| same, row `In a tuple, with an object initializer on one line in the false branch` | RH5308-003, RH5308-004, RH5308-008; FC-027 | `VerifyCodeFixWithEndOfLine` | pass |
| same, row `In the block of a lambda in a tuple` | RH5308-003, RH5308-004, RH5308-008; FC-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `L2.FixJoinsALoneOperatorWithItsRightOperand`, rows `In the block of a lambda in a tuple`, `In an object initializer in a tuple`, `In an arm of a switch expression in a tuple` | RH5302-004, RH5302-006; FC-003 | `VerifyCodeFixWithEndOfLine` | pass |

## Not covered, and why

- RH5308 between the braces of an object initializer or a switch arm in a tuple: pinned by `FixSpreadsABranchInParenthesesElsewhere`, as above; the lone operator needs one row. RH5302 had no such pin, so it has one row per kind of braces FMT-PIPE-024 names.
- Both rules between braces in a `for` header: the joined-construct fact is one for a header and a tuple. RH5308 in a lambda's block in a header is pinned by the same test.
- A chain with a line break that stays, in a header and a tuple: the formatter layout is pinned by the `d && e && Get(() => { return 1; })` rows of `ReihitsuFormatterNodeJoinedConstructTests`. Handover 12 does not list the one-line switch expression operand of a chain as uncovered, so it is no item here; no test for it was found in the RH5302 classes.
- The deviation handover 12 lists as a follow-up candidate: not part of the worklist.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5302|FullyQualifiedName~RH5308"
scripts/test.sh --project architecture
```

Observed: analyzer 307 passed, 0 failed (the changed `L8` method 26, the changed `L2` method 18); architecture 367 passed, 0 failed.

## Output questions

_None._

## Follow-up candidates

_None._

## Architecture findings

_None._
