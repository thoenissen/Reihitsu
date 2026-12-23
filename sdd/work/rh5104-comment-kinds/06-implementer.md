Role: implementer
Commit: 487603b
Verdict: tests pass

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5104CommentsMustBeOnTheirOwnLineAnalyzer.cs` | Reads the comments from the tree parsed with documentation comments, in every documentation mode; reports every ordinary comment kind, one location per `///` line; exempts a comment only between the first and the last token of a multi-line interpolated string; marks the lines that hold code once per file instead of searching tokens per comment | RH5104-001, -002, -003, -009 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.cs` | New guard `WouldDocumentDeclaration`: no fix when a token stands in front of the comment on its line, the first token of that line starts a declaration that takes documentation, and the compiler reads the comment's text as documentation | RH5104-008, -009 |
| `src/Reihitsu.Analyzer/Core/CommentPositionUtilities.cs` | `GetDocumentationStartIndex` extracted from `IsDocumentingComment`, which now calls it: one answer per token instead of per comment. The caller passes what counts as a documentation comment. `GetDeclarationStartingWith` compares positions instead of calling `GetFirstToken` at every ancestor | RH5104-002, cost tests |

## Policy owners

- Which documentation comments document a declaration — `rg "GetDeclarationStartingWith|IsDocumentingComment|GetDocumentationStartIndex" src`: `CommentPositionUtilities` only; RH5104 and its fix use it.
- Locations per `///` line — `rg GetCommentLocations src`: `CommentPositionUtilities` only; reused.
- The tree with parsed documentation — `rg GetRootWithParsedDocumentation src`: `DocumentationAnalysisUtilities` only; reused.
- What is a `/** */` comment: the analyzer reads the kind from the parsed tree; the fix lexes the comment's text with `SyntaxFactory.ParseLeadingTrivia`, because the document's tree may not hold it. Neither uses `IsMultiLineDocumentationText` (decision 5), whose answer for `/***` is unchanged for its other callers.

## Production diff size

 3 files changed, 154 insertions(+), 90 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5104"`: 61 failed, 95 passed, as the test implementer's handover says. The cost class was not run before the change. After it, all in Debug:

- `--project analyzer --filter "FullyQualifiedName~RH5104|FullyQualifiedName~RH503|FullyQualifiedName~RH504|FullyQualifiedName~RH7501|FullyQualifiedName~CommentPosition"`: 817 passed, 0 failed. Beyond RH5104, these are rules that use the changed helper.
- `--project cost --filter "FullyQualifiedName~RH5104"`: 8 passed, 0 failed.
- `--project architecture`: 367 passed, 0 failed.
- Source with a syntax error, with a temporary test (removed): `M(); ) /* a */ ] /** b */ M(); // c` behind `#if X // d`. Before: `a` and `c` reported; after: also `b`; `d` never.

## Disputed tests or scope

- No test or spec looks wrong.
- Scope: `CommentPositionUtilities` has other consumers (`CommentPositionAnalyzerBase`, RH5048, RH5034). Their answers are meant to stay, and their tests pass. One input was reasoned about, not tested: in source with a syntax error, `GetDeclarationStartingWith` can answer differently when a missing token that carries trivia stands in front of the declaration's first written token.
- Adjacent-fix candidate, one line: `StartsInsideLiteralOrComment` calls `SyntaxNode.FindTrivia` instead of `SyntaxTriviaUtilities.FindTrivia`. `squad/deferred/per-line-findtrivia-without-shared-helper.md` lists this call among five. Not done.

## Architecture findings

_None_ beyond decision 5 of `00-lead.md`.

## Follow-up candidates

_None._

No intended fix, suspected cause, or hoped-for verdict was in the prompt.
