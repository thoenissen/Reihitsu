Role: test implementer
Commit: 341beab
Verdict: tests written

All tests are in `tests/Reihitsu.Tooling.Test/Unit/LaneCheckCommandTests.cs` and go through `LaneCheckCommand.Execute` with `git diff --name-status --no-renames` lines, because the name-status letter (`M`, `A`, `D`) that decides modified versus added or deleted reaches only the command, not `LaneClassifier.ClassifyPath(path, isTextOnlyProven)`. The tests use no other API, so they do not fix where the implementer puts the status. Expected values come from `00-lead.md`, *Decisions taken*, row 1, and the rules of the lane-check table in `scripts/README.md`. No requirement covers the lane check, so no test has a `[Requirement]` tag.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ExecuteConfirmsTheDocsLaneForAModifiedChangeDoc` (`pass`, `fail`) | decision 1 (the issue's scenario); FC-003, the proof-verdict side | `Run` | fail: exit 1, `ChangeDoc` category, needs behavior-change |
| `ExecuteConfirmsTheDocsLaneForAModifiedChangeDocWithOtherText` | decision 1 | `Run` | fail: exit 1 |
| `ExecuteRejectsADocsClaimForAnAddedOrDeletedChangeDoc` (`A`, `D`) | decision 1, the added/deleted side; FC-003 | `Run` | pass |
| `ExecuteRejectsADocsClaimForARenamedChangeDoc` | decision 1, a rename as D + A | `Run` | pass |
| `ExecuteRequiresTheBehaviorChangeLaneForAnAddedChangeDocNextToAModifiedOne` | decision 1 | `Run` | fail: the modified change doc is listed as `ChangeDoc`, not `Text` |
| `ExecuteRejectsABehaviorChangeClaimWhoseOnlyChangeDocIsModified` | decision 1, "a behavior-change claim still needs an added change doc" | `Run` | fail: exit 0, claim confirmed |
| `ExecuteTreatsAModifiedChangeDocAsNoChangeDoc` (production → bug-fix, test → tests, wording + test → tests, wording → wording, tooling → tooling) | decision 1 in rules 2–5; FC-003 per rule that reads the change doc | `Run` | fail for bug-fix and both tests rows (need behavior-change today); pass for wording and tooling rows (the change doc decides nothing there, kept as the stable side and as this run's own diff shape) |
| `ExecuteReportsNoLaneWhenOnlyAModifiedChangeDocStandsNextToTooling` (wording + tooling, production + tooling) | decision 1 in rules 2 and 3 | `Run` | fail: exit 0, behavior-change confirmed |

Every failing test was run and fails on its assertion of the lane verdict (exit code or category line), not on compilation or setup: 10 fail, 43 pass in the class.

## Not covered, and why
- **A deleted change doc under a `behavior-change` claim.** Decision 1 says an added or deleted change doc "keeps the change-doc category and its current rules", which today lets a deleted one satisfy the behavior-change claim, and also says a behavior-change claim "still needs an added change doc". The two sentences disagree for a diff whose only change doc is deleted, so I wrote no test for that cell; the lead decides it. The docs-claim side of `D` is tested.
- **Other name-status letters.** `T` (type change) leaves the file present on both sides, so under the definition "present at the base and at the head" it would be modified; `U`, `X`, and `C`/`R` (three fields, already a tool error, pinned by `ExecuteRejectsAMalformedChangeLine`) do not come from `git diff --name-status --no-renames` on a change doc in practice. Left out as unreached.
- **Letter case and backslashes of a modified change doc path.** `ClassifyPath` already matches `sdd/changes/` case-insensitively, and `TryReadPaths` turns backslashes into slashes for every path; the change does not touch either.
- **`--wording-paths`.** It classifies resource files only; a change doc is never wording, so the change cannot reach it.
- **Existing tests.** `LaneClassifierTests` rows `sdd/changes/2026-10/introduce-sdd.md` and `sdd/changes/2026-11/policy.md` → `ChangeDoc` and the `TryGetRequiredLane` rows with `ChangeDoc` stay valid as they read: a path alone, without a status, still names a change doc's category. Every existing `LaneCheckCommandTests` change doc is an `A` line (`WordingChangesWithChangeDoc`), so none of them changes; no test in the test projects has an `M` or `D` line under `sdd/changes/` (`rg 'sdd/changes' tests/`).
- **Failure classes.** Only FC-003 (both sides of the condition) and FC-017 (exact verdict lines and exit codes asserted) reach a path classifier. The trivia, rewrite, code-fix, formatter, unsupported-shape, and cost classes and their matrices concern C# syntax handling and do not reach it.

## Commands
```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.LaneCheckCommandTests"
```

## Follow-up candidates
_None._
