Role: implementer
Commit: 4f63ab14 (parent; the changes are in the commit that adds this file)
Verdict: tests pass

My prompt carried no intended fix, cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksAnalyzer.cs` | Registers every assignment expression kind; the early return for an assignment that is the whole value of a declaration's `=` is removed; names and comments say "operator" instead of "equals operator" | RH5111-001, RH5111-002, RH5111-003 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.cs` | No behavior change: `GetEqualsToken` is `GetOperatorToken`, and the summaries say "operator" | RH5111-005 (wording) |

The message in `src/Reihitsu.Analyzer/AnalyzerResources.resx` was already changed by the spec author and matches answer 3A; I did not touch it.

## Policy owners
- Which kinds are assignment expressions: `rg -n "AddAssignmentExpression|AssignmentExpressionKinds" src` finds one owner, `RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer.AssignmentExpressionKinds`, whose completeness a test of RH6023 holds. RH5111 reuses it instead of adding a second list.
- Which trivia blocks a join: `rg -n "WouldJoinAcrossUnjoinableTrivia\(" src` finds `SyntaxTriviaUtilities.WouldJoinAcrossUnjoinableTrivia` as owner, with the forwarder in `LineBreakTriviaUtilities`; the fix already uses it, unchanged.

## Production diff size
`git diff --shortstat origin/main -- src`: 3 files changed, 22 insertions(+), 26 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5111"`: 136 failed, 324 passed, as 05 says.
- After it, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5111|FullyQualifiedName~RH6023|FullyQualifiedName~Reihitsu.Analyzer.Test.SelfHosting"`: 506 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
