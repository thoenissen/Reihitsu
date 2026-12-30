Role: spec checker
Commit: 7bc821aa7b27407e5dc631fe45927957034c8822
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2, 6 | `sdd/specs/analyzer/RH2010.md`, RH2010-006, "the data row written first MUST decide" | For a partial method with rows of two frameworks and the implementing part first in the text, "written first" reads as the first in the text, while the code takes the first row of the symbol's attribute list, that of the part without a body (05, observed). So the statement and its `Why:` either contradict the diff or leave two readings, and they touch the case that is still open (03, *Output questions* 1). After the lead's batch, the statement has to say which row is first, and the answer goes into the change doc's `Decisions`; a test then pins the case (test implementer). | spec author |
| 2 | 1 | `sdd/changes/2026-12/test-data-row-limit.md`, *Visible output changes* | The CLI change is not listed. `reihitsu-format` checks `reihitsu.json` by RH0001's rules (CLI-027), so a file with `maximumTestMethodDataRows` stops the run with "Unknown configuration setting" before and is accepted after. Item 2 names RH0001 only. Read from CLI-027 and 02 (*Surfaces*), not run. | spec author |
| 3 | 1 | Same file, *Visible output changes* items 1 and 9 against *Decisions* | No maintainer answer is recorded for listed changes outside the answered questions: the severity Warning, enabled, no fix, the report on the method's name once per method, the rule's title, and the new rule page and README row. `00-lead.md`, *Maintainer answers*, holds none either. Either the lead has an answer that covers them and it is recorded, or they join the pending batch. | spec author (lead asks) |

## Checked
1. Change doc: required (new rule), present, `Accepted`, has `Visible output changes`; findings 2 and 3.
2. Specs match the diff: RH2010, RH0001-007, RH0001-008, and the `configured-limits.md` sentence match the code and the resource text (the message of RH2010-006 equals `RH2010MessageFormat` with its three holes filled); finding 1.
3. IDs: ok. RH2010-001 to RH2010-006 are new, sorted in the ledger; none removed.
4. Code owners: ok. `SpecConsistencyTests` pass within the architecture run; the index row matches the header.
5. User documentation: ok. `documentation/rules/RH2010.md` follows `create-rule-doc` (footer, no formatter mention, no code fix, so no verifier output to match; the example has an opt-out for its configuration), agrees with the spec, and the README row and `helpLinkUri` page exist.
6. Open questions: one output question is open for the lead's batch (03, question 1; finding 1). The others have recorded answers. The one follow-up candidate is in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368".
8. Tags: ok. The tags on the RH2010 and RH0001 tests match the tables of 04, and every requirement under `Examples for the tests` is tagged.
9. Nothing left behind: ok. `sdd/work/` holds only `test-data-row-limit`.

Lane: `scripts/lane-check.sh behavior-change` confirms the claim.
