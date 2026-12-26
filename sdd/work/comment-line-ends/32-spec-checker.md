Role: spec checker
Commit: 6027f6c
Verdict: findings

Check of what the branch changed since 13b92c8 (repair round 3); changes from `main` alone were not checked. The prompt carried no intended fix, suspected cause, or hoped-for verdict. The messages of the coordinator session copied in as background were not used.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 4 (low) | `sdd/specs/shared/using-directive-ordering.md:7` and `sdd/specs/README.md:63`, against `src/Reihitsu.Analyzer.CodeFixes/Core/UsingDirectiveCodeFixUtilities.cs` (`CanOrganizeScopeUsings`) | SHARED-USING-012 is implemented by `UsingDirectiveCodeFixUtilities`, which no spec names as a code owner. `sdd/README.md` (*Code owners*) gives a type that implements shared behavior to that shared spec. The SHARED-USING header and the index name only the three `Reihitsu.Core` types. Markdown only; the architecture tests do not detect it. | spec author |

## Checked
1. Change doc: ok. Still `Accepted`. `Affected requirements` equals the 75 requirements that differ from `origin/main` (compared by script). Section 6 states the withheld using fixes; withholding for a rare input class is no output question (`squad/maintainer.md`), and it is recorded as row 19 and under `Taken by the author`.
2. Specs match the diff: ok. SHARED-USING-012 names the span that `CanOrganizeScopeUsings` passes to `LineEndingUtilities.HoldsOtherLineBreak`, both providers use it, and SHARED-FIX-008, RH7201-004 to RH7207-004, FMT-PIPE-030, and section 6 of the change doc agree with it.
3. IDs: ok. SHARED-USING-012 is the next number, sorted in the ledger; the ledger equals the requirement headings and has no duplicate.
4. Code owners: finding 1.
5. User documentation: ok. No rule page changed; the pages of RH7201 to RH7207 do not describe when the fix is withheld, which is right for a rare input class.
6. Open questions: ok. `27-spec-author.md` to `31-cleaner.md` have none, and no follow-up candidate.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`.
8. Test tags: ok. The tags agree with the tables of `28-test-implementer.md` and `30-test-implementer.md`; SHARED-USING-012 is tagged on added tests. The test replaced in `30` carried no tag.
9. Nothing left behind: ok. `sdd/work/` holds only `comment-line-ends/`.
