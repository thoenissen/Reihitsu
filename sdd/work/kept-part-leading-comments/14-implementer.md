Role: implementer
Commit: 943a1be
Verdict: tests pass

Repair round 1, for `00-lead.md` *Decisions taken* rows 11 and 16 (refuse a `///` comment above a part whose markers do not line up) and row 14 (audit findings #2 and #3). The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptLinesAbove.cs` | New `MarkersLineUp(token, text)`: reads the `///` markers in the token's leading trivia (a `SingleLineCommentTrivia` that is a documentation line where comments are not parsed; the `///` of every `DocumentationCommentExteriorTrivia` of a `SingleLineDocumentationCommentTrivia` where they are), one per line, and returns `false` where two markers on consecutive lines are not both the first text on their line in one column. Private `GetMarkers`/`GetExteriorMarkers`. `SplitLines` now ends a line with Core `SyntaxTriviaUtilities.EndsLine` (finding #2), and the private `EndsWithLineBreak`, `ToValues`, `Matches` copies are gone (findings #2, #3) | FMT-PIPE-037 (*A `///` comment whose markers do not line up*), FC-015 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` | `Mark` sets `KeepsLinesAbove` only where `KeptLinesAbove.MarkersLineUp` holds as well, so a refused part's lines above go to the phases and the part keeps its code. `ToValues` and `Matches` are now one range-aware public pair (`triviaList, start, end`), used by `Snapshot`, the put-back, and `KeptLinesAbove` (finding #3) | FMT-PIPE-037, FC-015 |
| `src/Reihitsu.Core/DocumentationCommentUtilities.cs` | New public `IsDocumentationLine(lineText)` (exactly three slashes after leading whitespace), moved from the analyzer so the formatter's check uses the same predicate | FC-015 |
| `src/Reihitsu.Analyzer/Core/DocumentationAnalysisUtilities.cs` | `IsDocumentationLine` delegates to the Core predicate; its six callers are unchanged | FC-015 |

## Policy owners
- Whether a trivia ends its line: `rg -n "private static bool (EndsWithLineBreak|EndsLine)" src --type cs` finds only the string-based diff helpers in `Reihitsu.Tooling/UnifiedDiffWriter.cs`, `Reihitsu.Cli/DiffGenerator.cs`, and the RH8402 fix (about file text, not trivia). The trivia owner is `SyntaxTriviaUtilities.EndsLine`/`EndsWithLineBreak`, now also used by `KeptLinesAbove.SplitLines`.
- Recording and comparing kept trivia: `rg -n "ToValues\(|bool Matches\(" src --type cs` finds only `KeptParts.ToValues`/`KeptParts.Matches`; `KeptLinesAbove` calls them.
- Whether a line is a `///` documentation line: `rg -n '"////"|DocumentationExterior \+ "/"' src --type cs` now finds only `DocumentationCommentUtilities.IsDocumentationLine` (Core); the analyzer's `DocumentationAnalysisUtilities.IsDocumentationLine` delegates to it.
- Whether the lines above a part stay: `SyntaxIndentationUtilities.TryGetLinesAbove` (which lines) and `KeptLinesAbove.MarkersLineUp` (the `///` refusal), both read only by `KeptParts.Mark`; the land-left refusal stays in `KeptPartLayout`.
- `rg -n "DocumentationCommentExteriorTrivia" src --type cs -l`: `DocumentationCommentUtilities` (alignment of continuation markers, a rewrite, not a check), RH8401 analyzer and fix (another rule's subject), and `KeptLinesAbove`. No other owner of "do the markers line up".

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` before this round: 20 files changed, 682 insertions(+), 193 deletions(-). Delta of this round (`git diff --shortstat HEAD -- src` before the commit): 4 files changed, 168 insertions(+), 110 deletions(-); about 50 of the deleted lines are the removed private copies and about 40 inserted lines are their range-aware replacements in `KeptParts`. No new type. New public members: `DocumentationCommentUtilities.IsDocumentationLine` (Core, moved from the analyzer), `KeptLinesAbove.MarkersLineUp` and `KeptParts.Matches` (both on internal types).

## Deleted special cases
_N/A._

## Tests run
All in Debug, after `scripts/format.sh` over the four changed files.
- Before the change: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests"`: `Failed: 34, Passed: 104, Total: 138`, as `13-test-implementer.md` says.
- After: same filter `Passed! - Failed: 0, Passed: 138, Total: 138`.
- `scripts/build.sh --configuration Debug`: 0 errors, 0 warnings.
- `--project analyzer`: `Passed! - Failed: 0, Passed: 15909, Total: 15909`.
- `--project formatter`: `Passed! - Failed: 0, Passed: 9297, Total: 9297`.
- `--project core`: `Passed! - Failed: 0, Passed: 1013, Total: 1013`.
- `--project architecture`: `Passed! - Failed: 0, Passed: 295, Total: 295`.
- `--project cli`: `Passed! - Failed: 0, Passed: 482, Skipped: 1, Total: 483`.

## Disputed tests or scope
- **The tab guard does not apply the `///` refusal.** `SyntaxIndentationUtilities.HoldsTabInFrontOfMovingLineAbove` still withholds the fix for a tab in front of a moving line above a part whose `///` markers do not line up, although those lines now go to the phases. This is the same conservative over-withholding the auditor accepted for the land-left case (*Hints*, third bullet); I left the guard unchanged so it stays a pure syntactic check in Core and needs no formatter type.
- **Scope: the doc-line predicate moved to Core.** To avoid a second copy of "exactly three slashes" in the formatter, `IsDocumentationLine` moved from the analyzer's internal `DocumentationAnalysisUtilities` to Core's public `DocumentationCommentUtilities`; the analyzer method now delegates. One new public Core member, no behavior change for its analyzer callers.

## Architecture findings
_None._ The row-11/16 class is refused by its cause (the markers on consecutive lines), not modelled: the check reads marker columns from the text and never predicts the indentation rewriter's column.

## Follow-up candidates
_None._
