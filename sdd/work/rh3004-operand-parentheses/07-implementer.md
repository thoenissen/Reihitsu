Role: implementer
Commit: c6e63e7 (base); production change and this handover in the commit that adds this file
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

Before the change, on c6e63e7 (Debug), `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"`: 258 total, 35 failed, as 04/06-test-implementer describe (the operand class and the changed tests of `RH3004UseLambdaSyntaxAnalyzerTests`).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` | `IsOperandOfCastOrBinaryOperator` (the withholding guard) replaced by `IsWrittenInParentheses`: parent is a cast, a binary expression, or a `SuppressNullableWarningExpression`; it no longer withholds, it selects the pair | RH3004-012 (RH3004-005 retired) |
| same | `CreateLambdaExpression` became `CreateReplacementExpression(anonymousMethod, lambdaAnnotation)`: in a pair position the lambda is wrapped in a `ParenthesizedExpression` whose `(`/`)` carry no trivia (no elastic trivia, so the code action's cleanup keeps `h+(...)` and `(Func<int>) (...)` spacing as written); the anonymous method's leading and trailing trivia go on the pair; the formatting annotation sits on the inner lambda, so `FormatNodeInDocumentAsync` and `MoveStatementsAsync` keep formatting exactly the lambda (FC-030) | RH3004-012, RH3004-006 |
| same | `GetExpressionBody`: in a pair position the comment/directive check runs on `block.WithoutTrailingTrivia()`, so a comment behind the closing brace does not keep a block body; outside pair positions unchanged | RH3004-003 first item, RH3004-012 |
| same | New `IsOperandOfUserDefinedOperatorAsync`: for a binary parent, reads `GetSymbolInfo(binary)`; withholds when the bound symbol, or any candidate symbol, is an `IMethodSymbol` with `MethodKind.UserDefinedOperator`; called last in registration, so the semantic model is fetched only for binary operands that pass the syntactic guards | RH3004-012 second paragraph |

XML summaries of every changed method were rewritten to the new code (FC-031).

## Policy owners
- `rg -n "MethodKind.UserDefinedOperator" src` — only the new RH3004 helper.
- `rg -n "static bool \w*(Parenthes|NeedsParen)\w*\(" src` — `GetOnlyMemberExpressionBodyRewriteUtilities.RequiresThrowExpressionParentheses` (throw-expression operands, different policy), `ParameterListParentPolicy` (unrelated), RH3002's `ParsesAsWrittenWithoutParentheses` (the reverse question, removal), the RH3004 helper. No existing owner of "which parent makes a lambda need a pair".
- `rg -n "Parent is CastExpressionSyntax or BinaryExpressionSyntax" src` — only RH3004.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` (after this commit): 1 file changed, 79 insertions(+), 20 deletions(-). No new type, no new public member.

## Deleted special cases
_N/A._ (The withholding guard `IsOperandOfCastOrBinaryOperator` was replaced, as RH3004-005's retirement requires.)

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"` — Passed! Failed: 0, Passed: 258, Total: 258.
- `scripts/test.sh --configuration Debug --project analyzer` — Passed! Failed: 0, Passed: 14395, Total: 14395.
- `scripts/test.sh --configuration Debug --project architecture` — Passed! Failed: 0, Passed: 282, Total: 282.
- `scripts/format.sh` over the changed file: formatted 0 of 1.

## Disputed tests or scope
- `IsOperandOfUserDefinedOperatorAsync` also withholds when a user-defined operator is only among `CandidateSymbols` (the binary expression did not bind, e.g. an ambiguity or error). RH3004-012 names "the operator the compiler bound"; in a document with a binding error there is no bound operator, and withholding there keeps today's output (no fix). No test covers it. If the lead prefers the literal reading, drop the `CandidateSymbols` clause (one line).

## Architecture findings
_None._

## Follow-up candidates
_None_ beyond those already in `00-lead.md`.
