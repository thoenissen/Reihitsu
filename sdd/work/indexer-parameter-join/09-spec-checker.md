Role: spec checker
Commit: e90a33d
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict, and I worked from the files and the diff `origin/main...HEAD`.

## thoenissen/Reihitsu#1889

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| | | | _None._ | |

### Checked
1. ok. `sdd/changes/2026-12/indexer-parameter-list-join.md` is `Accepted`, has no task list, and has `Visible output changes`. Answers 1A to 5A are recorded under `Decisions`.
2. ok. FMT-BREAK-058 is new. FMT-BREAK-011, FMT-BREAK-012, FMT-BREAK-013, FMT-BREAK-024, FMT-PIPE-014, SHARED-DIAG-010, and the RH5419 non-goal and RH5419-003 reasoning are reworded to match the join and its two guards. The RH5419 spec's examples and RH5419-001 still hold.
3. ok. FMT-BREAK-058 is the next free ID, inserted at its sorted place in `requirement-ids.txt`. No other ID is touched.
4. ok. No code owner changed and no spec was added. The architecture run below includes `SpecConsistencyTests`.
5. ok. `documentation/rules/RH5419` is unaffected: it names no formatter behavior and its fix output is unchanged.
6. ok. Every output question is answered in `00-lead.md` (batch 1 and batch 2). The follow-up candidates sit under `Follow-up candidates`, not in the specs.
7. ok. `scripts/test.sh --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`. FMT-BREAK-058 is covered by `IndexerParameterListJoinTests`.
8. ok. The 33 new tests in `IndexerParameterListJoinTests` carry `[Requirement("FMT-BREAK-058")]`, some with FMT-PIPE-004 as well. The retagged tests in the layout, accessor-list, continuation, attribute, RH5419, RH5110, and RH5417 test files match the test implementer's table. All four spec examples are tagged on at least one test.
9. ok. `sdd/work/` holds only `indexer-parameter-join`.

## thoenissen/Reihitsu#2123

Same change doc, spec, and tests as #1889; no separate findings.

### Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| | | | _None._ | |

### Checked
1 to 9: ok, as under #1889.
