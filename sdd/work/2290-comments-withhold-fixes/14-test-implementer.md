Role: test implementer
Commit: caa9df3 (new tests), on top of f146ae9 (merge of `origin/main`, 738d9ca)
Verdict: tests written

The merge is committed with the test resolution, and four new tests follow in a commit of their own. No test fails, so nothing goes back to the implementer. No production code was edited.

The prompt carried expected outcomes ("keep their RH5104 fix", "the fix must be offered"). They were not taken from it: each follows from the requirement in the table.

## Tests

### Changed in the merge (f146ae9)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5412 `VerifySpecificationExampleOfCommentsThatAreNotDocumentationCommentsIsFixed` | SHARED-EMPTY-008 | `VerifyEachCodeFixWithEndOfLine` | passes; both sides kept, `/**/` and `/*** d ***/` on their own lines |
| RH5412 `VerifySpecificationExampleOfADocumentationCommentBelowTheSemicolonKeepsTheFix` | SHARED-EMPTY-012 | `VerifyCodeFixWithEndOfLine` | passes; this run's side, unchanged |
| RH5412 `VerifyThreeStarCommentOnItsOwnLineBetweenClosingBraceAndSemicolonKeepsTheFixInEveryDocumentationMode` (4 rows; from `...KeepsTheFix...` of `main`) | SHARED-EMPTY-008, SHARED-COMMENT-001 | `VerifyCodeFixWithEndOfLineAndDocumentationMode` | passes; the shapes of `main` with the comment on its own line |
| RH5412 `VerifyThreeStarCommentOnTheLineOfTheClosingBraceOrTheSemicolonWithholdsTheFixInEveryDocumentationMode` (the other 5 rows of the same test) | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | passes |
| RH5412 `VerifyThreeStarCommentBehindTheSemicolonWithholdsTheFixInEveryDocumentationMode` (3 rows; was `...KeepsTheFix...`) | SHARED-EMPTY-012, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | passes |
| RH5412 `VerifyDocumentationCommentNextToAThreeStarCommentWithholdsTheFixInEveryDocumentationMode` | SHARED-EMPTY-008, SHARED-EMPTY-012 | `VerifyNoCodeFixIsOffered` | passes; in `K` and `L` the comments moved onto a line without code, so SHARED-FIX-017 does not apply and the documentation comment alone withholds the fix |
| RH3202 `VerifyCommentThatEndsInFrontOfASwitchSectionBlockInLambdaOfMethodWithholdsTheFix` (was `VerifyFixPlacesSwitchSectionBlockBelowCommentOfTheLabelsLineInLambdaOfMethod`) | SHARED-BODY-003, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | passes; same input, no fix. The FMT-BREAK-103 tag went, because the fix no longer produces that layout; `SwitchSectionBlockBehindCommentTests` in the formatter project pins it |

### New (caa9df3)

All four pass on the merged production code. They pin behavior that already exists, so none of them was seen failing.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5104 `ACommentThatStartsWithThreeStarsGoesAboveTheWholeMemberItStandsBehind` (comment kinds) | RH5104-009, RH5104-010 | `VerifyMovedComments` | passes; above documentation and attribute list, and above the first line of a wrapped member |
| RH3202 `ACommentThatStartsWithThreeStarsInFrontOfADeclarationWithholdsTheFix` | SHARED-FIX-017, SHARED-COMMENT-001 | `VerifyNoCodeFixIsOffered` | passes; with two stars the comments would document a declaration and not count |
| RH5104 `ACommentBehindAStatementThatStartsBehindAnotherStatementGoesAboveTheLineOfBoth` (placement) | RH5104-007, RH5104-010 | `VerifyEachCodeFixWithEndOfLine` | passes; both inputs of decision 12 |
| RH4109 `ACommentThatCountsOnAnUnchangedLineWithAnotherTextDoesNotWithholdTheRename` | SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | passes; the `// own` counterpart of decision 13 |

## Scenarios (bug fix)

Not a bug fix.

## Not covered, and why

- **That RH5104 reports a `/***` comment on a line of code**: already pinned by `CommentsThatStartWithThreeStarsAreReportedAndMoved` and `ThreeStarCommentsInsideDeclarationLinesAreReportedAndMoved`.
- **The `// read` input of decision 13**: the fix *may* be withheld, so no result is required.
- **The semicolon as the last line of the file behind a comment on its own line**: the fix leaves a final line break there. The RH5412 example and the `/***/` row therefore have a declaration behind the semicolon, as this run's side of the conflict already had.
- **`N` of the documentation-comment test**: a comment behind the semicolon always shares its line with it, so SHARED-FIX-017 also withholds that fix, and `N` no longer isolates SHARED-EMPTY-012.
- **Other merged tests that expect no fix**: they pass, but were not read for whether SHARED-FIX-017 alone now satisfies them.

## Commands

```shell
scripts/test.sh --project analyzer --filter "ClassName~RH5412EmptyClasses|ClassName~RH3202ExpressionStyleMethods|ClassName~RH5104CommentsMustBeOnTheirOwnLine|ClassName~RH4109PublicFieldCasing"
scripts/test.sh --project architecture
```

Results:

- On the tree of the merge commit, whole projects: analyzer 21187, formatter 14420, Core 1197, all passed. No merged test besides those `13-spec-author.md` names contradicts the specs.
- On caa9df3: the 9 new cases and all 368 architecture tests pass. The whole analyzer project was not repeated; the commit only adds tests.
- Not run: the CLI, Playground, tooling, cost, and self-hosting tests.

## Output questions

_None._

## Follow-up candidates

_None._
