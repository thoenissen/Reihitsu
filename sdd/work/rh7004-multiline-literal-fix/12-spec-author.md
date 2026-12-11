Role: spec author
Commit: 0bd9892
Verdict: spec written

Repair round 1 for `11-spec-checker.md`, finding 1. My prompt named the outcome to write (the one lead decision 9, item 1, accepted). That is a recorded lead decision, so I wrote it, and confirmed against the built code that it is today's output on both fixes. I did not treat it as a hoped-for verdict.

The gap: the tab condition is worded "whitespace in front of the first character" of a moving line. A content line of a raw string literal that holds only whitespace has no such character, and it is not a blank line (SHARED-FIX-007 defines blank lines outside string literals). So none of RH7004-007, RH3004-006, and SHARED-FIX-007 gave it an outcome. All three had the same gap; all three are closed.

Change doc `sdd/changes/2026-12/moved-strings-and-comments.md` stays Accepted. Its decision *A whitespace-only content line of a raw string literal* gains one sentence: a tab on such a line withholds neither fix (lead decision 9). No visible output is added beyond decision 9: on `main` every spanning string withheld the fix. Rule pages unchanged (a corner case).

## Changed requirements

- RH7004-007 — clarified. One sentence: a whitespace-only raw content line has no first character that is not whitespace, so a tab on it does not withhold. The line moves with the literal, the four columns written as spaces in front of its whitespace, the tab kept. The "A tab elsewhere" list names the line, and the `Why` gains one sentence.
- RH7004-008 — clarified. New example after the empty-content-line example: the input and output of the test `WhitespaceOnlyContentLineOfAMovingRawStringWithATabMovesWithIt` (18 spaces + tab becomes 22 spaces + tab).
- RH3004-006 — clarified. The same sentence for the block-body path: the line moves by the shift. A shift to the right goes in front of its whitespace. A shift to the left takes only whitespace in front of the tab. The tab is kept. The "A tab elsewhere" list names the line. Why a left shift never reaches the tab: the compiler requires a whitespace-only line holding a tab to begin with the closing quotes' indentation (CS9003, checked below). That indentation is spaces, or the fix is withheld. And the RH3004 shift never crosses column 0 on a moving line, which includes the closing quotes' line.
- SHARED-FIX-007 — clarified. Where it hands the tab check to RH3004-006 and RH7004-007, one clause says a tab on a whitespace-only raw content line withholds neither fix, and the line moves as the bullet's later whitespace-only sentence states.

No ID added, removed, or retired; no `Uses` row or code owner changed.

## Examples for the tests

- RH7004-008, new example (whitespace-only raw line with a tab). Already covered by `WhitespaceOnlyContentLineOfAMovingRawStringWithATabMovesWithIt` (tagged RH7004-008), LF and CRLF. The clause itself is in RH7004-007. The lead may want that test to carry RH7004-007 as well. That is a test change, outside my lane.
- RH3004-006: no test pins a tab on a whitespace-only raw line on the block-body path. Fixtures `/tmp/sa12/r3in/left.cs` (shift -4) and `right.cs` (shift +26) give `fixed` today with the tab kept, so a test could be written from them. Whether to add one is the lead's call.

## Examples checked

- RH7004-008 new example: the spec block, with markup stripped, is byte-identical to `/tmp/sa12/r7in/ws.cs`. `scripts/apply-fix.sh RH7004 /tmp/sa12/r7in` gives `fixed` for LF and CRLF, and the diff is the example's output (22 spaces + tab), which is also the test's `fixedSource`. `scripts/compile-fixture.sh --lang-version 11` on `/tmp/sa12/r7in` and `/tmp/sa12/r7out`: both compile.
- RH3004-006, no example added. `scripts/apply-fix.sh RH3004 /tmp/sa12/r3in`: `fixed` 4/4. Left shift: 33 spaces + tab becomes 29 spaces + tab. Right shift: 16 spaces + tab becomes 42 spaces + tab. Both inputs compile.
- Compiler premise: `scripts/compile-fixture.sh /tmp/sa12/cmp`. A tab-only line, and 10 spaces + tab under a closing line of 16 spaces, give CS9003. 10 spaces alone compiles.
- `scripts/test.sh --project architecture`: Passed 282, Failed 0.

## Output questions

_None._ The outcome is lead decision 9, and it is today's output of both fixes.

## Internal choices

- The rule is stated in RH7004-007 and RH3004-006, where each fix's tab check lives, plus one clause in SHARED-FIX-007, where the check is handed out. The example is in RH7004-008, beside the other whitespace-only and empty content-line examples. Alternative: state it in SHARED-FIX-007 only. Rejected, because each fix's tab list would still read as silent.

## Follow-up candidates

_None._
