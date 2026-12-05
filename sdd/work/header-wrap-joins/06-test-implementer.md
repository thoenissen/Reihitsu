Role: test implementer
Commit: 98366d1
Verdict: tests written

Follow-up stage for lead decision 8. The prompt carried the change to make (correct a disputed expected output), not a hoped-for verdict on the code; the expected value below comes from the unchanged requirements FMT-BREAK-031 and FMT-SPACE-002, not from the implementer's output. No production code touched.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ConstraintClauseWhereJoinTests.VerbatimTypeParameterAndAllowsRefStructConstraintJoinTheWhereLine` (`tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ConstraintClauseWhereJoinTests.cs`), changed: expected `where@V : IDisposable` instead of `where @V : IDisposable`; the `allows ref struct` half is unchanged | FMT-BREAK-037, FMT-BREAK-031, FMT-SPACE-002 | `AssertRuleResult` | pass |

The test keeps its purpose: both type parameters still leave their own line and join the `where` line. The join writes no space because `where@V` reads back as `where` plus `@V` (FMT-BREAK-031), and the joined gap then gets the spacing the pair has on one line, which no FMT-SPACE rule widens for a constraint clause's `where` (FMT-SPACE-002); `main` keeps a one-line `where@V` as written. Because the expected value now follows from those two requirements, the test is tagged with them in addition to FMT-BREAK-037. The summary comment states why no space is written.

## Scenarios (bug fix)
_Not applicable: follow-up correction of one expected value._

## Not covered, and why
Nothing new: the change edits one expected value; the matrix from `04-test-implementer.md` is unchanged.

## Commands
scripts/test.sh --project formatter --filter "FullyQualifiedName~ConstructorInitializerColonJoinTests|FullyQualifiedName~ConstraintClauseWhereJoinTests"   (45 passed)
scripts/test.sh --project analyzer --filter "<the analyzer filter of 04-test-implementer.md>"   (19 passed)
scripts/test.sh --project architecture   (282 passed)

## Follow-up candidates
- No spacing rule covers the gap behind a constraint clause's `where` in front of a verbatim identifier, so `where@T` stays as written, on one line and after a join (already recorded by the lead under decision 8).
