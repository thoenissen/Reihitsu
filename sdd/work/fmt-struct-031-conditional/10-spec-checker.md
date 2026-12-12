Role: spec checker
Commit: fc08d80
Verdict: consistent

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Findings
| # | Check | Location | What does not match | Owner |
|---|---|---|---|---|
| _None_ | | | | |

## Checked
1. ok. The change doc `sdd/changes/2026-12/type-semicolon-other-builds.md` exists, is Accepted, has `Visible output changes`, and its `Decisions` records maintainer answers 1A, 2A, 3B. Lead decisions are marked as not maintainer answers.
2. ok. FMT-STRUCT-031/018/017, FMT-INDENT-040, FMT-PIPE-024, SHARED-EMPTY-004 and RH5110-005 match the diff and the tests.
3. ok. FMT-INDENT-040 is the only new ID, inserted in sorted position. FMT-STRUCT-032 and FMT-INDENT-039 stay retired in place, with ledger lines kept.
4. ok. `scripts/test.sh --project architecture`: "Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282". The owner headers touched list no new types.
5. ok. No rule page is affected. The RH5110 and RH5404 specs gain examples, and no rule page changed.
6. ok. Questions 1 to 3 are answered in 00-lead.md. The one follow-up candidate (RH5404-003 wording) sits under `Follow-up candidates`.
7. ok. The architecture result is above. FMT-INDENT-040 and the other new requirements have covering tagged tests. `scripts/lane-check.sh behavior-change`: confirmed.
8. ok. Every test method the diff adds carries the tag its table row names. Tests added to classes the diff touches carry the tags too (FMT-PIPE-024 on the two node tests, FMT-STRUCT-018 and FMT-STRUCT-031 on the renamed K4 test).
9. ok for now. Only `sdd/work/fmt-struct-031-conditional` exists. The lead deletes it before publishing.
