Role: implementer
Commit: 5efa80a
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

On bab5b9c, before the change, the handed-over tests were not rerun separately; the first run after the change is below. The test implementer's run on 0151174 recorded 30 failures, each only the missing `static` (and the block column that follows from it).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` | `CreateLambdaExpression` writes every token of `AnonymousMethodExpressionSyntax.Modifiers` (`static`, `async`) in source order, each followed by one space, instead of only `async `. XML summary updated (FC-031). Registration (`FindUnsupportedSyntax(CreateLambdaExpression(...))`) and application share this method, so the precheck sees `static` too (FC-043). Block alignment under `async` / the parameter list comes from the formatter (`FormatNodeInDocumentAsync`, FMT-INDENT-028); no layout code changed. | RH3004-003, RH3004-006, RH3004-011 |

## Policy owners
- `rg -n "AsyncKeyword|\.Modifiers" src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core src/Reihitsu.Formatter` filtered to anonymous functions: the formatter's `JoinedGapUtilities.cs:50` and `PrefixKeywordSpacingRule.cs:28` (read `Modifiers`), `LambdaAlignmentContributor.cs:68-70` (anchor at `AsyncKeyword` of an anonymous method), and the changed line in the RH3004 provider. Which modifiers the lambda keeps has one owner, `CreateLambdaExpression`; the anchor policy is the formatter's and is reused unchanged.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 12 insertions(+), 5 deletions(-). No new type or member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3004"`: Passed! Failed: 0, Passed: 224, Skipped: 0, Total: 224
- `scripts/test.sh --configuration Debug --project analyzer`: Passed! Failed: 0, Passed: 12798, Skipped: 0, Total: 12798
- `scripts/format.sh` on the changed file: Formatted 0 of 1 file(s).

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
