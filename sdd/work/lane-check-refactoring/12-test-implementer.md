Role: test implementer
Commit: 8b5ce65d56605b6170710d5188bb417c4a2afdfa
Verdict: tests written

Issue: thoenissen/Reihitsu#2416, repair round 3, finding 2 of `11-auditor.md`. Expected values come from *Required result* and decision 6 in `00-lead.md`: the two widening orders, and "every other pair is unchanged". The prompt said the production code is final and the new cases are expected to pass; the expected values were not derived from that.

## Tests

Seven data rows added to `LaneClassifierTests.CoversFollowsTheWideningOrders` (`tests/Reihitsu.Tooling.Test/Unit/`). No `[Requirement]` tag: the test covers a tool. No existing row and no production code changed.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Docs, Tooling, false` (finding 2) | FC-003, FC-017 | direct call | green |
| `Tests, Tooling, false` (finding 2) | FC-003, FC-017 | direct call | green |
| `Tests, BehaviorChange, false` | FC-003 | direct call | green |
| `BugFix, Docs, true` | FC-003 | direct call | green |
| `BehaviorChange, Docs, true` | FC-003 | direct call | green |
| `Tooling, Docs, true` | FC-003 | direct call | green |
| `BehaviorChange, Tests, true` | FC-003 | direct call | green |

The rows cover existing behavior, so each was seen failing against a mutated `Covers` in a temporary worktree, since removed:

| Mutation of `Covers` | Result |
|---|---|
| tooling clause accepts `Lane.Tests or Lane.BugFix` | 1 failed: `Tests, Tooling` |
| tooling clause accepts `Lane.Docs or Lane.BugFix` | 1 failed: `Docs, Tooling` |
| result inverted for exactly the seven pairs | 7 failed: the seven new rows; the 212 earlier tests passed, so none of them pinned these pairs |

## Scenarios (bug fix)

Not a bug-fix run.

## Not covered, and why

All 36 claimed/required pairs were checked. 23 had a row, 7 are new, and 6 get no row because a command test in `LaneCheckCommandTests` pins them:

- `Docs, BugFix`: `ExecuteRejectsANarrowerClaim`.
- `Docs, BehaviorChange`: `ExecuteRejectsADocsClaimForAnAddedOrDeletedChangeDoc`.
- `Tests, Tests`; `BugFix, BugFix`; `BehaviorChange, BehaviorChange`; `Tooling, Tooling`: `ExecuteConfirmsEachLaneWithTheRunNoteAndRegisterEntries`.

`BehaviorChange, Docs` and `BehaviorChange, Tests` cannot be reached through the command: it rejects a behavior-change claim without a change doc before it asks `Covers`. The rows pin the public method only.

The remaining failure classes and the class matrices do not apply: no syntax tree is touched.

## Commands

- `scripts/test.sh --project tooling --filter "FullyQualifiedName~LaneC"`: 219 passed (run with `--configuration Debug`).
- `scripts/test.sh --project architecture`: 331 passed.
- `scripts/format.sh tests/Reihitsu.Tooling.Test/Unit/LaneClassifierTests.cs`: nothing to change.

## Follow-up candidates

_None._
