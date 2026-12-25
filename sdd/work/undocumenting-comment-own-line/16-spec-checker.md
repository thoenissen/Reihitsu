Role: spec checker
Commit: 47d6ead8b3e27cf5f5984baeaa66f148756ff406
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/2026-12/comment-that-documents-nothing.md`, header row `Affected requirements` | RH5020-003 is not listed, although this branch changes its statement ("for a `///` comment, that includes its later lines (SHARED-COMMENT-013)"). Compared requirement by requirement with `origin/main`: it is the only changed statement the row omits (SHARED-COMMENT-012 differs in an example only). | spec author |
| 2 | 4 | `sdd/specs/analyzer/RH3102.md`, `RH5306.md`, `RH7004.md`, header `Uses` | The code of these three rules (the RH3102 and RH7004 fixes, the RH5306 analyzer) now reads which comments belong to the previous line from `CommentLineUtilities`, a code owner of SHARED-COMMENT. RH3102-004, RH5306-001, and RH7004-007 rely on that behavior in their own words and do not name SHARED-COMMENT-013, so `Uses` omits it (`sdd/README.md`, *Code owners*: each caller's spec lists the IDs it relies on). SHARED-COMMENT-013 also says it applies to the rules and fixes "that name it". The stated behavior matches the code; no output is affected. | spec author |
| 3 | 2 | `src/Reihitsu.Analyzer/Core/CommentBlockLines.cs`, `AddComment(SyntaxTrivia, bool)`, comment above the `foreach` | It reads "The line break behind a line stands outside the comment (SHARED-COMMENT-013), so the lines below the first one do not follow the code in front of it". SHARED-COMMENT-013 says this only of the line break behind the last `///` line, and says the later lines belong to the code's line. The behavior rests on SHARED-COMMENT-003 (each line is a comment of its own, RH3201-001) with RH3201-002's "follows code"; the comment cites the wrong requirement. | implementer |

## Checked
1. Change doc: required, present, `Accepted`, has `Visible output changes` and no plan; entries 1 to 5 and 8 to 12 have their answer under `Decisions`, entries 6, 7, 13, and 14 are bug fixes, consequences of answers 1 to 3, or withheld fixes. Finding 1.
2. Specs against the diff: read the whole diff of `src/` and `sdd/specs/`; no requirement found that contradicts it. Finding 3.
3. IDs: ok. One new ID, SHARED-COMMENT-013, next free number, at its sorted position; none removed or retired.
4. Code owners: ok for existence and index (architecture tests). `CommentLineUtilities` is in the header and in `specs/README.md`. Finding 2.
5. User documentation: ok. `RH5020.md` matches RH5020-001 and keeps the page format. The pages of RH3201, RH5306, and RH8301 to RH8308 state nothing the specs now contradict. `formatter-architecture.md` matches the code.
6. Open questions: ok. Questions 1 to 6 are answered in two batches and recorded in the change doc and `00-lead.md`; the three follow-up candidates are listed in `00-lead.md`. The RH3201-009 limit in mode `None` (`09`, `10`) concerns a code fix, which no caller runs in that mode (`sdd/policy.md`, *Supported inputs*), so it is no candidate.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368, Duration: 1 m 13 s - Reihitsu.ArchitectureTests.dll (net11.0)`.
8. Tags: ok. The one added test without a tag besides a rename (`KeepsBlankLineAboveNestedTypeWhenDocumentationInsideIsRewritten`) is listed in `05` against no requirement. Of the requirements named under `Examples for the tests`, SHARED-BLANK-011 is covered by an existing tagged test that the diff changes to hold the new example, not by an added or newly tagged one; RH8302-004 and FMT-DOC-004 are only mentioned there, not asked for a test. The tables abbreviate some IDs ("their -002", "their withholding requirement"), which I read as naming them.
9. Nothing left behind: ok. `sdd/work/` holds this run's folder only.
