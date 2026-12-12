Role: test implementer
Commit: 99d387b
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from `00-lead.md` (decisions 7 and 8), `03-test-implementer.md`, `04-implementer.md`, and `sdd/specs/analyzer/RH3005.md` (RH3005-009), with FMT-PIPE-035, SHARED-FIX-007, and SHARED-FIX-013.

All tests are in `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsAnalyzerTests.cs`, appended at the end of the `Tests` region. Each one runs under LF and CRLF (`DataRow`). Helper key: fmt = `VerifyCodeFixLaysOutAsFormatter`, which first asserts that whole-document formatting changes nothing in the expected output and then runs the fix; plain = `VerifyCodeFixWithEndOfLine`. The fix's output must match byte for byte, and the result is analyzed again.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| FixLaysOutARightOperandAsFormattingDoesWhenALaterLineWouldStartLeftOfColumnZero | RH3005-009 / FC-003 | fmt | passes |
| FixLaysOutARightOperandAsFormattingDoesWhenALaterLineWouldStartInColumnZero | RH3005-009 / FC-003 | fmt | passes |
| FixLaysOutALeftOperandFromItsOpeningParenthesisBehindTheKeptRightOperandWhenALaterLineWouldStartLeftOfColumnZero | RH3005-009 / FC-003 | plain | **fails**: `+ Two` in column 26, expected 14 |
| FixLaysOutALeftOperandFromItsOpeningParenthesisBehindTheKeptRightOperandWhenALaterLineWouldStartInColumnZero | RH3005-009 / FC-003 | plain | **fails**: `+ Two` in column 26, expected 14 |
| FixMovesALineInANonRawInterpolationHoleNestedInARawStringOfTheRightOperandWithTheRawString | RH3005-009 / FC-022 | fmt | passes |
| FixLaysOutARightOperandAsFormattingDoesWhenAWhitespaceOnlyRawStringLineWouldStartLeftOfColumnZero | RH3005-009 / FC-022 | fmt | **fails**: the operand keeps its code |
| FixLaysOutARightOperandAsFormattingDoesWhenAWhitespaceOnlyRawStringLineWouldStartLeftOfTheStatement | RH3005-009 / FC-022 | fmt | passes |

Run on 99d387b: `Failed: 6, Passed: 135, Total: 141` for the RH3005 class. The 6 failures are the three failing tests, each under LF and CRLF. The 127 earlier rows all pass. Architecture tests: 295 passed.

### Ask 1: a later line that would start left of column 0 (decision 8)

**Right operand.** The fixture is `var b = 1000000 < Run(() =>`, and the fix moves the operand's first token from column 26 to 16, a shift of −10. The block `{` is written in column 9, so it would land in column −1, which is the fix's fallback path. The boundary test writes it in column 10, so it lands in column 0 and Core's shift succeeds. Either way the line lands left of the statement's indentation (8). FMT-PIPE-035 (*A part that cannot keep its lines*) then decides that the operand is laid out in the other mode. The expected output is therefore the formatter's own layout, with the block in column 20, as in the existing `…WouldStartLeftOfTheStatement` test (block landing in column 6). Both tests pass. All three rows give the same output on either side of the column-0 condition that the fix added.

**Left operand (`keepsLeft`, the second call of `TryMoveOperand`).** The fixture is:

```csharp
        var b = (Max
  + Two) < Run(() =>
   {
       return x;
   });
```

