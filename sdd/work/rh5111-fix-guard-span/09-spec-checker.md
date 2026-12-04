Role: spec checker
Commit: e577d97
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

None.

## Checked
1. Change doc: ok. `sdd/changes/2026-12/rh5111-fix-guard-span.md` is required (the code fix is offered where it was withheld), `Accepted`, has no task list, has `Visible output changes`, and its `Decisions` records the maintainer's B, 2A and 3A answers.
2. Specs match the diff: ok. RH5111-005 states the narrowed guard, the principle outside the two gaps, and the gap behind the `=` by reference to FMT-UNSUP-020 and SHARED-FIX-010. It keeps the one-requirement format, with `Why:`, examples, and `{|RH5111:...|}` markup. The provider change matches it.
3. IDs: ok. RH5111-005 is changed in place; no ID is added, reused, or removed, and `requirement-ids.txt` is untouched.
4. Code owners: ok. The owner types are unchanged and the `Uses` row gains only existing IDs. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.
5. User documentation: ok. The rule page is unchanged, and the change doc says why: it does not describe when the fix is withheld.
6. Open questions: ok. Q1, Q2 and Q3 have answers under `Maintainer answers` in `00-lead.md`; the spec author's handovers 02 and 04 and the skeptic's handover 03 list no unanswered output question. The one follow-up candidate (the formatter's directive-aware list layout) is under `Follow-up candidates`.
7. Coverage: ok. RH5111-005 is covered by `[Requirement("RH5111-005")]` tests, 27 in the new FixGuard file plus the 4 changed or renamed tests in the analyzer and conditional-access test files. The architecture result is quoted under check 4. `scripts/lane-check.sh behavior-change`: confirmed.
8. Test tags: ok. Every test listed in handover 05 carries its requirement tag. The remaining tags are SHARED-FIX-010 on three withheld-by-formatter tests and SHARED-FIX-002 on the Fix All tests. The examples named by the spec author (the conditional-access example and the two variants, the `value`/`other` example) are tagged on the changed tests.
9. Nothing left behind: ok. `sdd/work/` holds only this run's directory. The lead deletes it before publishing.
