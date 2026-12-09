Role: test implementer
Commit: 583fc63
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Expected values come from the RH3004-012 examples and sentences, RH3004-003/RH3004-006 (anchor, layout), and maintainer answers 1–3 in `00-lead.md`. No value was taken from a patched copy of the code. The skeptic's simulation outputs were not used as expected values. Columns were derived from RH3004-006 and FMT-INDENT-028: the block sits under `async`, otherwise under the parameter list's `(`, which is one column right of the added `(`.

As an independent check, every expected fixed text was run through `scripts/format.sh` on copies in `/tmp`. The formatter left the lambda layout of all of them unchanged. It differed only where the input differs on purpose:

- `h+`/`q+` without spaces (FC-030: the fix keeps the operator spacing as written).
- Blank lines around the `N(() => { })` statement, already known from 01-spec-author.
- The expression-bodied `operator +` of the helper type `D`.
- The four leading-trivia fixtures and the `!` comment fixture, which whole-document formatting refuses (FMT-UNSUP-011, FMT-UNSUP-014). The input already had those shapes.

Files:

- new: `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs`, which derives from `BatchCodeFixTestsBase`. Its `GetFixAllScenario` uses two expression-body operands in one expression.
- changed: `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxAnalyzerTests.cs`. The 8 tests tagged `RH3004-005` were rewritten in place, and the 2 other-side tests were retagged (decision #5).

Run on 583fc63, `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"`: 254 total, 31 failed, 223 passed.

Every failure is in the context `Iterative code fix application`, and each one fails on the issue's own difference:

- For cast and binary operands, no fix is offered, so the "fixed" text equals the source (for example, `-        var f = (Func<int, int>)((int x) => x + 1);` / `+        var f = (Func<int, int>)delegate (int x) { return x + 1; };`).
- For the `!` operand, today's fix writes `() => s!` and `() =>⏎{⏎}!` instead of `(() => s)!` and `(() =>⏎{⏎})!`.

`scripts/test.sh --project architecture`: 282 passed, 0 failed. The two failures 03-spec-author reported, the RH3004-012 coverage and the RH3004-005 tags, are gone.

## Tests

Class `RH3004UseLambdaSyntaxOperandTests`, new:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleCastBinaryAndNullCoalescingOperandsAreWrittenInParentheses | RH3004-012 | `Verify` + `AssertFormattingChangesNothing` | fail (no fix offered) |
| SpecExampleBlockBehindACastAndACommentBehindTheOperand | RH3004-012 | `Verify` + `AssertFormattingChangesNothing` | fail |
| SpecExampleBlockBehindACastAndACommentBehindTheOperandWithCarriageReturnLineFeed | RH3004-012 (FC-017 CRLF) | `VerifyEachCodeFixWithEndOfLine` | fail |
| SpecExampleNullForgivingOperandKeepsTheBangOnTheLambda | RH3004-012 | `Verify`; CS8603 marked in source and fixed state (`MarkupMode.Allow`), so the nullability warning must stay | fail (`() => s!`) |
| NullForgivingOperandWithABlockBodyKeepsTheBangOnTheLambdaWithCarriageReturnLineFeed | RH3004-012 (CRLF) | `VerifyCodeFixWithEndOfLine` | fail (`}!`) |
| SpecExampleOperandOfAUserDefinedOperatorIsReportedWithoutACodeFix | RH3004-012 | `VerifyNoCodeFixIsOffered` | pass (withheld today by the old guard; must stay) |
| SpecExampleOtherPositionsGetNoAddedPair | RH3004-003, RH3004-012 | `Verify` | pass (must stay) |
| DelegateSubtractionOperandIsWrittenInParentheses | RH3004-012 (built-in `-` is not user-defined) | `Verify` | fail |
| AsyncCastOperandsAlignTheirBlockUnderAsyncInsideThePair | RH3004-012 (anchor `async`, `static async` order; FC-025) | `Verify` | fail |
| ParenthesizedBinaryAndNullForgivingOperandsGetNoAddedPair | RH3004-012 (other side: parent is the parenthesized expression; FC-003) | `Verify`, CS8603 marked | pass (must stay) |
| OperandOfAUserDefinedOperatorWithoutAnExpressionTreeCandidateIsReportedWithoutACodeFix | RH3004-012 (clause holds for any user-defined operator) | `VerifyNoCodeFixIsOffered` | pass (must stay) |
| LeftOperandOfAUserDefinedOperatorIsReportedWithoutACodeFix | RH3004-012 | `VerifyNoCodeFixIsOffered` | pass (must stay) |
| UserDefinedOperatorOfAnOuterBinaryExpressionKeepsTheFix | RH3004-012 (FC-002: only the parent's bound operator decides; `p + delegate… + d`) | `Verify` | fail |
| LeftOperandWithTheOperatorOnTheNextLineKeepsTheOperatorLine | RH3004-012 (FC-027 multi-line) | `Verify` | fail |
| LeftOperandWithTheOperatorOnTheNextLineKeepsTheOperatorLineWithCarriageReturnLineFeed | RH3004-012 (CRLF) | `VerifyCodeFixWithEndOfLine` | fail |
| RightOperandBehindAnOperatorThatStartsItsLineAlignsUnderTheParameterList | RH3004-012 | `Verify` | fail |
| EndOfLineCommentBehindALeftOperandStaysBehindTheClosingParenthesis | RH3004-012 (FC-021) | `Verify` | fail |
| TriviaBehindALeftOperandStaysBehindTheClosingParenthesis | RH3004-012 (FC-019/FC-020: `/** */`, `#pragma`, `#if NEVER` with disabled text) | `Verify` | fail |
| DelimitedCommentInFrontOfARightOperandStaysInFrontOfTheOpeningParenthesis | RH3004-012 (FC-019) | `Verify` | fail |
| CommentsOnALineOfTheirOwnInFrontOfAnOperandStayInFrontOfTheOpeningParenthesis | RH3004-012 (`//` before a binary operand, `/** */` before a cast operand, own line) | `Verify` | fail |
| DirectivesInFrontOfARightOperandStayInFrontOfTheOpeningParenthesis | RH3004-012 (FC-020: `#if NEVER` with disabled text, `#pragma`) | `Verify` | fail |
| CommentInFrontOfTheNullForgivingOperatorStaysBehindTheClosingParenthesis | RH3004-012 | `Verify` | fail |
| OperandWithoutSpacesKeepsTheOperatorAndCastSpacingAsWritten | RH3004-012 (FC-030; matrix *Tokens that touch*: `h+(`, `(Func<int>) (`) | `Verify` | fail |
| OperandInsideTheExpressionBodyOfACastOperandGetsItsOwnPair | RH3004-012 (FC-027 nesting, FC-008) | `Verify` | fail |
| OperandInsideTheBlockOfABinaryOperandGetsItsOwnPair | RH3004-012 (FC-027 nesting in a moved block, FC-008) | `Verify` | fail |
| FixAllWritesEveryOperandOfOneExpressionInItsOwnPair | RH3004-012 (FC-008) | `Verify` + `AssertFormattingChangesNothing` | fail |
| FixAllWritesEveryOperandOfOneExpressionInItsOwnPairWithCarriageReturnLineFeed | RH3004-012 (CRLF, fix after fix) | `VerifyEachCodeFixWithEndOfLine` | fail |
| OperandWhoseLambdaTheFormatterRefusesIsReportedWithoutACodeFix | SHARED-FIX-010 (FC-043: the operand cell of the refused-body case) | `VerifyNoCodeFixIsOffered` | pass (must stay) |
| FixAllCorrectsEveryDiagnostic (inherited, from `GetFixAllScenario`) | — (FC-008) | base | fail |

Class `RH3004UseLambdaSyntaxAnalyzerTests`, changed. The old test names are the issue's withheld outputs, which RH3004-012 reverses. Each test keeps its input and now asserts the pair.

| Test (old name) | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| CastOperandIsWrittenInParentheses (CastOperandIsReportedWithoutACodeFix) | RH3004-012 | `Verify` | fail |
| LeftBinaryOperandIsWrittenInParentheses (LeftBinaryOperandIsReportedWithoutACodeFix) | RH3004-012 | `Verify` | fail |
| RightBinaryOperandIsWrittenInParentheses (RightBinaryOperandIsReportedWithoutACodeFix) | RH3004-012 | `Verify` | fail |
| MiddleBinaryOperandIsWrittenInParentheses (MiddleBinaryOperandIsReportedWithoutACodeFix) | RH3004-012 | `Verify` | fail |
| RightOperandOfNullCoalescingIsWrittenInParentheses (RightOperandOfNullCoalescingIsReportedWithoutACodeFix) | RH3004-012 | `Verify` | fail |
| LeftBinaryOperandWithBlockBodyIsWrittenInParentheses (LeftBinaryOperandWithBlockBodyIsReportedWithoutACodeFix) | RH3004-012 | `Verify` | fail |
| CastAndBinaryOperandsAreWrittenInParentheses (CastAndBinaryOperandsAreReportedWithoutACodeFix) | RH3004-012 | `Verify` | fail |
| FixAllWritesABinaryOperandInParenthesesWithTheOtherAnonymousMethods (FixAllLeavesABinaryOperandReported) | RH3004-012 (FC-008) | `Verify` | fail |
| ParenthesizedCastOperandAndCompoundAssignmentValueAreFixed | RH3004-003, RH3004-012 (retagged from RH3004-005) | `Verify` | pass |
| ConditionalBranchIsFixed | RH3004-003, RH3004-012 (retagged from RH3004-005) | `Verify` | pass |

## Not covered, and why

- **Pinned already, no new test (`coverage-first.md`):**
  - An argument with no pair: the many `G({|RH3004:delegate|} …)` and `N(…)` tests, and the `N(...)` line of `SpecExampleOtherPositionsGetNoAddedPair`.
  - A compound-assignment value and a conditional branch: the two retagged tests.
  - A plain `=` value: most RH3004 tests.
  - RH3002 does not report parentheses around a lambda: `NecessaryParenthesesAroundLambdaAreNotReported` (RH3002-003, "in any position").
  - `static`/`async` order outside operands: `RH3004UseLambdaSyntaxModifierTests`.
- **A comment on the closing brace's line behind a block that RH3004-003 would turn into an expression body**, such as `delegate () { return 1; } /* c */ + h`: not tested, because two readings of RH3004-003 give different output. Today the fix keeps a **block body** when a comment stands behind `}` on its line.
  - Characterized on 583fc63 with `scripts/apply-fix.sh RH3004` in an argument position, LF and CRLF: `N(delegate () { return 1; } /* c */);` → `N(() =>⏎{⏎return 1;⏎} /* c */);`. On the next line, `N(delegate () { return 2; }⏎/* d */);` → `N(() => 2⏎/* d */);`.
  - The comment is trailing trivia of the block's `}`, so a reading of "the block holds no comment" that includes the closing brace's trivia keeps the block. A reading that ends the block at `}` gives `(() => 1) /* c */ + h`.
  - The run now offers the fix behind an operator, where this shape is natural (change doc entry 4 has the comment behind a block body). For the lead to decide whether this is an output question or an answered pattern.
  - So every trailing-comment cell here uses a block body, where the output is decided either way.
- **Documentation mode (FC-040):** the `/** c */` cells run in the harness's default mode only. The comment is leading or trailing trivia outside the anonymous method, and RH3004-012 states it stays where it stood, whatever the parser makes of it. A mode-dependent result would show as a different text, not a different decision. Not added, to keep the matrix to the change.
- **Trivia matrix, partial:**
  - Covered: `/* */` in front on the same line, `//` and `/** */` in front on a line of their own, `#if`+disabled text and `#pragma` in front on their own lines; behind the operand, `/* */` (spec), `/** */`, end-of-line `//`, and `#pragma` and `#if`+disabled text on the operator's line.
  - Not added: `/** */` in front on the same line, and a `/* */` on its own line behind the operand. These are the same gaps as covered cells with a different comment kind.
  - The `!` parent gets one trailing-comment cell. Its operand has no gap in front other than the `=` gap, which no new pair touches.
- **Cast with a user-defined conversion operator:** RH3004-012's clause covers binary expressions only, and the change doc states a cast does no overload resolution. Not tested.
- **Parents that do not compile with an anonymous method** (skeptic table: `==`, `??` left, `is`/`as`, prefix/postfix other than `!`, member access, invocation, and others): no caller reaches them (`sdd/policy.md`, *Supported inputs*).
- **Language versions:** not varied. The skeptic compiled the results under 7.3, 9, and 10.
- **FC-046 (cost):** the change adds a parent check and one bound-operator read per registration, and no walk or recursion over nodes. The matrix *Cost on the analyzer path* does not apply.
- **FC-010/011/012 (formatter stability):** the formatter is not changed. Each fix result is checked as stable by `Verify`'s re-analysis. Three tests also assert `AssertFormattingChangesNothing`, and the `format.sh` sweep is above.
- **FC-018, FC-023, FC-036 (naming), FC-022 (raw strings), FC-024, FC-029, FC-038–FC-042 (no shape declared), FC-044 beyond the bound-operator clause, FC-045:** they cannot reach this change, which adds a pair around a node the fix already rewrites, plus a parent and operator check.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxOperandTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxAnalyzerTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"
scripts/test.sh --project architecture
```

## Follow-up candidates

- A compound assignment whose user-defined operator has a delegate candidate and an expression-tree candidate: `d += delegate () { return 1; };` with `operator +(D, Func<int>)` and `operator +(D, Expression<Func<int>>)`.
  - `scripts/apply-fix.sh RH3004` on 583fc63 reports `invalid-result` under LF and CRLF: the fix writes `d += () => 1;`, which no longer compiles.
  - This is pre-existing: the parent is an assignment expression, outside RH3004-012's parent set and its user-defined clause.
  - It is the same cause as the argument-position candidate already in `00-lead.md` (an expression-tree candidate changes overload resolution), so it extends that candidate rather than needing an issue of its own.
- The comment behind the closing brace that keeps a block body (*Not covered*, second item): a candidate only if the lead decides it lies outside the run.
