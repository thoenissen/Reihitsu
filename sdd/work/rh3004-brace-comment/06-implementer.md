Role: implementer
Commit: 9363a88
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` | `GetExpressionBody` checks the block for comments and directives without the closing brace's trailing trivia in every position. Before, it did so only where `IsWrittenInParentheses` held. Its XML summary now says this (FC-031). No other code changed: off the parenthesized path, `CreateLambdaExpression` already carries the anonymous method's trailing trivia (`WithTriviaFrom`), so the comment stands behind the expression body as written, and `FormatNodeInDocumentAsync` lays out the lambda (FC-030). `WithholdsFixForLines` already returns early on the expression-body path, so the three flip cells (RH3004-006 tab, RH3004-008 second and third conditions) become fixable through the same `GetExpressionBody` call. Its summary still holds, because those gates are worded as block-body-path gates. | RH3004-003, RH3004-012 |

## Policy owners
- `rg -n "WithoutTrailingTrivia\(\)\)" src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core`: one hit, `GetExpressionBody`. It is the single owner of the decision "does the block become an expression body", and `WithholdsFixForLines` and `ApplyCodeFixAsync` read it.
- `rg -n "IsWrittenInParentheses\(" src`: the declaration and two readers, `CreateLambdaExpression` and `CreateReplacementExpression`. Both still decide only where the trivia goes and whether parentheses are added. `GetExpressionBody` no longer reads it.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 5 insertions(+), 8 deletions(-). No new type and no new member.

## Deleted special cases
_N/A._ No shape was declared unsupported. The removed parenthesized-position condition in `GetExpressionBody` is the change itself.

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"`: Passed, 0 failed, 429 passed. This includes the 52 `RH3004UseLambdaSyntaxBraceCommentTests` cases and `RH3004UseLambdaSyntaxOperandTests`.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed, 0 failed, 15802 passed.
- `scripts/test.sh --configuration Debug --project architecture`: Passed, 0 failed, 295 passed.
- `scripts/format.sh` on the changed file: formatted 0 of 1.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
