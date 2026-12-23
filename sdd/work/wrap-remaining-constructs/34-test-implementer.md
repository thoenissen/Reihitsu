Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

Repair round 2, findings 2 and 3 of `32-auditor.md`, for thoenissen/Reihitsu#2229 and thoenissen/Reihitsu#2230 together (the `for` header rule is shared). Expected values come from RH5308-007, RH5111-004, RH5111-006, and FMT-PIPE-024 as committed in 9ba7bc3. The prompt named no intended fix.

## For the spec author: the first example of RH5308-007 marks the wrong operator

Both conditionals in parentheses of that example have their `?` on a line of its own in its column (`b` in column 38, `?` in 42; `b` in 34, `?` in 38; counted from 0), so the analyzer reports the `:` behind `count`, as RH5308-001 states, not the `?` the example marks. `scripts/apply-fix.sh --diagnostics-only RH5308` on the example reports 6,51 and 11,47, which are the two `:`. The test uses the example's code with the `:` marked. Either the marks move to the `:`, or the two lines get another column.

## Tests

New: `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyJoinedConstructTests` (A) and `RH5111AssignmentsMustHaveProperLineBreaksJoinedConstructTests` (B). `ReihitsuFormatterNodeJoinedConstructTests` (C) has two new methods, and its helper now takes a context as well. Everything runs under LF and CRLF.

"Positions" are the three parts of a header, a tuple, and a tuple in a header (A and the assignments of B); the lambdas of B have the three parts and a tuple. One test runs all of them, so a red test names only its first failing position.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `NoFixIsOfferedForABranchInParentheses` (13 constructs, all positions): either branch, both, several pairs, a branch of a branch, a `//` comment, in an argument, an expression-bodied lambda, an index, an array initializer, in front of `switch`; one whose condition keeps its fix | RH5308-007; FC-002, FC-003, FC-016, FC-027 | `GetCodeFixActionsAsync` per diagnostic | 13 red |
| A `NoFixIsOfferedForAnyOperatorOfABranchInParentheses`: the example, a `:`, a conditional without parentheses inside the branch | RH5308-007 | same | 3 red |
| A `FixAllLeavesTheBranchesInParenthesesReported` | RH5308-007, SHARED-FIX-002; FC-008 | `Verify` with marks in the fixed state | 2 red |
| A `FixJoinsAConditionalWithoutAnotherOneAroundIt` (4), `FixJoinsAConditionalThatIsNoBranchInParentheses` (6: condition, argument, operand, cast), all positions | RH5308-004, RH5308-007; FC-003 | fix at one diagnostic, exact text, formatting changes nothing | green |
| A `FixOfTheOutermostConditionalIsOffered` (4: branch with and without parentheses, header and tuple) | RH5308-004, RH5308-007; FC-003 | exact text | green |
| A `FixSpreadsABranchInParenthesesElsewhere` (10: six places outside, four behind braces inside a header or a tuple) | RH5308-004, RH5308-007; FC-003 | exact text, formatting changes nothing | green |
| A `SpecExampleFixIsOfferedForAConditionalThatIsNoBranchInParentheses`; the class's Fix All scenario | RH5308-004, RH5308-007, SHARED-FIX-002 (the scenario: SHARED-FIX-001, SHARED-FIX-002) | `Verify`, one Fix All iteration | green |
| B `FixJoinsAnAssignment` (5 constructs, all positions) | RH5111-004; FC-028 | `VerifyCodeFixWithEndOfLine`, formatting changes nothing | 4 red; `Without a conditional access` green |
| B `FixJoinsAWrappedLink` (4 chain shapes, all positions) | RH5111-004, RH5111-006; FC-028 | same | 4 red |
| B `FixJoinsTheDefaultValueOfALambdaParameter` (3, all positions) | RH5111-004; FC-028 | same | 3 red |
| B `FixJoinsADeclaratorOfAHeader` | RH5111-004 | same | green |
| B `FixJoinsInAnArgumentWhatTheFormatterJoins` (5) | RH5111-004; FC-003 | same | 1 red (`Behind a conditional access, joined`, the shape `33-spec-author.md` reports); 4 green |
| B `FixKeepsTheLineBreaksInsideTheValueElsewhere` (6 places, 3 assignments each) | RH5111-004; FC-003 | same | green |
| B `FixKeepsTheOperatorWrapInTheDefaultValueOfALambdaParameterElsewhere` (3) | RH5111-004; FC-003 | same | green |
| B `SpecExampleConstructsInAHeaderATupleAndAnArgumentAreJoined`; the class's Fix All scenario | RH5111-004, SHARED-FIX-002 (the scenario: SHARED-FIX-001, SHARED-FIX-002) | `Verify`, one Fix All iteration | 3 red |
| C `TargetInAContextIsLaidOutAsTheConstructAroundTheContextDemands` (10: the three parts, tuple, parameter list, argument; an operator chain around a block in a header, a tuple, an index) | FMT-PIPE-024; FC-028 | `FormatNodeInDocumentWithContextAsync` | 10 red |
| C `TargetInAContextOutsideTheseConstructsKeepsItsWrap` (6) | FMT-PIPE-024; FC-003 | same | green |

Now: A and B 77 tests, 33 red (18 in A, 15 in B); C 40 tests, 10 red. The red tests of A fail because a fix is offered or applied; those of B and C differ from the expected text in line breaks and indentation alone.

**Check of the expected values.** In a throwaway worktree outside the repository, with a prototype of both decisions, all of A, B, and C pass, and so do all existing RH5111 and RH5308 classes and the node-level classes of the formatter. So no existing test there asserts the opposite, and I changed none. The prototype corrected no output I had derived from a requirement; it did show mistakes in my fixtures (columns, marks, a missing blank line), which I corrected from the requirements. The worktree is removed.

## Not covered, and why

- One-line property, element-access arguments, case-label pattern, and assigned collection initializer as facts of a context: no caller passes such a node. The RH5111 fix passes a chain, a declaration's statement or member, a parameter list, or an enum; `FluentChainCodeFixHelper`, RH3208, and RH7101 pass a statement, a member, or a type, which stand behind braces wherever a header, a tuple, or a list is around them, so no fact holds for them either (read from the four call sites of `FormatNodeInDocumentWithContextAsync`) (`sdd/policy.md`, *Supported inputs*).
- A chain or a parameter list as the context of a construct that starts a later line of it: `RH5111AssignmentsMustHaveProperLineBreaksLaterLineTests` pins it, green with the prototype.
- A comment or directive around the `=`, or behind an operator of a conditional: withheld as before (RH5111-005, RH5308-005), pinned by the existing classes. In a header, A has the row with a `//` comment.
- Cost, naming, and unsupported-shape classes: no walk per node, symbol, or refused shape changes.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~JoinedConstructTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterNodeJoinedConstructTests"
scripts/test.sh --project architecture
```

The architecture tests pass (367), `EveryRequirementOfAnEnforcedSpecIsCovered` included.

## Follow-up candidates

_None._
