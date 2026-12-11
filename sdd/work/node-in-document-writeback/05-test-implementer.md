Role: test implementer
Commit: 009dda3
Verdict: tests written

Behavior-change lane. The tests come from FMT-PIPE-036, from the changed FMT-PIPE-023 example, and from the RH5403-003 examples and prose in the spec diff of e141ba4. They also cover the change doc `sdd/changes/2026-12/else-if-target-under-else.md` (Accepted) and the candidate inputs in `03-skeptic.md`, all read against the maintainer's answers and decisions 9 and 10 in `00-lead.md`. Expected values come from the spec examples and requirement text. Where an output is kept, the value is the one the spec states (today's output). My prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

All results below were run on 009dda3 plus these test edits, with production code unchanged. Results:
- `RH5403StatementMustNotBeOnSingleLineAnalyzerTests`: 15 new tests fail under LF and CRLF (30 rows), 7 new tests pass, and every earlier test passes (112 passed).
- `ReihitsuFormatterDetachedRootTests`: 3 tests fail (the two updated tests and one new test), and 32 pass.
- `--project architecture`: 282 passed. `EveryRequirementOfAnEnforcedSpecIsCovered` now finds FMT-PIPE-036 covered.

Every failure is the brace and body column FMT-PIPE-036 changes. In each, today's output puts the braces under the `if` keyword (columns 13, 15, 21, 24, 32 and so on) where the test expects the line-start column. No test fails on a compile error, a missing helper, or unrelated layout.

## Tests

File A: `tests/Reihitsu.Analyzer.Test/Formatting/RH5403StatementMustNotBeOnSingleLineAnalyzerTests.cs`. Every A test has LF and CRLF DataRows and uses `VerifyCodeFixWithEndOfLine`. That helper runs the markup verifier: one pass, Fix All, re-analysis with no RH5403 left. It then applies the fix once to the raw text and compares byte for byte, line endings included.

