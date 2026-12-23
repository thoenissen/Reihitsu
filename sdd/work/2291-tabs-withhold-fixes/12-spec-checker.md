Role: spec checker
Commit: 30d0a80
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/2026-12/tabs-withhold-fixes.md`, *Visible output changes*, section 9 (raw string literal in a construct whose line starts in column 0), and *Decisions* | Section 9 is listed as a visible output change, and `Decisions` has no entry for it: none of its headings records an answer or says that FMT-PIPE-035 already decides the output. Sections 1 to 8 and 10 each have one. | spec author |
| 2 | 2 | `sdd/specs/shared/casing.md:1257` (SHARED-CASING-010); `src/Reihitsu.Analyzer.CodeFixes/Base/CasingCodeFixProviderBase{T}.cs:707` | The casing Fix All now gives no candidate for a diagnostic whose document lets no fix be offered (a reported tab, or a hiding carrier). Such a name therefore no longer belongs to a same-new-name group: with `Total` and `total` of one type in two documents, one of them holding the tab or carrier, the other is renamed. SHARED-CASING-010 says the Fix All MUST skip every member of a group of reported names that would receive the same new name and conflict, and no requirement or change-doc entry states that a withheld name is left out of the group. Derived from the code and `06-implementer.md`, *Disputed tests or scope*; not run. | spec author |

## Checked
1. Change doc exactly when required: required and present, `Accepted`, no task list; finding 1. `Affected requirements` matches the requirement sections that differ from `origin/main` (the RH60xx fix examples are listed by rule).
2. Specs match the diff: finding 2. Searched the specs for tab conditions of single fixes and found no leftover. The "as written" copies in SHARED-FIX-007 (*Shared line*) require a line that begins with a member, so no reported tab can be copied there, and SHARED-FIX-016 states that it covers copies. `scripts/apply-fix.sh` on RH5114 and RH7203 with a line that begins `→*/`: the tab stays where it stands and is not copied to a new line.
3. IDs: ok. SHARED-FIX-015 and SHARED-FIX-016 are the next free numbers, sorted in the ledger; no line removed, nothing retired.
4. Code owners: ok. `ReihitsuCodeFixProviderBase` exists and is in the header and in `sdd/specs/README.md`; no owner type was removed.
5. User documentation: ok. `general-notes.md` carries the answered text; no rule page changes, and none states a tab condition of a fix.
6. Open questions: ok. The questions of `01`, `02`, `03`, and `04` are answered in the three batches of `00-lead.md`; the RH5110 comment lines and RH7501 are under `Follow-up candidates`; `05` to `10` raise none.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367`.
8. Requirement tags: ok. Compared the rows of the tables in `05`, `09`, and `10` with the attributes on the tests by script: no row names a missing test or a missing tag, no added or newly tagged test lacks a row, and every requirement under `Examples for the tests` in `04` and `08` is tagged.
9. Nothing left behind: ok. `sdd/work/` holds this run only.

`scripts/lane-check.sh behavior-change`: confirmed.
