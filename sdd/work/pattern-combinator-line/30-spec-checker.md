Role: spec checker
Commit: b80623c
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Scope: the final round, everything since cc0b07e, on top of the previous check (`25-spec-checker.md`).

## Findings

| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 2 | `sdd/changes/2027-01/rh5309-pattern-combinators.md`, *The fix is withheld when the `is` would not keep its column*, the fourth sentence | "The fix is therefore also withheld for a chain in a `for` header or a tuple, which it would write on one line" leaves out "behind such a tested expression". As written, no chain in a `for` header or a tuple gets a fix, which contradicts RH5309-006, RH5309-008 ("This holds in a joined chain as well"), and the change doc's own section on `for` headers and tuples, where the fix writes the chain on one line. Low; text only. | spec author |

The finding of `25-spec-checker.md` (the place of the closing delimiter of a positional pattern) is resolved in RH5309-006 and in the change doc.

## Checked
1. Change doc: ok. Still `Accepted`, under the merge month, no task list. The added line `c` of the visible output change is a withheld fix for a rare input class (decision 19 of `00-lead.md`), not an output question.
2. Specs match the diff: finding 1. Otherwise ok: RH5309-006 and RH5309-008 state what the new tests assert; FMT-BREAK-106 and FMT-PIPE-017 say what they are cited for; `Uses` follows the references.
3. IDs: ok. The round adds none; the ledger diff against `main` is RH5309-001 to -008.
4. Code owners: ok. No header owner changed; `SpecConsistencyTests` is part of the run under check 7.
5. User documentation: ok. The rule page is unchanged in the round, and the new cases are corner cases the page need not name.
6. Open questions: ok. `27` and `28` raise none and name no follow-up candidate.
7. Coverage and consistency: ok. `scripts/test.sh --project architecture --no-build`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Requirement tags: ok. The two new tagged tests agree with the `Tests` table of `28-test-implementer.md`, and both requirements under `Examples for the tests` of `27-spec-author.md` are tagged. The two changed cost tests verify a failure class, not a requirement. `scripts/test.sh --no-build --project analyzer --filter "FullyQualifiedName~RH5309&TestCategory!=Cost"`: 307 passed, 0 failed.
9. Nothing left behind: ok. Only this run's `sdd/work/`.
