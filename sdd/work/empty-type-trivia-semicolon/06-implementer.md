Role: implementer
Commit: b3e92b633482efefbf792797d49bd385a1e2908d
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict. The constraints I followed come from `00-lead.md`, *Decisions taken* 6 and 7.

Before the change, the handed-over filter gave 54 failed and 385 passed. That matches 05-test-implementer.md.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` | **Moved here:** the FMT-STRUCT-031 text removal, unchanged, as `BuildTriviaBehindRemovedSemicolon`, `CountTrailingTrivia`, and `IsWhitespaceOrLineBreak`. They came from the formatter transform. The new public entry point is `SplitTriviaAroundRemovedSemicolon(closeBrace, semicolon[, lineStartIndentation])`, which returns the brace's trailing trivia and the trivia that leads the next token. **Indentation option:** with an indentation given, what the removal puts at the start of a line (a comment, or the next token unless the file ends there) starts with that indentation. Helper: `IndentLineStart`. **`HasMeaningfulBodyTrivia`:** no longer has the gap term. Removing the semicolon now keeps the gap, so the gap is not discarded. **New `HasConditionalBoundaryInFrontOfSemicolon`:** checks for disabled text in the gap, or `SyntaxTriviaUtilities.ContainsUnbalancedConditionalDirectives` over the span from the brace's end to the semicolon's start. **`HasMeaningfulTriviaInFrontOfSemicolon`:** unchanged; only its summary lost the empty-type sentence. It still serves RH5404 and RH5110. | SHARED-EMPTY-005, -006, -007; FMT-STRUCT-031 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/DeclarationClosingBraceSemicolonRemovalTransform.cs` | `RemoveSemicolonBehind` now calls `SplitTriviaAroundRemovedSemicolon(closeBrace, semicolon)` with no indentation. Formatter behavior is unchanged: the formatter test project passes in full. | FMT-STRUCT-031 (unchanged) |
| `src/Reihitsu.Analyzer.CodeFixes/Base/EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.cs` | **Registration:** also withheld when `HasConditionalBoundaryInFrontOfSemicolon` or the new `HasDocumentationCommentInFrontOfSemicolon` holds. The latter reuses `CommentPositionUtilities.IsDocumentationComment`, which decides by text in every documentation mode. **`ApplyCodeFixAsync`:** when the declaration owns a semicolon behind its closing brace, `RemoveSemicolonBehindClosingBrace` first removes that semicolon in the document through the shared split. It passes the indentation of the line on which the declaration starts, and puts the second part in front of the next token's leading trivia; the next token may be the end-of-file token. After that, `FormatMemberOnLinesOfItsOwnAsync` separates and formats as before. A sibling that shares a line is therefore judged on the text without the semicolon (SHARED-FIX-007), and the formatter converts a declaration that no longer has a semicolon. | SHARED-EMPTY-005 to -008, SHARED-FIX-007 |

The pre-step runs for every semicolon behind the brace, including a gap with only whitespace. Every existing RH541x test still passes on that path.

The `#region` cell (`VerifyRegionDirectivesBetweenClosingBraceAndSemicolonAreReportedWithoutCodeFix`) is now withheld through `ReihitsuFormatter.FindUnsupportedSyntax`, as 05 expected.

## Policy owners

- **FMT-STRUCT-031 text removal.** Searched with `rg -n 'SplitTriviaAroundRemovedSemicolon\(|BuildTriviaBehindRemovedSemicolon\(|CountTrailingTrivia\(' src`. There is one definition, in `EmptyTypeDeclarationSemicolonAnalysisUtilities`, with two callers: the transform and the fix base. The old private copy in the transform is deleted, not duplicated (decision 6).
- **Conditional group that does not open and close in a span.** Searched with `rg -n 'ContainsUnbalancedConditionalDirectives\(' src`. The owner is `SyntaxTriviaUtilities.ContainsUnbalancedConditionalDirectives`, reused. Other callers: `ExpressionBodyRewriteUtilities`, `OrderingMoveSafety`, `GetOnlyMemberExpressionBodyRewriteUtilities`, `ControlFlowBraceTransform`, and the RH7309 fix.
- **Documentation comment recognized by text.** Searched with `rg -n 'static bool IsDocumentationComment\(|static bool IsDocumentationLine\(|IsMultiLineDocumentationText\(string' src`. The owner is `CommentPositionUtilities.IsDocumentationComment`, reused. It builds on `DocumentationAnalysisUtilities.IsDocumentationLine` and the private `IsMultiLineDocumentationText`.
- **Line indentation from text.** Reused `FormattingTextAnalysisUtilities.GetLeadingWhitespace(GetLineText(...))`, the same call that `BlankLineCodeFixUtilities.GetLineIndentation` (private) and `TargetAttributeListShapeCodeFixProviderBase` make.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src` gives 3 files changed, 271 insertions(+), 115 deletions(-). About 110 of the insertions are the moved removal code and its comments, and the transform lost the same amount.

No new type was added. The new public members are `SplitTriviaAroundRemovedSemicolon` (two overloads) and `HasConditionalBoundaryInFrontOfSemicolon`, all on an existing Core utility.

## Deleted special cases

_N/A._

## Tests run

- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH541|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatter.Formatting.RH5412"` gives `Passed! - Failed: 0, Passed: 439`.
- `scripts/test.sh --configuration Debug --project core` gives `Passed! - Failed: 0, Passed: 1006`.
- `scripts/test.sh --configuration Debug --project formatter` gives `Passed! - Failed: 0, Passed: 9152`.
- `scripts/test.sh --configuration Debug --project architecture` gives `Passed! - Failed: 0, Passed: 282`.
- `scripts/test.sh --configuration Debug --project analyzer` gives `Passed! - Failed: 0, Passed: 14948`.

`scripts/format.sh` ran over the three changed files.

The Debug build had warnings left for the cleaner: RH5201 at lines 100–101 and RH5029 at line 123 of the fix base, before formatting. I removed the RH2009 warning myself by extracting `IndentLineStart`.

## Disputed tests or scope

- **Spec ownership note, not a dispute.** FMT-STRUCT-031's text removal now lives in `EmptyTypeDeclarationSemicolonAnalysisUtilities`, which is already a SHARED-EMPTY code owner. The *Code owners* row of `sdd/specs/formatter/structural-transforms.md` names `DeclarationClosingBraceSemicolonRemovalTransform`, which still exists and calls it, but not the Core class. It is not a new type, so `SpecConsistencyTests` does not ask for it. Whether to name it is the spec author's call.
- **SHARED-EMPTY-006 *Behind the semicolon*, read literally.** Where the removal puts the next token, not a comment, at the start of a line, the next token also gets the declaration line's indentation. An example is `    } // note⏎    ; }`, where the enclosing `}` is the next token. That is the requirement's text ("the next member, or a comment" is phrased as an example of what stood behind). Formatting the document would put such a closing brace one level out. No test covers this input. It is rare: no member follows, so BreakGaps does not run.

## Architecture findings

_None._ The fix does not restate the formatter's removal; both call the one Core statement.

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
