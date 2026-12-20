Role: test implementer
Commit: a4ea9ef
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict, so there was nothing to ignore. Expected values come from the FMT-BREAK-026 and RH5110-003 examples and text at a4ea9ef. Where no example shows a cell, the expected value comes from the requirement text, and the columns of unchanged parts come from `main`'s output for the same fixture (`scripts/format.sh` on `/tmp/ti/`, `/tmp/ti3/`). Every new or changed test fails on the unchanged code, and every failure differs only at the arrow gaps or in the layout that follows from them (checked with a diff of each failure's expected against actual). A test that pins unchanged behavior passes.

## Tests

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/MemberArrowJoinTests.cs` (helper: `FormatterTestsBase.AssertRuleResult`, which checks LF, CRLF, a second pass, and per-phase stability):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleArrowOfAnAsyncMemberReturningAnAliasJoinsTheParameterList` | FMT-BREAK-026 | AssertRuleResult | fail |
| `SpecExampleLineBreakInsideTheExpressionStays` | FMT-BREAK-026; FC-027 | AssertRuleResult | fail |
| `SpecExampleArrowOfAMemberKeptForAConditionalGroupJoinsInTheCompiledBranch` (method, ctor, finalizer, operator, conversion operator; disabled branch unchanged) | FMT-BREAK-026; FC-025 | AssertRuleResult | fail |
| `SpecExampleArrowBehindAHeadThatSpansLines` (input and output are class constants, because the method would exceed RH2008's limit) | FMT-BREAK-026 | AssertRuleResult | fail |
| `ArrowOfAnAsyncMethodJoinsTheParameterList` × 8 rows: custom task type, generic custom task type, alias of `ValueTask<int>` with both gaps, `T?`, blank line behind the arrow, blank lines on both sides, modifiers, generic method without a clause | FMT-BREAK-026; FC-025, FC-003 | AssertRuleResult | fail |
| `ArrowOfAnAsyncLocalFunctionJoinsInEveryEnclosingScope` × 4 rows: `static` local function, inside a local function, in a lambda's block, in an accessor's block | FMT-BREAK-026; FC-027 | AssertRuleResult | fail |
| `ArrowOfAnAsyncMethodInAnExtensionBlockJoins` | FMT-BREAK-026; FC-024 | AssertRuleResult | fail |
| `ArrowJoinsTheClosingParenthesisOfAParameterListOverSeveralLines` × 2 rows: blank line in front of the arrow, expression below the arrow | FMT-BREAK-026; FC-003 | AssertRuleResult | fail |
| `ArrowStartsALineBehindTheLastConstraintClause` × 5 rows: two clauses, a `new()` constraint ending in `)`, a generic type constraint ending in `>`, a clause behind a wrapped parameter list, a local function with a blank line behind the arrow | FMT-BREAK-026; FC-002, FC-003 | AssertRuleResult | fail |
| `LaidOutArrowsOfKeptMembersStay` (arrow below a clause, arrow behind a wrapped list's `)`, one-line member) | FMT-BREAK-026; stable valid code | AssertRuleResult (no expected) | pass |
| `ExpressionOverSeveralLinesBehindAnArrowBelowAConstraintClause` (`??` continuation at the `_first` column + 4, as in the spec's `??` example) | FMT-BREAK-026; FC-027 | AssertRuleResult | fail |
| `MultiLineExpressionsBehindAJoinedArrowAreLaidOutFromTheJoinedLine` (a lambda block under the lambda's `(`, and switch braces under the governing expression, as a property's arrow lays them out on `main`) | FMT-BREAK-026; FC-027 | AssertRuleResult | fail |
| `ArrowStartsALineBehindAConstructorInitializer` (`: this(1,⏎2) => …` and `: base() =>⏎…`) | FMT-BREAK-026; FC-003 | AssertRuleResult | fail |
| `ArrowOfALocalFunctionAndOfAnIfBranchKeptForAConditionalGroupJoins` (local function in a group; `#if !DEBUG` as the compiled branch) | FMT-BREAK-026; FC-025 | AssertRuleResult | fail |
| `ArrowBehindAConstraintClauseInANonVerbatimInterpolationKeepsItsLineInCSharp10` | FMT-BREAK-044 | AssertRuleResult (no expected, C# 10) | pass |
| `JoinAppliesInANodeLevelRoot` (`FormatNode` of the method, LF and CRLF) | FMT-BREAK-026; FC-028 | `ReihitsuFormatter.FormatNode` | fail |

Changed and new tests in `tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeAroundTheClausesTests.cs`. All of them run under LF and CRLF, and `Verify` covers one-pass convergence:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleOfAnArrowOnTheClausesLineStartsALineBelowTheClause`. Renamed from `VerifySpecificationExampleOfAnExpressionBodyBehindTheClauseIsKept`; the expected `M` and `L` now have the arrow below the clause | RH5110-003 | VerifyEachCodeFixWithEndOfLine | fail |
| `VerifyFixKeepsAnExpressionBodyOnALaterLineAndPlacesItsArrow`. The spec example's `O` was added (a lone arrow, expression below it). `M` and `N` were already expected as the spec now states | RH5110-003 | VerifyEachCodeFixWithEndOfLine | fail (only `O`) |
| `VerifySpecificationExampleOfAnExpressionBodyThatKeepsItsLinesMovesWithTheClause`. The expected value is now `where T : class⏎        => Foo(1,⏎               2);` | RH5110-003 | VerifyCodeFixWithEndOfLine | fail |
| `GetFixAllScenario` (`FixAllCorrectsEveryDiagnostic`). `N` is now expected with its arrow below the clause | RH5110-003 (scenario, untagged) | BatchCodeFixTestsBase | fail |
| `VerifyFixRemovesABlankLineInFrontOfTheArrow` (new; the skeptic's `e_blank_line`) | RH5110-003 | VerifyCodeFixWithEndOfLine | fail |
| `VerifyFixPlacesAnArrowAtTheEndOfTheClausesLineBelowTheClause` (new; `int M<U>() where U : class =>⏎1+2;` and the async alias `N`) | RH5110-003 | VerifyEachCodeFixWithEndOfLine | fail |
| `VerifyFixKeepsTheOffsetOfALaterLineToTheFirstTokenOfAnExpressionBehindALoneArrow` (new; `Foo` moves from column 8 to 11, `2);` from 12 to 15) | RH5110-003; FC-027 | VerifyCodeFixWithEndOfLine | fail |

Two expected values come from the requirement text, not from an example. The lead may want to check that they raise no output question:
- **`VerifyFixPlacesAnArrowAtTheEndOfTheClausesLineBelowTheClause`, member `M`.** Today the fix gives a block body there, because the part could not keep its lines. RH5110-003 now says the expression's first token joins the arrow's line "wherever the `=>` and the expression were written — on the clause's line, …", so `1+2` has no later line and stays an expression body: `where U : class⏎        => 1+2;`.
- **`VerifyFixKeepsTheOffsetOfALaterLineToTheFirstTokenOfAnExpressionBehindALoneArrow`.** RH5110-003 says "The later lines of that code keep their offset to its first token, so … an expression with its first token." 04-spec-author.md said the implementer "may build it either way". The two readings give different columns for `2);` (15 against 12). I took the normative sentence.

## Scenarios (bug fix)

_N/A_ — behavior change.

## Existing tests that assert a changed output

I searched with `rg` for every line that starts with `=>` in a test string, for every `) =>` at a line end, for `where … =>` and `: this/base(…) =>`, and for conditional groups around an arrow, in the Formatter, Analyzer, CLI, and Playground test projects.
- **Changed:** the four RH5110 tests above.
- **Left unchanged, each checked:**
  - `VerifySpecificationExampleOfAnExpressionBodyThatCannotKeepItsLinesIsLaidOut`. Its fallback to a block body still holds by the spec's own numbers.
  - `VerifyNoFixIsOfferedForACommentInFrontOfTheArrow*`. The fix is withheld, so there is no fix result.
  - RH3202 chained-member tests: `int P()⏎=> 1;` lies outside the fixed node (FC-030).
  - RH5303 `Create()⏎=> new()`. It lies outside the fix's target.
  - `StatementSemicolonJoinTests`, `EndOfLineWhitespaceOwnerTests`, `ConstructorInitializerColonJoinTests`, and `NonVerbatimInterpolationLineBreakTests`: these members are converted to block bodies.
  - `AsyncUnknownTaskTypeExpressionBodyTests`: already on one line.
  - The CLI hidden-code tests and the precheck, RH5040, RH3203, and RH3208 tests: unsupported input, or analyzer-only.

## Not covered, and why

- **Trivia in a gap (FC-004, FC-005, FC-019 to FC-021).** Every cell is a refusal (FMT-UNSUP-012/013), pinned per member kind: `UnsupportedExpressionBodyArrowLeadingCommentTests` (method, local function, constructor with an initializer, finalizer, operators, constraint clauses, `#pragma`/`#if`/`#region`, groups around a clause), `UnsupportedExpressionBodyArrowCommentTests`, `ExpressionBodyArrowCommentTests`, `UnsupportedRegionInsideMemberTests`, and `CliHiddenCodeEndToEndTests`. No member kind is left out, so there is no new test.
- **Property, indexer, and accessor arrows.** Pinned by `AccessorArrowJoinTests`, `LineBreakRequirementTests` (FMT-BREAK-026 example), and the RH5401/RH5419 tests. The text for them is unchanged.
- **One-line async alias members stay (stable side).** Pinned by `AsyncUnknownTaskTypeExpressionBodyTests`.
- **FC-013 / SHARED-DIAG-010.** The skeptic ran 12 layout rules over the After blocks: 0 diagnostics, LF and CRLF. No layout rule reports the arrow of these members (change doc). RH5110 reads the `where` column, which the change does not move. So no `VerifyFormatter` parity test.
- **FC-028 for code fixes.** No code fix passes such a member to `FormatNode` (skeptic). The public `FormatNode` is covered by `JoinAppliesInANodeLevelRoot`.
- **RH5110 Fix All (FC-008).** Covered by the updated `GetFixAllScenario`, which has two diagnostics, one with an expression body.
- **Other code fixes (RH5404, RH5417, RH5403, RH5111, chain fixes, RH3202/3203/3208, RH5401/5419).** The skeptic's table shows their result does not change.
- **FC-038 to FC-043.** Nothing is declared unsupported (answer 5A).
- **FC-018 and FC-036 (renames), FC-045, FC-046, and the ordering and tab matrices.** The change does not reach them.
- **FC-031.** This is the implementer's to check.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/async-arrow-join/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.LineBreaks.MemberArrowJoinTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/async-arrow-join/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
```

Results on the unchanged code:
- Formatter class: 29 failed, 2 passed (`LaidOutArrowsOfKeptMembersStay`, `ArrowBehindAConstraintClauseInANonVerbatimInterpolationKeepsItsLineInCSharp10`).
- RH5110 classes: 13 failed (the 7 tests above, LF and CRLF, plus Fix All), 289 passed.
- Neighbours `AsyncUnknownTaskTypeExpressionBodyTests|AccessorArrowJoinTests|NonVerbatimInterpolationLineBreakTests|ExpressionBodyDirectiveGuardTests`: 127 passed.
- `scripts/test.sh --project architecture`: 331 passed.

## Follow-up candidates

_None._
