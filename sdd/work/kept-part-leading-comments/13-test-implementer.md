Role: test implementer
Commit: a249e80
Verdict: tests written

Repair round 1, second test pass, for `00-lead.md` *Decisions taken* row 16 and the widened FMT-PIPE-037 bullet *A `///` comment whose markers do not line up* (`12-spec-author.md`). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Expected values come from FMT-PIPE-037. On the refused side the spec says "the phases lay them out", so the expected value is `main`'s output, which I measured. I copied the changed test class onto a throwaway worktree of `origin/main` (dc12bb4, now removed). All 24 rows of `FixLaysOutTheLinesAboveAMemberWhere*` pass there, including the three refused cells below in both modes. The lone-line test fails on `main`, as expected, because `main` does not keep the lines above.

All changes are in one file: `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.cs`. Every test listed has the rows LF/CRLF × parsed (`Diagnose`)/not parsed (`None`) and runs through `VerifyCodeFixWithEndOfLineAndDocumentationMode`. That helper re-analyzes the fixed source, so it also checks one-pass convergence.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| FixLaysOutTheLinesAboveAMemberWhereADocumentationCommentMarkerBehindABlockCommentStartsInTheColumnOfTheNextMarkers (**renamed and changed** from `FixMoves…InTheColumnOfTheNextMarkersWithTheMember`). Input: `/* a */ ///` with markers 18/18/18. Expected is now `main`'s output. Parsed: `/* a */` on its own line, then the three `///` lines, all in column 4. Not parsed: `/* a */ /// <summary>` on one line, the later lines in column 4. | FMT-PIPE-037, RH5404-003 | VerifyCodeFixWithEndOfLineAndDocumentationMode | fails in all 4 rows. Head keeps `/* a */ /// <summary>` in column 4 and leaves the later markers in 18 (parsed) or 12 (not parsed) instead of 4 |
| FixLaysOutTheLinesAboveAMemberWhereALaterDocumentationCommentMarkerStandsBehindABlockCommentInTheColumnOfTheOtherMarkers (**new**). The `/* a */` stands in front of the **middle** marker, and all markers are in column 18. The amended text covers "either line". Parsed: `/// <summary>`, `/* a */`, `/// x`, `/// </summary>`, each on its own line in column 4. Not parsed: `/* a */ /// x` on one line, every line in column 4 | FMT-PIPE-037, RH5404-003 | same | fails in all 4 rows. Head moves the lines by the shift (`/// <summary>` in 12, `/* a */ /// x` in 4, `/// </summary>` in 18 parsed or 12 not parsed) |
| FixLaysOutTheLinesAboveAMemberWhereADocumentationCommentMarkerStandsBehindTheEndOfABlockCommentThatSpansLines (**new**). The end `*/` of a block comment that spans lines is in front of the first marker, and all markers are in column 18. The spec author names this as text that can stand in front of a marker. Expected, from `main`: `/* a` in column 4, the later line `b */` keeps column 13, and the `///` lines are in column 4. Parsed, the `///` comment starts its own line. Not parsed, `b */ /// <summary>` stays one line | FMT-PIPE-037, RH5404-003 | same | fails in all 4 rows. Head keeps `b */ /// <summary>` and leaves the later markers in 18 (parsed) or 12 (not parsed) |
| FixKeepsABlockCommentAndADocumentationCommentOnOneLineAboveAMemberAsOneLine (existing, **widened** from LF/CRLF to all four rows; the assertion is unchanged). This is the lone-line exception next to the refused cells: `/* c */ /// <summary>x</summary>` with no `///` line directly above or below it stays with the member | FMT-PIPE-037, RH5404-003 | same (was VerifyCodeFixWithEndOfLine) | passes in all 4 rows |

Head run of the class: 34 failed, 104 passed (138 in total). The 34 are the 24 from `11-test-implementer.md`, minus the 2 parsed rows of the old same-column test, plus the 12 rows of the three tests above. I read each new diff. Only the lines above `_b` differ, and `int _b = 1+2;` keeps its code in every refused cell, on `main` and on the head.

## Scenarios (bug fix)
_Not a bug-fix run._

## Not covered, and why
- **The other row-11 tests** (cells (a) to (d), column 0, separated by a `//` line or a blank line, the aligned side, only the refused member's lines): their inputs have every marker first on its line, so the amended text decides them as the earlier text did. I left them unchanged.
- **A `/* */` comment in front of a marker where the markers also start in different columns**: both arms of the condition refuse it. The existing test `…MarkerBehindABlockCommentStartsInAnotherColumnThanTheNextMarkers` covers it.
- **A lone `/* */ ///` line with a `///` line separated from it by a blank line or a `//` line**: the two lines are not consecutive, so they are not compared. The existing separated-by-a-line tests cover that arm of "consecutive".
- **Other callers with `keepsLinesAboveParts: true`, and RH5303/RH5304 (`false`)**: the reasons in `11-test-implementer.md` still hold. The condition is about the trivia above a part, not about the caller.
- **Other existing tests with `*/ ///`** (`rg -l '\*/ ///' tests src`): they are formatter whole-document or public node-level tests, and RH8304/RH5048 analyzer tests. None reaches the layout-only mode with lines above kept, and the public overload passes `false`. Nothing to change.
- **Failure classes**: FC-003, both sides of the widened condition (text in front of the first, a later, or no neighbouring marker; same column), FC-040 (parsed and not-parsed rows), and FC-017 (exact output) are covered above. The other classes are unchanged from `11-test-implementer.md`.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests"
```

## Follow-up candidates
_None._
