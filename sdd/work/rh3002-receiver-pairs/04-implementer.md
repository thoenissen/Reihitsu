Role: implementer
Commit: 8243b73
Verdict: tests pass

Prompt check: the prompt named the issue, slug, lane, handovers, change doc, and spec, and asked for the 26 red tests to pass without changing assertions. It carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002OperatorSpanUtilities.cs` | New `StandsBetweenJoiningOperators(ParenthesizedExpressionSyntax)`. It returns false for a pair in structured trivia (directive condition). Otherwise it walks the pair's ancestors, skipping parenthesized expressions. At every span level around the pair's `(`, it checks for a `<` before the `(` and a `>` after it that has a joining token (`(`, `[`, `&`, `^`) behind it. A level is a non-parenthesized node with its own bracket open at the `(`, or a span holder, or the root. A `<` only counts if it stands behind the `(` of the innermost enclosing parenthesized expression, so an outer pair between the same operators shields the inner pair. The existing span traversal moved into `GetRelationalOperatorsOfSpan(bracketOwner, opener)`, which both `GetJoiningOperatorPositions` (same behavior) and the new check use. New helpers: `HasJoiningOperatorsAround` and `IsSpanHolder`. `IsSpanHolder` now replaces the two inline copies of the holder predicate. | RH3002-004 (second paragraph, "between" condition, inner-pair scope, directive case) |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | `IsUnnecessary` adds `RH3002OperatorSpanUtilities.StandsBetweenJoiningOperators` to the guard chain that keeps parentheses. The comment now names pairs between the operators. | RH3002-004 |

The code fix is unchanged, as the change doc requires.

## Policy owners
- `rg -n "StatementSyntax or MemberDeclarationSyntax or AccessorDeclarationSyntax" src` found the span-holder predicate only in `RH3002OperatorSpanUtilities.cs`, where it is now the single `IsSpanHolder`. The other hit, in RH3106, is an unrelated function lookup.
- `rg -n "IsFollowedByJoiningToken|GetJoiningOperatorPositions|StandsBetweenJoiningOperators" src`: the joining-token set and the span definition are owned only by `RH3002OperatorSpanUtilities`. The new check reuses both and has no private copy.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 127 insertions(+), 25 deletions(-). No new type and no new public member; the new method is `internal`, in an existing internal static class.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: 0 errors and 0 warnings. A first draft had two RH2009 warnings; splitting the helpers removed them.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: `Passed! - Failed: 0, Passed: 446, Skipped: 0, Total: 446`. Before the change this was 26 failed and 420 passed.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 13645, Skipped: 0, Total: 13645`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 282, Skipped: 0, Total: 282`
- `scripts/format.sh` on both changed files: 0 of 2 files formatted.

## Disputed tests or scope
_None._

Cost note for the auditor: the check runs for every parenthesized expression that reaches the guard chain. It visits each span level from the pair up to the root. Each level visits only the nodes of its own span: nested holders and nested bracket pairs are skipped. Class, namespace, and block levels are therefore cheap, because their children are holders. The cost per pair is the sum of the sizes of the spans around it, the same order as the existing operand check.

## Architecture findings
_None._

## Follow-up candidates
_None._
