Role: spec checker
Commit: e041394
Verdict: consistent

The prompt carried no intended fix or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| - | - | - | none | - |

## Checked
1. ok. Change doc `sdd/changes/2026-12/kept-part-leading-comments.md` exists, Accepted, has Visible output changes (1-11) and Decisions for the maintainer's answers (1A/2A, batch 2 1A/2A).
2. ok. FMT-PIPE-037 added; RH5303-005, RH5304-004, RH5404-003, SHARED-FIX-013, FMT-INDENT-009/010 amended; the diff behavior (lines above a part keep text and move with the part, RH5303/RH5304 as before, tab withholding) is stated.
3. ok. FMT-PIPE-037 is the next free ID, inserted at its sorted position in requirement-ids.txt; no other ID touched.
4. ok. KeptLinesAbove added to the pipeline.md owners and to sdd/specs/README.md; the architecture tests find all owners.
5. ok. No rule page under documentation/rules/ is touched; none affected (code-fix output of RH5404 pages not changed in this diff).
6. ok. All four output questions answered (00-lead.md); none open, none in the spec; follow-up candidates: none.
7. ok. `scripts/test.sh --project architecture`: Passed! - Failed: 0, Passed: 295, Skipped: 0, Total: 295. FMT-PIPE-037 is covered.
8. ok. New tests carry [Requirement] tags matching the 05 table (FMT-PIPE-037 on the RH5404/RH5403/RH5417/RH5305 tests, SHARED-FIX-013, RH5404-003, RH5303-005, RH5304-004); the cost test (FC-046) is untagged as listed, verifying no requirement.
9. ok. sdd/work/ holds only this run's folder (to be deleted by the lead before publishing).
