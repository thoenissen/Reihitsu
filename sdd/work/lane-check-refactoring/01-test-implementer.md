Role: test implementer
Commit: ddc50995a9b86938ebb62026958d47612a9a3efd
Verdict: tests written

Issue: thoenissen/Reihitsu#2416. Expected values come from the table under *Required result* in `00-lead.md`.

## Tests

No test carries a `[Requirement]` tag: the tests cover a tool, which no spec requirement describes.
`Command` is `LaneCheckCommandTests`, `Classifier` is `LaneClassifierTests`, both in `tests/Reihitsu.Tooling.Test/Unit/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| Classifier `TryGetRequiredLaneReturnsTheNarrowestAdmittingLane`, 5 new rows: production + tooling alone, with text, with test, with wording, and with wording + text + test | FC-003, row 1 of the table | direct call | red: no lane found |
| Command `ExecuteConfirmsTheBugFixLaneForProductionAndToolingWithoutChangeDoc` | row 1, verdict line | `Run` | red: exit 3 instead of 0 |
| Command `ExecuteRejectsAToolingClaimForProductionAndToolingWithoutChangeDoc` | row 1, claim that does not cover | `Run` | red: exit 3 instead of 1 |
| Command `ExecuteRejectsABehaviorChangeClaimForProductionAndToolingWithoutChangeDoc` | row 1, claim without a change doc | `Run` | red: exit 3 instead of 1 |
| Command `ExecuteTreatsAModifiedChangeDocAsNoChangeDoc`, new row production + tooling | FC-003, a modified change doc is no change doc | `Run` | red: exit 3 instead of 0 |
| Classifier `TryGetRequiredLaneFindsNoLaneForAnUnknownPathNextToProductionAndTooling` | FC-003, row 4 | direct call | green |
| Command `ExecuteReportsNoLaneWhenOnlyAModifiedChangeDocStandsNextToWordingAndTooling` | row 3 | `Run` | green |

Existing tests that asserted the old answer:

- Classifier `TryGetRequiredLaneFindsNoLaneForProductionAndToolingWithoutChangeDoc` and `TryGetRequiredLaneFindsNoLaneForProductionWordingAndToolingWithoutChangeDoc`: removed; their inputs are now rows of `TryGetRequiredLaneReturnsTheNarrowestAdmittingLane`.
- Command `ExecuteReportsNoLaneWhenOnlyAModifiedChangeDocStandsNextToTooling`: its production row moved to `ExecuteTreatsAModifiedChangeDocAsNoChangeDoc`; its wording row stays, as the renamed test in the last table row.

`rg "LaneClassifier|LaneCheck" src tests` names no other test file.

## Scenarios (bug fix)

Not a bug-fix run.

## Not covered, and why

- Production + tooling with a change doc (row 2): pinned by the two existing `BehaviorChange` rows of `TryGetRequiredLaneReturnsTheNarrowestAdmittingLane`, with and without wording.
- Wording + tooling without a change doc (row 3): pinned by `TryGetRequiredLaneFindsNoLaneForWordingAndToolingWithoutChangeDoc` and `ExecuteReportsNoLaneForWordingAndToolingWithoutChangeDoc`.
- Unknown path alone, next to text, or next to wording (row 4): pinned by the existing unknown-path tests of both classes.
- Which claim covers which lane: unchanged, pinned by `CoversFollowsTheWideningOrders`.
- The documents, comments, and messages that must agree with the table (FC-031): no test reads their prose; not checked here.
- `scripts/lane-check.sh` itself: no test runs it; it passes the command's exit code through a mapping the required result does not change.
- The remaining failure classes (trivia, rewrites, code fixes, formatter, unsupported shapes, cost) and the catalog's matrices: the change decides over a set of path categories and touches no syntax tree.

## Commands

- `scripts/test.sh --project tooling --filter "FullyQualifiedName~LaneC"`: 208 tests, 9 failed (the red rows above), 199 passed.
- `scripts/test.sh --project architecture`: 331 passed.

## Follow-up candidates

_None._
