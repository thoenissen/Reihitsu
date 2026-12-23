Role: spec checker
Commit: cd87538
Verdict: findings

No prompt text carried an intended fix, a suspected cause, or a hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| 1 | 8 | `tests/Reihitsu.Formatter.Test/Regression/Cleanup/FinalLineBreakTests.cs` | `01-spec-author.md`, *Examples for the tests*, names FMT-PIPE-004 (for the outputs of the changed requirements, LF and CRLF). No test the diff adds or newly tags carries `[Requirement("FMT-PIPE-004")]`, and `05-test-implementer.md` does not list it or say why. The second pass itself is run by `AssertRuleResult`, so only the tag (or a stated reason against it) is missing | test implementer |

## Checked
1. Change doc: ok. Required (FMT-CLEAN-007 changes), `Accepted`, has `Visible output changes`, no task list; the maintainer's three answers are in `Decisions` and cover every listed change.
2. Specs match the diff: ok. The `CleanupPhase` change is stated by FMT-CLEAN-005 to -007; FMT-STRUCT-031's example follows; RH5603-001 matches the unchanged analyzer's `OnSyntaxTree`. No other block under `sdd/specs/` or `documentation/` ends in a directive or `///` line followed by a final line break, as far as a script over the `csharp`/`cs` blocks shows.
3. IDs: ok. None added or retired; the ledger is unchanged.
4. Code owners: ok. No header owner changed; `specs/README.md` needs no change; `SpecConsistencyTests` is part of the run under 7.
5. User documentation: ok. `documentation/rules/RH5603.md` is unaffected and agrees with the spec.
6. Open questions: ok. All three output questions, with the skeptic's two amendments, are answered; the one follow-up candidate is under `Follow-up candidates` in `00-lead.md` and in no spec.
7. Coverage and consistency: ok. No new requirement. `scripts/test.sh --project architecture`: `Passed!  - Failed:     0, Passed:   367, Skipped:     0, Total:   367`. `scripts/lane-check.sh behavior-change`: confirmed.
8. Requirement tags: finding 1. The `Tests` table and the tags of the added tests otherwise agree.
9. Left behind: ok. `sdd/work/` holds only this run's folder.
