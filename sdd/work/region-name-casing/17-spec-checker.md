Role: spec checker
Commit: fe7efd7
Verdict: consistent

No intended fix, suspected cause, or hoped-for verdict was in my prompt. (The launch context held short maintainer replies to the lead; I did not use them.)

Third check, after repair round 1. Compared in detail: the delta since c1829e9 that belongs to this run (0f479b9, c4212b8, e6494fb, 0cb4f2a, 0ecfe88). For unchanged paths the results of 07 and 10 stand.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

Findings of 11-auditor.md, as far as they concern what is written down: 1 is decided by maintainer answer 7 (SHARED-REGGROUP-008, RH7311-004, change doc); 2 by answer 8 and decisions 14 and 15 (SHARED-TYPEREGION-006, SHARED-REGGROUP-007, one owner in `PrescribedRegionNameUtilities`); 3 is fixed (the change doc's *An excluded base list does not count* names the nested type).

Note, not counted: `RegionThatOpensInTheHeaderOrganizesTheType` (RH7305) and `RegionThatOpensInTheHeaderIsComparedWithTheRegionsOfTheType` (RH7309), both untagged, pin that a region opened in a type's header counts as the type's, while SHARED-TYPEREGION-006 says "braces" for these two rules. The behavior is that of `main`, the diff does not change it, and the mismatch is under *Follow-up candidates* in 00-lead.md.

## Checked
1. Change doc: ok. Required, `Accepted`; the visible changes added in the round (compiled region around an excluded branch, header and trailing `;`) are listed, and answers 7 and 8 are in `Decisions`; SHARED-TYPEREGION-006 is under `Affected requirements`.
2. Specs match the diff: ok. SHARED-REGGROUP-008's two conditions match `IsPrescribedInAnyBranch` (RH7302, RH7306, RH7307, RH7311; RH7308 calls `IsPrescribed`); SHARED-REGGROUP-007 and SHARED-TYPEREGION-006 match `RegionDirectiveUtilities.GetOwningTypeDeclaration`.
3. IDs: ok. No ID added in the round; the 8 of the branch are at sorted positions, none removed.
4. Code owners: ok. No `Code owners` row changed in the round; architecture tests pass.
5. User documentation: ok. No rule page or README change in the round.
6. Open questions: ok. 12 to 16 raise none; the third batch is answered; follow-ups are recorded in 00-lead.md.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367".
8. Tags: ok. The tagged tests of 13 carry the requirements its table names; the untagged ones (cost, RH7305, RH7309) are listed against no requirement.
9. Left behind: ok. Only `sdd/work/region-name-casing/`.

Also run: `scripts/lane-check.sh behavior-change`: confirmed. `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH730|FullyQualifiedName~RH731|FullyQualifiedName~RH740|FullyQualifiedName~RH741"`: 811 of 811 pass.
