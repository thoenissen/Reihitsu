Role: implementer
Commit: 202e5f02b36465999ee5f592839ce38803cf0e05
Verdict: tests pass

Repair round 1. `10-auditor.md` suggests a change for each finding. For finding 1, decisions 11 and 15 to 17 of `00-lead.md` and SHARED-BLANK-011 decided, not its suggestion. The repairs of findings 2 and 3 follow decision 13 and match what it suggests.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/TokenGapAnalysis.cs` | New `IsBlankLineRequiredForDirective`: the one check whether a run of blank lines keeps a line, read from the leading trivia around it | SHARED-BLANK-011 |
| `src/Reihitsu.Core/FormattingTextAnalysisUtilities.cs` | New `IsBlankLineRequiredForDirective` over text positions, which only maps them to that check. `GetOpeningBraceLineEndIndices` decides each brace at the next token of its one walk, without a search from the root (finding 2), and skips a missing brace (finding 3) | SHARED-BLANK-011, SHARED-BLANK-010 |
| `src/Reihitsu.Core/RegionDirectiveBlankLineUtilities.cs` | The start-of-body removal asks the check, with the content behind the removed lines | SHARED-FIX-007, SHARED-BLANK-011 |
| `src/Reihitsu.Analyzer.CodeFixes/Base/WhitespaceSpanRemovalCodeFixProviderBase.cs` | New `CanOfferFix` hook, true by default | RH5022-004 |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider.cs` | Withholds the fix where the check keeps the line | RH5022-004, SHARED-BLANK-011 |
| `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineTokenCleanupRewriter.cs` | `RemoveBlankLinesBelowOpeningBrace` and, for decision 14, `RemoveBlankLinesAfterDocumentationComment` leave the run where the check keeps a line; the existing step for consecutive blank lines reduces the run to one | FMT-BLANK-007, FMT-BLANK-010, SHARED-BLANK-011 |

## Policy owners

- Blank line that a directive needs: `rg -n 'IsBlankLineRequiredForDirective' src` finds the one owner, `TokenGapAnalysis`, its position form in `FormattingTextAnalysisUtilities`, and four readers: the RH5022 fix, `RemoveDirectiveLines` (RH7303, RH7310), and the two removals in `BlankLineTokenCleanupRewriter`.
- Line directly below an opening brace: `TokenGapAnalysis.TryFindOpeningBraceLineEnd`, unchanged.

## Production diff size

Run: 11 files changed, 260 insertions(+), 123 deletions(-). This round: 6 files changed, 142 insertions(+), 21 deletions(-). No new type.

## Deleted special cases

_N/A._

## Tests run

Debug, on the committed production code. Before the change, 27 of 204 analyzer tests and 20 of 57 formatter tests failed; the failing counts are those of `13-test-implementer.md`, whose `23` counts the new formatter class alone. The cost tests were not run before the change.

- `scripts/test.sh --project analyzer --filter` over RH5022 to RH5028, RH5031, RH5032, RH5301, RH5404, RH6004, RH7303, RH7310, RH8302, and `CostTestCategory`: 996 passed, 0 failed. This covers every rule that uses the changed code-fix base class.
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~BlankLine|FullyQualifiedName~CommentBehindOpeningBraceTests"`: 1072 passed, 0 failed.
- `scripts/test.sh --project core --filter "FullyQualifiedName~TokenGapAnalysis|FullyQualifiedName~FormattingTextAnalysis|FullyQualifiedName~Region"`: 68 passed, 0 failed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~RH5022"`, alone: 3 passed, 0 failed.
- `scripts/test.sh --project architecture`: 367 passed, 0 failed.
- `scripts/build.sh --configuration Debug`: 0 warnings. `scripts/format.sh` changes none of the 6 files. The Release build was not run.

## Disputed tests or scope

- `Reihitsu.Core` gains two public members, both named `IsBlankLineRequiredForDirective`; no direct Core test covers them (decision 10 for the earlier member).
- FMT-BLANK-018 still removes the blank line in `{ /** a */ /* b */ /// c`, blank line, `/* d */ }` (run with `scripts/format.sh`), although a comment follows the run. SHARED-BLANK-011 names FMT-BLANK-007 and FMT-BLANK-010 only, and that step (`RemoveBlankLinesAboveGluedComment`) removes nothing where a directive or disabled text stands in the gap, so no directive can break. Left as it is. The RH5022 fix is withheld for the same input, as the requirement says.

## Architecture findings

_None._

## Follow-up candidates

_None._
