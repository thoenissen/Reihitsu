Role: spec checker
Commit: 2b8c0c6
Verdict: findings

Checked `git diff origin/main...HEAD` (origin/main 6ff1143). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 2 | `sdd/changes/2026-12/rh7303-regions-inside-elements.md`, *Visible output changes* and *What* (RH7303-006 / RH7310-005 bullet) | Two RH7310 fix results differ from `main` and are not listed. With `/* a */ // b` directly above the `#region` and code directly below the `#endregion`, `main` offers the fix and the branch withholds it. With `int _a; /** a */` on the line above the `#region`, `main` withholds it and the branch offers it. Both follow the unchanged statement of RH7310-005 (lead decisions 17, 18), and tests `NoFixIsOfferedForEveryCommentFormThatStandsDirectlyAboveTheRegion` and `FixIsOfferedForEveryCommentFormThatStartsBehindCodeAboveTheRegion` pin them. The *What* bullet says the RH7310 fix "is already withheld in the same case", which does not hold for the first input. The `main` results are taken from `06-spec-author.md` and `07-test-implementer.md`, not run again here. | spec author |
| 2 | 1 | Same file, *Decisions* against visible changes 18, 19, and 21 | No entry records a decision for these three: RH7309 fix withheld, RH7303 fix withheld for a comment, `#endregion` without `#region` reported. There is no maintainer answer for them; `00-lead.md` decisions 4, 5, 13, and 20 decide them as not in question (withheld fix for a rare input class; an unchanged requirement demands the report). Check 1 and `sdd/README.md`, *Change docs*, ask for a recorded answer for every listed change. No output question is open. | spec author |

## Checked
1. Change doc: required, present, `Accepted`, has `Visible output changes`, no task list; findings 1, 2.
2. Specs against the diff: every behavior of the production diff is stated by a requirement and none contradicts it (RH7303, RH7304, RH7309-005, RH7310, SHARED-TYPEREGION-005 to -008, SHARED-FIX-007, FMT-UNSUP-023); formats ok. The change-doc gap is finding 1.
3. IDs: ok. RH7303-006 and SHARED-TYPEREGION-007, -008 are the next free numbers, at their sorted positions; no ledger line removed.
4. Code owners: ok. No type added, renamed, or removed; `SpecConsistencyTests` passes within the architecture run.
5. User documentation: ok. `documentation/rules/RH7303.md` matches the spec, names no formatter, keeps the footer; its examples are unchanged. The pages of RH7304, RH7305, RH7309, RH7310, and RH7311 state nothing the change contradicts.
6. Open questions: ok. All questions of `01-`, `02-`, `04-spec-author.md` and `03-skeptic.md` are answered (two batches) or recorded as decided by an answer (decision 9); `06-` and `10-` have none. The one candidate of `06-spec-author.md` is repaired in the run (decision 17).
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367". Each new requirement (RH7303-006, SHARED-TYPEREGION-007, -008) is tagged on new tests.
8. Tags: ok. The tags of the added and newly tagged tests agree with the `Tests` tables of `05-`, `07-`, `09-test-implementer.md`; every requirement under *Examples for the tests* is tagged on a new test.
9. Left behind: ok. Only `sdd/work/rh7303-executable-places/`.
