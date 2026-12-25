Role: spec checker
Commit: ec759bf
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Scope: the findings of `24-spec-checker.md`, and `HEAD` against the automatic merge of 7a942e3 with da0ea35.

## The findings of `24-spec-checker.md`

Both are resolved.

- **1:** RH5104-007 now names the excepted documentation: that of the declaration whose first token is the first one behind the start of the target line. This matches `WouldPassCommentOrDirective`. The input of decision 24 has its example and a tagged test; `apply-fix.sh RH5104` offers the fix on da0ea35 and none on ec759bf, LF and CRLF, as the new row of change-doc entry 18 says.
- **2:** the last sentences of the second paragraph exempt step 1 only and say that a line reached by step 3 is judged, as `TryFindTargetLine` does. The example `// items` no longer contradicts it.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/2026-12/comments-withhold-fixes.md`, `Affected requirements` | RH5108-004 is missing. Its text differs from `main` since the second merge (its last example now states no fix in every documentation mode and has a new pair inside an interpolated string), as RH5101-004, RH5102-004, RH5107-004, and RH5109-004 do, which are all listed. It is the only requirement that differs from da0ea35 and is not listed; only RH5108-003 is there. | spec author |

## Checked
1. Change doc: finding 1. Otherwise ok: the added text of *What*, entry 8, entry 18, `Depends on`, and *Earlier decisions this replaces* holds. Run on da0ea35 and ec759bf, LF and CRLF: the RH5114 and RH3208 fixes of entry 8 are offered before and not after; the RH5002 fix stays. No further fix that `comment-that-documents-nothing.md` shows was found withheld (RH8308, RH3202, RH5203, RH5405, RH5030, and RH5306 on its `P` run the same on both).
2. Specs match the diff: ok. The repairs in `src/` (RH5114 gap, the deleted RH7004 condition, the rename) are stated by SHARED-FIX-017, RH5114-003, RH7004-004, and RH7004-007. The "MUST NOT withhold the fix" sentences of RH5101-004, RH5107-004, and RH5108-004 are limited by SHARED-FIX-017, *Other requirements about comments*.
3. IDs: ok (no ID added or removed; architecture tests).
4. Code owners: ok (`ReportedCommentLineUtilities` for SHARED-FIX, the `Core` class `CommentLineUtilities` for SHARED-COMMENT, index rows match).
5. User documentation: ok (the merge repair changes nothing under `documentation/`).
6. Open questions: ok (`25`, `26`, `27` list none).
7. Coverage: ok. `scripts/test.sh --project architecture` on ec759bf: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`. No requirement was added.
8. Tags: ok. The tags of the tests in the tables of `27` match them. The analyzer tests were not run here; the 59 spec blocks `25` ran were not repeated.
9. Left behind: ok (only `sdd/work/2290-comments-withhold-fixes/`).
