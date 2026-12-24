Role: spec checker
Commit: 54ff81a3edd1579c7ea0689dc7cda4e7f76b8b9c
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `squad/deferred/rh5111-wrapped-link-behind-receiver-the-layout-moves.md`, *Output today*, last sentence | It says the fix is withheld for a tab in front of the assignment by RH5111-007, which this branch retires. SHARED-FIX-015 decides it now, for a reported tab anywhere in the file. `01-spec-author.md` (entry 6) and `03-spec-author.md` (*For the lead*) name it; it is not changed. The entry's own case stays open | lead (a deferred entry, none of the three authoring roles) |

## Checked

Scope: what changed since bc0e8e3 beyond `origin/main` (6a80d04, 03b871f, f04044e, 3186cb0, 44d0edf, the conflict resolutions), and the added and removed lines of specs, change docs, rule pages, and `src` of 59db1c6..HEAD compared with those of 2ad336e..bc0e8e3. The differences are the retirement of RH5111-007 with what follows from it, the unions of the `Uses` rows, and the removal of the RH5111 tab check; nothing `main` brought is lost.

1. Change doc: ok. RH5111-007 (retired), FMT-PIPE-017, RH5111-006, and RH6025-004 are listed; status `Accepted`; the new rows of section 1 are SHARED-FIX-015 applied to one rule, under the maintainer's answer that the list of exceptions is complete.
2. Specs match the diff: finding 1; the specs themselves ok. No source or test file names RH5111-007.
3. IDs: ok. The ledger gains SHARED-FIX-015 and SHARED-FIX-016 and loses nothing; RH5111-007 keeps its line and heading with a `Status: Retired` reason.
4. Code owners: ok (architecture tests).
5. User documentation: ok. The branch changes only `general-notes.md` under `documentation/rules/`; the RH5111, RH5308, and RH6025 pages say nothing about tabs.
6. Open questions: ok. `01`, `03`, and `03b` raise none; no follow-up candidate is open.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 367, Skipped: 0, Total: 367`.
8. Tags: ok. The tags of the tests added or retagged in the RH5111, RH5308, and RH6025 classes agree with the table of `04-test-implementer.md`; those in the RH7303, RH7309, and RH7310 classes with `04b-test-implementer.md`. SHARED-FIX-015, the one requirement under *Examples for the tests*, is tagged.
9. Nothing left behind: ok for the branch's diff. The tree also holds `sdd/work/rh7303-header-regions/00-lead.md`, another run's folder that `origin/main` (59db1c6) tracks; the branch did not add it.

## Not in this check

The three tests about a region in a type's header (RH7308, RH7402, RH7405) that fail on `origin/main`: the lead handles them.
