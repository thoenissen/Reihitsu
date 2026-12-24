Role: implementer
Commit: 4f2af96
Verdict: tests pass

The prompt carried no hoped-for verdict. Its "one amended refusal" matches row 18.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider.cs` | The guard no longer asks whether a link of the left side starts a line, so its use of the `FluentChain` links is gone; `HasTabInFrontOfWrappedAssignment` is now `HasTabInsideLineInFrontOfAssignment`, with its summary rewritten | RH5111-007 |

"Behind a conditional access's `?`" needs no check of its own: any other assignment is its own context, so the span in front of it is empty.

Both spec-example tests hold the same code as the final examples of RH5111-007. No difference.

## Policy owners
- Tab in whitespace: `rg "'\\t'" src -g '*.cs'`. Unchanged from `28-implementer.md`: no shared helper fits.
- Outermost node of the chain: `FluentChain.GetOutermostChainNode`, reused through `GetFormattingContextNode`.
- Whitespace-only text: `FormattingTextAnalysisUtilities.IsWhitespaceOnly`, reused.

## Production diff size
Whole run: 33 files changed, 1130 insertions(+), 542 deletions(-). This round: 1 file changed, 6 insertions(+), 14 deletions(-). No new type.

## Deleted special cases
_N/A._

## Tests run
Debug. Before the change, the guard class: 9 failed, 55 passed, as handed over. After it:
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5111"`: 548 passed, 0 failed
- `scripts/test.sh --project architecture`: 367 passed, 0 failed

## Disputed tests or scope
_None._ Both points of `28-implementer.md` are settled by row 18 and covered by tests.

## Architecture findings
_None._

## Follow-up candidates
_None._
