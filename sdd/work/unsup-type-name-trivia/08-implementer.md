Role: implementer
Commit: d2a03c7
Verdict: tests pass

The prompt held no intended fix, no suspected cause, and no hoped-for verdict, so there was nothing to set aside. Inputs: `00-lead.md`, the accepted change doc `sdd/changes/2026-12/unsupported-declaration-head-trivia.md` (with *Special cases*), the spec diff against `origin/main` (`unsupported-syntax.md` FMT-UNSUP-017 and FMT-UNSUP-024), `06-spec-author.md`, and `07-test-implementer.md` (ceb5bdc). The handed-over tests failed on 4ea729b as 07 describes. All of them pass on d2a03c7.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Enumerations/JoinedGap.cs` | New gaps `IndexerParameterList` (`this`–`[`) and `ParameterListOpenParen`. Summaries of `DeclarationTypeName`/`DeclarationHeadKeyword` and of the enum no longer say these gaps are kept and not refused. | FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/JoinedGapUtilities.cs` | `GetGapInFrontOf` returns `IndexerParameterList` for the `[` of an indexer's `BracketedParameterListSyntax`. It returns `ParameterListOpenParen` for the `(` of a `ParameterListSyntax` whose parent is a `BaseMethodDeclarationSyntax`, a delegate, a local function, an anonymous method, a `TypeDeclarationSyntax` (class, struct, record, interface, union, extension block), or a parenthesized lambda with a return type (new `GetParameterListOpenParenGap`). New public `GetDeclaredType(SyntaxNode)` holds the FMT-BREAK-056 declaration-to-type map. `GetDeclarationOfTypeEndingWith` now reads that map instead of its own copy, with unchanged behavior. Class summary updated. | FMT-UNSUP-017, FMT-UNSUP-024, FMT-BREAK-056 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs` | Five reason constants with the accepted texts: `DeclarationTypeNameCommentReason`, `DeclarationHeadKeywordCommentReason`, `IndexerParameterListCommentReason`, `ParameterListOpenParenCommentReason`, and `DeclarationTypeCommentReason`. `AddLastCandidates` collects the FMT-UNSUP-024 candidate in its existing descendant walk and lists it after FMT-UNSUP-022 and before FMT-UNSUP-023. The order comments and the summary are updated. | FMT-UNSUP-017, FMT-UNSUP-024, FMT-UNSUP-023 order |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.JoinedGap.cs` | `GetJoinedGapReason` maps the four gaps to their reasons. | FMT-UNSUP-017 |
| `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.DeclarationType.cs` (new partial of `PrecheckPhase`, no new type) | `FindTriviaInsideDeclarationType(owner)` takes the owned type of a node: `GetDeclaredType`, a parameter's type, a lambda's return type, a conversion operator's type, and the name of the explicit interface specifier of a property, indexer, event, method, operator, or conversion operator. `FindTriviaBetweenTokensOfType` finds the first comment, directive, or disabled text between two tokens of that type. Because the check starts at the owner, an input that holds only the type is not refused (FMT-UNSUP-003). | FMT-UNSUP-024 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | Deleted special case: `DeclarationTypeName` and `DeclarationHeadKeyword` are joined unconditionally. Only `StatementSemicolon` keeps the `WouldJoinAcrossUnjoinableTrivia` refusal. Summary and remarks updated. | FMT-BREAK-056, FMT-BREAK-057 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakListRewriter.cs` | Deleted special case: the `WouldJoinAcrossUnjoinableTrivia` refusal in `CollapseOwnedOpenParenToDeclarationLine`. Summary states why the gap holds only whitespace. `CollapseOpenParenToDeclarationLine` keeps its refusal (*Checked and kept*). | FMT-BREAK-011, FMT-BREAK-045 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ListElementInteriorJoinRewriter.cs` | `IsOwnedGap` loses its private copy of the parameter-list-owner test (`token.Parent is ParameterListSyntax && Parent is not ParenthesizedLambdaExpressionSyntax { ReturnType: null }`). The `JoinedGapUtilities.GetGap` check above it now returns the same answer through `ParameterListOpenParen`. The comment moved there. No behavior change: the formatter suite is unchanged at 9559 passed. | FC-015 (one owner) |

## Policy owners

- `rg -n "WouldJoinAcrossUnjoinableTrivia" src --type cs`: remaining owners are `ContinuationJoinRewriter` (StatementSemicolon), `LineBreakListRewriter.CollapseOpenParenToDeclarationLine` and `CollapseCloseParenToParameterLine`, `LineBreakAssignmentRewriter`, `AttachedPartLineStartRewriter`, `ChainLineBreakRewriter`, `GenericConstraintLineBreakRewriter`, `ListElementInteriorJoinRewriter.CanJoin`, and `AccessorListLayout`. None of them guards a gap this change declares. Each serves a gap that stays supported or a node-level input without the owner.
- `rg -n "JoinedGapUtilities.GetGap|IsJoinedGap" src --type cs`: readers are `PrecheckPhase.JoinedGap` (reasons), `ContinuationJoinRewriter.IsJoinedGap` (the new gaps fall to `_ => false`, so it does not join them), `ListElementInteriorJoinRewriter.IsOwnedGap` (owned, as before), and `GenericConstraintLineBreakRewriter` (reads `NameSeparator` only).
- Declaration-to-type map (FMT-BREAK-056): `rg -n "DeclarationPatternSyntax declarationPattern => declarationPattern.Type|FromClauseSyntax fromClause => fromClause.Type" src --type cs` finds only `JoinedGapUtilities.GetDeclaredType`. The precheck and `GetDeclarationOfTypeEndingWith` both read it, and `DeclaredNameSpacingRule` reads it through the latter.
- Parameter-list owner test: `rg -n "ParenthesizedLambdaExpressionSyntax \{ ReturnType: null \}" src --type cs` finds `LineBreakListRewriter.VisitParenthesizedLambdaExpression`, the join's own dispatch, and no other copy now that `ListElementInteriorJoinRewriter`'s is removed.
- Trivia test: `FindFirstUnsupportedOperatorTrivia` (existing, `PrecheckPhase.cs`) is reused. No new copy.

## Production diff size

`git diff --shortstat origin/main...HEAD -- src`: 8 files changed, 235 insertions(+), 66 deletions(-). No new type. The new file is a partial of `PrecheckPhase`, and `GetDeclaredType` is a new public member of the internal static class `JoinedGapUtilities`. It is the extracted FMT-BREAK-056 map and is shared by the precheck and the join (see *Disputed tests or scope*).

## Deleted special cases

- `ContinuationJoinRewriter.IsJoinedGap`: the `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, token) == false` condition for `JoinedGap.DeclarationTypeName` and `JoinedGap.DeclarationHeadKeyword` is deleted. This fulfills *Special cases / Deleted*, "The join's refusal in the gaps of a declaration's head".
- `LineBreakListRewriter.CollapseOwnedOpenParenToDeclarationLine`: the `|| LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia(previousToken, openParenToken)` condition is deleted. This fulfills "The join's refusal in front of a parameter list's opener".
- Spec text: deleted by the spec author, as *Special cases / Deleted* lists.
- Kept, as *Checked and kept* says: the refusal in the `StatementSemicolon` arm, the refusal in `CollapseOpenParenToDeclarationLine`, `ListElementInteriorJoinRewriter.CanJoin`, and the list guards and alignment of type argument lists and tuple types. `DeclaredNameSpacingRule` is unchanged.
- Further special cases found: none. The `IsOwnedGap` change above removes a duplicated condition, not a special case of the shape.

## Tests run

All in Debug, on the working tree that became d2a03c7.

- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~UnsupportedDeclarationHeadCommentTests|FullyQualifiedName~UnsupportedDeclarationTypeCommentTests|FullyQualifiedName~DeclarationTypePrecheckCostTests"`: Passed! Failed: 0, Passed: 260.
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Precheck|FullyQualifiedName~LineBreaks"`: Passed! Failed: 0, Passed: 4786.
- `scripts/test.sh --configuration Debug --project formatter`: Passed! Failed: 0, Passed: 9559 (run after the final change).
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5111|…|FullyQualifiedName~RH6005"` (the 07 filter): Passed! Failed: 0, Passed: 1776.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed! Failed: 0, Passed: 15767 (run after the final change).
- `scripts/test.sh --configuration Debug --project cli --filter "FullyQualifiedName~CliDeclarationHeadCommentEndToEndTests"`: Passed! Failed: 0, Passed: 13.
- `scripts/test.sh --configuration Debug --project cli`: Passed! Failed: 0, Passed: 495, Skipped: 1. The skipped test is `OnWindowsADirectoryDifferingOnlyInCaseIsTheSameDirectory`, which is Windows-only.
- `scripts/test.sh --configuration Debug --project architecture`: Passed! Failed: 0, Passed: 295.
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.

## Disputed tests or scope

- **New public member.** `JoinedGapUtilities.GetDeclaredType(SyntaxNode)` is public in an internal static class. I extracted it from `GetDeclarationOfTypeEndingWith` so that the FMT-BREAK-056 declaration list has one owner, shared by the join and the new FMT-UNSUP-024 check, instead of a second copy in the precheck (FC-015). I name it here because `findings.md`, *Scope*, names a new public member.
- **Code owners.** I added no new type, so no `Code owners` row changes. `sdd/formatter-architecture.md` already names FMT-UNSUP-024 in the precheck row. The spec checker may want `JoinedGapUtilities.GetDeclaredType` mentioned there next to `JoinedGapUtilities.GetGap`. That is a spec-author decision.
- **Open lead worklist item.** Change doc section 8 says RH5109 loses its fix for a comment inside a parameter's type, but on main RH5109 already withholds it (07). That is untouched here and stays with the spec author.

## Architecture findings

_None._

## Follow-up candidates

_None new._ The three candidates in `00-lead.md` stand. The precheck's nested-lambda cost is unchanged by this change, because the FMT-UNSUP-024 check runs inside the existing descendant walk of `AddLastCandidates` and looks at each type's tokens once.
