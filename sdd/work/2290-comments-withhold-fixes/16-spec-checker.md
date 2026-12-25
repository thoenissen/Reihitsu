Role: spec checker
Commit: 6b2f66b
Verdict: findings

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## The findings of `12-spec-checker.md`

Both are resolved.

- **1 (RH5602-004 example):** `/* note */` now stands on its own line. `apply-fix.sh RH5602` on the example, LF and CRLF, gives the shown output.
- **2 (SHARED-CASING-010):** listed. The 103 IDs under `Affected requirements` are exactly the requirements whose section differs between `origin/main` and `HEAD` (compared by script over `sdd/specs/`).

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/2026-12/comments-withhold-fixes.md`, *Earlier decisions this replaces* | It does not name two change docs that came with the merge and whose outputs this branch replaces. [three-star-comments-are-ordinary](../../changes/2026-12/three-star-comments-are-ordinary.md) records the maintainer's choice that a three-star comment next to the semicolon does not withhold the RH5412 to RH5416 and RH5418 fix, and shows it offered for `K` and `L`; `apply-fix.sh RH5412` on both gives `no-fix-offered` (LF and CRLF). [section-block-brace-behind-comment](../../changes/2026-12/section-block-brace-behind-comment.md), entry 2, shows an RH3202 result for `b */ { A(); break; }`; the branch's test `VerifyCommentThatEndsInFrontOfASwitchSectionBlockInLambdaOfMethodWithholdsTheFix` pins that no fix is offered. Entry 8 mentions the `/***` case for `K` but names no earlier decision. | spec author |
| 2 | 8 | RH5602-004; `14-test-implementer.md` | `13-spec-author.md` names RH5602-004 under *Examples for the tests*, and no test the diff adds or newly tags carries it (the branch only removes the tag from one test). No test holds the changed example's shape tagged with it; `ACommentInFrontOfTheReportedWhitespaceWithholdsTheFixInFixAll` has `/* d */` plus trailing whitespace on its own line and is tagged SHARED-FIX-017 only. | test implementer |

## Checked
1. Change doc: present, `Accepted`, `Visible output changes` and `Decisions` present, no task list; the text the merge added to *What* and entry 8 agrees with `apply-fix.sh` (`class K { } /*** d ***/;` not offered, the comment on its own line offered); finding 1.
2. Specs match the diff: ok. RH5602-004, SHARED-EMPTY-008, and SHARED-EMPTY-012 give the shown result with `apply-fix.sh`, LF and CRLF. The other examples of the specs that came with the merge were not run again; `13-spec-author.md` states its sweep.
3. IDs: ok (against `origin/main` the ledger only gains RH5104-010 and SHARED-FIX-017, at their sorted places).
4. Code owners: ok (architecture tests).
5. User documentation: ok. Nothing under `documentation/` changed since 9709574 except what `origin/main` brought in.
6. Open questions: ok. `13` and `14` list none and no follow-up candidate.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368`. The analyzer classes of RH3202, RH4109, RH5104, RH5412, and RH5602: 821 of 821 passed.
8. Tags: the tags of the added and renamed tests match the tables of `14`; SHARED-EMPTY-008 and SHARED-EMPTY-012 are tagged; finding 2.
9. Left behind: ok (only `sdd/work/2290-comments-withhold-fixes/`).

## Notes for the lead
- `VerifyCommentThatEndsInFrontOfASwitchSectionBlockInLambdaOfMethodWithholdsTheFix` kept the SHARED-BODY-003 tag of the test it replaces. It now asserts that no fix is offered, which SHARED-FIX-017 states; SHARED-BODY-003 states the converted block, which the test no longer sees. Not counted as a finding.
