Role: implementer
Commit: 73bd4d6cb19ae10d84445f0b18c50b139fe60437
Verdict: tests pass

Repair round 1, finding 1 of `10-auditor.md`. My prompt carried no suspected cause; the change suggested in the finding was treated as a suggestion only. The cause was confirmed in the code: every blank line was one `SyntaxTriviaList.Insert`, which copies the whole list.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs` | `InsertBlankLinesAtSeparationPoints` builds the new leading trivia in one forward pass, copying each trivia once, instead of one list insertion per blank line | FMT-BLANK-026 (cost only) |

Output: the lines that get a blank line, the range check, the insertion index, and the inserted trivia are the same as before; without a missing blank line the token is still returned as it is. All three callers, and so all four gaps, use this method, which repairs every member the finding lists as new.

The method's XML summary still describes it; the comment about the backward order is replaced.

## Policy owners
Unchanged: `rg -n "InsertBlankLinesAtSeparationPoints" src` finds one method and its three callers, all in `BlankLineEditor`.

## Production diff size
` 2 files changed, 179 insertions(+), 107 deletions(-)`; no new type. Delta of the round: 1 file changed, 21 insertions(+), 11 deletions(-).

## Deleted special cases
_N/A._

## Tests run
All in Debug, all on the committed code.

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLinePhaseDirectiveGapCostTests"`, alone: 2 passed. The red run was not repeated; `12-test-implementer.md` measured a ratio of 55.3 on the unrepaired code. A second run, with `dotnet test --no-build` to show the times, also passed: ratio 0.2 for the alternating directives (0.022 s against 0.137 s), 1.2 below one comment; the bound is 7.
- `scripts/test.sh --project formatter --filter "(FullyQualifiedName~BlankLine|FullyQualifiedName~HeaderElementLineStartTests|FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~SpecExample)&FullyQualifiedName!~CostTests"`: 1852 passed.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5205StatementLambda|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLine"`: 497 passed.
- `scripts/test.sh --project architecture`: 368 passed.

The other three gaps were not timed on their own.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
