Role: spec checker
Commit: cfcf26b
Verdict: findings

Repair round 1. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 6 | `sdd/work/excluded-string-region-lines/00-lead.md`, *Follow-up candidates* | The follow-up candidate of handover 11 is not listed: SHARED-FIX-015 states that a rename leaves a reported tab in another document as written, but a tab on a directive line in front of a reference the renamer qualifies there could be rewritten, also without an opening (not run). Its `Why:` ("so a tab there does not matter") rests on the same point. The requirement's normative text is as on `main`. | lead |

## Checked

1. ok. The change doc is `Accepted`; the repair adds section 11 (a withheld fix for a rare class, demanded by SHARED-FIX-003 and recorded under *No fix changes a kept line*). `Affected requirements` equals the 34 requirements whose text `git diff origin/main...HEAD` changes (scripted, no difference either way).
2. ok. SHARED-FIX-018 (result decides, other documents, Fix All) and SHARED-CASING-010 match `ChangesKeptDirectiveAsync`, the casing base, and RH2001. The layout-only repair, including the `#endregion` line without an opening, brings the code to FMT-PIPE-035, FMT-PIPE-037, and FMT-PIPE-044. The new flag of the kept values is a plain value (FMT-PIPE-024). The RH5601 change alters no behavior. Spec examples were not re-run by hand; handover 12 reports the three RH4002 examples as run.
3. ok. The repair adds no ID; the ledger diff against `main` only holds the earlier additions, and the architecture run passes.
4. ok. No new type and no owner changed; `SpecConsistencyTests` runs within check 7.
5. ok. No rule page changes; a withheld fix for a corner case needs none.
6. Finding 1. Handovers 11 to 14 raise no output question; the other candidates are listed.
7. ok. `scripts/test.sh --project architecture` (Release, with build: 0 warnings), on cfcf26b: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. ok. The `[Requirement]` attributes of the tests added in the repair match the `Tests` table of handover 12; SHARED-FIX-018 and SHARED-CASING-010, named under `Examples for the tests` in handover 11, are tagged.
9. ok. `sdd/work/` holds only this run's folder.
