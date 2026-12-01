Role: implementer
Commit: see the commit that adds this file ("Withhold the RH5110 and RH5404 fixes and drop the node-level semicolon branches")
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond decision 7 of `00-lead.md`, which it named. The work rests on `00-lead.md` (decisions 7–9), `05-implementer.md`, `06-spec-author.md` (RH5110-005, RH5404-004, FMT-STRUCT-031 *Inside the formatted node*), `07-test-implementer.md`, and the specs.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/EmptyTypeDeclarationSemicolonAnalysisUtilities.cs` | New public `HasMeaningfulTriviaInFrontOfSemicolon(BaseTypeDeclarationSyntax)`: the declaration owns a `;` and the brace's trailing trivia or the `;`'s leading trivia holds anything but whitespace and line breaks. It is the former last clause of `HasMeaningfulBodyTrivia`, extracted unchanged and widened from `TypeDeclarationSyntax` to `BaseTypeDeclarationSyntax` (enums). `HasMeaningfulBodyTrivia` now calls it, so SHARED-EMPTY-005 and the two withholdings share one predicate | RH5110-005, RH5404-004, SHARED-EMPTY-005 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider.cs` | No fix is registered when the formatted declaration is a `BaseTypeDeclarationSyntax` for which the predicate holds. The check sits next to the existing `FindUnsupportedSyntax` refusal, with a comment | RH5110-005 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5404ElementMustNotBeOnSingleLineCodeFixProvider.cs` | Same check on the reported declaration, next to the extension-block refusal, with the comment extended | RH5404-004 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | Reverted to `origin/main`. The `WriteBackTrailingTrivia` special case and `WriteBackBehindRemovedSemicolon` from 97a070f are deleted (decision 7). Without them, a removed `;` that is the target's last token falls into the existing branch: the `;`'s document trailing trivia is written behind the brace. With only whitespace in the gap, that gives the expected result (`}; // c` → `} // c`, `}⏎;⏎` → `}⏎`) | decision 7, FMT-STRUCT-031 |
| `src/Reihitsu.Formatter/Pipeline/StructuralTransforms/Rewriter/DeclarationClosingBraceSemicolonRemovalTransform.cs` | The node-level-only branch is deleted (decision 7): the `_root` field, the `Visit` override, `IsVisited`, and the "next token not visited → everything trails the brace" branch of `RemoveSemicolonBehind`. `IsSemicolonBehindClosingBrace` is `private` again because its only outside caller, the write-back, is gone. The `RemoveSemicolonBehind` summary was updated (FC-031) | decision 7, FMT-STRUCT-031 |

Why the deleted branch served only the withheld class: with only whitespace and line breaks between `}` and `;`, `BuildRemainingTrivia` returns just the `;`'s trailing trivia. That trivia ends at the first line break, so `CountTrailingTrivia` counts all of it and nothing is left pending. The not-visited branch therefore changed the output only when a comment, directive, or disabled text stood in the gap, at a node-level root whose last token is that `;`. FMT-STRUCT-031 does not decide that case, and RH5110-005/RH5404-004 withhold every caller that would reach it. In whole-document formatting the next token, at the latest the end-of-file token, is always visited.

Consequence to know: if a direct call of `FormatNode`/`FormatNodeInDocumentAsync` passes such a target, the pending trivia is dropped. No repository caller passes one (`sdd/policy.md`, *Supported inputs*; FMT-STRUCT-031 *Inside the formatted node*), so I added no guard. A guard would be a node-level branch again, and decision 7 asks to replace that kind of branch with the refusal.

## Policy owners
- `rg -n "SemicolonToken.IsKind\(SyntaxKind.SemicolonToken\)|CloseBraceToken.TrailingTrivia" src --type cs`: the gap check has one owner, `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon`, used by `HasMeaningfulBodyTrivia` (SHARED-EMPTY-005), RH5110, and RH5404. The other hits do something else. `EmptyTypeDeclarationSemicolonTransform.CreateSemicolonToken` reads the brace trivia to build a token. `SwitchCaseBraceRewriter` handles block braces. `RH5404ElementMustNotBeOnSingleLineAnalyzer` checks whether a semicolon is present, for reporting.
- "Is this the `;` behind a declaration's closing brace" is still owned only by `DeclarationClosingBraceSemicolonRemovalTransform.IsSemicolonBehindClosingBrace`, now private.

## Production diff size
- `git diff --shortstat origin/main -- src`: 6 files changed, 296 insertions(+), 16 deletions(-). New type: `DeclarationClosingBraceSemicolonRemovalTransform` (internal, from round 05). New public member: `EmptyTypeDeclarationSemicolonAnalysisUtilities.HasMeaningfulTriviaInFrontOfSemicolon` (Core). It was extracted from an existing clause, and its consumers are the three named above.
- Delta of this round (`git diff --shortstat HEAD -- src` before commit): 5 files changed, 32 insertions(+), 85 deletions(-).

## Deleted special cases
No shape is declared unsupported, so the change-doc entry is _N/A_. Under decision 7, which replaces the growth that served only the withheld class with the refusal, I deleted these:
- `ReihitsuFormatter.WriteBackTrailingTrivia`: the `markedTokens.Count == 0 && IsSemicolonBehindClosingBrace(...)` branch, and `WriteBackBehindRemovedSemicolon`.
- `DeclarationClosingBraceSemicolonRemovalTransform`: `_root`, `Visit`, `IsVisited`, and the not-visited branch of `RemoveSemicolonBehind`.

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnalyzerTests"`: Failed 0, Passed 134. Before the change: 18 failed (`07-test-implementer.md`).
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~EmptyTypeDeclarationTrailingSemicolonTests|FullyQualifiedName~StructuralTransformRequirementTests|FullyQualifiedName~ReihitsuFormatterNodeClosingBraceSemicolonTests"`: Failed 0, Passed 83.
- `scripts/test.sh --configuration Debug --project formatter`: Failed 0, Passed 7851.
- `scripts/test.sh --configuration Debug --project analyzer`: Failed 0, Passed 13157.
- `scripts/test.sh --configuration Debug --project architecture`: Failed 0, Passed 282.
- `scripts/test.sh --configuration Debug --project core`: Failed 0, Passed 938.
- `scripts/test.sh --configuration Debug --project cli`: Failed 0, Passed 482, Skipped 1.
- `scripts/format.sh` on the four edited source files: formatted 0 of 4.

## Disputed tests or scope
_None._ Scope note for the lead: the new public Core member is a shared helper with three consumers (`findings.md`, *Scope*). It is the existing SHARED-EMPTY-005 clause extracted rather than copied, as `06-spec-author.md` (*Internal choices*) preferred.

## Architecture findings
_None._ The finding from `05-implementer.md` is settled by decision 7. The refusal sits in the two fixes, and the formatter no longer carries a node-level path for the class.

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