File F: `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterDetachedRootTests.cs`. Every F test uses `AssertFormatsTarget`, which runs `FormatNodeInDocumentAsync`. Each one covers LF and CRLF, with a space and with a tab in the target, plus a second pass.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `FixOfTheBlockOfAnElseIfPutsTheBracesUnderTheElse` (spec example; `AssertFormattingChangesNothing` on the result) | FMT-PIPE-036, RH5403-003, SHARED-FIX-007 | VerifyCodeFixWithEndOfLine | fails (13 vs 8) |
| A `FixOfAnElseIfWithItsOwnElsePutsTheTrailingElseUnderTheFirstElse` (b_chain, 2 diagnostics, one fix clears both; formatter-clean) | FMT-PIPE-036, SHARED-FIX-007; FC-008 | VerifyCodeFixWithEndOfLine | fails |
| A `FixOfTheTrailingElseBlockKeepsTheLaidOutElseIfUnderTheElse` (h_trailing_else, path 2; formatter-clean) | FMT-PIPE-036, SHARED-FIX-007 | VerifyCodeFixWithEndOfLine | fails |
| A `FixOfAChainOfOneLineElseIfsKeepsTheNextElseIfInTheColumnOfTheElse` (v_two_elseif, path 3, 2 diagnostics plus Fix All; formatter-clean) | FMT-PIPE-036, SHARED-FIX-007; FC-008, FC-026 | VerifyCodeFixWithEndOfLine | fails |
| A `FixOfTheBlockOfTheThirdLinkOfAnElseIfChainPutsTheBracesUnderItsElse` (l_nested_elseif) | FMT-PIPE-036; FC-026 | VerifyCodeFixWithEndOfLine | fails |
| A `FixOfAnElseIfBehindAClosingBracePutsTheBracesWhereTheLineStarts` (r_cuddle, answer 2B) | FMT-PIPE-036, RH5403-003 | VerifyCodeFixWithEndOfLine | fails (15 vs 8) |
| A `FixOfAnElseIfBehindAWholeIfOnOneLinePutsTheBracesWhereTheLineStarts` (c_sameline, answer 2B) | FMT-PIPE-036, RH5403-003 | VerifyCodeFixWithEndOfLine | fails (24 vs 8) |
| A `FixOfAnElseIfBehindALoopHeaderOnOneLinePutsTheBracesWhereTheLineStarts` (`while (b) if (x) { } else if (y) {…}`, decision 10) | FMT-PIPE-036 | VerifyCodeFixWithEndOfLine | fails (34 vs 8) |
| A `FixOfAnElseIfBehindAReportedIfOnOneLineLaysOutTheElseIfFromTheLineStart` (k_fixall_chain: the `else if`'s fix alone, then all fixes) | FMT-PIPE-036; FC-008 | TryApplyCodeFixAtAsync + Verify + VerifyCodeFixWithEndOfLine | fails |
| A `FixOfAnElseIfWithACommentBetweenElseAndIfPutsTheBracesUnderTheElse` (f_comment) | FMT-PIPE-036; FC-021 | VerifyCodeFixWithEndOfLine | fails (21 vs 8) |
| A `FixOfAnElseIfWithAWrappedConditionKeepsTheAnchoredLineAndPutsTheBracesUnderTheElse` (d_anchor) | FMT-PIPE-036 | VerifyCodeFixWithEndOfLine | fails |
| A `FixOfAnElseIfIndentedWithTabsCountsEachTabInFrontOfTheElseAsOneColumn` (o_tabs; braces behind 2 spaces, body behind 6) | FMT-PIPE-036; tab-width cell "tab in the whitespace in front of the target" | VerifyCodeFixWithEndOfLine | fails (7 vs 2) |
| A `FixOfAnElseIfInALambdaBodyPutsTheBracesUnderTheElse` (s_lambda, column 16) | FMT-PIPE-036; FC-027 | VerifyCodeFixWithEndOfLine | fails |
| A `FixOfAnElseIfInTheEmbeddedStatementOfALoopPutsTheBracesUnderTheElse` (u_while_embedded, column 12) | FMT-PIPE-036; FC-027 | VerifyCodeFixWithEndOfLine | fails |
| A `FixOfAnElseIfHoldingAReportedIfPutsTheOuterBracesUnderTheElse` (t_nested: the outer fix alone, then each fix in turn) | FMT-PIPE-036; FC-026, FC-027 | TryApplyCodeFixAtAsync + Verify + VerifyEachCodeFixWithEndOfLine | fails |
| A `FixOfAnIfBehindAnotherStatementPutsTheBracesUnderTheIf` (g_stmt, column 13) | FMT-PIPE-036, RH5403-003; FC-003 | VerifyCodeFixWithEndOfLine | passes |
| A `FixOfAnIfOnTheLineOfALoopHeaderPutsTheBracesUnderTheIf` (`while (b) if`, column 18) | FMT-PIPE-036, RH5403-003; FC-003 | VerifyCodeFixWithEndOfLine | passes |
| A `FixOfAnIfBehindALabelPutsTheBracesUnderTheIf` (`L: if`, column 11) | FMT-PIPE-036, RH5403-003; FC-003 | VerifyCodeFixWithEndOfLine | passes |
| A `FixOfAWhileOnTheLineOfAnElsePutsTheBracesUnderTheWhile` (j_else_while, column 13) | FMT-PIPE-036; FC-003 | VerifyCodeFixWithEndOfLine | passes |
| A `FixOfAnIfOnALineOfItsOwnBelowItsElsePutsTheBracesUnderTheIf` (e_ownline, spec example) | FMT-PIPE-036; FC-003, FC-021 | VerifyCodeFixWithEndOfLine | passes |
| A `FixOfAnIfBelowItsElseAndADirectivePutsTheBracesUnderTheIf` (`#pragma warning disable` between `else` and `if`) | FMT-PIPE-036; FC-019, FC-020 | VerifyCodeFixWithEndOfLine | passes |
| A `FixOfAnIfBehindAMultiLineCommentThatBeganBehindItsElsePutsTheBracesUnderTheIf` (m_mlcomment, column 21) | FMT-PIPE-036; FC-003, FC-021 | VerifyCodeFixWithEndOfLine | passes |
| F `ElseIfTargetKeepsTheLineCommentBehindItsCondition`: existing test; expectation changed from column 13 to 8, tag added | FMT-PIPE-023, FMT-PIPE-036, FMT-BREAK-036 | AssertFormatsTarget | fails (13 vs 8) |
| F `ElseIfTargetKeepsTheBlockCommentBehindItsCondition`: existing test; expectation changed from column 13 to 8, tag added | FMT-PIPE-023, FMT-PIPE-036, FMT-BREAK-036 | AssertFormatsTarget | fails (13 vs 8) |
| F `ElseIfTargetBehindAClosingBraceGetsItsBracesWhereTheLineStarts` (new) | FMT-PIPE-036 | AssertFormatsTarget | fails (15 vs 8) |
| F `IfOfAnElseClauseOnALineOfItsOwnKeepsItsBracesUnderTheIf` (new; other side at the formatter level) | FMT-PIPE-036; FC-003 | AssertFormatsTarget | passes |

The FMT-PIPE-036 conditions and both sides of each:
- **The `if` of an `else` clause.** Yes: every failing A row. No: `a++; if`, `while (b) if`, `L: if`, and `else while`.
- **On the `else`'s line.** Yes: with and without a comment between `else` and `if`. No: `// c` on its own line, a directive, and a multi-line comment.
- **Line start equals the `else`, or comes before it.** Equal: a_elseif and the rows like it. Before: r_cuddle, c_sameline, the loop header, and k.

## Scenarios (bug fix)

_N/A_: this is the behavior-change lane.

## Not covered, and why

- **Existing tests that assert a changed output.** For each changed output I searched the test projects with `rg "else if"`, `else /*`, `} else`, and `FormatNodeInDocument`. Only the two F tests above assert one (column 13), and both are updated. `RH5403…Tests` had no `else if` test. `NonVerbatimInterpolationLineBreakTests` contains `else if` but does not call a node-level entry point or RH5403. No other code fix passes a statement to `FormatNodeInDocumentAsync` (03-skeptic, Premise).
- **The context entry point.** FMT-PIPE-036 leaves it undecided. `ElseIfTargetWithContextKeepsTheLineCommentBehindItsCondition` already pins column 8, and it stays green.
- **`FormatNode` on the `if` of an `else` clause (FC-028).** Already pinned by `FormatNodeOnIfOfElseClauseAddsNoLevel` and `FormatNodeOnElseIfWithTrailingCommentGetsTheResultOfTheNodeWithoutParent`, both green.
- **Whole-document formatting, the CLI, and `FormatSyntaxTree`.** The change doc says they do not change, and the self-hosting and regression suites cover them.
- **`a++; if (x) { } else if (y) {…}` and `L: if (x) { } else if (y) {…}`.** Both use the same "code in front of the `else`" side as r_cuddle, c_sameline, and the loop-header row, and the spec gives column 8 for all of them. One more row would test no other condition, so I did not add them. This is a judgement, not a single-call-site proof.
- **RH5204 on the fix output (FC-007).** Not asserted with the RH5204 analyzer. Four outputs that whole-document formatting writes unchanged (a_elseif, b_chain, h_trailing_else, v_two_elseif) instead assert `AssertFormattingChangesNothing` (SHARED-FIX-007). By SHARED-DIAG-010 that implies they are RH5204-clean. r_cuddle and c_sameline are not formatter-clean as a whole, because document formatting breaks their lines, so they get no such assertion.
- **The tab matrix.** Covered: the cell "tab in front of the target" (o_tabs) and "tab inside the target" (the F tests' marker). The cell "whole document" is not this change.
- **Not applicable to this change:**
  - FC-018 and FC-036: no rename.
  - FC-006, FC-022 to FC-025, FC-045: the fix's syntax is unchanged, and only columns move.
  - FC-038 to FC-043: no shape is declared unsupported.
  - FC-046: the change adds one fact per call, with no walk over nodes.
  - FC-013 and FC-014: no new rule.
  - The *Documentation-comment ownership*, *Picking the last element*, *Converted type*, *Tokens that touch*, and *Ordering-move* matrices: their conditions are not met, because no declaration, list position, type read, built token pair, or ordering move is involved.
  - *Both sides of a removed token*: the fix removes no token.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5403StatementMustNotBeOnSingleLineAnalyzerTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.ReihitsuFormatterDetachedRootTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None_ beyond those already in `00-lead.md`. The kept outputs pinned here (`a++; if`, `while (b) if`, `L: if`, `else while`, and `else /* a⏎ b */ if`, all with braces under their keyword) are the RH5204 shapes that the 2A/RH5204 follow-up candidate already names. When that follow-up changes them, these tests change with it.
