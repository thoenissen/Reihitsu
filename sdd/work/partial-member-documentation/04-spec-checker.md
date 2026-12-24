Role: spec checker
Commit: a1324bb0
Verdict: findings

The prompt carried no intended fix, cause, or hoped-for verdict to set aside.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | Merge, scope 4 | `squad/deferred/primary-constructor-param-on-other-partial-type-part.md`, `Output today` (line 22) | "Not reported" holds for RH8101 only since `main`'s SHARED-DOC-020 and SHARED-DOC-015: on the same input, RH8102 now reports the `<param name="X">` of the second part, at (6,5)-(6,30) of the entry's `Input`, LF and CRLF. A reader takes the input as reported by nothing. The rest of the entry holds: RH8101 reports nothing with the line and reports `X` without it, and RH8101-001 still does not cover the parts of a partial type. The fix is to name RH8101 in that sentence and add the RH8102 report. | spec author (a record; the lead may have it edited by whoever owns the register) |

## Checked
1. Change doc: ok. The merge changes only the ID in it. Its statement that the specs leave partial types uncovered (line 35) is about the rules that require an element, where SHARED-DOC-001, SHARED-DOC-005, and RH8108-001 still say so; `main`'s SHARED-DOC-015 and SHARED-DOC-020 cover partial types for the rules that check elements only.
2. Specs match the diff: ok. Four conflicted files compared line by line with both parents: every added line of either side is in the merge, or in a combined line (the `Uses` rows of RH8101, diagnostics.md, and element-documentation.md; the introduction of element-documentation.md; the second paragraph of SHARED-DIAG-004; RH8101-001) that keeps both sides' content. SHARED-DOC-015, -020, and -021 are byte for byte `main`'s; SHARED-DOC-022 is the run's former SHARED-DOC-020 with only the ID changed. No contradiction between SHARED-DOC-022 and SHARED-DOC-020, -021, -013, -015, SHARED-DIAG-004, SHARED-DIAG-013, RH8101-001, or `documentation-rules-every-declaration.md`, including partial constructors, partial types, and the setter's `value`.
3. IDs: ok. SHARED-DOC-022 is the next free number, stands in sorted position in the ledger, and no line of `main`'s ledger is gone. In the run's diff, only the run's files name SHARED-DOC-022; every SHARED-DOC-020 left in `src/`, `tests/`, and `sdd/specs/` means `main`'s requirement. The PR description names neither ID.
4. Code owners: ok. Unchanged by the merge resolution; covered by the cleaner's architecture run.
5. User documentation: ok. The run changes no rule page; the merge resolution touches none.
6. Open questions: ok. The merge raises no output question in the handovers.
7. Coverage and consistency: ok. Not repeated; the cleaner's run on this tree: `scripts/test.sh --no-build --project architecture`, Passed 367, Failed 0, Skipped 0.
8. Test tags: ok. The run's tags name SHARED-DOC-022; no tag of the run's test files names SHARED-DOC-020.
9. Left behind: ok. `sdd/work/` holds only this run.

`squad/notes/2026-12-24-partial-member-documentation.md`: no statement made untrue by `main`.

The deferred input was run with `scripts/apply-fix.sh --diagnostics-only` for RH8101 and RH8102, with and without the `<param>` line.
