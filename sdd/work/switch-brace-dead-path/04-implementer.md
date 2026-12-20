Role: implementer
Commit: (this commit; see `git log -1 -- sdd/work/switch-brace-dead-path/04-implementer.md`)
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/SwitchCaseBraces/Rewriter/SwitchCaseBraceRewriter.cs` | Deleted `RemoveBraces`, its guard `BraceTokensCarryCommentsOrDirectives`, and the helper `BraceTriviaCarriesCommentOrDirective` only the guard used. `VisitSwitchStatement` now returns the switch as written when `HasAnyMultiLineSection` is false, before the cross-section checks; `BuildSections`/`BuildSection` lose the `anyMultiLine` parameter. Class, `BuildSections`, and `BuildSection` summaries describe brace insertion only (FC-031). | FMT-SWITCH-001, FMT-SWITCH-008 (unchanged); brace-removal non-goal |
| `src/Reihitsu.Formatter/Pipeline/SwitchCaseBraces/SwitchCaseBracePhase.cs` | Summary: adds braces only; a switch with no multi-line section stays as written; braces are never removed. Text-only. | same |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/SwitchExpressionContributor.cs` | Summary names the first token of the governing expression as the anchor. Text-only (FC-037 proof below). The local `switchColumn` keeps its name, so the file stays text-only. | FMT-INDENT-027 (unchanged) |

## Policy owners
- `rg -n "RemoveBraces|BraceTokensCarryCommentsOrDirectives|BraceTriviaCarriesCommentOrDirective" src tests sdd/specs sdd/formatter-architecture.md`: no hits remain.
- `rg -n "HasAnyMultiLineSection" src`: the one owner of the multi-line decision is `SwitchCaseBraceRewriter.HasAnyMultiLineSection` (declaration and its one call). No new policy and no private copy.

## Production diff size
`git diff --shortstat origin/main -- src`: 3 files changed, 19 insertions(+), 88 deletions(-). No new type, member, or dependency.

## Deleted special cases
_N/A._ The run declares no shape unsupported. The deleted guard belonged to the removed dead path (change doc, *What*), not to a declared-unsupported shape.

## Tests run
- `SQUAD_ROLE=implementer REIHITSU_TIMING_LOG=… scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.SwitchCaseBraces|FullyQualifiedName~SwitchCaseBraceRequirementTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.Indentation.IndentationTests.SwitchExpressionArmsRemainAlignedWithGoverningExpression"`: Passed 57, Failed 0. This includes `LeavesSingleLineBlockUnchangedWhenNoSectionIsMultiLine`, which was red before the change.
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --project architecture`: Passed 331, Failed 0.
- `scripts/verify-text-only.sh --base HEAD --head worktree`: `SwitchExpressionContributor.cs` and `SwitchCaseBracePhase.cs` are text-only (documentation trivia only). `SwitchCaseBraceRewriter.cs` is behavioral, as expected.
- `scripts/format.sh` over the changed paths: 0 of 3 files formatted.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
