Role: test implementer
Commit: b3164c4
Verdict: tests written

All of them pass on the current code; no production change is needed for them. The RH7309 fix had no test with a tab, so it gets the same three tests.

## Tests

Each of these tests is in `RH7303DoNotPlaceRegionsWithinElementsAnalyzerTests`, `RH7309RegionsShouldFollowCategoryOrderAnalyzerTests`, and `RH7310EmptyRegionsShouldBeRemovedAnalyzerTests`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ATabInTheCodeWithholdsTheFix` (7, 5, and 6 rows; LF and CRLF) | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | green |
| `ATabInALiteralOrACommentKeepsTheFix` (2 rows; LF and CRLF) | SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine`, which runs the single fix and Fix All | green |
| `FixAllLeavesADocumentWithATabInTheCodeUnchanged` | SHARED-FIX-015 | `Verify` with a second document | green |

- The rows with a tab in the code: another member, a line in or moved with the region, the blank line the fix removes (RH7303, RH7310), in front of the region directive, behind `#region`, in the region name (RH7303, RH7310), and in the comment behind `#endregion`.
- The tab in a comment stands behind a statement or a member, not on a directive's line. Both sides of a rule use the same document, so only the place of the tab differs.
- In the Fix All test, the document without a tab offers the action and is corrected; the other holds the tab and keeps its text and its diagnostics.

The tests can fail. In a separate worktree, removed since:

| Change to `ReihitsuCodeFixProviderBase` | Red |
|---|---|
| Only the check in `CreateFixAllProvider` skipped | 2: the Fix All tests of RH7303 and RH7310. RH7309 uses the batch fixer, which registers each fix |
| `IsWithheldForReportedTabs` set to `false` | 21: every row of `ATabInTheCodeWithholdsTheFix` and the three Fix All tests |

## Scenarios (bug fix)

_None: not a bug fix._

## Not covered, and why

- A Fix All started in the document that holds the tab: no caller reaches it, because no fix is offered there to start it from.
- The other places of a tab, RH5601 turned off, and disabled text: `RH5103CodeMustNotContainMultipleStatementsOnOneLineTabTests` pins them for the shared check in `ReihitsuCodeFixProviderBase`, from which the three providers derive.
- A tab in the region name for RH7309: the name decides the rule's category; the rows behind `#region` and behind `#endregion //` cover the directive's line.
- Idempotency, comments, and directives in a gap: no layout changes in this step.

## Commands

```shell
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~.RH7303DoNotPlaceRegionsWithinElementsAnalyzerTests.|FullyQualifiedName~.RH7309RegionsShouldFollowCategoryOrderAnalyzerTests.|FullyQualifiedName~.RH7310EmptyRegionsShouldBeRemovedAnalyzerTests."
scripts/test.sh --project architecture --configuration Debug
```

203 and 367 passed.

## Seen on the way

The Debug build reports one warning, S1172, in `tests/Reihitsu.Analyzer.Test/Base/AnalysisCostVerifier.cs(202,82)`: the parameter `syntaxTree` of `GetAllDiagnosticsAsync` is unused. The file came with `main` (31e55b9) and is not changed here.

## Follow-up candidates

_None._
