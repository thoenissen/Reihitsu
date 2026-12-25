Role: spec checker
Commit: 9709574
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH5602.md`, RH5602-004, the example (spec not in the diff) | It shows the fix turning `int y; /* note */` followed by three spaces into the line without them. That line holds a comment RH5104 reports, and SHARED-FIX-017 counts a change of the whitespace at a line's end. `apply-fix.sh RH5602` on the example (LF and CRLF) fixes the other three lines, gives `no-fix-offered` for this one, and leaves its spaces. The change doc's `Affected requirements` does not list RH5602-004 either. | spec author |
| 2 | 1 | `sdd/changes/2026-12/comments-withhold-fixes.md`, `Affected requirements` | SHARED-CASING-010, clarified by this branch (decision 10), is not listed. The other 101 requirement IDs listed are exactly the other requirements whose text or examples differ from `main`. | spec author |

## Checked
1. Change doc: present, `Accepted`, has `Visible output changes` and `Decisions`, no task list; finding 2.
2. Specs match the diff: finding 1.
3. IDs: ok (RH5104-010 and SHARED-FIX-017 added at their sorted places; no ledger line of `main` removed).
4. Code owners: ok (`CommentLineUtilities` named in `code-fixes.md` and `specs/README.md`; architecture tests pass).
5. User documentation: ok. `general-notes.md` carries the text of change-doc entry 9; `apply-fix.sh` on the Violation blocks of RH5409 to RH5411 gives their Correction; `RH5104.md` needs no change.
6. Open questions: ok. The handovers 05, 07, and 10 list none, and questions 1 to 18 are answered.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Tags: ok. Every tag a test adds is in the tables of 06 or 08, and RH5104-004 to -008, -010, SHARED-FIX-017, and SHARED-CASING-010 are each tagged on an added test. Checked by script over the added tags.
9. Left behind: ok (only `sdd/work/2290-comments-withhold-fixes/`).

## Notes for the lead
- Finding 1 was found by a text heuristic over before/after blocks of the analyzer and shared specs, with `apply-fix.sh` on a selection of its hits. It is not a run of every unchanged example.
- `00-lead.md` says no follow-up candidates, but `03-skeptic.md` names one for "the cells A leaves" (the RH5104 fix writes a comment where the formatter refuses it), and `05-spec-author.md` reports such a case (`/* one */` in front of the `;`). It is not an open question, so it is no finding; the lead should apply the follow-up filter or record why not.
