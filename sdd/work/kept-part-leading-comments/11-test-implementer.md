Role: test implementer
Commit: 7947388
Verdict: tests written

Repair round 1. These tests cover audit finding #1 (cells (a) to (d)) and `00-lead.md` *Decisions taken* rows 11 and 15, as the spec author wrote them into FMT-PIPE-037 (`10-spec-author.md`). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Expected values come from FMT-PIPE-037. In a refused cell, the spec says "the phases lay them out". So the expected value is `main`'s output, and I measured it. The whole class ran on a throwaway worktree of `origin/main` (dc12bb4, now removed). Every refused cell below passes there, in all four rows: (a), (b), (c), (d), and the `/* */` refused cell, the latter with its parsed and not-parsed expectations. The aligned-side tests fail on `main` as expected, because `main` does not keep the lines above.

All changes are in one file: `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.cs` (now 1682 lines). Every new test has the rows LF/CRLF × parsed (`Diagnose`)/not parsed (`None`) and goes through `VerifyCodeFixWithEndOfLineAndDocumentationMode`, except the whitespace test, which has LF/CRLF. Each test re-analyzes the fixed source, so one-pass convergence is checked too.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| FixMovesEveryLineOfADocumentationCommentThatSpansLinesWithTheMember (existing, **changed**: parsed-only becomes all four rows; the assertion is unchanged; the aligned side, markers all in 12 → 6; auditor: "cannot falsify … FC-040") | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLineAndDocumentationMode | passes (both modes) |
| FixLaysOutTheLinesAboveAMemberWhoseDocumentationCommentMarkersStartInDifferentColumns (cell (a), the spec example: 12/10/14) | FMT-PIPE-037, RH5404-003 | same | fails in all 4 rows: lines at 6/6/6 instead of the phases' 4/4/4 |
| FixLaysOutTheLinesAboveAMemberWhereALaterDocumentationCommentMarkerStartsInColumnZero (cell (b): 12/0/12) | FMT-PIPE-037, RH5404-003 | same | fails in all 4 rows: 6/6/6 instead of 4/4/4 |
| FixLaysOutTheLinesAboveAMemberWhereOnlyTheFirstDocumentationCommentMarkerStartsInColumnZero (cell (c): 0/12/12) | FMT-PIPE-037, RH5404-003 | same | fails in all 4 rows: 0/12/12 instead of 4/4/4 |
| FixLaysOutTheLinesAboveAMemberWhoseDocumentationCommentMarkersStartInDifferentColumnsAndWouldLandLeftOfTheDeclarationsLine (cell (d): markers 6/5/6, shift −2, declaration's line at 4) | FMT-PIPE-037, RH5404-003 | same | fails in the parsed rows (4/4/4 instead of 8/8/8). The not-parsed rows already pass, as the auditor reported |
| FixKeepsADocumentationCommentThatSpansLinesInColumnZeroAboveAMemberThatMoves (all markers in column 0, the same-column side "column 0 included") | FMT-PIPE-037, RH5404-003 | same | passes |
| FixMovesTwoDocumentationCommentsInDifferentColumnsWithACommentLineBetweenThemWithTheMember (12, `//` line, 14: not compared, all move −6) | FMT-PIPE-037, RH5404-003 | same | passes |
| FixMovesTwoDocumentationCommentsInDifferentColumnsWithABlankLineBetweenThemWithTheMember (12, blank, 14: not compared, all move −6, the blank line stays) | FMT-PIPE-037, RH5404-003 | same | passes |
| FixLaysOutTheLinesAboveAMemberWhereADocumentationCommentMarkerBehindABlockCommentStartsInAnotherColumnThanTheNextMarkers (`/* a */ ///` marker 18, next markers 12: refused). Mode-dependent expectation, both taken from `main`: parsed, FMT-DOC-001 puts the `///` on its own line behind `/* a */`; not parsed, one line. All at 4 | FMT-PIPE-037, RH5404-003 | same | fails in all 4 rows: `/* a */ /// <summary>` kept, later lines at 12 instead of 4 |
| FixMovesADocumentationCommentWhoseFirstMarkerStandsBehindABlockCommentInTheColumnOfTheNextMarkersWithTheMember (`/* a */ ///` marker 18, next markers 18: same column, all move −6 → marker 12) | FMT-PIPE-037, RH5404-003 | same | **fails in the parsed rows**: later markers stay at 18 instead of 12. The not-parsed rows pass. See the note below |
| FixLaysOutOnlyTheLinesAboveTheMemberWhoseDocumentationCommentMarkersStartInDifferentColumns (`// c` + `///` 12/10/12 above `_b`, `// d` above `_c`: "none of the lines above that part" covers `// c`, and the refusal does not reach `_c`'s lines) | FMT-PIPE-037, RH5404-003 | same | fails in all 4 rows: `// c` and the doc lines at 6 instead of 4. `// d` at 6 already holds |
| FixRemovesTheWhitespaceBehindABlockCommentAboveAMemberAndKeepsTheWhitespaceAtTheEndOfACommentLine (row 15: `/* c */···` loses its spaces, `// d···` keeps them) | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLine + ExpandWhitespaceMarkers | passes (a guard, as the spec author predicted) |

Head run of the class: 24 failed, 104 passed. The 24 failures are exactly the rows listed above as failing. I read each diff: only the lines above the refused part differ, or the later markers in the `/* */` same-column case. `int _b = 1+2;` keeps its code in every refused cell, on `main` and on the head.

**Note for the implementer (same-column side behind `/* */`, parsed).** For input `/* a */ /// <summary>` with the marker in column 18, then `/// x` and `/// </summary>` with markers in 18, and `int _b` moving −6, the head gives `/* a */` in column 4 with its marker in 12, but leaves the later markers in 18. FMT-PIPE-037 *Columns* puts them at 12, the shift. The not-parsed rows give 12. This is the same two-owner cause as finding #1 (`AlignContinuationExteriorMarkers` versus `KeptPartLayout`), on the side the refusal does not cover. That is an observation, not a diagnosis.

## Scenarios (bug fix)
_Not a bug-fix run._

## Not covered, and why
- **RH5403, RH5417, RH5305, and the other `keepsLinesAboveParts: true` callers.** Each passes the same flag to `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync`. That call reaches `ReihitsuFormatter`'s internal overload (`linesAboveSpans`) and then `KeptPartLayout`, where `keptParts.KeepsLinesAbove(partIndex)` is checked (`rg -n "keepsLinesAboveParts|KeepsLinesAbove" src`). The new condition is about the trivia above a part, not about the caller. A misaligned `///` above a statement would only exercise the same path. RH5404 is the caller the spec examples name.
- **Callers with `keepsLinesAboveParts: false` (RH5303, RH5304).** The lines above are laid out by the phases on both sides of the new condition. The existing RH5303/RH5304 "must stay" tests cover that.
- **SHARED-FIX-013, a tab in front of a moving `///` line of a refused part.** The spec author left the guard unchanged ("conservative over-withholding"), and the existing tab tests pin it. No new condition reaches it.
- **A single `///` line next to a `/** */` comment.** The condition compares two consecutive `///` lines only. `/** */` lines are not `///` markers, and existing tests cover them.
- **Formatter idempotency and whole-document formatting.** The public overload passes `false` (auditor FC-010 to FC-012). The code-fix verifier re-analyzes the fixed source, so the fix converges in one pass.
- **Failure classes.** FC-003 (both sides of the condition: same column, different column, separated by another line, column 0, behind `/* */`), FC-040 (parsed and not-parsed rows on every new test), and FC-017 (exact output) are covered above. The auditor's dismissals of the other classes still hold, because this round adds only a condition on the lines above a part.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests"
```

## Follow-up candidates
_None._
