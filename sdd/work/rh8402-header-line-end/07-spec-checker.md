Role: spec checker
Commit: 796d7a7
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH8402.md`, RH8402-006; test `CommentBehindADelimitedHeaderOnItsLineIsReportedAndReplaced`, rows "Documentation comment" and "Delimited documentation comment"; change doc, change 3 | The tests assert, under RH8402-006, that for `/* Copyright (c) Example. */ /// <summary>Type</summary>` the fix writes a line break between the header and the documentation comment. These files are newly reported by this diff. No requirement states that line break for them: RH8402-006 demands it only "when code follows the run's last comment on its line", and a documentation comment is not code (it ends the run). RH8402-005's "text follows the header" sentence does not reach them, because its coverage sentence excludes a run that contains `copyright`. The fix already does this for old headers, so this is a clarification with no output change; RH8402-003 forces the line break, since the result would otherwise be reported again. Change 3 is headed "code or a comment on its line" and shows only a comment that is removed; a documentation comment is kept. | spec author |

## Checked
1. Change doc: ok. Required and present, `Accepted`, has `Visible output changes`, no task list; changes 1 to 4 are covered by answers 1A, 2A, 3A in `Decisions`. See finding 1 for the documentation-comment variant of change 3.
2. Specs match the diff: finding 1. RH8402-003 matches `StartsWithHeader`, including the header that ends with a line break; RH8402-005 and RH8402-006 match the unchanged fix; the SHARED-FIX-003 exception matches RH8402-006; SHARED-FIX-017 agrees with the withheld and offered examples.
3. IDs: ok. No new, renumbered, or removed ID.
4. Code owners: ok. Unchanged; `specs/README.md` row matches.
5. User documentation: ok. `documentation/rules/RH8402.md` is unchanged and consistent; no note on withheld fixes or corner cases.
6. Open questions: ok. All three are answered and recorded in the change doc and `00-lead.md`; the `#!` case is under `Follow-up candidates` and not newly written into a spec.
7. Coverage: ok. No new requirement. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Tags: ok. Every row of the test implementer's table carries its `[Requirement]` attributes; RH8402-003, -005, and -006 are each tagged on added tests.
9. Left behind: ok. `sdd/work/` holds only this run's folder.

Lane: `scripts/lane-check.sh behavior-change` confirms the claim.

## Note, not a finding
In RH8402-006's first sentence, the inserted "which SHARED-FIX-003 names as an exception" now sits directly in front of the colon that introduces "everything from the start of the file through the run's last comment", so that span reads as the explanation of the exception instead of the run. It can be tidied together with finding 1.
