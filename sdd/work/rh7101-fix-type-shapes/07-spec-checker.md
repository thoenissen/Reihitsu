Role: spec checker
Commit: 506b7155
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

None.

## Checked
1. ok. The change doc `sdd/changes/2026-12/rh7101-fix-type-shapes.md` is required (the visible fix result changes), has no task list, has `Visible output changes`, is `Accepted`, and records the maintainer's batch 1 answers (Q1 A, Q2 B) in `Decisions`. Its affected-requirements list matches the requirements the diff touches.
2. ok. RH7101-008 and FMT-PIPE-039 are new; RH7101-004/-005/-007, FMT-PIPE-023/-029, FMT-UNSUP-002/-007, and SHARED-FIX-010 are changed to match. Format holds (normative sentence, `Why:`, examples, `{|RH7101:...|}` markup). No stale "whole type" statement remains in the touched specs.
3. ok. FMT-PIPE-039 and RH7101-008 are the next free numbers, at their sorted positions in `requirement-ids.txt`; no line removed or renumbered.
4. ok. `ReihitsuFormatter` is still a type (now partial); owners unchanged. `SpecConsistencyTests` ran inside the architecture project.
5. ok. `documentation/rules/RH7101*.md` is not in the diff and carries no withheld-fix note. The correction matches the fix output. The category range fits.
6. ok. Both output questions are answered (Q1 A, Q2 B) and recorded. The one follow-up candidate is in `00-lead.md`.
7. ok. `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 302, Skipped: 0, Total: 302`. RH7101-008 and FMT-PIPE-039 have covering `[Requirement]` tests in the diff.
8. ok. The diff adds tests tagged RH7101-008 (44 tag lines), FMT-PIPE-039 (10), FMT-UNSUP-007, FMT-UNSUP-002, and SHARED-FIX-010. Every requirement named under `Examples for the tests` is tagged on at least one new or rewritten test. RH7101-005, RH7101-004, FMT-PIPE-023, and FMT-PIPE-029 keep tags on existing tests; the test implementer's handover gives the reasons for the untagged ones. I did not check every row of its table.
9. ok. Only `sdd/work/rh7101-fix-type-shapes/` exists; the lead deletes it before publishing.
