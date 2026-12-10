Role: spec checker
Commit: a28a247
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

## Checked
1. ok. The change doc `sdd/changes/2026-12/rh3201-comment-at-line-start-keeps-indentation.md` exists for RH3201-008, which is new behavior. It is `Accepted` and has no task list. It has `Visible output changes` and `Decisions`, and the Decisions record answer 1A and the indentation-keeping decision. The clarifications (RH3201-005/-007, RH3001-007, RH3005-008, RH3101-005, RH3105-005) need no change doc, and none was written for them.
2. ok. RH3201-008 is in the required format (normative sentence, Why, example). It matches the production diff, which adds the new branch and switches to DocumentOrderFixAllProvider under SHARED-FIX-002. The clarifications write down existing behavior.
3. ok. RH3201-008 is the next free ID and sits at its sorted position in requirement-ids.txt. Nothing was reused or removed.
4. ok. Owners are unchanged, and `sdd/specs/README.md` still matches. `Uses` lists SHARED-FIX-003 and SHARED-FIX-006. SpecConsistencyTests passed in the architecture run.
5. ok. No rule page change was needed; the normal case is unchanged. `documentation/rules/RH3201.md` exists.
6. ok. Output question 1 was answered (1A); decisions 3 and 4 are recorded; the spec author's 04 and the skeptic's 03 leave none open. Follow-up candidates: none.
7. ok. `scripts/test.sh --project architecture`: "Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282". RH3201-008 has 19 covering tests.
8. ok. Every RH3201 test the diff adds or retags has its `[Requirement]` tag as the 05 table lists. The ten generic-name tests carry RH3001-007, RH3005-008, RH3101-005, or RH3105-005. Every requirement named under "Examples for the tests" is tagged on at least one test.
9. ok. The only `sdd/work/` directory is this run's (`rh3201-safe-fix-inputs`); the lead deletes it before publishing.
