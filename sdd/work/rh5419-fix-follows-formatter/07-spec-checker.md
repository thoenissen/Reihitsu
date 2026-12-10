Role: spec checker
Commit: 495e67f
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| | | | None. | |

## Checked
1. ok. The change doc `sdd/changes/2026-12/rh5419-fix-follows-formatter.md` is present and the change needs it (the fix's boundary changes). It is `Accepted`, has no task list, has `Visible output changes`, and its `Decisions` records Q1 A and Q2 A.
2. ok. RH5419-003 and RH5419-004 are changed in place, with the normative sentence, `Why:`, and examples with `{|RH5419:…|}` markup. FMT-BREAK-058 and SHARED-DIAG-010 are reworded and agree with the diff, which deletes the fix's own join and guard.
3. ok. No ID is added, retired, or renumbered. `requirement-ids.txt` is untouched.
4. ok. No owner type changed. `scripts/test.sh --project architecture` finished with `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.
5. ok. `documentation/rules/RH5419.md` is untouched and states nothing about the withheld fix. Its `### Correction` is unaffected.
6. ok. No open output question. Q1 and Q2 are answered in `00-lead.md`. The answered pattern of decision #8 is to go into the PR Review notes.
7. ok. The spec diff touches an enforced spec with no new requirement, and the architecture project passes (see 4). Every changed spec example has a covering `[Requirement]` test.
8. ok. All 11 added tests in the RH5419 analyzer tests and the formatter test carry `[Requirement("RH5419-004")]`, and also `RH5419-003` where the `Tests` table lists it. Every example named under `Examples for the tests` is tagged on at least one added test.
9. ok. `sdd/work/` holds only this run's directory.
