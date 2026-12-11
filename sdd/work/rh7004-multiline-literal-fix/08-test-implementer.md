Role: test implementer
Commit: e234937 (tests; this line amended in the follow-up commit)
Verdict: tests written

Repair pass for lead decisions 12 and 13 (`00-lead.md`), from `06-implementer.md` (*Disputed tests or scope*, items 1–3) and `07-spec-author.md` with its RH3004 spec diff (210af28). My prompt named the worklist only: no intended fix, suspected cause, or hoped-for verdict to ignore. Expected values come from RH3004-006/-008 as amended and from maintainer answers 1B/2A. They are not taken from the implementer's output. The implementer's reported outputs match them.

All changes are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests.cs`. A script checked that the three spec-example tests below match their `RH3004.md` blocks byte for byte, markup included, after the raw-string indentation is stripped.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FixKeepsTheLaterLineOfAStringWhoseLineHoldsHashBehindOtherTextInItsColumn` (LF, CRLF). Replaces disputed `FixWithheldForAStringWhoseLineHoldsHashBehindOtherText` and its `…WithCarriageReturnLineFeed` twin (decision 12, item 1). `b #c` is no `#` line, so the fix is offered: the block moves +11 and `b #c");` keeps column 0 | RH3004-006, RH3004-008 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixKeepsTheLaterLineOfADelimitedCommentBehindTheFirstStatementInItsColumnWithCarriageReturnLineFeed`. Replaces disputed `FixWithheldForADelimitedCommentThatSpansLinesWithCarriageReturnLineFeed` (item 2). The comment follows the first statement, so it counts for nothing (RH3004-008 *Place*). `/* first` moves +11 and `second */` keeps column 15 (answer 2A) | RH3004-006, RH3004-008 | `VerifyCodeFixWithEndOfLine(…, "\r\n")` | pass |
| `SpecExampleStringsAndCommentsThatSpanLinesWithoutAHashLineKeepTheFix` (LF, CRLF). Only the helper changed, to the one that applies each fix (item 3). Expected text unchanged | RH3004-006, RH3004-008 | `VerifyEachCodeFixWithEndOfLine` | pass |
| `SpecExampleRawStringLiteralThatSpansLinesOpenedOnTheOpeningBraceLineWithholdsTheFix` (LF, CRLF). The new RH3004-008 negative example | RH3004-006, RH3004-008 | `VerifyNoCodeFixIsOffered(ConvertEndOfLine(…))` | fail: fix offered (withholding not built) |
| `FixWithheldForAnInterpolatedRawStringLiteralThatSpansLinesOpenedOnTheOpeningBraceLine` (LF, CRLF). The `$"""` arm of condition 2 | RH3004-008 | `VerifyNoCodeFixIsOffered` | fail: fix offered |
| `FixWithheldForAUtf8RawStringLiteralThatSpansLinesOpenedOnTheOpeningBraceLine` (LF, CRLF). The `"""u8` arm | RH3004-008 | `VerifyNoCodeFixIsOffered` | fail: fix offered |
| `FixWithheldForARawStringLiteralThatSpansLinesInAHoleOpenedOnTheOpeningBraceLine` (LF, CRLF). A raw literal nested in a hole of `$"x{…}"` | RH3004-008 | `VerifyNoCodeFixIsOffered` | fail: fix offered |
| `SpecExampleRawStringLiteralThatSpansLinesOpenedBelowTheOpeningBraceLineKeepsTheFix` (LF, CRLF). The new fix-offered example: the first statement stands behind `{`, the literal opens on a later line, and the lines move +17 | RH3004-006, RH3004-008 | `VerifyCodeFixWithEndOfLine` | pass |
| `FixRewritesABlockWhoseOpeningBraceLineHoldsARawStringLiteralThatEndsOnThatLine` (LF, CRLF). The other side of "spans lines": `"""a"""` on the brace line of a multi-line block, so the fix is offered and `Console.WriteLine(x);` goes to the statement column | RH3004-006, RH3004-008 | `VerifyCodeFixWithEndOfLine` | pass |

Run at the working tree (on top of 332de8b): `Failed: 8, Passed: 124, Total: 132` for the class. The 8 failures are the four withholding tests, LF and CRLF, each failing on `Assert.IsEmpty(actions)`: a fix is offered. The analyzer and compiler-diagnostic part of the helper passes first, so each input compiles and is reported. That is the right reason.

## Scenarios (bug fix)
_N/A_ (behavior change).

## Not covered, and why
- A raw literal opened on the brace line whose later lines stand right of the first statement, where both shifts agree. The spec withholds it the same way, through the same check (07, *Internal choices*), and one cheap check serves every negative test above. No separate test.
- `$$"""` on the brace line: not tested, as in decision 10. Test markup reads `$$`, and it is the same token kind as `$"""`.
- Expression-body path with a raw literal on the brace line (`{ return """…`): condition 2 applies to the block-body path only. That path is already pinned by `FixRewritesASingleReturnOfAMultiLineRawStringLiteralAsAnExpressionBody` and the other RH3004-007 tests.
- I searched the other RH3004 test files for a fix asserted on a raw literal that spans lines and opens on the brace line (`rg 'delegate\|\}[^{]*\{ .*"""' tests/Reihitsu.Analyzer.Test/Clarity`) and found none. The formatter hit `HoleAnchorInStatementColumnAlignmentTests.cs:1525` is formatter-only, not RH3004.
- Fix All / convergence: `SpecExampleStringsAndCommentsThatSpanLinesWithoutAHashLineKeepTheFix` now runs the each-fix helper over two diagnostics, and `Verify` runs Fix All. The new condition only withholds, so it adds no new convergence case.

## Commands
```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3004UseLambdaSyntaxMultiLineTokenAndDirectiveTests"
```
The Debug build is not blocked by the RH2009 complexity error in `src/Reihitsu.Core/SyntaxIndentationUtilities.cs`, which stops only the Release build. I did not run Release.

## Follow-up candidates
_None._
