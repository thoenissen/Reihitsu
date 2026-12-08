Role: spec checker
Commit: 08d3efe3
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/formatter/indentation.md` line 3551 (FMT-INDENT-034, last paragraph) | States that the RH5308 fix of `var s = ( // c⏎x + 3) > 0 ? 1 :⏎2;` gives `x + 3) > 0` column 12. Under RH5308-004 and FMT-PIPE-035 the condition is a part that keeps its code and moves with its first line, and the updated test expects column 8. The file is not in the diff, so the contradiction is unfixed. The RH5302 example just above it (lines 3521-3543) is outside this diff and stands. | spec author |

## Checked
1. Change doc: ok. `sdd/changes/2026-12/layout-fix-parts-keep-their-code.md` is Accepted, has `Visible output changes` and `Decisions`, and has no task list. The lead's file records the batch 1-5 answers for the visible outputs.
2. Specs match the diff: finding 1. The other requirements are consistent with the diff as far as read; no format defect found.
3. IDs: ok. FMT-PIPE-035 and SHARED-FIX-013 are the next free numbers and sit at their sorted positions in `requirement-ids.txt`. Nothing was reused or deleted.
4. Code owners: ok. `sdd/specs/README.md` lists KeptParts, KeptPartSkippingRewriter, KeptPartLayout, and ConstructPartsCodeFixUtilities. The SpecConsistency tests pass inside the architecture run.
5. User documentation: ok. The diff changes no rule page. The `### Correction` examples of the eleven affected rules are already formatted code and are unaffected by the part write-back. I did not run the code fixes on them.
6. Open questions: ok. The lead's file records every output question as answered (batches 1-5) and every outside question under Follow-up candidates.
7. Coverage: ok. `scripts/test.sh --project architecture` gave "Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282". Every new or changed requirement has a covering `[Requirement]` test (FMT-PIPE-035 in 10 files, SHARED-FIX-013 in 11, each RH5xxx requirement in 1 or more). `scripts/lane-check.sh behavior-change` confirms the lane.
8. Tags: ok. Every requirement in the 09 spec author's "Examples for the tests" (FMT-PIPE-035, RH5101-003, RH5404-003) has a tagged test. I did not compare the 06/10 `Tests` tables with the tags method by method.
9. Leftovers: ok. Only `sdd/work/layout-fix-part-writeback/` is tracked under `sdd/work/`, and the lead deletes it before publishing.
