Role: spec author
Commit: 221c83d
Verdict: spec written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's decision 9, which is the change it asked for. This handover works from `00-lead.md` (decisions 9 and 10), `02-spec-author.md`, `05-test-implementer.md`, `sdd/specs/analyzer/RH3005.md`, FMT-PIPE-035, and SHARED-FIX-013. The spec commit is be93edd.

**Read this first: decision 9's boundary does not take in every failing cell.** The left-operand test `…BehindTheKeptRightOperandWhenALaterLineWouldStartInColumnZero` stays offered under decision 9. In that test, `+ Two` lands exactly in column 0. Column 0 is left of the statement (column 8), so FMT-PIPE-035 (*A part that cannot keep its lines*) still lays the left operand out in the other mode, behind the kept right operand. The formatter's layout-only mode then writes `+ Two` in column 26, but FMT-PIPE-035 (*Where a part starts*) requires 14. So decision 10's premise ("after decision 9 no known caller reaches it") does not hold for this cell. The lead has two ways to settle it. (Internal choice, see below.)

## Changed requirements

- RH3005-010 — An operand line that would move left of column 0 withholds the fix — added. The fix is withheld when an operand that spans lines would move to the left by more columns than stand in front of one of its later lines that move with it. That is, such a line would start left of column 0. The diagnostic is still reported.
  - What counts: only lines that move, as FMT-PIPE-035 (*The later lines of a part*) classifies them. Lines that keep their column and blank lines do not count.
  - A content line of a raw string that holds only whitespace counts, measured by its whitespace. An empty content line does not count.
  - Boundary: a line that lands exactly in column 0 leaves the fix offered.
- RH3005-009 — clarified: it now opens with "Where RH3005-010 does not withhold it, …". Nothing was removed. RH3005-009 never stated that the fix lays out an operand as the formatter does when the operand cannot keep its lines. That behavior is inherited from FMT-PIPE-035 through SHARED-FIX-013 and still applies to a line that lands in column 0 up to the statement's indentation minus 1. The only statements of it are the test names `FixLaysOut…AsFormattingDoes…`, which belong to the test implementer.
- `sdd/specs/requirement-ids.txt` gains RH3005-010.
- The rule page `documentation/rules/RH3005.md` is unchanged, because this is a withheld fix for a rare class (`sdd/policy.md`, *Code-fix coverage*).

## Examples for the tests

RH3005-010:
- withheld (`b1`): a lambda block that would land in column -1.
- withheld (`b2`): a whitespace-only raw content line of two spaces that would land in column -2. The example's blank-looking line holds those two spaces.
- offered (`b3`): a block that would land exactly in column 0. Its output is the FMT-PIPE-035 other-mode layout, the same as the passing `…WouldStartInColumnZero` right-operand test.
- offered (`b4`): a verbatim text line in column 2 under a shift of −4. The line keeps its column, so it does not count.

What the existing tests need under the new spec:
- `…RightOperand…WouldStartLeftOfColumnZero`, `…LeftOperand…WouldStartLeftOfColumnZero`, and `…WhitespaceOnlyRawStringLineWouldStartLeftOfColumnZero` become no-fix tests.
- `…RightOperand…InColumnZero` and `…WhitespaceOnlyRawStringLineWouldStartLeftOfTheStatement` stay as they are.
- `…LeftOperand…InColumnZero` is the open point above.

## Examples checked

- RH3005-010, input of the withheld block:
  - `scripts/compile-fixture.sh` gave `compiles`.
  - `apply-fix.sh --diagnostics-only RH3005` gave two diagnostics on the operators, matching the markup.
  - `apply-fix.sh RH3005` today gives `fixed` under LF and CRLF. That is the change not built yet: the spec now withholds both fixes. Today's results are `b1` laid out by the formatter's other mode, and `b2` with the whitespace line emptied (class b of decision 9).
- RH3005-010, offered input and output:
  - Both compile.
  - `apply-fix.sh RH3005` under LF and CRLF gives exactly the example's output.
  - `scripts/format.sh` on a copy of the output, run twice, changed only the final newline.
- Fixtures are in `/tmp/sa3005c` (`in`, `out`, `fmt`).
- `scripts/test.sh --project architecture` did not run because the build fails: `tests/Reihitsu.Analyzer.Test/Clarity/RH3005UseReadableConditionsAnalyzerTests.cs(19,14): error RH2111: This type has 3189 lines of code, which exceeds the limit of 3000.` The test file at 99d387b causes this, not this commit, which touches only Markdown. The test implementer has to split the class or move tests before any build passes. RH3005-010 will fail the coverage test until a test carries `[Requirement("RH3005-010")]`.

## Output questions

_None._

## Internal choices

- **Open point: the left operand landing exactly in column 0.** I wrote the boundary the lead named (column 0 stays offered). Under it, the cell above still reaches the formatter's misplacement of a part laid out in the other mode behind a kept part. There are two ways to settle it:
  - (a) Keep this boundary, and either restore decision 10's formatter follow-up or fix the misplacement in the run, since a caller (this RH3005 cell) reaches it.
  - (b) Move the boundary to the cause FMT-PIPE-035 uses: withhold whenever a moving later line of an operand would start left of the indentation of the line the comparison starts on. That is whenever an operand cannot keep its lines. Under (b), RH3005 never reaches the other mode, decision 10 holds, and no formatter column is involved. But (b) also withholds the cells that pass today: the right operand landing in column 0 and the whitespace line landing in column 6. (b) also matches the "i.e. whenever an operand cannot keep its lines" wording in decision 9.
  - I recommend (b), because it deletes the fallback reach entirely, as decision 9 intended. Switching the spec costs a one-sentence change to the condition and to the `b3` example. The lead decides.
