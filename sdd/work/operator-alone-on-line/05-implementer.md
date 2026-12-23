Role: implementer
Commit: 239aace
Verdict: tests pass

No prompt or handover text named an intended fix.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzer.cs` | `CheckBinaryExpression` reports when the right operand starts on a later line than the operator, wherever the operator stands, or when the operator is below its left operand and outside its column; one report for both. The nested conditions became one. Summary updated | RH5302-001, RH5302-002, RH5302-003, RH5302-006 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer.cs` | `GetMisalignment` takes the branch behind the operator and also reports when it starts on a later line; the order of the operators is unchanged. Summaries updated | RH5308-003, RH5308-008 |

Both conditions compare start lines of spans, so the trivia between operator and operand does not matter. No code fix, formatter phase, `Reihitsu.Core` helper, or text changed.

## Policy owners
`rg -ln "LogicalAndExpression|ConditionalExpressionSyntax" src/Reihitsu.Analyzer src/Reihitsu.Analyzer.CodeFixes src/Reihitsu.Core src/Reihitsu.Formatter/Pipeline/LineBreaks -g '*.cs'`, judged by file name and the handovers, not by reading each file:

- Report of the operator's line and column: the two analyzers above, one per rule; no other analyzer in the list is a layout rule about the operator's line (RH5045 is about comments).
- Layout: the formatter's line-break phase, which the two code-fix providers delegate to; unchanged.

## Production diff size
2 files changed, 27 insertions(+), 26 deletions(-); no new type.

## Deleted special cases
_N/A._

## Tests run
- Before the change, `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5302|FullyQualifiedName~RH5308"`: 95 failed, 203 passed, as handover 04 says.
- After the change, the same command: 298 passed, 0 failed.
- `scripts/test.sh --configuration Debug --project architecture`: 367 passed, 0 failed.
- `scripts/format.sh` ran over both files before the tests.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
