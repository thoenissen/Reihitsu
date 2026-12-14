Role: spec checker
Commit: faa35f2
Verdict: findings

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 8 | `tests/Reihitsu.Analyzer.Test/Formatting/RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.cs`, `VerifyContainingClosingBraceBehindABlockCommentOnItsLineKeepsTheFixAndGetsALineOfItsOwn` | The spec author (07, `Examples for the tests`) names SHARED-EMPTY-006 as the requirement whose new example (`class A; /* note */` then `}`, in `empty-type-declarations.md`) this test covers. The test carries `[Requirement("SHARED-EMPTY-009")]` and `[Requirement("SHARED-FIX-007")]` but not `SHARED-EMPTY-006`, and the table in 08 lists only those two. No test the diff adds or newly tags carries SHARED-EMPTY-006. | test implementer |

## Checked
1. Change doc: ok. `sdd/changes/2026-12/shared-line-scope.md` exists, is `Accepted`, has `Visible output changes` and no task list. Its `Decisions` records the lead's rare-shape decisions (00-lead rows 1-3, 6-8, 10); there are no maintainer answers, and 00-lead says none were needed.
2. Specs match the diff: ok. SHARED-FIX-007, SHARED-FIX-006, RH5417-003, SHARED-EMPTY-006 and SHARED-EMPTY-009 are amended and consistent with the code change in `BlankLineCodeFixUtilities.cs` and the change doc. The new examples use the `{|RH####:…|}` markup.
3. IDs: ok. No new IDs; `requirement-ids.txt` is untouched and no ID is reused, renumbered or deleted.
4. Code owners: ok. No header owner changed. The only header edit is `RH7101-004` added to the `Uses` of code-fixes.md. `SpecConsistencyTests` passes inside the architecture run.
5. User documentation: ok. No rule page changed, and the change doc says none needs to.
6. Open questions: ok. 01, 03 and 07 list no open output questions, and every shape question is decided in 00-lead. The follow-up candidate (extend #1394) is under `Follow-up candidates`.
7. Coverage: `scripts/test.sh --project architecture` gives `Passed!  - Failed:     0, Passed:   302, Skipped:     0, Total:   302`. SHARED-FIX-007 has 42 tagged tests and RH5417-003 has 1 in the diff. The new SHARED-EMPTY-006 example has no test tagged for it (finding 1).
8. Tags: finding 1. Otherwise the SHARED-FIX-007 and RH5417-003 tags match the tables in 05 and 08.
9. Leftovers: ok. The only `sdd/work/` on the branch is `shared-line-scope`; the lead deletes it before publishing.
