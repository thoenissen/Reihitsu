Role: spec checker
Commit: 2535f3c
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| – | – | – | None. | – |

## Checked
1. ok. The change doc is required (RH0001-008 and RH0001-009 add behavior). It has no task list, has `Visible output changes`, and is `Accepted`. Decisions hold the answers `1A, 2A` and `1a 2a 3a 4a`, one subsection per answer.
2. ok. RH0001-008, RH0001-009, RH0001-002 (the exception), SHARED-LIMIT-001, and the RH0001-007 `Why:` match the diff and the change doc. The format holds: normative sentence, `Why:`, and examples.
3. ok. RH0001-008 and RH0001-009 are the next free IDs, in sorted position in `requirement-ids.txt`. Nothing is reused or removed.
4. ok. No code owner changed, and `SpecConsistencyTests` passes.
5. ok. The `RH0001.md` rule page states the behavior in short, with no formatter mention and no withheld-fix note. The `### Correction` is unchanged and valid. The footer is intact.
6. ok. No open output question remains. The lone-surrogate candidate is under `Follow-up candidates` in `00-lead.md`.
7. ok. `scripts/test.sh --project architecture`: Passed! Failed: 0, Passed: 281, Skipped: 0, Total: 281. RH0001-008 and RH0001-009 are covered.
8. ok. The diff adds 29 tags for RH0001-008, 20 for RH0001-009, 5 for SHARED-LIMIT-001, 1 for RH4009-001, and 1 for RH0001-002. The counts match the `Tests` table of `06-test-implementer.md`. Every requirement named under `Examples for the tests` is tagged.
9. ok. `sdd/work/` holds only this run's directory, which the lead deletes before publishing.
