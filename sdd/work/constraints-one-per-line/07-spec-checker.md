Role: spec checker
Commit: 8ef6901
Verdict: consistent

The prompt carried no intended fix, no suspected cause, and no hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc: ok. Required (three new rules), `Accepted`, no task list, has `Visible output changes`; all twelve answers of the two batches and 6A are under `Decisions`.
2. Specs match the diff: ok. The three analyzers and the shared fix base read against RH5128 to RH5130; FMT-BREAK-037 `Why` and the non-goals of RH5107, RH5110, RH5125 do not contradict the diff. Every `csharp` example of the three specs and the change doc (44) was run on the implemented rules with `scripts/apply-fix.sh`: reported spans equal the marks (157 rule and line-ending comparisons, no mismatch); every before/after pair of the specs and the change doc gives the stated result (LF), and the "no code fix is offered" examples get none.
3. IDs: ok. 16 new IDs at their sorted position, no ledger line removed or moved.
4. Code owners: ok. `ConstraintClauseLayoutCodeFixProviderBase` is named by RH5129; index rows match the headers. `SeparatedListLineUtilities` (new) is named by no spec: it serves two specs that each state their own reading and no shared spec holds it, so it was not counted as a missing owner.
5. User documentation: ok. Three pages follow the format, no formatter mention, footer present; `RuleDocumentationExampleTests` (corrections equal the fix output), package metadata, and resource tests are in the analyzer run below; README rows and `.sln` entries present.
6. Open questions: ok. No output question open; the three follow-up candidates of the handovers are in `00-lead.md`; none is written into a spec as undecided.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   375, Skipped:     0, Total:   375`.
8. Tags: ok. The 99 rows of the `Tests` table were compared by script with the `[Requirement]` attributes of the added test methods: no difference and no added test missing from the table (the three `FixAllCorrectsEveryDiagnostic` rows are inherited scenarios). `tests/` is unchanged since 2903888.
9. Left behind: ok. Only `sdd/work/constraints-one-per-line/`.

## Tests run
- `scripts/test.sh --project architecture`: 375 passed, 0 failed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RuleDocumentation|...RH5128|...RH5129|...RH5130|...PackageMetadata|...ResourcesTests"`: 564 passed, 0 failed.
