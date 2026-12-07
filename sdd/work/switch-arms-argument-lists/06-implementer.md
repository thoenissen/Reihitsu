Role: implementer
Commit: 99ff0c3
Verdict: tests pass

My prompt named only the issue, the slug, the branch, and the files to read. It carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/AttachedPartLineStartRewriter.cs` | `CanJoin` also selects the gap in front of the `)` of an `ArgumentListSyntax` (every parent) or an `AttributeArgumentListSyntax` (new private `IsArgumentListCloseParenthesis`), joined only when `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` finds no comment, directive, or disabled text in the gap. The rewriter joins the `(` gap in the same pass, so the line break removed in front of `)` counts for the constructs around the list exactly as the one in front of `(` does: after the initializer rewriter and the first ternary pass (collection expressions still count it, FMT-BREAK-022), before the list, bracketed-list, chain, binary-operator, second ternary, and array-brace rewriters (they judge the line it becomes). Summary, remarks, and method docs updated (FC-031) | FMT-BREAK-059; RH5101-003, RH5102-003 through the fixes' delegation |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` | New `VisitSwitchExpression`: moves a comma that starts a line behind the arm in front of it with the shared `CollapseSeparatorsToPreviousElementLine` (also a trailing comma), then puts every arm after the first on its own line with the shared `TokenGapNormalizer.EnsureTokenStartsLine` (the line break goes behind the comma and a comment that trails it; an arm already starting its line, also behind a glued `/** */`, stays). The first arm and the braces stay `LineBreakBlockRewriter`'s/`BracePlacer`'s. Class summary names the arms | FMT-BREAK-060, FMT-BREAK-038; RH5206-003 through the fix's delegation |

No change to the RH5101, RH5102, or RH5206 analyzers or fixes: they delegate to the formatter.

## Policy owners
- `rg -n "CloseParenToken" src/Reihitsu.Formatter/Pipeline/LineBreaks`: `LineBreakListRewriter.CollapseCloseParenToParameterLine` (parameter lists, FMT-BREAK-011 — not reused, because placing the argument-list join in the list rewriter would decide it after the first ternary pass and inside the bottom-up list visit, a different counting point from FMT-BREAK-039's `(` join that FMT-BREAK-059 ties it to); `ListElementInteriorJoinRewriter.IsClosingToken` (leaves closing delimiters to their owners; unchanged); pattern and positional-clause helpers (not argument lists). The trivia guard reused is the one owner `LineBreakTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` → `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia`; the join itself is the existing `LineBreakTriviaUtilities.JoinGaps`.
- `rg -n "CollapseSeparatorsToPreviousElementLine|EnsureTokenStartsLine" src`: the comma move (FMT-BREAK-038) has one owner, `LineBreakTriviaUtilities.CollapseSeparatorsToPreviousElementLine`, used by the initializer and list rewriters; the line start has one owner, `TokenGapNormalizer.EnsureTokenStartsLine`, used by the block rewriter. Both reused, no copy.
- `rg -n "\.Arms" src/Reihitsu.Formatter src/Reihitsu.Core`: only the new visit and `SwitchExpressionContributor` (indentation, unchanged).

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 71 insertions(+), 13 deletions(-). No new type; one new private method (`IsArgumentListCloseParenthesis`) and one new override (`VisitSwitchExpression`).

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~ArgumentListClosingParenthesisJoinTests|FullyQualifiedName~SwitchExpressionArmLineStartTests|FullyQualifiedName~ThrowOperandPrecedenceExpressionBodyTests|FullyQualifiedName~StrandedDocumentationLineStartTests|FullyQualifiedName~ArrayInitializerBraceLineTests|FullyQualifiedName~AssignmentInsideArgumentListTests|FullyQualifiedName~NonVerbatimInterpolationLineBreakTests|FullyQualifiedName~PrefixChainAnchorTests|FullyQualifiedName~PositionalPatternClosingParenthesisBlankLineTests"`: Passed 295, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5101|FullyQualifiedName~RH5102|FullyQualifiedName~RH5206"`: Passed 170, Failed 0.
- `scripts/test.sh --configuration Debug` (default run): Analyzer 13948 passed; Formatter 9005 passed; Core 1003 passed; Cli 482 passed, 1 skipped; Architecture 282 passed; Tooling 288 passed; Playground 175 passed; no failures.
- `scripts/format.sh src tests --check`: 0 of 2191 files need formatting (the repository's own source is already stable under the new layout). The self-hosting scan was not run locally (outside the default run).

## Disputed tests or scope
_None._

## Architecture findings
_None new._ The run's existing finding (03-skeptic.md: the counting rule for removed line breaks lives in rewriter order plus several spec statements) stands; this change follows it by placing the `)` join in the same rewriter and pass as the `(` join rather than adding another order-dependent point.

## Follow-up candidates
_None new._ The candidates in `00-lead.md` stand.
