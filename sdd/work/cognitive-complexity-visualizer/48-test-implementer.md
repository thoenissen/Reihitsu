Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

## Tests
Four rows in `ComplexityUnknownTypeTests.OnlyUnknownNameAnywhereShowsTheLine` (finding 8). All pass on the current code. In a worktree, since removed, each part was deleted on its own; each time only its row failed, on the missing line, and the other 65 passed.

| Test | Requirement / failure class | Helper | Expected now | Deleted part that fails it |
|---|---|---|---|---|
| `lock on a name in parentheses` | PLAY-022, PLAY-024 (FC-017) | `AssertLineBehind` | pass | arm for `ParenthesizedExpressionSyntax` in `GetMarkedName` |
| `lock on a name with !` | PLAY-022, PLAY-024 (FC-017) | same | pass | arm for `PostfixUnaryExpressionSyntax` in `GetMarkedName` |
| `extern alias` | PLAY-022, PLAY-024 (FC-017) | same | pass | `case "CS0430"` |
| `ambiguous extension property` | PLAY-022, PLAY-024 (FC-017) | same | pass | `case "CS9339"` |

The line break in the summary of `UndeclaredTypeReportedWithAnotherNameShowsTheLine` is removed; its text is unchanged.

## Not covered, and why
- Decision 31 (a lambda the compiler rejects only as a whole): a stated limit, not pinned, as the lead asked.
- `using ((text.Unknown))`: reaches the same arm of `GetMarkedName` as the `lock` row.
- The architecture tests were not run: the lead limited this round to the focused class.

## Commands
`scripts/test.sh --configuration Debug --project playground --filter "FullyQualifiedName~ComplexityUnknownTypeTests"`: 341 of 341.

## Follow-up candidates
_None._
