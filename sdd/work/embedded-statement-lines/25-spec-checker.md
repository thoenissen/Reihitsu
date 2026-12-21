Role: spec checker
Commit: 7149eba (HEAD before this handover)
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict; none was used.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| none | | | | |

## Checked
Scope: the renumbering after the merge of origin/main 6890905 (decision 23); the other checks stand as in 21-spec-checker.

- 1 Change doc: ok. `sdd/changes/2026-12/embedded-statement-lines.md` is Accepted and its Affected requirements name FMT-BREAK-073 and FMT-BREAK-074 (and FMT-SWITCH-003 with 073). No 070-072 in it.
- 2 Specs match the diff: ok. Headings `### FMT-BREAK-073` (line-breaks-statements.md:1086) and `### FMT-BREAK-074` (:1297); their cross-references (lines 15, 1304, 1306), RH5403.md (Uses row, line 360) and switch-case-braces.md (Uses row, line 161) all say 073/074. The diff of `src`, `tests`, `sdd/specs`, `sdd/changes` and the architecture doc has no added or removed line that mentions FMT-BREAK-070, 071 or 072.
- 3 IDs: ok. `requirement-ids.txt` diff against main adds only FMT-BREAK-073, 074 (after main's 070-072) and FMT-PIPE-041, in sorted position. Main's 070-072 are untouched. Their uses in indentation.md and the other spec files are main's own and are not in the run's diff lines.
- 4 Code owners: ok. Covered by the architecture run below (SpecConsistencyTests included).
- 5 User documentation: ok, no change in this round.
- 6 Open questions: ok, none open (22-spec-author, 23-test-implementer, 24-cleaner report none; escalation 10 is the lead's).
- 7 Coverage: ok. `scripts/test.sh --no-install --project architecture`: `Passed!  - Failed: 0, Passed: 331, Skipped: 0, Total: 331`. `EveryRequirementOfAnEnforcedSpecIsCovered` passes for 073/074.
- 8 Test tags: ok. The diff's added lines carry `[Requirement("FMT-BREAK-073")]` on 22 lines and `[Requirement("FMT-BREAK-074")]` on 10, in EmbeddedStatementLineBreakTests, ChainedContinuationKeywordTests, LabelColonSpacingTests and the RH5205 test; no tag of 070-072 was added or removed. The src comments in LineBreakContainedBlockRewriter.cs (lines 60, 160, 176, 178) say 073/074 and match main-free meaning.
- 9 Nothing left behind: ok. The branch holds `sdd/work/` only for `embedded-statement-lines`; worktree clean before this handover.
- Architecture doc: ok. The `LineBreakPhase` row in `sdd/formatter-architecture.md` cites FMT-BREAK-073/074 for this run's insertions and keeps main's row.
