Role: spec checker
Commit: d9982c5c736995e341df47f18bc25dd1d12d5b16
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Repair round 1; I read 00-lead.md, 13-auditor.md, 14 to 16, and the diff against origin/main.

Note for the lead: `17-cleaner.md` does not exist in `sdd/work/fmt-struct-031-conditional/`. The cleaner has not run after the repair round (the last cleaner handover is 12). This is not a spec finding; run it before the auditor on the repair.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| - | - | - | none | - |

## Checked
1. Change doc: ok. `sdd/changes/2026-12/type-semicolon-other-builds.md` exists (behavior-change lane, `lane-check.sh` confirms), Status Accepted, no task list or plan, has `Visible output changes`. The repair adds visible outputs only as bug-fix restorations (FMT-PIPE-003) and rare shapes left as written or a withheld fix (`maintainer.md`: nothing in question); decision 15/17 record this and the Decisions section carries the new entry.
2. Specs match the diff: ok. FMT-STRUCT-031 states the declaration condition (inside = trivia of tokens behind the first token up to the closing brace, brace leading trivia included; first-token and non-group directives excluded) and matches `HasConditionalDirectiveInsideDeclaration` per 16-implementer.md; the gap cases are unchanged. FMT-STRUCT-018 and FMT-INDENT-040 are consistent with it; the old "never on the brace's line" wording is gone (grep). Format (Why, examples) holds.
3. IDs: ok. Only `FMT-INDENT-040` was added, after FMT-INDENT-039, and none was reused or removed. The repair adds none.
4. Code owners: ok. SpecConsistencyTests pass (below). The Uses rows of structural-transforms.md (SHARED-EMPTY-004) and pipeline.md are updated.
5. User documentation: ok, not affected. No rule page changes; the change doc and 14-spec-author.md say so.
6. Open questions: ok. The spec author's output questions are none; 15 and 16 raise none. Batches 1 and 2 are answered in `00-lead.md`. Follow-up candidates sit in `00-lead.md`.
7. Coverage: `scripts/test.sh --project architecture`: Passed! Failed 0, Passed 295, Skipped 0, Total 295. No new requirement ID this round (FMT-INDENT-040 already has tagged tests); the new FMT-STRUCT-031, FMT-STRUCT-018, and FMT-INDENT-040 examples are covered by tagged tests.
8. Tags: ok. Every new test in `DeclarationClosingBraceSemicolonDirectiveInsideTests`, `EmptyTypeDeclarationAnotherBuildTests`, `KeptDeclarationSemicolonColumnTests`, `ReihitsuFormatterNodeClosingBraceSemicolonTests`, and the RH5110, RH5404, and RH5412 tests carries `[Requirement]` as 15-test-implementer.md's table lists (FMT-STRUCT-031, FMT-STRUCT-018, FMT-INDENT-040, SHARED-EMPTY-004). Each requirement named under `Examples for the tests` is tagged on at least one test.
9. Nothing left behind: ok. `sdd/work/` holds only `fmt-struct-031-conditional` (the lead deletes it before publishing).
