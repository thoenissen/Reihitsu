Role: spec checker
Commit: 6147218 (the head checked; the diff checked is 6bce23d..6147218)
Verdict: consistent

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: `00-lead.md` (rows 21 to 25 and the last *Maintainer answers* entry), `16-auditor.md` finding 1, handovers `17`, `18` (superseded in part by `19`), `19`, `20`, `21`, and the diff since 6bce23d. Repair round 2 changes only #2117's surface; #2118 has no change in this round.

## thoenissen/Reihitsu#2117

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|

None.

### Checked
1. Change doc: ok. `declaration-keyword-and-designation-joins.md` stays `Accepted`, has `Visible output changes` (section 9 rewritten for the refusal and the joins without trivia), `Affected requirements` gains FMT-UNSUP-024 (widened), and `Decisions` records the maintainer's answer A and the rare-shape join (rows 23 and 24). No task list.
2. Specs match the diff: ok. FMT-UNSUP-024 (list member, *These types only* exception with both sides, node-level sentence, `Why:`, new example with location 1,15), FMT-BREAK-066 (one paragraph, example of joins), and FMT-INDENT-034 (FMT-UNSUP-024 added to the refusing list and to `Uses`) agree with `PrecheckPhase.FindTriviaInsideDeclarationType`, which owns every `RefTypeSyntax` and `ScopedTypeSyntax`, and with the unchanged reason text (row 25). No `WouldJoinAcrossUnjoinableTrivia` check is in the `RefTypeKeyword` arm; the change doc's *Deleted* entry says so. The f63399b "kept as written" wording is gone from the specs and the change doc (searched). The stale "keeps its line break, as on `main`" text is gone.
3. IDs: ok. No new ID; `requirement-ids.txt` unchanged.
4. Code owners: ok. No owner changed. `scripts/test.sh --project architecture`: `Passed!  - Failed: 0, Passed: 302, Skipped: 0, Total: 302`.
5. User documentation: ok. No rule page affected; `documentation/` is untouched.
6. Open questions: ok. The round raised none (`19`: none; `17`, `20`, `21`: none). The one open question, escalation 10 of row 22, is answered A ("A yes, unsupported") and recorded under *Maintainer answers* and in the change doc's *Decisions*. Rows 23 to 25 are rare-shape or answered-pattern decisions recorded in `00-lead.md` and the change doc, and each is listed for the PR's `Review notes` by the lead.
7. Coverage: ok. The spec diff adds no new requirement, and every changed FMT-UNSUP-024 and FMT-BREAK-066 example is covered by a `[Requirement]` test: `UnsupportedRefTypeCommentTests` (the spec example, positions, trivia, documentation modes, builds, entry points, partial node, built node), the CLI end-to-end test, the RH5302 withheld-fix test, and `DeclarationKeywordJoinTests.KeywordsOfARefTypeOutsideADeclarationsTypeJoinTheTokenBehindThem`. The change doc's examples (section 9, the `typeof(ref readonly⏎int)` and using alias joins) are covered by that last test.
8. Tags: ok. The tables of `17` match the tags in the diff (FMT-UNSUP-024, SHARED-FIX-010, FMT-UNSUP-003, FMT-UNSUP-005, FMT-BREAK-066), and every requirement `19` names under *Examples for the tests* is tagged on a test the diff adds.
9. Nothing left behind: ok. `sdd/work/` holds only this run's directory.

### Notes (not findings)
- c22fe53 deletes `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/RefTypeKeywordGapTriviaTests.cs` (the shared-index slip the prompt names). The file was added by d716460 in this run and is absent from `origin/main`, so the net branch diff holds no such file; its no-trivia join test lives on in `DeclarationKeywordJoinTests`, as `17` states.
- `18-spec-author.md` is superseded for a `ref` type that is no declaration's type; `19` and the specs at HEAD are the record.
- The spec example of FMT-BREAK-066 for a `ref` type outside a declaration is not copied verbatim by a test; the test uses neighbouring inputs of the same shape and the same joins, so this is no finding.

## thoenissen/Reihitsu#2118

No change in this round; nothing to check. Findings: none.