The right operand's block lands exactly in column 8, the statement's indentation, so it keeps its code (the boundary of FMT-PIPE-035). Its last line `})` therefore ends in column 10, and the left operand's `(` goes to column 13 with `Max` in 14. That is a shift of −3, so `+ Two` would land in column −1. In the boundary test, `+ Two` is written in column 3 and lands in column 0. In both cases the left operand cannot keep its lines, so it is laid out in the other mode. Its tokens are then tokens of the target behind the kept right part, on the part's last line. FMT-PIPE-035 (*Where a part starts*) says such a token "follows the part as it is kept, and so does every line the indentation phase lays out from such a token". `+ Two` is laid out from `Max` (FMT-INDENT-018; RH3005-009's example b4 puts `+ Two` under `Max`). Expected:

```csharp
        var b = Run(() =>
        {
            return x;
        }) > (Max
              + Two);
```

Observed in both tests, under LF and CRLF: `+ Two` is in column 26. That column is where `Max` would stand behind the right operand as whole-document formatting lays it out (`}) > (Max` with `}` in column 20), not behind the right operand as kept. Both paths give the same column: the fallback, where the left operand is passed as no part, and the column-0 path, where it is passed as a part and the formatter falls back. The observed column is written by the formatter's layout-only mode, not computed by the fix.

### Ask 2: a non-raw hole line nested in a raw string (decision 7)

The right operand is `Len($"""⏎ a{F($"x{⏎ y}z")}b⏎ """)`, and the fix moves it 4 columns left. The `y}z")}b` line starts in the hole of the non-raw `$"x{…}z"`, which stands in a hole of the raw string. Under FMT-PIPE-035 (*The later lines of a part*), that line moves with the raw string. The test expects every later line, the `y` line included, 4 columns further left. The test passes, and whole-document formatting leaves the expected output unchanged. **The two classifiers agree on this cell**, so decision 7's withholding is not triggered. The fixture uses a single `$` because the markup parser reads `$$` as a caret marker.

### A further disagreement between the two classifiers, found while building ask 1

This is a content line of a raw string that holds only whitespace. The fixture is `var b = 0 < Len3(x,y+1, """` with content lines in column 32, a line holding only two spaces, and a shift of −4. FMT-PIPE-035 says such a line "counts, and it starts where its whitespace ends after the shift". That puts it in column −2, left of the statement, so the operand is laid out in the other mode. The expected output is the formatter's own layout, which is `Len3(x,⏎y + 1,⏎"""…` with the arguments wrapped and the literal in column 21. That output is pinned by the passing sibling test, whose whitespace line holds 10 spaces and lands in column 6, and the formatter falls back there. Observed with 2 spaces, under LF and CRLF: the operand keeps its code (`Len3(x,y+1, """`, content in column 28), and the whitespace line is written empty. Core `TryShiftWrappedLines` writes such a line empty instead of refusing the shift (its doc comment says it loses at most the whitespace it has). The formatter then receives an empty content line, which does not count. This is an observation of where the output differs, not a prescribed fix.

## Scenarios (bug fix)
_N/A — follow-up coverage pass. There is no new reproduction._

## Not covered, and why
- **The left-of-column-0 path with a raw string's content line holding text.** Raw string text lines are moved by the same `TryShiftWrappedLines` call as the block lines covered above. The refusal happens in `TryAppendShiftedLine` for any moving line with text (`rg -n "TryAppendShiftedLine" src/Reihitsu.Core/SyntaxIndentationUtilities.cs`). The whitespace-only line, which takes the one other branch there, has its own test.
- **A nested-hole cell in the left operand.** A left operand must be constant-like (RH3005-001), and an interpolated string with a method call in a hole is not constant, so the cell cannot be reached.
- **A tab in front of a moving line**: withheld by SHARED-FIX-013 and pinned by H02 (03-test-implementer.md).
- **The kept-line side** (a verbatim line or a comment in column 0 whose column is left of the shift): `GetKeepsColumn` classifies such a line as keeping its column before any shift is applied, so it never refuses. Pinned by A09/A11/B03, which pass.
- **Fix All**: these fixtures hold one diagnostic each. The fallback is decided for each fix separately, and Fix All runs each fix in document order (`DocumentOrderFixAllProvider`, already pinned by I01 and D02).

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005UseReadableConditionsAnalyzerTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3005UseReadableConditionsAnalyzerTests.FixLaysOutALeftOperandFromItsOpeningParenthesisBehindTheKeptRightOperand"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3005UseReadableConditionsAnalyzerTests.FixLaysOutARightOperandAsFormattingDoesWhenAWhitespaceOnlyRawStringLine"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3005UseReadableConditionsAnalyzerTests.FixMovesALineInANonRawInterpolationHoleNestedInARawStringOfTheRightOperandWithTheRawString"
```

## Follow-up candidates
- The left-operand failure is in the column that the formatter's layout-only mode writes for a line of a no-part operand behind a kept part. If the lead finds that it lies outside the run's components, the same shape may reach other construct/parts fixes: a part laid out in the other mode, standing behind a kept part on the kept part's last line, with a later line hanging from one of its tokens. A formatter-level test in `Reihitsu.Formatter.Test`, through `FormatNodeInDocumentAsync` in layout-only mode, would pin that independently of RH3005.
