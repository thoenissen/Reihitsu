Role: implementer
Commit: 2a90afb (code: 9901cbe, 2a90afb)
Verdict: test disputed

Every handed-over red test passes. Nine cases of three existing tests that are not on the test handover's list stay red, because they pin output this change replaces (*Disputed tests or scope*). The prompt named the two decisions of the lead (owner in Core, narrow fix) and no other intended fix, cause, or verdict.

## #962

A comment behind code that documents nothing stays there and is laid out like its ordinary twin.

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/DocumentationCommentUtilities.cs` | Owns "documents a declaration", moved from the analyzer's `CommentPositionUtilities`; `IsKeptBehindSource` replaces `IsStrandedBehindCode`; `DocumentsFollowingCode` is gone | SHARED-COMMENT-001, FMT-DOC-003 |
| `src/Reihitsu.Formatter/Pipeline/DocumentationComments/Utilities/KeptDocumentationComments.cs` (new) | While a phase runs, such a comment is the ordinary comment with the same text, where the parser puts an ordinary one; behind the phase it is restored | FMT-DOC-014, FMT-DOC-015, FMT-PIPE-021, FMT-BREAK-044 |
| `FormattingPipeline.cs` | Runs the region, line-break, switch-case brace, blank-line, spacing, indentation, and cleanup phases, and the wrap by width, on that form | FMT-DOC-014 |
| `StructuralTransformPhase.cs` | Same for the transforms. A comment in front of a token a transform may remove (`;`, the `}` of an accessor list or accessor block) stays as parsed | FMT-STRUCT-012, FMT-STRUCT-015, FMT-STRUCT-026, FMT-STRUCT-031 |
| `UsingDirectiveOrderingPhase.cs`, `UsingDirectiveOrderingRewriter.cs`, `UsingLeadingTriviaBuilder.cs`, `ReihitsuFormatter.cs` | Such a comment travels with its directive. Behind the directive that becomes the last one in front of a type, it goes on its own line above it, and its text is normalized in the same run. The last directive keeps its trailing trivia when it was the last one before | FMT-USING-005, FMT-USING-006, FMT-DOC-004, FMT-PIPE-027, FMT-PIPE-030 |
| `UsingDirectiveOrderingUtilities.cs` | Such a comment trails the previous directive: it leads nothing, and its line break counts as that directive's | SHARED-USING-008, SHARED-USING-011, RH7207-001, RH7207-002 |
| `DocumentationAnalysisUtilities.cs`, `RH8302...Analyzer.cs` | RH8301 and RH8303 read the owner through the shared list; RH8302 skips the lines of such a comment | RH8301-002, RH8302-002, RH8303-001 |
| `CommentPositionUtilities.cs`, `CommentBlockLines.cs`, RH5034, RH5104, and the fixes of RH5104, RH7501, and the empty-type rules | Call the owner in Core; no behavior change intended | SHARED-COMMENT-001 |

RH8304, RH8305, and RH8307 change only through `IsLeftAsWritten`.

## #1533

| File | What changed | Requirement |
|---|---|---|
| `DocumentationCommentFormattingPhase.cs` | One rule for both forms, behind any text: a comment that documents a declaration starts its own line. It replaces the two movability checks and the relocation code | FMT-DOC-001, FMT-DOC-002 |

## #2111

No code of its own: a comment between two query clauses documents nothing, so the changes of #962 cover it (FMT-DOC-003, FMT-DOC-014).

## Whole run

`sdd/formatter-architecture.md`: the rows of `DocumentationCommentFormattingPhase`, `UsingDirectiveOrderingPhase`, and `StructuralTransformPhase`, and a paragraph on `KeptDocumentationComments`. The row of `BlankLinePhase` stays true.

## Policy owners

`rg -n "DocumentsDeclaration\(|GetFirstDocumentingIndex\(|GetDocumentingCommentsStart\(|IsKeptBehindSource\(" src -g '*.cs'`: declared only in `DocumentationCommentUtilities`; all other hits are calls, from the formatter (3 files) and the analyzer (6 files).

`rg -n "DocumentsFollowingCode|IsStrandedBehindCode|IsDocumentingComment" src -g '*.cs'`: no hit.

`shared/comment-placement.md` does not list `DocumentationCommentUtilities` as a code owner of SHARED-COMMENT-001: `EveryTypeIsCodeOwnerOfAtMostOneSpec` allows one spec per type, and `formatter/documentation-comments.md` already lists it. Whether to move the entry is the spec author's decision.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 21 files changed, 987 insertions(+), 629 deletions(-).

New type: `KeptDocumentationComments` (internal, 352 lines).

## Deleted special cases

The run declares no shape unsupported. The change made these unnecessary, and they are deleted:

- `DocumentsFollowingCode`, `IsMovableDelimitedDocumentation`, `HasOwningLeadingSourceOnSameLine`, and the relocation code around them.
- `TokenGapNormalizer.TryPlaceTokenBehindLeadingDocumentationComment` and `FindLastStructuredTriviaIndex` (92 lines).
- `UsingTrailingTriviaBuilder.LeadingDocumentationCommentSpansLine` and the documentation-comment kind in `EndsInUnterminatedSingleLineComment`.

Kept: `BlankLineTriviaBoundaryRewriter.IsInlineDocumentation`. I removed it and eight tests that run the blank-line phase alone failed. The guard in `ControlFlowBraceTransform` for interpolation holes stays as well (FMT-BREAK-044).

## Tests run

All in Debug.

- Before the change, on an unmodified worktree of d33eccd, the classes of the test handover: formatter 307 failed of 1347, analyzer 17 failed of 551, as the handover says.
- After the change, those classes plus the classes whose text holds a documentation comment behind code (`--filter`, 145 formatter and 148 analyzer classes in total): formatter 2 failed, 7752 passed; analyzer 7 failed, 8178 passed. All nine are the disputed cases below.
- `--project core`: 1126 passed, at 2a90afb. `--project architecture`: 367 passed, at 2a90afb.
- By hand with the CLI: two files with such comments in many positions against a copy with ordinary comments. They differ only where a comment documents a declaration or keeps an accessor block. `--check` on the output reports nothing.

The two broad filters are large, but neither is a whole project. No default run was made, and the run time of the formatter was not measured.

## Disputed tests or scope

Tests, none of them changed:

| Test | Asserts | Decided by |
|---|---|---|
| `OrderByClauseLayoutTests.DocumentationCommentBehindACommaDependsOnTheDocumentationMode`, rows "Delimited comment, parsed and diagnosed" and "Single-line comment, parsed" | The comment moves onto a new line and wraps the clause | FMT-BREAK-075, FMT-DOC-003, FMT-DOC-014: it stays behind the comma. The sibling `ADocumentationCommentBehindACommaDoesNotWrapTheClause` asserts that. Both modes now give the same output, so the test's name and summary no longer hold |
| `RH5022OpeningBraceMustNotBeFollowedByBlankLineFormatterTests.VerifyFormatterRemovesBlankLineBelowOrdinaryCommentThatFollowsDocumentationComment`, all 5 rows | `/** a */` behind the `{` of a class in front of a field, and of an enum in front of a member, stays behind the brace | FMT-DOC-001 names the opening brace of a type and of an enum: it documents the member and moves. The array, accessor-list, and method-body parts of the test still hold |
| `RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzerTests.VerifyFixIsWithheldForADocumentationCommentInsideAWrappedListTheFormatterKeepsOnSeveralLines`, both rows | The fix is withheld, because the comment goes on its own line | FMT-DOC-014 and RH5419-004: the formatter now joins `int this[⏎int a, /** c */ int b]` as it joins the `/* c */` form, for which RH5419-004 offers the fix. Entry 12 of the change doc names RH5419. The test handover expected this guard to keep its value |

Scope, for the lead's decision:

- `KeptDocumentationComments` is a new type of more than 100 lines, which seven phases run through. Decision 2 asked for narrow fixes in each component and called a shared layout component too large. It moves no layout rule into a shared place; it only changes the form in which the phases see the comment. I chose it because the alternative is a rule for this comment in every phase. Check whether this is escalation 9.
- `DocumentationCommentUtilities` has new public members, moved from the analyzer: `IsDocumentationComment`, `DocumentsDeclaration`, `GetDocumentingCommentsStart`, `GetDeclarationStartingWith`; and new: `GetFirstDocumentingIndex`, `IsKeptBehindSource`.
- Known limit: in a gap where SHARED-BLANK-011 keeps a blank line for a directive, such as `{ /** a */ /* b */ /// c` above a directive or a comment, the comments stay as parsed and are laid out as on `main`, not as FMT-DOC-014 states. Whether the directive compiles depends on the parsed form. The check is the existing `IsBlankLineRequiredForDirective`.

## Architecture findings

_None new._ Both findings of the skeptic are resolved: finding 1 by the owner in Core, finding 2 because no phase states a rule for such a comment.

## Follow-up candidates

- `/// x` on its own line at the end of a file keeps the final line break, against FMT-CLEAN-005 (still so, checked with the CLI; the `//` form loses it). Damages no code; the corpus was not searched. The end-of-file change of this run covers only a comment behind code.
- RH5405 fix on `if (a > 0) a++; /// x` in front of `b++;` (already in `00-lead.md`): not rechecked.
- `squad/deferred/three-star-comment-taken-for-documentation.md` and `documentation-comment-text-rule-copies.md` name members of `CommentPositionUtilities` that are now in `DocumentationCommentUtilities`; their component lines need the new name.
