Role: implementer
Commit: uncommitted merge of e810b12 (origin/main) into d0a822e; every file is staged
Verdict: tests pass, except eight whose values the table of `17-spec-author.md` or its section *For the implementer / Examples for the tests* changes

No conflict marker is left. No asserted value was changed. The prompt carried no intended fix beyond decision 17.

## Conflicts

| File | Resolution |
|---|---|
| `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs`, `RH5104...CodeFixProvider.cs`, `RH7501...CodeFixProvider.cs`, `CommentBlockLines.cs`, `RH5034...Analyzer.cs` | Main's side. Both sides call the same member; only the type differs |
| `CommentPositionUtilities.cs` | Main's side: `IsOrdinaryComment` lives in `DocumentingCommentUtilities`, and `GetOrdinaryCommentsOfParsedTree` is new here |
| `RH5104...Analyzer.cs` | Main's side: its private `GetOrdinaryComments` is that shared method now, which RH6025 reads too |
| `RH3202...ParenthesisCommentTests.cs` | Both tests kept; both pass |
| `LabelColonSpacingTests.cs` | One test with two names and two expected values, so it is now two tests. `DocumentationCommentBehindTheColonGetsOneSpaceOnEachSide` (the run) passes, `DocumentationCommentThatAnotherPhaseMovesOffTheLabelsLineKeepsItsGap` (main) fails |

## Changes without a conflict

| File | What changed | Requirement |
|---|---|---|
| `DocumentingCommentUtilities.cs` | `GetFirstDocumentingIndex` moved here; `GetDocumentingCommentsStart` uses it instead of a loop of its own | SHARED-COMMENT-001 |
| `DocumentationCommentUtilities.cs` | The run's copies are removed: `IsDocumentationComment`, `DocumentsDeclaration`, `GetDocumentingCommentsStart`, `GetFirstDocumentingIndex`, `GetDeclarationStartingWith`, `IsMultiLineDocumentationText` | decision 17 |
| `DocumentationCommentUtilities.IsKeptBehindSource`, `DocumentationAnalysisUtilities.cs` | Ask `IsDocumentingComment` with the parsed kind, as `KeptDocumentationComments` does. The removed method decided by the text, so a `/*** */` comment behind a kept `///` could make the text step and the layout phases disagree | FMT-DOC-003, FMT-DOC-014 |
| `KeptDocumentationComments.cs`, `DocumentationCommentFormattingPhase.cs`, `UsingDirectiveOrderingRewriter.cs` | Type name only | |
| `sdd/formatter-architecture.md` | Type name in the row of the documentation-comment phase | |

## Main's changes that merged without a conflict

Read and checked; none needs a change:

- **Horizontal spacing.** `CommentSpaceWriter` runs on settled comments and gives them the space of an ordinary one. In a C# 10 interpolation they are not settled; it reads them from the next token and gives the same space. The first written token of a node-level entry point is looked up on the settled tree.
- **Cleanup, joins, precheck.** The final line break, the function-pointer and array-bracket joins, and the precheck's checks treat a settled or parsed comment as an ordinary one.
- **Analyzers.** RH5104, RH5034, RH6025, RH8309, and `CommentPositionAnalyzerBase` read `DocumentingCommentUtilities`; RH8301 to RH8305 and RH8307 keep the run's `IsLeftAsWritten` and `IsKeptBehindSource`, which read it too.

## Policy owners

`rg -n "GetDocumentingCommentsStart|GetFirstDocumentingIndex|GetDeclarationStartingWith|IsDocumentingComment\b" src -g '*.cs'`: all four are declared only in `DocumentingCommentUtilities`. The owner rows in the specs need no change.

## Production diff size

`git diff --shortstat origin/main -- src`: 16 files changed, 1000 insertions(+), 543 deletions(-). No new type from the merge.

## Deleted special cases

_N/A._

## Tests run

Debug, on the staged code; the build has no warning. The selection is every test class either side changed in these projects, plus every class whose name concerns comments, documentation, or (formatter) using directives, blank lines, spacing, and cleanup.

- `--project formatter`, 208 classes: 8206 passed, 8 failed.
- `--project analyzer`, 148 classes: 5797 passed.
- `--project core`: 399 passed. `--project cli`: 25 passed. `--project architecture`: 367 passed.
- Not run: the changed classes of the tooling and self-hosting projects. The validator's default run covers them.

### Red tests, all explained by `17-spec-author.md`

| Test | Requirement |
|---|---|
| `DocumentationCommentThatDocumentsNothingTests.WhitespaceInFrontOfTheCommentBecomesOneSpaceInAGapOnOneLine` | FMT-SPACE-046, FMT-DOC-014 |
| `DocumentationCommentThatDocumentsNothingTests.SpacesBetweenTwoCommentsAreCollapsed` | FMT-SPACE-046, FMT-SPACE-014 |
| `UsingDirectiveDocumentationCommentTests.SpacesInFrontOfACommentThatMovesAwayGoWithIt`, row `No space` | FMT-SPACE-046, FMT-USING-006 |
| `HeaderElementLineStartTests.AttributeListBehindDelimitedDocumentationCommentLeavesTheDirectivesLine` | FMT-SPACE-046 |
| `NonVerbatimInterpolationLineBreakTests.SpacesNextToDocumentationCommentInInterpolationDependOnTheLanguageVersion`, rows `Behind an opening parenthesis` and `Several spaces behind an opening parenthesis` | FMT-BREAK-044 |
| `CommentTouchesCodeSpacingTests.CommentOfDocumentationStyleInsideCodeGetsItsSpaces` (main) | FMT-DOC-014 |
| `LabelColonSpacingTests.DocumentationCommentThatAnotherPhaseMovesOffTheLabelsLineKeepsItsGap` (main) | FMT-SPACE-042 |

The actual output is the expected value the spec author gives in each case. Main's tests the spec author asks to watch are green. The summary of the first test still says that no space is inserted, and the interpolation test's says that the token pair decides.

### Generated shapes

15444 files, one shape each: 78 positions (statements, expressions, members, using directives, the start and the end of the file); 11 comment sequences of `/** */`, `///`, `/* */`, and `//`; up to six spacings, among them none on either side, none in front, and none behind; and up to seven followers (blank lines, `// d`, `#pragma`, `#if`). 93 of them do not compile, because the comment ends an interpolation or stands in front of a directive on its line; the formatter leaves these as they are. 1158 are refused as unsupported, as many as with ordinary comments.

- `scripts/format.sh` twice: no second run changes a file. The 11286 files that were also written with CRLF give the same output. The interpolation files are stable under `--lang-version 10` too.
- `scripts/compile-fixture.sh`: every output compiles, apart from those 93. No comment and no directive is lost.
- Against copies with ordinary comments, the output differs only where a comment documents a declaration or is sorted with its using directive, for a run of `///` lines (one comment, FMT-DOC-003), and for a comment on its own line at the end of the file, which `squad/deferred/doc-comments-separated-by-blank-line-at-end-of-file.md` holds.
- RH6025 on 858 of the outputs reports a comment only in the 61 files the formatter refuses.

The fixtures are in `/tmp/impl18.JJlLMS`; my scripts and test logs are the `/tmp/*18*` files next to it.

## Disputed tests or scope

- `IsKeptBehindSource` and `DocumentationAnalysisUtilities` now decide by the parsed kind (above). The difference shows only for a `/*** */` comment between a kept comment and a later documentation comment. Checked with one input, which is stable; no test covers it.

## Architecture findings

_None._

## Follow-up candidates

_None._
