Role: implementer
Commit: (this commit; base 453e7bd)
Verdict: tests pass

Decision 13/15 (`00-lead.md`), auditor finding #3: the span of a `<` and a `>` is now stated by tokens as the second paragraph of RH3002-004 says. My prompt carried the task and the constraint to keep the refusal a cheap syntactic check; it carried no suspected cause or hoped-for verdict beyond the handovers.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002TypeArgumentListUtilities.cs` | `GetOperatorRange` (node kinds: outermost expression widened to argument, attribute-argument, and tuple lists) removed. New `GetSpanHolder` (innermost `StatementSyntax`, `MemberDeclarationSyntax`, `AccessorDeclarationSyntax`, or `AttributeSyntax` around the operator token, else the root), `GetInnermostOpeningBracket` (walks the operator's ancestors up to the holder, skips `ParenthesizedExpressionSyntax`, returns the first node whose own `(`/`[`/`{` is still open at the operator), and `GetEnclosingOpeningBracket` (scans one node's child tokens up to the position). `HasJoiningOperator` compares holder and opening token of both operators and searches only inside the bracket owner (or the holder). The tokens between the operators are not read; no list or construct kind is named. Summaries of `WouldJoinTypeArgumentListAcrossOperands` and `HasJoiningOperator` now say "span". | RH3002-004 (second paragraph) |

## Policy owners
- `rg -n "GetOperatorRange|same range" src tests sdd/specs`: no hit left.
- `rg -n "OpenParenToken or SyntaxKind.OpenBracketToken|OpenBraceToken or" src`: `SyntaxTriviaUtilities.cs:114` (Core, trivia/line decision) and `ContinuationLineContributor.cs:122` (formatter indentation); neither decides which bracket pair encloses an operator, so the span has one owner, `GetInnermostOpeningBracket`.
- The container list in `GetArguments` stays: it serves RH3002-004's first paragraph (argument joins), a separate decision; the second statement of it that the auditor named (in `GetOperatorRange`) is gone.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` (before this commit): 3 files changed, 302 insertions(+), 54 deletions(-). This round: 1 file changed, 99 insertions(+), 29 deletions(-). No new type; three private methods added, one removed.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors. `scripts/format.sh` on the changed file: no change.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: `Passed! - Failed: 0, Passed: 412, Total: 412` (15 failed before).
- `… --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3003"`: `Passed! - Failed: 0, Passed: 63, Total: 63`.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 13302, Total: 13302`.
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282, Total: 282`.
- `scripts/test.sh --configuration Debug --project selfhosting --filter "Name~RH3002|Name~RH3003"`: `Passed! - Failed: 0, Passed: 53, Total: 53`.

## Disputed tests or scope
_None._

## Architecture findings
_None._ The span is a token check (holder node plus innermost bracket token); it models nothing of the parser's scan.

## Follow-up candidates
_None new._
