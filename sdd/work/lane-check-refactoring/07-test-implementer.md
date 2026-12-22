Role: test implementer
Commit: 35d9497a484523abb17622afc67dceb8753f3c34
Verdict: tests written

Issue: thoenissen/Reihitsu#2416, repair round 2, finding 1 of `06-auditor.md`. Expected values come from *Required result* and decision 5 in `00-lead.md`. The suggested change in the auditor's finding table was not used as a source.

## Tests

No test carries a `[Requirement]` tag: the tests cover a tool, which no spec requirement describes.
Both classes are in `tests/Reihitsu.Tooling.Test/Unit/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `LaneClassifierTests.CoversFollowsTheWideningOrders`, row `BugFix, Tooling` changed from `false` to `true`; summary states both widening orders | FC-001 | direct call | red: `false` |
| `LaneCheckCommandTests.ExecuteConfirmsABugFixClaimForToolingWithoutProduction`, new, 4 rows: tooling alone, with a test (the auditor's counterexample: a test project file and a test), with text, with an added change doc | FC-001, FC-003 | `Run` | red: exit 1 instead of 0; the expected verdict is `confirmed — claimed bug-fix, diff needs only tooling`, the unchanged format for a claim wider than the needed lane |

## Scenarios (bug fix)

Not a bug-fix run.

## Not covered, and why

- A `tooling` claim on a diff that needs `bug-fix` or `wording`: pinned by the existing rows of `CoversFollowsTheWideningOrders` and by `ExecuteRejectsAToolingClaimForProductionAndToolingWithoutChangeDoc` and `ExecuteRejectsAClaimThatDoesNotCoverTheWordingLane`.
- A `bug-fix` claim on wording + tooling: without a change doc no lane is found, whatever the claim, pinned by `ExecuteReportsNoLaneForWordingAndToolingWithoutChangeDoc` and `TryGetRequiredLaneFindsNoLaneForWordingAndToolingWithoutChangeDoc`; with one the diff needs `behavior-change`, pinned by the rows of `TryGetRequiredLaneReturnsTheNarrowestAdmittingLane` and the row `BugFix, BehaviorChange, false`.
- That tooling with a test, text, or a change doc needs `tooling`: the new command test asserts it in the verdict line.
- The summary of `Covers` and the prose in `scripts/README.md`, `squad/lanes.md`, and `squad/lead.md` (FC-031): no test reads them; not checked here.
- The remaining failure classes and the class matrices: no syntax tree is touched.

## Commands

- `scripts/test.sh --project tooling --filter "FullyQualifiedName~LaneC"`: 212 tests, 5 failed (the red rows above), 207 passed.
- `scripts/test.sh --project architecture`: 331 passed; run before two text edits in the new command test: one data-row path became `CONTRIBUTING.md`, and the expected verdict gained `only`.

## Follow-up candidates

_None._
