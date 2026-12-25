Role: test implementer
Commit: ccaaee345389c9db0875018249f6e0a664cce40b
Verdict: tests written

Repair round 1, test part of finding #1, for the text and examples of 0e569f2. 17 cases added to `RH3201DirectiveBehindCommentTests`; the class has 85, all green. No red test, no existing case changed.

## Tests
Every test runs under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| EmptyCommentsThatTogetherKeepCodeExcludedAreReportedWithoutACodeFix | RH3201-010; spec block 6, verbatim | VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed | green |
| FixIsWithheldForEveryCommentThatTogetherWithOthersKeepsCodeExcluded (11) | RH3201-010; each statement of block 6 on its own, and the failing members of 08-auditor.md | VerifyNoCodeFixIsOfferedWhereDocumentationIsParsed, then VerifyFixAll | green |
| LastOfTwoEmptyCommentsInFrontOfAGroupWithoutCodeStays (2) | RH3201-010, SHARED-FIX-002, SHARED-FIX-003; spec blocks 7 and 8, verbatim | VerifyFixAllLeavesTheLastComment (single fixes and Fix All) | green |
| LastOfSeveralEmptyCommentsStays, new row "Conditional directive of an active group" (`#if !NEVER`) | RH3201-010, SHARED-FIX-002, SHARED-FIX-003 | VerifyFixAllLeavesTheLastComment | green |
| FixIsOfferedWhereTheDirectiveStaysValid, 2 new rows: only a comment as disabled text; comment behind a group whose directive stands on a line without code | RH3201-010; other side of the condition | VerifyCodeFixWithEndOfLine | green |

Where no fix is offered, Fix All has nothing to start from. The 11 cases therefore run it on a file with one more empty `//` whose fix is offered: only that comment goes, by single fix and by Fix All.

Check that the tests can fail: in a temporary worktree, since removed, with the result of `KeepsTheTokensApart` ignored, the 12 withheld cases fail with "No code fix may be offered" and the other 73 pass. In that run the 12 stop at this first assertion, so their Fix All part was not seen failing.

## Not covered, and why
- One empty comment in front of disabled code: pinned by `FixIsWithheldBetweenCodeAndAConditionalGroupWithDisabledText`.
- `#pragma` without disabled code behind it: pinned by `LastOfTwoEmptyCommentsThatKeepADirectiveValidStays` and `LastOfSeveralEmptyCommentsStays`.
- `#region` with several comments, and the two "holds" rows of 08-auditor.md with comments on lines of their own: not added; the new paragraph changes nothing there.

## Commands
With the timing-log prefix of `squad/README.md`. The timing log also holds the run in the temporary worktree.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3201DirectiveBehindCommentTests"` (85 passed)
- `scripts/test.sh --project architecture` (368 passed)

## Follow-up candidates
_None._
