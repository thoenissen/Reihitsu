Role: spec checker
Commit: 7222bdf
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/specs/analyzer/RH5103.md`, RH5103-001 ("although the formatter keeps the line as it is"); `sdd/specs/shared/diagnostics.md`, SHARED-DIAG-010 ("although the formatter leaves an empty statement and its neighbours on their line"); change doc, *Decisions*, empty statement ("The formatter leaves such a line as written (FMT-BREAK-006), so the diagnostic stays until the author removes the `;`") | The three state without limit what FMT-BREAK-006 limits: where an FMT-BLANK requirement asks for a blank line between the empty statement and its neighbour, the two are split. `scripts/format.sh` turns `M(); ; return 1;` into `M();;`, blank line, `return 1;`, and `M(); ; if (x > 0) …` likewise, which clears RH5103; `M(); ; M();` stays. What is reported does not differ: only the statements about the formatter are wrong | spec author |

## Checked
1. Change doc: ok. Required and present, `Accepted`, `Visible output changes` present; entries 1, 2, 4, 5 have the maintainer's answer under `Decisions` (entry 1 and 2: thoenissen/Reihitsu#1116; 4 and 5: batch 2), entry 3 is decided by the unchanged RH5103-004 and RH5103-005. No task list.
2. Specs match the diff: finding 1. Otherwise the analyzer and code-fix diff is stated by RH5103-001 to RH5103-003; the formatter is unchanged and FMT-BREAK-006 and FMT-BREAK-007 are clarifications.
3. IDs: ok. No ID added, retired, or removed.
4. Code owners: ok. Headers name the same owners; `specs/README.md` matches; `SpecConsistencyTests` is part of the architecture run below.
5. User documentation: ok. The rule page's *Description* matches the spec and the accepted text; no formatter mention, no corner case; footer and example unchanged.
6. Open questions: ok. Batches 1 and 2 are answered and recorded; the two follow-up candidates are under `Follow-up candidates` in `00-lead.md`, and neither is written into a spec.
7. `scripts/test.sh --project architecture`: "Passed!  - Failed: 0, Passed: 368, Skipped: 0, Total: 368". No new requirement.
8. Requirement tags: ok. RH5103-001, -003, -004, -005 and FMT-BREAK-006 are tagged on tests the diff adds; the added methods carry the tags of the test implementer's table.
9. Left behind: ok. `sdd/work/` holds only this run's folder.
