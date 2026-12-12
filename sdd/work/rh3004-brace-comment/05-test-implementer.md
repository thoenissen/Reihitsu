Role: test implementer
Commit: 61499d8
Verdict: tests written

All new tests are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxBraceCommentTests.cs`. It is a new class on `BatchCodeFixTestsBase<RH3004UseLambdaSyntaxAnalyzer, RH3004UseLambdaSyntaxCodeFixProvider>` with its own Fix All scenario. Expected values come from the RH3004-003 examples, the change doc, and the skeptic's cells 1 to 9 as the lead accepted them (decisions 1 and 2 in `00-lead.md`). None comes from a patched copy of the code. My prompt carried no intended fix or verdict.

Run on `61499d8` (the code is unchanged): 52 test cases, 44 fail and 8 pass. Every failure has the right cause, read from the assertion diff:
- In the positions that are offered today, the fix writes the block body `() =>` / `{` / `return n;` / `} /* c */` where the expression body `() => n /* c */` is expected.
- In the three flip cells, no fix is offered today, so the source stays as written.

No test failed on a compile error, on markup, or on unrelated layout.

## Tests

Every row is a `[DataRow("\n")]`/`[DataRow("\r\n")]` pair unless it is marked "LF only". The base class runs one-pass convergence and re-analysis (`Verify`) in every row.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleCommentBehindTheClosingBraceStandsBehindTheExpressionBodyInEveryPosition` | RH3004-003 (positive example: argument, assignment, conditional, multi-line initializer, `//` with `);` next line, parenthesized, return); FC-030 | `VerifyEachCodeFixWithEndOfLine` | fail (block bodies) |
| `SpecExampleCommentInFrontOfTheClosingBraceOrBehindABlockThatDoesMoreKeepsTheBlockBody` | RH3004-003 (negative example); FC-003 | `VerifyEachCodeFixWithEndOfLine` | pass (must stay) |
| `CommentBehindTheClosingBraceInAnArrowExpressionClauseStandsBehindTheExpressionBody` | RH3004-003; FC-016/FC-027 parent cell | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentBehindTheClosingBraceInAFieldAndAPropertyInitializerStandsBehindTheExpressionBody` | RH3004-003; parent cell | `VerifyEachCodeFixWithEndOfLine` | fail |
| `CommentBehindTheClosingBraceInACompoundAssignmentStandsBehindTheExpressionBody` (`+=`, `??=`) | RH3004-003; parent cell | `VerifyEachCodeFixWithEndOfLine` | fail |
| `CommentBehindTheClosingBraceInAYieldReturnStandsBehindTheExpressionBody` | RH3004-003; parent cell | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentBehindTheClosingBraceInTheFalseBranchOfAConditionalStandsBehindTheExpressionBody` | RH3004-003; parent cell | `VerifyCodeFixWithEndOfLine` | fail |
| `EndOfLineCommentBehindTheClosingBraceInAConditionalBranchKeepsTheNextLineWhereItStood` (`:` on the next line) | RH3004-003; FC-021, FC-030 | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentBehindTheClosingBraceInAnArrayAndACollectionInitializerStandsBehindTheExpressionBody` | RH3004-003; parent cell | `VerifyEachCodeFixWithEndOfLine` | fail |
| `CommentBehindTheClosingBraceInATupleElementStandsBehindTheExpressionBody` | RH3004-003; parent cell | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentBehindTheClosingBraceInALambdaExpressionBodyStandsBehindTheExpressionBody` | RH3004-003; parent cell | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentBehindTheClosingBraceInASwitchExpressionArmStandsBehindTheExpressionBody` | RH3004-003; parent cell | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentBehindTheClosingBraceInsideParenthesesThatAreABinaryOperandStandsBehindTheExpressionBody` (`(delegate … /* c */) + p`) | RH3004-003, RH3004-012; FC-003 (the side of the removed parenthesized-position condition next to the operand tests) | `VerifyCodeFixWithEndOfLine` | fail |
| `WhitespaceInFrontOfACommentBehindTheClosingBraceIsWrittenAsWritten` (four spaces, tab, none) | RH3004-003 ("as written, with the whitespace"); skeptic cell 4 | `VerifyEachCodeFixWithEndOfLine` | fail |
| `TwoCommentsBehindTheClosingBraceStandBehindTheExpressionBody` | RH3004-003; *Trivia in a gap* | `VerifyCodeFixWithEndOfLine` | fail |
| `DocumentationStyleCommentBehindTheClosingBraceStandsBehindTheExpressionBody` (`/** c */`) | RH3004-003; *Trivia in a gap* | `VerifyCodeFixWithEndOfLine` | **pass** (see note below) |
| `DelimitedCommentOverTwoLinesBehindTheClosingBraceStandsBehindTheExpressionBody` | RH3004-003; skeptic cell 5, FC-027 | `VerifyCodeFixWithEndOfLine` | fail |
| `DelimitedCommentWithAHashLineBehindTheClosingBraceDoesNotWithholdTheFix` | RH3004-003, RH3004-008 (the span ends at `}`) | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentOnTheLineAfterTheClosingBraceStaysWhereItStood` | RH3004-003; FC-003 (leading trivia of the next token, skeptic cell 7) | `VerifyCodeFixWithEndOfLine` | pass (must stay) |
| `TabInFrontOfALineOfABlockThatOnlyReturnsAValueWithACommentBehindTheClosingBraceIsFixed` (the change doc's example) | RH3004-003, RH3004-006; skeptic cell 3 | `VerifyCodeFixWithEndOfLine` | fail (no fix offered) |
| `ParameterListCommentOverTwoLinesWithACommentBehindTheClosingBraceIsFixed` | RH3004-003, RH3004-008; skeptic cell 3 | `VerifyCodeFixWithEndOfLine` | fail (no fix offered) |
| `BlockOverTwoLinesInAnInterpolationHoleWithACommentBehindTheClosingBraceIsFixed` | RH3004-003, RH3004-008; skeptic cell 3 | `VerifyCodeFixWithEndOfLine` | fail (no fix offered) |
| `FixWithheldWhereTheExpressionBodyBindsToAnExpressionTreeOverloadWithACommentBehindTheClosingBrace` (LF only) | RH3004-013 | `VerifyNoCodeFixIsOffered` | pass (must stay) |
| `NestedAnonymousMethodWithACommentBehindTheClosingBraceIsFixedWhileTheOuterFixStaysWithheld` (LF only; the outer diagnostic stays, `MarkupMode.Allow`) | RH3004-003; FC-027 nesting, skeptic cell 9 | `Verify` | fail |
| `AnonymousMethodReturnedFromALambdaBlockWithACommentBehindTheClosingBraceStandsBehindTheExpressionBody` | RH3004-003; skeptic cell 9 | `VerifyCodeFixWithEndOfLine` | fail |
| `FixAllWritesEveryCommentBehindTheClosingBraceBehindItsExpressionBodyInOneIteration` | SHARED-FIX-002, RH3004-003; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `FixAllCorrectsEveryDiagnostic` (inherited; scenario `N(delegate … /* a */, delegate … /* b */)`) | SHARED-FIX-001, SHARED-FIX-002 (tags on the base) | `GetFixAllScenario` | fail |

**Note on the `/** */` row.** On the unchanged code, `p = delegate () { return 1; } /** c */;` is already fixed to `p = () => 1 /** c */;`. `scripts/apply-fix.sh RH3004` confirms this under LF and CRLF. The same probe showed that `/** d */` in front of `}` keeps the block body. So this cell already has answer A's output today, while `/* */` and `//` do not. The test pins that output so the change keeps it. This is an observation, not a diagnosis.

