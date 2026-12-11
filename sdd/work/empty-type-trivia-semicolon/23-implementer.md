Role: implementer
Commit: <see git log: the commit that adds this file>
Verdict: tests pass

This round carries out decisions 23 and 24 of `00-lead.md` (architecture refusal for `20-auditor.md` #5), from SHARED-EMPTY-012 and `22-test-implementer.md`. My prompt also said how to build the guard: reuse the existing text-based documentation-comment check, and remove per-position documentation-comment logic that the guard makes unnecessary. That is a suggested fix, so I did not take it as given. I derived the change from SHARED-EMPTY-012 ("recognized by its text, as SHARED-EMPTY-008 recognizes it") and from the auditor's architecture finding (two statements of "what the removal puts at a line start"). It turns out the same, but it comes from those sources. Before the change, the handed-over filter was red as 22-test-implementer.md reports: 42 withholding cells offered the fix.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs` | New private `HasDocumentationCommentBehindSemicolon`, added to the registration guard. It holds when `HasMeaningfulTriviaInFrontOfSemicolon` holds (a comment, directive, or disabled text in the gap; this is the existing Core owner) and a trivia accepted by `CommentPositionUtilities.IsDocumentationComment` appears in the semicolon's trailing trivia concatenated with the next token's leading trivia, end-of-file token included, read up to the first `EndOfLineTrivia`. In None mode the comment is in the `;`'s trailing trivia. In Parse and Diagnose modes it is the next token's leading trivia, because the `;`'s trailing trivia then has no line break. The concatenated read finds it in either place. | SHARED-EMPTY-012 |
| `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` | **Removed per-position documentation-comment logic:** (a) `PutsWhatFollowsSemicolonAtLineStart` no longer reads the end-of-file token's leading trivia. With nothing but whitespace behind the `;`, it now answers "the next token is not end-of-file", which is the same reading as the edit's `IndentLineStart`. That leading trivia could be non-whitespace only for a documentation comment in Parse/Diagnose mode, and SHARED-EMPTY-012 now withholds that case. This removes the guard/edit disagreement in the auditor's architecture finding. (b) `PutsContainingClosingBraceAtLineStart` no longer requires the `}`'s leading trivia to be whitespace. With whitespace-only `;` trailing trivia, that leading trivia on the semicolon's line can only hold a documentation comment. Both summaries were rewritten to describe the new code and to name SHARED-EMPTY-012 as the place the documentation comment is decided (FC-031). | SHARED-EMPTY-006, -009, -011, -012 |

Why (a) and (b) change no other output: an ordinary comment on the line behind `;` is always the `;`'s trailing trivia, in every mode, and a directive cannot start mid-line. So the removed reads only ever saw a documentation comment. Every input that reaches them also satisfies -012's gap condition, because both methods start from `PutsWhatFollowsSemicolonAtLineStart`, which requires gap content. Cells O and P are now withheld by both -012 and -009. Every guard is a conjunct of the registration, so this is the same result.

## Policy owners

- **Documentation comment by text.** `rg -n "IsDocumentationComment\b" src --glob '*.cs'` finds one owner, `CommentPositionUtilities.IsDocumentationComment`. Its callers are the SHARED-EMPTY-008 gap check, the new -012 check, RH7501's fix, and its own file. I reused it.
- **Gap holds a comment, directive, or disabled text.** `rg -n "HasMeaningfulTriviaInFrontOfSemicolon" src` finds one owner, `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon`. Its callers are RH5404, RH5110, and now the empty-type fix base. I reused it.
- **What the removal puts at a line start.** `rg -n "PutsWhatFollowsSemicolonAtLineStart|IndentLineStart" src` finds the guard `PutsWhatFollowsSemicolonAtLineStart` and the edit `BuildTriviaBehindRemovedSemicolon`/`IndentLineStart`. They are still two statements. They now read the same trivia: the first non-whitespace trivia of the `;`'s trailing trivia, then end-of-file or not. The edit was not touched, so the formatter transform is unchanged.

## Production diff size

- `git diff --shortstat origin/main...HEAD -- src` before this commit: 4 files changed, 421 insertions(+), 124 deletions(-).
- This round: 2 files changed, 37 insertions(+), 13 deletions(-). Most of the insertions are XML documentation.
- No new type and no new public member.

## Deleted special cases

_N/A._ The run declares no shape unsupported. The removed reads are listed under *Changes* (a) and (b).

## Tests run

- Handed-over filter (`22-test-implementer.md`, *Commands*, first line) with `--configuration Debug`: `Passed! - Failed: 0, Passed: 78`.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests"`: `Passed! - Failed: 0, Passed: 203`.
- `--project analyzer`: `Passed! - Failed: 0, Passed: 15046`.
- `--project core`: `Passed! - Failed: 0, Passed: 1006`.
- `--project formatter`: `Passed! - Failed: 0, Passed: 9152`.
- `--project architecture`: `Passed! - Failed: 0, Passed: 282`.
- `scripts/build.sh --configuration Debug`: Build succeeded, no warnings. `scripts/format.sh` on both files: formatted 0 of 2.

## Disputed tests or scope

_None._ One reading for the lead: the -012 check reads up to the first line-break trivia, not the first line break in the text. Take a delimited comment that spans lines behind the `;` followed by `///` (`; /* a⏎b */ /// x`). It is withheld in every mode, although the `///` stands on a later line than the `;`. This is consistent across modes, it is a withholding for a rare input, and the output equals `main`. No test pins it.

## Architecture findings

_None._ This change narrows the auditor's finding to its remaining form. The guard and the edit are still two statements of one decision, but they no longer disagree on any input that reaches the edit.

## Follow-up candidates

_None._
