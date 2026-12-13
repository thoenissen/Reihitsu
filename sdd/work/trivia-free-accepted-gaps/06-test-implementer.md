Role: test implementer
Commit: a6ab34f
Verdict: tests written

Repair round 1. Inputs: `00-lead.md` (decision 6), `01-test-implementer.md`, and `05-auditor.md` (findings #1 and #2). My prompt named the worklist and carried no intended fix or suspected cause. It is a tooling lane, so there are no `[Requirement]` tags. All tests go through `TriviaFreeCommand.ExecuteAsync` and assert on the report, as before. The fixtures are the auditor's G1, G2, F4, and G3, unchanged (`/tmp/audit-tf/`).

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TriviaFreeCommandAcceptedGapTests.ExecuteAsyncDoesNotAcceptAJoinedBlankLineOutsideStatementsArmsAndCollectionElements` (6 rows: G1 behind `[` of a collection expression, `break-missing in CollectionExpression`, whose two other joined gaps stay accepted; G2 between two arguments, `break-missing in ArgumentList`; F4 inside a member-access chain, `break-missing in SimpleMemberAccessExpression`; each LF and CRLF) | FC-003 (rejected side of the new condition), FC-002 (blank line in a `break-missing` gap is a condition of its own), FC-016, CRLF (a `\r\n` blank line must count as one) | `ExecuteAsync` over `TemporaryDirectoryFixture` | fail: all 6 rows fail on `passed: 0 / 1`, because the file passes today |
| `…ExecuteAsyncAcceptsAJoinedBlankLineBetweenCollectionElements` (G3, LF and CRLF: the file passes, and all 3 joined gaps are accepted under `break-missing in CollectionExpression`) | FC-003 (accepted side) | same | pass. It is the accepted side and holds on the unchanged code. It fails if the fix rejects every `break-missing` gap that holds a blank line. |

Expected counts come from the auditor's measurement on the head build (`/tmp/audit-tf/out*.txt`). G1 and G3 each give 3 `break-missing in CollectionExpression` gaps, and G2 and F4 each give 1. Under decision 6, exactly the gap that holds the blank line moves to the differing list.

Finding #2, test part: the class summary now states the accepted gaps as the code and decision 6 define them. `blank-missing` is accepted between statements, arms, or elements. `break-missing` is accepted when B's joined line and both A lines next to the gap fit 150. When A's gap holds a blank line, `break-missing` is also accepted only where a `blank-missing` gap would be accepted. The production comments and the `scripts/trivia-free.sh` header belong to the implementer.

Run on a6ab34f: the 6 new rejected rows fail. The 2 G3 rows and the other 48 `TriviaFreeCommand*` tests pass.

## Not covered, and why
- **Between two block statements, and between two switch-expression arms, when the gap is joined.** B always has a line break there (auditor, finding #1), so no `break-missing` gap with a blank line exists at those positions.
- **Array-initializer elements (F3).** The rule already reaches it through the same `IsBetweenStatementsArmsOrElements` predicate that G3 exercises. The existing `IndentNextToShortWrapSource` test already holds an accepted joined blank line between two array-initializer elements (`ExecuteAsyncAcceptsNoGapOfAnotherKindForFittingTheLimit`), so it covers that case.
- **A joined blank line over the line limit.** It is rejected by length whatever the position. The existing 151 and 187 rows cover the length side.
- **G4 (inside a binary expression).** The formatter removes the blank line, so the measurement never sees it (auditor).
- The rest of the failure classes are unchanged from `01-test-implementer.md`.

## Commands
```shell
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommandAcceptedGapTests"
scripts/test.sh --project tooling --filter "FullyQualifiedName~Reihitsu.Tooling.Test.Unit.TriviaFreeCommand"
```

## Follow-up candidates
_None._
