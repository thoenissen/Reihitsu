Role: implementer
Commit: (this commit; production changes and handover together, on top of d1dbe19)
Verdict: tests pass

Repair round 2, for lead decisions 17, 18, and 21 (`00-lead.md`). I worked from `16-auditor.md` findings 1 and 2, `17-spec-author.md` with its spec diff (aa6a9ac), and `18-test-implementer.md`. My prompt said to refuse finding 1's class by the cause the spec states, with a cheap check. That is the lead's recorded decision 17/21 and the spec's RH7004-007 / RH3004-008 condition 3 clause, so I implemented the spec as written. I did not take it as a hoped-for verdict. The prompt carried no suspected cause.

Baseline at d1dbe19 (production changes stashed), using the filter of `18-test-implementer.md`: `Failed: 14, Passed: 116, Total: 130`. The 14 failures are exactly the ones listed there, failing for the reasons it gives. No test was changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/StringInterpolationUtilities.cs` | New public `IsInsideInterpolation(SyntaxNode)`: is any ancestor an `InterpolationSyntax`? This covers every `$` form. | RH7004-007, RH3004-008 condition 3 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Organization/RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider.cs` | `TryCreateChanges` refuses when a statement follows the declaration (`movedSpan` not empty) and the declaration is inside an interpolation. A declaration that is the last statement in a hole keeps the fix. The summary was updated (FC-031). | RH7004-007 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs` | `WithholdsFixForLines` refuses on the block-body path only, after the expression-body return, when the anonymous method is inside an interpolation and its braces are on different lines. One-line blocks and the expression-body path keep the fix. The summary was updated (FC-031). | RH3004-008 condition 3, RH3004-010 |
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | `TryAppendShiftedLine`: the test for a blank line of code is now decided by its cause. A line whose start is not inside a token (`!FindToken(line.Start).Span.Contains(line.Start)`) is trivia and is written empty. Before, the test was `SpanStart >= line.Start`, which wrongly took in the first content line of an interpolated raw literal, because its text token starts exactly at the line start. The summary now states the distinction. | SHARED-FIX-007, RH7004-008, RH3004-006 |

## Policy owners
- `rg -n "InterpolationSyntax" src --glob '*.cs' | rg -i "ancestor|FirstAncestor"`: the only owner is the new `StringInterpolationUtilities.IsInsideInterpolation`. RH7004 and RH3004 both use it. The existing `IsInsideSingleLineInterpolation` in the same type answers a narrower question (non-verbatim, C# 10 and earlier) and is unchanged.
- `rg -n "TryAppendShiftedLine" src`: the blank-line test is in `SyntaxIndentationUtilities` only. Both `TryShiftMovedLines` and `TryShiftWrappedLines` use it. The ordering path (`spanningContent != null`) takes the earlier branch, so its behavior did not change.

## Production diff size
- `git diff --shortstat origin/main -- src` (including this round): 12 files changed, 507 insertions(+), 185 deletions(-).
- Delta of this round: 4 files, 36 insertions(+), 12 deletions(-). Most of it is XML documentation.
- No new type. There is one new public member, `StringInterpolationUtilities.IsInsideInterpolation`. I put it in Core so the two fixes share one owner for the policy.

## Deleted special cases
_N/A._ No shape is declared unsupported. Escalation 10 for decision 17 is still open for the pre-publish batch.

## Tests run
- Baseline: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3004UseLambdaSyntaxMovedStringsAndCommentsTests|FullyQualifiedName~RH7004UsingDeclarationsShouldNotBeUsedMovedStringsAndCommentsTests"` → `Failed: 14, Passed: 116, Total: 130`, with the changes stashed.
- The same filter with the changes → `Passed: 130, Total: 130`.
- `--project analyzer` → `Passed: 15072, Total: 15072`.
- `--project core` → `Passed: 1006`.
- `--project formatter` → `Passed: 9152`.
- `--project architecture` → `Passed: 282`.
- `scripts/build.sh --configuration Debug` → `Build succeeded`, with no warnings in the grep.
- `scripts/format.sh` over the four changed files: 0 of 4 reformatted.

## Disputed tests or scope
- **Scope, small:** one new public member in Core (`IsInsideInterpolation`), shared by the two fixes. Without it, each provider would have had its own copy of the ancestor walk (FC-015).

## Architecture findings
_None._ Decision 17 refuses finding 1's class by its cause. The walk-bound difference between `MovesWithWrappedCode` and `KeptPartLayout.GetEnclosingInterpolatedString` is still recorded in the decision-14 follow-up. With this refusal, no fix that moves lines reaches the unbounded part of the walk for an enclosing interpolated string.

## Follow-up candidates
_None_ beyond those already in `00-lead.md`.
