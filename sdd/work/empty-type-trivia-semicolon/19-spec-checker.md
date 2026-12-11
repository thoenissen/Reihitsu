Role: spec checker
Commit: 0263aad
Verdict: consistent

Repair round 1 re-check after `18-spec-author.md`. My prompt carried no intended fix, suspected cause, or hoped-for verdict, and I would have ignored one.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None._ | | | | |

## Checked

1. Change doc: ok (unchanged since the earlier check; the repair is text only).
2. Specs match the diff: ok. Finding 1 of `17-spec-checker.md` is fixed: `RH5412`, `RH5413`, `RH5414`, `RH5415`, `RH5416`, and `RH5418` list SHARED-EMPTY-010 and SHARED-EMPTY-011 in `Uses` and in the intro sentence. The widened `Why:` in `sdd/specs/formatter/structural-transforms.md` (line 920) names both, and its `Uses` row has both.
3. IDs: ok. No ID changed.
4. Code owners: ok. `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`.
5. Rule pages: ok, none changed.
6. Open questions: ok, none.
7. Coverage: ok, the architecture result above.
8. Test tags: ok, no test changed in this repair.
9. Leftovers: ok, only this run's `sdd/work/`.
