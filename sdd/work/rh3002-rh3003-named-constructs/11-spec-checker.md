Role: spec checker
Commit: 24acf98
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| – | – | – | None. | – |

## Checked
1. ok. The change doc `sdd/changes/2026-12/rh3002-rh3003-named-constructs.md` is Accepted, has `Visible output changes`, and has no task list. Its Decisions record batches 1 to 3 and the 2147483648 and RH3002-011 decisions.
2. ok. RH3002-001, -002, -004, -006, -011, -012 and RH3003-001, -002 match the diff.
3. ok. RH3002-011 and RH3002-012 are inserted in sorted position in `requirement-ids.txt`. No ID was reused or removed.
4. ok. Code owners are unchanged, `sdd/specs/README.md` lines 84 and 85 match, and `SpecConsistencyTests` is part of the architecture run.
5. ok. The rule pages are unchanged, and the change doc's Decisions record why. The diagnostic ID range and `helpLinkUri` pages are unchanged and present.
6. ok. Every output question has an answer in `00-lead.md`. The 06 correction is a corrected prediction, not a question. The follow-ups are listed under `Follow-up candidates`.
7. ok. `scripts/test.sh --project architecture` gives `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. Every new requirement (RH3002-011 and RH3002-012 included) has a tagged test.
8. ok. The new and changed test methods carry `[Requirement]` tags as the tables list them. RH3002-011 and RH3002-012 are tagged, and RH3003-001 and RH3003-002 are tagged in the changed tests.
9. ok. Only this run's `sdd/work/` folder is on the branch. The lead deletes it before publishing.
