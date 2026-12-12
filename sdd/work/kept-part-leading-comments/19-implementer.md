Role: implementer
Commit: merge commit of 851157a (origin/main) into the branch at 7d21cde (merge base dc12bb4); this handover is part of that commit
Verdict: tests pass

Merge resolution of the production files, per `00-lead.md` (merge in progress, next step after `18-test-implementer.md`). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | Conflict resolved, both sides kept: this run's `TryGetLinesAbove` and `HoldsTabInFrontOfMovingLineAbove`, and `main`'s summary of `MovesWithWrappedCode` naming the RH3005 operand. `main`'s deletion of `IsWithinSwitchSectionLabelRegion` and `ComputeAnchorDerivedIndentation` kept; this run's code calls neither (`rg` over `src` and `tests`: no hit) | FMT-PIPE-037, SHARED-FIX-013; SHARED-FIX-007 (`main`) |
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3005UseReadableConditionsCodeFixProvider.cs` | Semantic merge conflict: `main`'s new RH3005 fix calls `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` and `HoldsTabInFrontOfALineOfAPart`, which this run gave a required `keepsLinesAboveParts` argument, so the merged tree did not build (CS7036 twice). Both calls now pass `keepsLinesAboveParts: true`; the guard's inline comment names the moving line above an operand | SHARED-FIX-013 (lines above stay with the part unless the rule's spec says the formatter lays them out; RH3005's spec `Uses` SHARED-FIX-013 and says nothing of the kind), FMT-PIPE-037 |

No other production file was changed by both sides (`comm` of the two sides' `src` file lists: only `SyntaxIndentationUtilities.cs`). The auto-merged `main` files (`LineBreakPhase`, `MemberLineStartRewriter`, `TokenGapNormalizer`, `LineBreakTriviaUtilities`, `BlankLineCodeFixUtilities`, the statement blank-line, RH3004, RH3005, RH3208, RH5103, RH5011 providers) interact with this run's change only through `ConstructPartsCodeFixUtilities` (the RH3005 case above) and through the formatter's line-break phase under layout-only mode; the RH5404 enum tests of `main` and this run's lines-above tests pass together.

## Policy owners
- Whether the lines above a part stay: `rg -n "keepsLinesAboveParts" src --type cs` — `ConstructPartsCodeFixUtilities` and `ReihitsuFormatter` (the owner), and one argument per caller: `false` for RH5303 and RH5304 (RH5303-005, RH5304-004), `true` for every other caller, now including RH3005.

## Production diff size
`git diff --shortstat 851157a -- src` (merged tree against `main`): 23 files changed, 778 insertions(+), 230 deletions(-). Delta of this merge resolution on this run's side: the RH3005 provider, 2 call arguments and 3 comment lines. No new type, no new public member.

## Deleted special cases
_N/A._

## Tests run
All in Debug. `scripts/format.sh` over `SyntaxIndentationUtilities.cs`, the RH3005 provider, and `RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs`: `Formatted 0 of 3 file(s).`
- `scripts/build.sh --configuration Debug`: before the RH3005 change 2 errors (CS7036); after, 0 warnings, 0 errors.
- `--filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5404"`: `Passed! - Failed: 0, Passed: 329, Total: 329`.
- `--filter "…Formatting.RH5403|…Formatting.RH530|…Formatting.RH5417"`: `Passed! - Failed: 0, Passed: 736, Total: 736`.
- `--filter "…Clarity.RH3005|…Clarity.RH3004|…Formatting.RH3208|…Formatting.RH5103|…Formatting.RH50"` (main's RH3005, RH3004, RH3208, RH5103, statement blank-line and RH5011 classes): `Passed! - Failed: 0, Passed: 1903, Total: 1903`.
- `--project analyzer`: `Passed! - Failed: 0, Passed: 16150, Total: 16150`.
- `--project formatter`: `Passed! - Failed: 0, Passed: 9334, Total: 9334`.
- `--project core`: `Passed! - Failed: 0, Passed: 1007, Total: 1007`.
- `--project cli`: `Passed! - Failed: 0, Passed: 482, Skipped: 1, Total: 483`.
- `--project architecture`: `Passed! - Failed: 0, Passed: 295, Total: 295`.
- After the final comment edit in the RH3005 provider: `scripts/format.sh` on it `Formatted 0 of 1 file(s).`; `--filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005"`: `Passed! - Failed: 0, Passed: 203, Total: 203`.

## Disputed tests or scope
- **RH3005 lines above an operand are untested.** `keepsLinesAboveParts: true` for RH3005 follows SHARED-FIX-013 as written, but no RH3005 test has a comment or directive line above an operand (for example `if (⏎    // c⏎    0 < a)`), nor a tab in front of such a line, so neither the kept lines above nor the widened tab guard is pinned for RH3005. The comparison's first token keeps its line and column (FMT-PIPE-017), so the shift of the part that lands first is 0 and such a line keeps its text and column. Routing to the test implementer is the lead's call; the RH3005 spec could also name it as the other rules' specs do.

## Architecture findings
_None._

## Follow-up candidates
_None._
