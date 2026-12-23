Role: test implementer
Commit: b271299
Verdict: tests written

Pins batch 3, A and decision 25 of `00-lead.md` for RH7303 and RH7310. No production code changed. Focused run: 11 failed, 146 passed. Every failure has the same diff: one line break too many behind the directive that ends the file.

Classes are in `tests/Reihitsu.Analyzer.Test/Formatting/`: *RH7310* is `RH7310EmptyRegionsShouldBeRemovedAnalyzerTests`, *TopLevel* is `RH7303DoNotPlaceRegionsWithinElementsTopLevelStatementsTests`.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH7310 `CodeFixLeavesNoLineBreakBehindADirectiveOrCommentThatEndsTheFile`, 7 directive rows | RH7310-004, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine`, LF then CRLF | fails |
| same, row `Comment` | same | same | passes |
| RH7310 `CodeFixKeepsTheEndOfTheFileBehindADirectiveThatFollowsTheRegion` (2 rows) | RH7310-004, SHARED-FIX-007 | same | passes |
| RH7310 `FixAllLeavesNoLineBreakBehindADirectiveThatEndsTheFile` (LF, CRLF) | RH7310-004, SHARED-FIX-002, SHARED-FIX-007 | `Verify` with one Fix All iteration | fails |
| TopLevel `CodeFixLeavesNoLineBreakBehindADirectiveThatEndsTheFile` (2 rows: without and with a line break behind the `#endregion`) | RH7303-004, SHARED-FIX-007 | `VerifyTopLevelCodeFix`, LF then CRLF | fails |

The first test replaces `CodeFixKeepsTheLineBreakOfADirectiveThatEndsTheFile`, whose name, summary, and row `Directive` stated the old rule. Its input is now the row `End of an empty conditional block`; the row `Comment` keeps its input and expected text.

A test that checks LF and CRLF in one body stops at the first failure, so only the Fix All test has shown the CRLF failure so far.

## Not covered, and why

- **The line break at the end of a file that ends in code, for RH7303**: pinned by `CodeFixKeepsTheLineBreaksAtTheEdgesOfTheFileThatTheRemovalDoesNotLeave`, unchanged.
- **RH7303 with a directive behind the region, and each directive kind again for RH7303**: both code fixes reach the end of the file through one call each of `RegionDirectiveBlankLineUtilities.RemoveDirectiveLines` (`rg RemoveDirectiveLines src -g '*.cs'`: the two providers and the declaration). RH7303 has one test to show it reaches that code.
- **Formatter output**: the change does not reach it.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH7303DoNotPlaceRegionsWithinElementsTopLevelStatementsTests|FullyQualifiedName~RH7310EmptyRegionsShouldBeRemovedAnalyzerTests"
```

`scripts/test.sh --project architecture` was not run: the prompt limits the run to the changed classes. Both files are formatted with `scripts/format.sh`.

## Follow-up candidates

_None._

The prompt carried no intended fix and no hoped-for verdict.
