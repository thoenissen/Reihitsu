Role: test implementer
Commit: 409614a
Verdict: tests written

This pass pins the behavior that `00-lead.md` *Decisions taken* row 22 accepts. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

The rule comes from SHARED-FIX-013 (*Withholding*): the tab clause applies only "where the lines above the parts stay with them". FMT-PIPE-037 says that the lines above a part whose `///` markers do not line up do not stay with it.

On the offered side, the expected value is `main`'s output. I checked it by copying the changed test class onto a throwaway worktree of `origin/main` (851157a, now removed). All 8 rows of the two `…MarkersDoNotLineUp` tests pass there.

I also ran the class on a throwaway worktree of f419610, the commit before the shared predicate. There the same 8 rows fail, and they fail for the right reason: the fix is withheld, so the source comes back unchanged, which is the row-17 behavior. The 8 rows of the lined-up side pass there.

The guard counts a tab as one column (`MarkersLineUp` compares character offsets). So on the lined-up side, `⇥` followed by 11 spaces puts the marker at offset 12, the same column as the other markers.

All four tests are in `tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.cs`. Each has the rows LF/CRLF × parsed (`Diagnose`) / not parsed (`None`). The offered tests use `VerifyCodeFixWithEndOfLineAndDocumentationMode`, which re-analyzes the result and so also checks one-pass convergence.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| FixIsOfferedForATabInFrontOfTheFirstLineOfADocumentationCommentAboveAMemberWhoseMarkersDoNotLineUp. The markers are at offsets 12 (`⇥` + 11 spaces), 10 and 14. Expected (from `main`): the three `///` lines are in column 4, the tab is gone, and `int _b = 1+2;` keeps its code | SHARED-FIX-013, FMT-PIPE-037 | VerifyCodeFixWithEndOfLineAndDocumentationMode | passes on head (4 rows); fails on f419610 (withheld) |
| FixIsOfferedForATabInFrontOfALaterLineOfADocumentationCommentAboveAMemberWhoseMarkersDoNotLineUp. The tab is on the middle `///` line, which is inside the doc-comment trivia when parsed. The markers are at 12, 10 and 14. The expected value is the same | SHARED-FIX-013, FMT-PIPE-037 | same | passes on head (4 rows); fails on f419610 (withheld) |
| NoFixIsOfferedForATabInFrontOfTheFirstLineOfADocumentationCommentAboveAMemberWhoseMarkersLineUp. This is the other side of the condition (FC-003): a three-line `///` comment with every marker at offset 12 and the tab on the first line | SHARED-FIX-013 | VerifyNoCodeFixIsOffered(source, documentationMode) | passes on head (4 rows) |
| NoFixIsOfferedForATabInFrontOfALaterLineOfADocumentationCommentAboveAMemberWhoseMarkersLineUp. The same, with the tab on the middle line | SHARED-FIX-013 | same | passes on head (4 rows) |

Head run of the class: 154 passed, 0 failed.

## Scenarios (bug fix)
_Not a bug-fix run._

## Not covered, and why
- **Coverage first on the withholding side.** `NoFixIsOfferedForATabInFrontOfADocumentationCommentAboveAMember` already pins a tab before a one-line `///` comment, but only in the default `Parse` mode. No existing test pinned a multi-line comment whose markers line up, a tab on a later `///` line, or the `None` mode. In parsed mode a later line takes a different branch of `HoldsTabInFrontOfMovingLineAbove` (the trivia starts before the line). That is why I added the two withholding tests.
- **No existing test asserts withholding for the row-17 class.** `23-implementer.md` reports this, and the full class plus all guard callers pass on head. So I changed no test.
- **Other callers of the guard (RH3005, RH5308, RH53xx, RH54xx, RH51xx).** They all reach the one predicate, `SyntaxIndentationUtilities.LinesAboveStayWithPart`, through `ConstructPartsCodeFixUtilities.HoldsTabInFrontOfALineOfAPart` (`rg -n "LinesAboveStayWithPart" src --type cs`: one definition, two consumers, `KeptParts.Mark` and that guard). The condition being pinned lives inside that shared method and does not depend on the caller, so one rule's tests cover it. RH3005 and RH5308 are covered for first-token trivia by the row-20 tests.
- **The refused class where lines above would land left of the target's line.** That refusal is the formatter's (`KeptParts.FailedLinesAbove`), not part of the predicate, and its guard behavior did not change in row 21.
- **Failure classes.** Covered here: FC-003 (both sides of the markers condition), FC-040 (both documentation modes), FC-017 (exact output), and line endings. The others are unchanged from `13-test-implementer.md`.

## Commands
```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests&(FullyQualifiedName~MarkersDoNotLineUp|FullyQualifiedName~MarkersLineUp)"
```

## Follow-up candidates
_None._
