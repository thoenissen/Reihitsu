Role: spec checker
Commit: 97e6918
Verdict: findings

No intended fix, suspected cause, or hoped-for verdict was in the prompt.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 1, 2 | `sdd/changes/2026-12/generated-code-detection.md`, header row `Affected requirements` | The diff changes the text of FMT-PIPE-027 (`sdd/specs/formatter/pipeline.md`, bullet *Output of a run that formatted*: "one left alone because of a generated-code marker"), and `01-spec-author.md` lists it as clarified, but the header does not name FMT-PIPE-027. It does name SHARED-DIAG-001, which is a clarification too. | spec author |

## Checked
1. Change doc: required and present, `Accepted`, no task list; `Visible output changes` 1 to 7 each have a recorded answer in `Decisions` (the `is_global`, `--max-line-length`, and broken-link cases as decisions 3 and 5 of `00-lead.md` and in the doc). Finding 1.
2. Specs match the diff: compared the production diff with CLI-007, CLI-008, CLI-018, CLI-027 to CLI-029, SHARED-GEN-001 to SHARED-GEN-003, FMT-PIPE-006, and PLAY-015; no contradiction and no unstated behavior of a shipped surface found. The trace's changes are stated in `scripts/README.md`. The name list and marker test removed from `PartialMemberUtilities` are the same logic as the new owner's. Requirement format ok. Finding 1.
3. IDs: ok. CLI-028, CLI-029, SHARED-GEN-001 to 003 are inserted at their sorted positions; no ledger line removed or moved.
4. Code owners: ok. `GeneratedFileUtilities`, `EditorConfigLookup`, `FileSettingsLookup`, `ConfigurationFileProblem` exist and are listed in the headers and `specs/README.md` (architecture tests). `FileSettings` is a data record without behavior of its own and is not listed.
5. User documentation: ok. The section *Generated files* of `src/Reihitsu.Cli/README.MD` matches SHARED-GEN-001 to 003 and CLI-028/029; no rule page changed. Not a finding, because the analyzers' behavior is unchanged: `documentation/rules/general-notes.md`, *Generated code*, does not mention `generated_code`, as on `main`.
6. Open questions: ok. All output questions of `01` to `05` are answered (batches 1 to 3); the skeptic's question 2 and 4 replacements are the ones answered; no handover lists a follow-up candidate.
7. Coverage: ok. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   368, Skipped:     0, Total:   368` (`Reihitsu.ArchitectureTests.dll`). `scripts/lane-check.sh behavior-change`: `LANE CHECK: confirmed`.
8. Requirement tags: ok. The tags of the added and newly tagged tests match the tables of `06` and `08`; every ID under `Examples for the tests` of `02`, `04`, and `05` is tagged on an added test.
9. Nothing left behind: ok. `sdd/work/` holds only this run's folder.
