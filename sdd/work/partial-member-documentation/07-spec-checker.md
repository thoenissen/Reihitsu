Role: spec checker
Commit: 0866e5507df5cdfd8773e384e51b86940ba9963c
Verdict: consistent

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

_None._

## Checked
1. Change doc: ok. Required (new requirement SHARED-DOC-020), `Accepted`, no task list, has `Visible output changes`; `Decisions` records both maintainer answers, which cover every listed change; its affected requirements match the spec diff.
2. Specs match the diff: ok. The production diff (which documentation a part is judged by) is stated by SHARED-DOC-020 and the requirements that refer to it; no contradiction found in the analyzers that call the changed expansion; RH8203's reports are not meant to change and its spec is unchanged.
3. IDs: ok. SHARED-DOC-020 is the next free number, sorted in the ledger; origin/main has no commits this branch lacks.
4. Code owners: ok. No owner added, renamed, or removed; `SpecConsistencyTests` is part of the architecture run below.
5. User documentation: ok. No rule page changed; the affected pages say nothing the change contradicts.
6. Open questions: ok. Both output questions of 01 and 02 are answered; the summary-rule candidate is in the run; the primary-constructor `<param>` candidate is under `Follow-up candidates` in 00.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367`.
8. Test tags: ok. The tags in `PartialMemberDocumentationTests` match the `Tests` table; SHARED-DOC-020 and RH8101-001 are tagged.
9. Nothing left behind: ok. `sdd/work/` holds only this run's folder.

## Notes (not findings)
- The `<remarks>` of `XmlDocumentationExpander.GetExpandedDocumentation` says a part's symbol can carry the other part's documentation "only when both parts have a documentation comment". A defining part without a comment also gets the implementing part's from its symbol (as the remarks of `GetExpandedDocumentationOfPart` state). No report depends on it: the callers return early for a declaration without a comment, and RH8203 reaches this path only with a comment on the part. It is a source comment, outside the checks above.
- RH8101-001 and RH8108-001 say "This requirement covers what SHARED-DOC-011, SHARED-DOC-012, and SHARED-DOC-020 cover"; SHARED-DOC-020 states coverage for parts only. It reads as the conditions for parts, not as a restriction to parts.
