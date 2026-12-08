Role: test implementer
Commit: the commit that adds this handover (tests and handover together)
Verdict: tests written

Repair round 2, decisions 27 and 28 of `00-lead.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from FMT-PIPE-035 (*The later lines of a part*, *A part that cannot keep its lines*) and RH5102-003, not from the code. Production code is unchanged by me.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5102…AnalyzerTests.FixMovesTheLinesOfAMisalignedRawStringLiteralArgumentByItsShift` (LF, CRLF) — replaces `FixLaysOutARawStringLiteralArgumentAsTheFormatterDoes` (decision 27) | RH5102-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | pass: same input (`"""` at 13, `a` and closing at 12); the argument moves to 10 (shift −3), `a` and `"""` to 9, not aligned at 10 |
| `RH5102…AnalyzerTests.FixLaysOutARawStringLiteralArgumentWhoseLinesWouldMoveLeftOfTheListAsTheFormatterDoes` (LF, CRLF) — decision 28 | RH5102-003, FMT-PIPE-035 (*cannot keep*) | same | pass: `a` and `"""` written at 9 would go to 6, left of the list line's indentation 8, so the argument is laid out as in the other mode: all three lines at 10 |
| `RH5102…AnalyzerTests.FixKeepsARawStringLiteralArgumentWhoseLinesMoveIntoTheIndentationOfTheList` (LF, CRLF) — decision 28, other side of the condition | RH5102-003, FMT-PIPE-035 (*cannot keep*: "exactly that column keeps its code") | same | pass: `a` and `"""` written at 11 go to exactly 8 and keep the code |

`RH5102…` stands for `tests/Reihitsu.Analyzer.Test/Formatting/RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.cs`.

**Watched to fail for the right reason (temporary local mutations, reverted, not committed):**
- With the call to `KeptPartLayout.RecordRawStringLinesLeftOfTarget` commented out, only the *would move left* test fails (LF and CRLF); the other two pass.
- With its comparison `< rootLineStartColumn` changed to `<=`, only the *exactly that column* test fails (LF and CRLF).
- The replaced test's old expectation (column 10) fails on this head, as implementer 20 reported; the re-expected one passes.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- **The old `VerifyCodeFixMatchesFormatter` comparison** for the misaligned raw string is dropped: FMT-PIPE-035 now makes the fix differ from whole-document formatting there, so an exact-output test replaces it (route offered in implementer 20).
- **A whitespace-only content line of a raw string toward *cannot keep*.** Whether such a line is a "blank line" that does not count is not stated clearly by FMT-PIPE-035; I wrote no test rather than pick an output. Not a change of this round's scope.
- **Raw interpolated string hole lines toward *cannot keep*.** A hole line or content line cannot stand left of the closing quotes in a valid raw literal, and the closing line is already counted by both tests; `RecordRawStringLinesLeftOfTarget` walks the same line loop for every line kind (`MovesLine` check), so no separate arm.
- **Other surfaces of the same method** (RH5101, RH5403, …): the method is called from the one site `KeptPartLayout.Place` (`rg -n "RecordRawStringLinesLeftOfTarget" src` gives the declaration and one call), for every part, so one rule's fixture reaches it.

## Commands
```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests"
```
Result on this head: Failed 0, Passed 113. Architecture: Passed 282.

## Follow-up candidates
_None._
