Role: implementer
Commit: 4b1bad27
Verdict: tests pass

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/DocumentingCommentUtilities.cs` | `IsMultiLineDocumentationText` also refuses text that starts with `/***`; its summary and that of `IsDocumentationComment` state the compiler's reading | SHARED-COMMENT-001, and through it RH3201-001, RH3201-002, RH5034-001, RH7501-004, SHARED-EMPTY-008, SHARED-EMPTY-012 |
| `src/Reihitsu.Core/CommentTouchUtilities.cs` | `IsReadAsDocumentation` deleted (row 9 of *Decisions taken*). `IsCountedComment` was then the same expression as `DocumentingCommentUtilities.IsOrdinaryComment`, so it calls that method | SHARED-TOUCH-001 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3201CommentsMustContainTextCodeFixProvider.cs` | New private method `DetachesDocumentationComment`, checked before a fix is registered | RH3201-009, SHARED-FIX-003 |

## Policy owners

- Which text opens a `/** */` comment: `rg 'StartsWith\("/\*' src -g '*.cs'` finds `IsMultiLineDocumentationText`, and `ConfigurationManager`, which only asks whether the configured header text is written as a comment (`/*`) and decides nothing about documentation. Every other reader calls `IsDocumentationComment` or reads the trivia kind.
- Which comment documents a declaration: `rg 'GetFirstDocumentingIndex|GetDocumentingCommentsStart' src` finds the owner `DocumentingCommentUtilities` and its callers; the new check calls both methods.
- What is an empty comment: `rg IsEmptyComment src` finds the owner `CommentBlockLines.IsEmptyComment`; the new check calls it.

## Production diff size

3 files changed, 43 insertions(+), 25 deletions(-). No new type, no new public member.

## Deleted special cases

_N/A._

## Tests run

Before the change: core 5 failed, 8 passed; analyzer 59 failed, 689 passed, as handed over. After it, in Debug:

```shell
scripts/test.sh --configuration Debug --project core --filter "FullyQualifiedName~DocumentingCommentUtilitiesTests|FullyQualifiedName~CommentTouch"
# 13 passed, 0 failed
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~.RH3201|FullyQualifiedName~.RH503|FullyQualifiedName~.RH504|FullyQualifiedName~.RH7501|FullyQualifiedName~.RH541|FullyQualifiedName~.RH5104|FullyQualifiedName~.RH6025"
# 2356 passed, 0 failed
scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~HorizontalSpacing|FullyQualifiedName~CommentTouch|FullyQualifiedName~CommentSpac"
# 295 passed, 0 failed
scripts/test.sh --configuration Debug --project architecture
# 368 passed, 0 failed
```

`scripts/format.sh` ran over the three files. No Release build was run.

## Disputed tests or scope

_None._ The deferred register entries the lead names for deletion are untouched.

## Architecture findings

_None._

## Follow-up candidates

_None._
