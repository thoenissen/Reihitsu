Role: test implementer
Commit: 4d83e5f
Verdict: tests written

Follow-up pass for Decision 7 of `00-lead.md` and the RH3004-012 clarification of `05-spec-author.md` (07540a5). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Expected values come from the new RH3004-012 example pair ("A comment behind the closing brace …"), the clarified first paragraph of RH3004-012, the clarified first item of RH3004-003, and maintainer answers 1A, 2A, 3A. No value was taken from a patched copy of the code.

File changed: `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxOperandTests.cs` (4 tests added at the end of the `Tests` region). No other file.

Run on 4d83e5f, `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxOperandTests"`: 34 total, 27 failed, 7 passed (04's 23 failures in this class plus the 4 new ones). Each new test fails in `Iterative code fix application` on the issue's own difference: for binary and cast operands no fix is offered (fixed text equals the source); for the `!` operand today's fix keeps a block body and writes `() =>⏎{⏎return s;⏎} /* d */!` instead of `(() => s) /* d */!`.

`scripts/test.sh --project architecture`: 282 passed, 0 failed.

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleCommentBehindTheClosingBraceOfAnOperandThatOnlyReturnsAValue | RH3004-012, RH3004-003 (both sides: comment behind `}` → expression body, binary left and cast operand; comment in front of `}` → block body; FC-003) | `Verify` + `AssertFormattingChangesNothing` | fail (no fix offered) |
| SpecExampleCommentBehindTheClosingBraceOfAnOperandThatOnlyReturnsAValueWithCarriageReturnLineFeed | RH3004-012, RH3004-003 (CRLF) | `VerifyEachCodeFixWithEndOfLine` | fail |
| CommentBehindTheClosingBraceOfARightOperandAndANullForgivingOperandThatOnlyReturnAValue | RH3004-012, RH3004-003 (the other two parent kinds: right binary operand, `!`; CS8603 kept, `MarkupMode.Allow`) | `Verify` | fail (`p +` no fix; `!` keeps block and regroups) |
| EndOfLineCommentBehindTheClosingBraceOfALeftOperandThatOnlyReturnsAValue | RH3004-012, RH3004-003 (FC-021: `//` behind `}`, operator on the next line) | `Verify` | fail |

## Not covered, and why

- **Tests of 934da93 that the clarified spec decides differently:** none. Every test of 934da93 with trivia behind an operand's closing brace uses a block that does not only return a value (`delegate () { }`: `SpecExampleBlockBehindACastAndACommentBehindTheOperand` and its CRLF variant, `EndOfLineCommentBehindALeftOperandStaysBehindTheClosingParenthesis`, `CommentInFrontOfTheNullForgivingOperatorStaysBehindTheClosingParenthesis`, the `/** c */` line of `TriviaBehindALeftOperandStaysBehindTheClosingParenthesis`), so its block body holds under either reading. The `#pragma` and `#if` lines of `TriviaBehindALeftOperandStaysBehindTheClosingParenthesis` already expect `(() => 1)`: those directives are leading trivia of the operator on the next line, not trailing trivia of `}`, and the clarification agrees. Checked with `grep` for `} /*`, `} //`, and `return …; }` in `RH3004UseLambdaSyntaxOperandTests.cs` and `RH3004UseLambdaSyntaxAnalyzerTests.cs`.
- **Directive in the gap behind `}`:** a directive cannot stand on `}`'s line, so it is always leading trivia of the next token; pinned by `TriviaBehindALeftOperandStaysBehindTheClosingParenthesis` (expression body, directive behind the pair).
- **Other side "block that does not only return a value, comment behind `}`":** pinned by the `delegate () { } /* c */` tests above (block body kept).
- **Positions without an added pair (argument, assignment value) with a comment behind `}`:** outside the run; open follow-up of `05-spec-author.md`. No test, so no test decides that output question.
- **Fix All with this shape:** the shape adds no co-occurrence condition beyond 04's Fix All tests; the spec example has three diagnostics in one document and runs through `Verify`'s batch path.
- **Documentation mode, `/** */` behind `}` of a single-return block:** same gap as the `/* */` cells; not added, as in 04.
- Other failure classes: unchanged from `04-test-implementer.md`.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004UseLambdaSyntaxOperandTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._ (The argument-position case is already carried in `00-lead.md` from `05-spec-author.md`.)
