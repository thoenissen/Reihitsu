Role: spec checker
Commit: d45da9b
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict. I worked from `00-lead.md`, handovers 01 to 08, and `git diff origin/main`.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

None.

## Checked
1. ok. The change doc is required (RH5113-004 retired, 005 and 006 added) and is `Accepted`. It has a `Visible output changes` section and no task list. Both visible changes have the maintainer's answer (1A, 2A) in `Decisions`.
2. ok. RH5113-005 and RH5113-006 follow the format (normative sentence, `Why:`, examples, `{|RH5113:;|}` markup). RH5113-004 keeps its heading with `Status: Retired`. The diff matches the specs: the `FindUnsupportedSyntax` guard is gone and the declaration-scoped, error-only check is added. The clarification of SHARED-ATTR-025 (an error-only predicate) needs no spec edit, because that spec says "a syntax error". The Core and RH5514 tests pin it.
3. ok. `RH5113-005` and `RH5113-006` sit at their sorted position in `requirement-ids.txt`, and `RH5113-004` stays. Every ID in the `Uses` row exists in the ledger.
4. ok. The owners are unchanged and exist, and `sdd/specs/README.md` lists RH5113 with matching owners. Architecture run: `Passed!  - Failed: 0, Passed: 282, Skipped: 0, Total: 282` (`scripts/test.sh --project architecture`).
5. ok. `documentation/rules/RH5113.md` makes no claim about the withheld fix, and its `### Correction` equals the fix output. It has the footer and no formatter mention. Nothing needed an edit. The category (RH5###, Layout) fits. The help page exists.
6. ok. Handovers 01 to 04 hold no open output question: both were answered (1A, 2A) and recorded in the change doc. No follow-up candidates.
7. ok. The diff touches `sdd/specs/`; the architecture result is quoted above. RH5113-005 (4 tests) and RH5113-006 (13 tests) are covered, and no `RH5113-004` tag remains.
8. ok. The tags match handover 05's table: 11 tests on RH5113-003, 4 on 005, 13 on 006. The RH5514 warning test carries `SHARED-ATTR-025`, as 07's table lists. Every requirement named under `Examples for the tests` is tagged. The Core tests verify no requirement and are untagged, which is allowed.
9. ok. `sdd/work/` holds only `rh5113-fix-guards`. `scripts/lane-check.sh behavior-change` reports: confirmed.

Note, not a finding: `sdd/changes/2026-11/fix-layout-scope.md` still says RH5113 stays withheld. It is a historical change doc and the new one depends on it, so it stays as written.
