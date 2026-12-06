Role: implementer
Commit: 51eaea8
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The issue's *Affected* section names a suspected cause; I worked from the handovers, FMT-BREAK-022/056, and the code.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | The run split now depends on where a head gap stands: a declaration-head gap (FMT-BREAK-056/057) whose token behind stands inside a construct FMT-BREAK-022 judges as written (ancestor walk, stopping at the first `StatementSyntax`) is no longer joined by the first run but by the second, which runs after `LineBreakInitializerRewriter`; every other head gap still joins in the first run. New private `StandsInConstructJudgedAsWritten`; `IsJoinedGap` condition, its summary, the field and constructor-parameter docs, and the class remarks updated (FC-031). | FMT-BREAK-022, FMT-BREAK-056 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` | New `internal static IsJudgedAsWritten(SyntaxNode)`: the six FMT-BREAK-022 constructs this rewriter lays out (collection expression, list pattern, property and positional pattern clause, parenthesized pattern, complex element initializer), stated next to their layout. | FMT-BREAK-022 |

Why the walk stops at a statement: a statement inside such a construct sits in a lambda's or anonymous method's block, which already makes the construct multi-line, so a statement-level head (`int⏎x = 1;` in a lambda block) keeps joining early, before the assignment and semicolon rewriters, as today. Rows of *Members that hold* in `01-skeptic.md` (accessor list, split fields, pattern chain without a construct, list/conditional judged as the line it becomes) are outside any such construct and keep the first run; their pinning tests pass.

## Policy owners
- `rg -n "ListPatternSyntax|ComplexElementInitializerExpression" src/Reihitsu.Formatter src/Reihitsu.Core` (and `rg -n "CollectionExpressionSyntax" … | rg -i "ListPattern|Property|Positional|Parenthesized"`): no existing owner of the FMT-BREAK-022 construct set. Other sets found belong to other policies and are not copies: `BinaryOperatorLineBreakRewriter` (FMT-BREAK-017's multi-line operand set, no collection expression), `SwitchCaseBraceRewriter.LabelContainsMultiLinePattern` (FMT-SWITCH), `SyntaxIndentationUtilities.IsOwningConstruct` (indentation), `BraceBlankLinePolicy` (blank lines). The new set lives in `LineBreakInitializerRewriter`, the FMT-BREAK-022 layout owner; the "spans several lines" judgment itself is unchanged and still read only there and in `PatternLineStartUtilities`.
- Declaration-head gap: still stated once in `JoinedGapUtilities.GetGap`; joined only by `ContinuationJoinRewriter`.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 53 insertions(+), 6 deletions(-) (mostly XML docs). No new type; one new internal static member (`LineBreakInitializerRewriter.IsJudgedAsWritten`) and one private method.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~JoinedDeclarationInsideWrappedConstructTests|FullyQualifiedName~DeclarationTypeNameJoinTests"`: before the change Failed 23, Passed 41 (as the handover says); after: Passed 64, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5305"`: Passed 41, Failed 0.
- `scripts/test.sh --configuration Debug --project formatter`: Passed 8917, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 13934, Failed 0.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.
- `scripts/format.sh` on both changed files (reformatted the new pattern's alignment in `LineBreakInitializerRewriter.cs`).

## Disputed tests or scope
_None._

## Architecture findings
_None._ The fix adds no copy of the "spans several lines" condition and no prediction of a join: it only moves the head join behind the component that judges the construct, for gaps inside one.

## Follow-up candidates
_None._
