Role: spec checker
Commit: 8e325486
Verdict: findings

No prompt or handover carried an intended fix, a suspected cause, or a hoped-for verdict.

The diff checked is `git diff origin/main...HEAD` (merge base c2cfb76f). `origin/main` has moved on by one commit (the RH5110 record struct change), so the two-dot diff shows that change reversed; it is no part of this run. That commit and this branch both touch files under `sdd/`, so merging `main` is still to do.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 8 | Tests of FMT-BREAK-088, FMT-SPACE-010, FMT-SPACE-021, FMT-SPACE-024, FMT-SPACE-030, FMT-DOC-014 | `02-spec-author.md` names these under `Examples for the tests`, but no test the diff adds or newly tags carries them (FMT-SPACE-030 stands on one retagged test, `FormatNodeOnAQueryExpressionWritesTheSpaces`, as an old tag; its new tag is FMT-BREAK-104). No output is unpinned: each changed example of these requirements is asserted by a test that already carried the tag and whose expected text the diff updates (`SpecExampleAClauseThatFitsBehindALaterBreakIsJoined`, `SpecExampleOneSpaceAroundPatternOperatorsAndTheEqualsOfALetClause`, `DeclaredNamesGetOneSpaceBehindTheirTypeOrPattern`, `ModifiersAndPrefixKeywordsGetOneSpaceBehind`, `SpecExampleGapsBetweenClausesGetTheSpaceAndTheFirstFromKeepsItsGap`, `CommentsStayOnTheirLineUnlessTheyDocumentADeclaration`). The mismatch is with the letter of check 8 only. | test implementer |

## Checked
1. Change doc: ok. Required, `Accepted`, has `Visible output changes`, no task list; answers 1A to 6B and the follow-up decisions are under `Decisions`; `Affected requirements` names every requirement section the diff changes.
2. Specs match the diff: ok.
3. IDs: ok. FMT-BREAK-104 to 106 are the next free numbers, sorted in the ledger.
4. Code owners and index: ok. `QueryClauseLineBreakRewriter` is in the header, `specs/README.md`, and `formatter-architecture.md`.
5. User documentation: ok. No rule page needs a change; the `RH3007` example already has one clause per line.
6. Open questions: ok. Questions 1 to 11 are answered or taken under the maintainer's advance answer and recorded; no follow-up candidate is open.
7. Coverage: ok. `scripts/test.sh --no-build --project architecture` after `scripts/build.sh` (0 warnings, 0 errors): `Passed!  - Failed: 0, Passed: 368, Skipped: 0, Total: 368`.
8. Test tags: finding 1. Otherwise the `Tests` table and the tags of the added tests agree.
9. Nothing left behind: ok. The only folder under `sdd/work/` is this run's.
