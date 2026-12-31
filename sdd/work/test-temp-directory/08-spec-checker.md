Role: spec checker
Commit: 1cc62c8
Verdict: consistent

## Findings

_None._

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

## Checked

1. Change doc: ok. Required (new rule), `Accepted`, `Visible output changes` present, no task list; changes 1 to 3 are recorded under `Decisions` (answers 1A, 2A, 3A, 5A; the `cref`, `object`, `dynamic`, `nameof`-method and `SpecialDirectories.Temp` rows follow answer 2A). Change 4 is the page and README row of that rule.
2. Specs match the diff: ok. The analyzer's behavior (test-project gate, the four methods as call or method group, `cref` and `nameof` silent, span without argument list) is stated by RH2011-001 to -005; `shared/line-count.md` changes its introduction only.
3. IDs: ok. RH2011-001 to -005 are new, sorted in the ledger, no ledger line removed.
4. Code owners: ok. Covered by the architecture run below; the index row matches the header.
5. User documentation: ok. `documentation/rules/RH2011.md` follows `create-rule-doc` (no formatter mention, no corner-case note, footer, no code fix so no `### Correction` to compare with a fix); test-project wording as on the RH2008 and RH2111 pages; `helpLinkUri` page exists; README row and `.sln` entry present.
6. Open questions: ok. The questions of handover 01 are answered in `00-lead.md`; that of handover 03 is decision 3 of `00-lead.md` and is stated in the change doc. No follow-up candidates.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`. Each of RH2011-001 to -005 has a tagged test.
8. Tags: ok. The tags in the two new test classes match the `Tests` table of handover 05; the cost tests and the `RH2011` row of `RuleSeverityTests` verify no requirement.
9. Nothing left behind: ok. `sdd/work/` holds `test-temp-directory` only.

## Message and title

- Message: `RH2011MessageFormat` equals answer 3A and number 3 of the change doc's visible output changes, character for character.
- Title: `RH2011Title` equals answer 5A and the change doc, plus the trailing period that the neighbouring resource titles carry; spec and rule page heading have it without.
- No file under `tests/` quotes the message or the title (`rg` for both texts).

## Note

The change doc lies in `changes/2026-12`; `00-lead.md` already records that it moves when the merge falls in 2027-01.