## Scenarios (bug fix)

_N/A._ This is a behavior change. The intake reproduction is in `00-lead.md`.

## Not covered, and why

- **Operand positions** (cast, binary, `??`, `!`, with `/* */`, `/** */`, or `//` behind `}`): already pinned by `RH3004UseLambdaSyntaxOperandTests` (`SpecExampleCommentBehindTheClosingBraceOfAnOperandThatOnlyReturnsAValue` and its CRLF twin, `CommentBehindTheClosingBraceOfARightOperandAndANullForgivingOperandThatOnlyReturnAValue`, `EndOfLineCommentBehindTheClosingBraceOfALeftOperandThatOnlyReturnsAValue`, and the `/** c */` case near line 1569). The outputs stay the same, so I wrote no new test (coverage-first). They run green on this head.
- **Existing tests that assert a changed output:** none. `rg '\}\s*/[*/]' tests/Reihitsu.Analyzer.Test/Clarity/RH3004*.cs` finds only operand-position fixtures. No other test project applies the RH3004 fix. Nothing was changed or left in a stale state.
- **Directive in the `}`'s trailing trivia** (*Trivia in a gap*, FC-005, FC-020): no input reaches it. Trailing trivia ends at the first line break, and a directive must start its own line. A directive on the line after `}` is the leading trivia of the next token. The fix does not touch that token, and RH3004-009 and the existing directive tests cover directives inside the anonymous method.
- **Documentation mode** (FC-040): this is no declared shape. `/** */` behind `}` is trailing trivia, which the parser never attaches to a member, so the mode has no reader here. I added one `/** */` row and no per-mode rows.
- **Attribute argument and interpolation parents:** an anonymous method cannot be an attribute argument (it is not a constant), so that parent is unreachable. The interpolation parent is covered by the flip cell `BlockOverTwoLinesInAnInterpolationHole…`.
- **Formatter idempotency and parity** (`AssertFormattingChangesNothing`): no formatter phase changes. The positive spec output holds FMT-UNSUP-017's shape (a comment in front of a statement's `;`), so the formatter refuses the whole file. An "unchanged" assertion would pass without showing anything, so I wrote none. `FormatterSelfHostingTests` covers repository stability.
- **FC-031** (XML summaries of `GetExpressionBody` and `CreateLambdaExpression`): no test can check this. It is for the implementer and the auditor.
- **FC-046 cost:** the change removes a condition and adds no walk.
- **Not reachable from this change:** FC-006 (the expression text is the original return expression), FC-018 and FC-036 (no rename), FC-022 and FC-023 (literals and identifiers are untouched), FC-024 and FC-025 (no member rewrite), FC-026 (one token per anonymous method; Fix All with two on one line is covered), FC-029, FC-038 to FC-043 (no shape declared), FC-044 and FC-045 (the binding check reads the binder; one RH3004-013 test is kept for the body flip), and the matrices *Documentation-comment ownership*, *Picking the last element*, *Converted type*, *Ordering moves*, and *Anchor token*.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxBraceCommentTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxOperandTests"
```

## Follow-up candidates

_None._ The `/** */` observation above sits inside this run's scope. The change makes it the same as `/* */` and `//`, so it is no out-of-scope find.
