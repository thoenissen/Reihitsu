Role: implementer
Commit: 6ccf295 (production; base 9b0040a)
Verdict: tests pass

Structural repair under lead decision 5 (audit 1, findings 1 and 2); not a repair round. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the auditor's suggestion, which I re-derived rather than copied (see *Re-derivation*).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/LineBreakPhase.cs` | The early `ContinuationJoinRewriter` run in front of `LineBreakBlockRewriter` is deleted; the one remaining run (behind `AttachedPartLineStartRewriter`, after `LineBreakInitializerRewriter`) joins every gap, the declaration-head gaps included. | FMT-BREAK-022, FMT-BREAK-056, FMT-BREAK-057 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/ContinuationJoinRewriter.cs` | Deleted the `joinsDeclarationHeads` constructor parameter and `_joinsDeclarationHeads` field, the run split in `IsJoinedGap`, the ancestor walk `StandsInConstructJudgedAsWritten`, and the now-unused `using Microsoft.CodeAnalysis.CSharp.Syntax`. Class remarks restated for one run (finding 2: the false reasons for the early run are gone); the `IsJoinedGap` summary drops the run sentence (FC-031). | FMT-BREAK-022, FMT-BREAK-056 |
| `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakInitializerRewriter.cs` | Deleted `IsJudgedAsWritten`, the second statement of the FMT-BREAK-022 construct set; the file is back to `main`. The set is stated once again, by the rewriter's visit dispatch. | FMT-BREAK-022 |

## Re-derivation
Removing the early run is safe exactly when no rewriter between the two former positions reads a line break in a declaration-head gap. I checked each of the six:
- `LineBreakBlockRewriter`: reads line breaks only through `LineBreakDetection.ShouldNormalizeAccessorListBraces`, which tests for an auto-property accessor list without interior trivia, not for lines.
- `TernaryLineBreakRewriter(true)`: with `spreadsOnlyNestedConditionals` it returns before `LineBreakDetection.IsMultiLine`; it spreads only nested conditionals.
- `LineBreakInitializerRewriter`: `SpansMultipleLines` in `LayOutDelimitedList`, `VisitRecursivePattern`, and `VisitParenthesizedPattern` reads a head gap's break — the defect of the issue, which the change must not have; the other reads (element first token, `{`/`(` leading break, type-to-`(` gap of a positional pattern) are not head gaps.
- `LineBreakContainedBlockRewriter`, `LineBreakAssignmentRewriter`, `DeclarationSemicolonLineBreakRewriter`, `AttachedPartLineStartRewriter`: read only the `=`, delimiter, `;`, and attached-part gaps.

So the only observable effect of the early run was to hide head-gap breaks from FMT-BREAK-022's judgment — the issue's bug. The constructs the old remarks named (pattern chain, accessor list) are laid out by `BinaryOperatorLineBreakRewriter` and `PropertyLayoutLineBreakRewriter`, both behind the remaining run. The full test projects confirm it.

## Policy owners
- `rg -n "IsJudgedAsWritten|joinsDeclarationHeads|new ContinuationJoinRewriter" src tests`: after the change only the one construction in `LineBreakPhase.CreateRewriters`; no copy of the FMT-BREAK-022 construct set remains (its one statement is `LineBreakInitializerRewriter`'s visit dispatch).
- Declaration-head gap: stated once in `JoinedGapUtilities.GetGap`; joined only by `ContinuationJoinRewriter`.
- "Spans several lines": `LineBreakTriviaUtilities.SpansMultipleLines`, unchanged.

## Production diff size
- `git diff --shortstat origin/main -- src` (run after this round): 2 files changed, 7 insertions(+), 23 deletions(-). `LineBreakInitializerRewriter.cs` is unchanged against `main`.
- Delta of this round (`git diff --shortstat 9b0040a -- src`): 3 files changed, 7 insertions(+), 70 deletions(-).
- No new type, no new member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/format.sh` on both changed files: `Formatted 0 of 2 file(s).`
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~JoinedDeclarationInsideWrappedConstructTests|FullyQualifiedName~DeclarationTypeNameJoinTests"`: Passed 64, Failed 0.
- `scripts/test.sh --configuration Debug --project formatter`: Passed 8917, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`: Passed 13934, Failed 0 (includes the RH5305 tests).
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.
- `scripts/test.sh --configuration Debug --project cli`: Passed 482, Skipped 1, Failed 0.
No test was changed.

## Disputed tests or scope
_None._

## Architecture findings
_None._ The finding of audit 1 is resolved: the early run, the ancestor walk, and the copied construct set are gone, so the FMT-BREAK-022 constructs are stated in one place.

## Follow-up candidates
_None._