- **Only lines that move count.** Decision 9 says "any line after its first". I limited this to the lines FMT-PIPE-035 moves, so that a verbatim, comment, or directive line that keeps its column does not withhold. The alternative is to count every later line, which would also withhold, for example, `b4`.
- **The shift is the operand's first-token shift.** A line that hangs from a joined token (FMT-PIPE-035) is measured with the operand's shift too, as decision 9 states and as the pre-shift applies it. The alternative is to measure it by its anchor's move.
- **A new requirement rather than a sentence in RH3005-009.** This follows the pattern of RH3005-005 to RH3005-008: each withholding is its own requirement with "the diagnostic is still reported".
- **No change doc.** The withholding replaces output that broke SHARED-FIX-007 for a rare class. The policy records such a withholding in the rule's spec, as a local decision. The alternative is a change doc, because a requirement with new behavior is added. The lead decides (`sdd/README.md`, *When a change doc is required*).

## Follow-up candidates

_None._ This depends on the open point above: under (a), decision 10's formatter follow-up is reachable again.

## Addendum — decision 11 (option b)

RH3005-010 has been amended as decision 11 asks. Its new title is "An operand that cannot keep its lines withholds the fix".

**The condition.** The fix is withheld, and the diagnostic still reported, when a later line of an operand that moves with it would start left of the indentation of the line the comparison starts on. That indentation is the column of the first token or comment on that line. This is FMT-PIPE-035's own condition, and it is moved by the operand's first-token shift.
- Only lines that move count, as FMT-PIPE-035 classifies them.
- A whitespace-only raw content line counts. It starts where its whitespace ends after the move.
- A later line that lands exactly in the indentation column leaves the fix offered.

**Examples.**
- Withheld:
  - `b1`: a block that would land in column -1.
  - `b2`: a 2-space raw content line that would land in column -2.
  - `b3`: a block that would land in column 7, left of the statement's column 8.
- Offered:
  - `b4`: a block that lands exactly in column 8. The operand is kept, and `{`, `return x;`, `})` move ten columns left with `Run`.
  - `b5`: a verbatim line kept in column 2.
- The earlier offered column-0 example and its other-mode output are gone. RH3005 no longer reaches the FMT-PIPE-035 other mode, so decision 10 holds.

**Examples checked.**
- Both inputs and the output compile (`scripts/compile-fixture.sh`).
- `--diagnostics-only` gives three diagnostics in the withheld block, matching the markup.
- `apply-fix.sh RH3005` under LF and CRLF gives exactly the example's output for `b4` and `b5`.
- Today it still fixes `b1` to `b3`. That is the withholding not yet built.
- `b4`'s output is the part kept as SHARED-FIX-013 keeps it. Whole-document formatting would lay the lambda block out differently, so a test of `b4` uses the plain helper, not `VerifyCodeFixLaysOutAsFormatter`.
- Fixtures are in `/tmp/sa3005c/in3` and `/tmp/sa3005c/out3`.

**Resulting test expectations** (RH3005 test class):

| Test | Under decision 11 |
|---|---|
| `FixLaysOutARightOperandAsFormattingDoesWhenALaterLineWouldStartLeftOfTheStatement` | no fix offered (withheld) |
| `FixLaysOutARightOperandAsFormattingDoesWhenALaterLineWouldStartLeftOfColumnZero` | no fix offered |
| `FixLaysOutARightOperandAsFormattingDoesWhenALaterLineWouldStartInColumnZero` | no fix offered |
| `FixLaysOutALeftOperandFromItsOpeningParenthesisBehindTheKeptRightOperandWhenALaterLineWouldStartLeftOfColumnZero` | no fix offered |
| `FixLaysOutALeftOperandFromItsOpeningParenthesisBehindTheKeptRightOperandWhenALaterLineWouldStartInColumnZero` | no fix offered |
| `FixLaysOutARightOperandAsFormattingDoesWhenAWhitespaceOnlyRawStringLineWouldStartLeftOfColumnZero` | no fix offered |
| `FixLaysOutARightOperandAsFormattingDoesWhenAWhitespaceOnlyRawStringLineWouldStartLeftOfTheStatement` | no fix offered |
| `FixMovesALineInANonRawInterpolationHoleNestedInARawStringOfTheRightOperandWithTheRawString` | unchanged (offered) |

**What the test implementer must still check.**
- Every other existing test whose operand has a moving later line left of its statement's indentation also turns into a no-fix test. The test implementer has to sweep for these; I did not run every row.
- Boundary tests that need writing: a moving line landing exactly in the indentation column, which stays offered (`b4`), and one column left of it, which is withheld.
- The kept side for the left operand also needs a test. The existing left-operand fixture with the right operand's block landing in column 8 can serve, with `+ Two` landing at or right of column 8.
- The RH2111 build failure of the test class (3189 lines > 3000) still blocks every build, as stated above.
