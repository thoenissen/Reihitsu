Role: spec checker
Commit: 05ba08f
Verdict: findings

Check of the repair round and the second merge of main (commits after aed5b48 not from main, and the resolved conflicts). The lead's prompt carried no intended fix, suspected cause, or hoped-for verdict. Base: `git diff origin/main`.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1 | `sdd/changes/2026-12/comment-touches-code.md`, *Visible output changes*, "The RH5111 fix — a wrapped link behind a receiver with extra or missing spaces" | The repair added this visible output change to a doc with status `Accepted`, and no maintainer answer covers it: the matching entry under *Decisions* ("In front of the code a fix changes, the spacing stays as written during the layout too") records no choice of the maintainer, and `00-lead.md` holds it as lead decisions (rows 14, 15). Check 1, `sdd/README.md` (*Change docs*, status) and `squad/repairs.md` ("a change-doc amendment is asked only for the visible output changes it adds or alters") require the answer for a listed change. The output itself is what RH5111-006 already demanded, so either the lead asks for it, or the section leaves *Visible output changes* as the bug fix it is (named in the PR) | spec author |

## Checked
1. Change doc: finding 1. Otherwise ok: required, has *Visible output changes* and *Decisions*, no task list; *Affected requirements* names FMT-PIPE-017, FMT-PIPE-024, and RH5111-006.
2. Specs match the diff: ok. The guard in `HorizontalSpacingRewriter.VisitToken` is stated by FMT-PIPE-010, FMT-PIPE-017, FMT-PIPE-024, and FMT-SPACE-046, and `sdd/formatter-architecture.md` says the same. Searched the specs and the architecture document for the old mechanism (the context layout reducing spaces, the indentation phase as the only reader of the target position) and found no leftover. Both merge resolutions keep both sides (RH5111-006 wording; the `HorizontalSpacingPhase` and `CleanupPhase` rows). RH5111-006's last sentence does not hold behind a tab or a moved line break in the receiver; that is the register candidate in `00-lead.md`, a bug against the spec, not a spec statement to change. I did not run the spec examples again (`17-spec-author.md`, `19-spec-author.md`).
3. IDs: ok. The diff against main only adds the nine IDs of the run; no duplicate.
4. Code owners: ok. No header gained or lost a type in the repair; SpecConsistencyTests pass within check 7.
5. User documentation: ok. The repair changes no rule page, and the run's diff against main changes only `RH6025.md`.
6. Open questions: ok. `14` to `21` raise no output question; their follow-up candidates are under *Follow-up candidates* in `00-lead.md`.
7. Coverage: ok. `scripts/test.sh --project architecture`: "Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367".
8. Test tags: ok. The tests of `15` and `18` carry the requirements their tables list; RH5111-006, named under *Examples for the tests*, is tagged.
9. Left behind: ok. `sdd/work/` holds only this run's folder.
