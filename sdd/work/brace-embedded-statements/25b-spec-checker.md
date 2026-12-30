Role: spec checker
Commit: ed4eab11bab72e31b00b4b1fca0ddb84ea2e22d5
Verdict: consistent

Text repair only: `git diff 1af753b ed4eab1 -- sdd/specs sdd/changes`, read together with the repair of 1af753b that `25a-spec-author.md` describes. No build and no test was run.

## Findings
_None._ Findings 1 to 3 of `25-spec-checker.md` are closed.

## Checked
1. Change doc: ok. The sentence in front of item 1 and the reworded sentences of items 2, 4, 8, 9, 10 and of the directive decision agree with FMT-STRUCT-003 (and, for item 8, SHARED-BRACE-003); no new or widened behavior, `Status: Accepted` unchanged.
2. Specs against the diff: ok, no requirement text changed.
3. IDs: ok, none added, retired, or renumbered.
4. Code owners and index: ok, the `Uses` row of `line-breaks-statements.md` lists `FMT-SWITCH-001` in sorted position; no owner changed.
5. User documentation: ok, no rule page changed.
6. Open questions: ok, `25a-spec-author.md` raises none.
7. ok, not re-run here; `25a-spec-author.md` records on 1af753b: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`. No new requirement.
8. ok, no test changed by this repair.
9. ok, only `sdd/work/brace-embedded-statements/`.

The prompt carried no intended fix, suspected cause, or hoped-for verdict.
