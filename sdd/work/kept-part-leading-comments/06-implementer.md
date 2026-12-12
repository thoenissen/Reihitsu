Role: implementer
Commit: fbc3782
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | New `TryGetLinesAbove(token, text, out span)`: the lines above a token are the lines in front of its line that its leading trivia starts on, where that trivia starts at the start of a line and holds a comment, directive, or disabled text. One owner for "which lines", read by the formatter's `KeptParts.Mark` and by the fix's withholding. New `HoldsTabInFrontOfMovingLineAbove(root, text, token)`: a tab in front of a line above that moves; a blank line, disabled text, a later line of a comment that spans lines (other than `///`), and a line `KeepsItsColumn` keeps withhold nothing | FMT-PIPE-037, SHARED-FIX-013 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | New **internal** overload `FormatNodeInDocumentAsync(document, target, parts, bool keepsLinesAboveParts, cancellationToken)`; the public parts overload delegates with `false`, so its behavior is unchanged. `FormatAroundPartsAsync` carries the set of part spans whose lines above stay, and reruns with a part's lines above left to the phases when the layout records that a moving line above it would land left of the target's line | FMT-PIPE-035, FMT-PIPE-037 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptPart.cs` | `KeepsLinesAbove` flag and the kept `LinesAbove` values | FMT-PIPE-037 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` | `Mark` takes the spans whose lines above stay and sets the flag where the part's first token, not the target's first token, has lines above in the document (`TryGetLinesAbove`); `Snapshot` records them; `Restore` (and so every put-back) puts them back; `FailedLinesAbove`, `MarkLinesAboveFailed`, `KeepsLinesAbove`. `ToValues`/`FromValues` became `public static` for the new type | FMT-PIPE-037 |
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptLinesAbove.cs` (new) | Records the lines above a part from its first line with text, and puts them back after a phase: each line with text gets its kept trivia, while the blank lines in front of the first of them, the blank lines between them (where the phase left as many lines with text), and the trivia on the part's first line stay the phase's | FMT-PIPE-037 (*Text*, *Blank lines*) |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/KeptPartLayout.cs` | Places the lines above a part that keeps them with the existing `PlaceCommentLines`, by the shift of the part's first token; a line that would land left of the target's line records `MarkLinesAboveFailed` instead of failing the part | FMT-PIPE-037 (*Columns*, *A line that would land left*) |
| `src/Reihitsu.Analyzer.CodeFixes/Core/ConstructPartsCodeFixUtilities.cs` | `FormatAroundPartsAsync` and `HoldsTabInFrontOfALineOfAPart` take `keepsLinesAboveParts`; the withholding also checks the lines above each part where they stay | SHARED-FIX-013 |
| 13 providers under `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/` (RH5101, RH5102, RH5107, RH5109, RH5303, RH5304, RH5305, RH5306, RH5307, RH5308, RH5403, RH5404, RH5417) | Pass `keepsLinesAboveParts: true`, apart from RH5303 and RH5304, which pass `false` | SHARED-FIX-013, RH5303-005, RH5304-004 |
| `sdd/specs/formatter/pipeline.md`, `sdd/specs/README.md` | `KeptLinesAbove` named under *Code owners* and in the index row | implementer step 5 |

## Policy owners
- `rg -n "TryGetLinesAbove|HoldsTabInFrontOfMovingLineAbove|KeptLinesAbove\.|KeepsItsColumn\(" src --type cs`: which lines are above a part is decided only by `SyntaxIndentationUtilities.TryGetLinesAbove` (callers: `KeptParts.Mark`, `HoldsTabInFrontOfMovingLineAbove`); whether such a line keeps its column only by `SyntaxIndentationUtilities.KeepsItsColumn` (callers in this change: `KeptPartLayout.PlaceCommentLines`, `HoldsTabInFrontOfMovingLineAbove`; existing callers in `SyntaxIndentationUtilities` unchanged). The put-back of kept trivia stays in `KeptParts`/`KeptLinesAbove`, the column in `KeptPartLayout`.
- `rg -n -i "lines? above" src --type cs -l` found no other copy of the decision; the other hits are blank-line and documentation rules about unrelated "line above" facts.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 20 files changed, 682 insertions(+), 193 deletions(-). About 160 of the deleted and re-inserted lines are moves, not changes: the new internal `FormatNodeInDocumentAsync` overload sits behind the public members (RH7110), and `KeptParts.ToValues`/`FromValues` moved among its public members.

New type: `KeptLinesAbove` (internal static, formatter), split out of `KeptParts` to keep that type under RH2111's 500 lines. New internal member: the `FormatNodeInDocumentAsync` overload with `keepsLinesAboveParts`; no public member was added.

## Deleted special cases
_N/A._

## Tests run
All in Debug, on fbc3782's tree, after `scripts/format.sh` over the changed source files.
- Before the change, the test implementer's combined filter (RH5404, RH5403, RH5417, RH5305, RH5303, RH5304): `Failed: 81, Passed: 674, Total: 755`, as the handover says.
- After: same filter `Passed! - Failed: 0, Passed: 755, Total: 755`.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 15855, Total: 15855`.
- `--project formatter`: `Passed! - Failed: 0, Passed: 9297, Total: 9297`.
- `--project core`: `Passed! - Failed: 0, Passed: 1013, Total: 1013`.
- `--project cli`: `Passed! - Failed: 0, Passed: 482, Skipped: 1, Total: 483`.
- `--project architecture`: `Passed! - Failed: 0, Passed: 295, Total: 295`.
- `scripts/build.sh --configuration Debug` after touching a changed file, which forces a rebuild: no errors and no warnings.

## Disputed tests or scope
- **Scope: callers that do not reach the case also ask.** FMT-PIPE-037 and the change doc say every fix that lays out its construct under SHARED-FIX-013 asks for the lines above, apart from RH5303 and RH5304. So RH5101, RH5102, RH5107, RH5109, RH5306, RH5307, and RH5308 pass `true` as well, although their own withholding or reporting keeps a comment or directive in front of a part from reaching the formatter. That touches 13 provider files with a one-argument change each.
- **Blank lines between lines above, where the phases decide them.** Where a phase changes how many lines above a part hold text (the documentation-comment phase does not: it rewrites a `///` comment inside one trivia), `KeptLinesAbove` puts back the kept lines with the blank lines between them as written, instead of the phase's. Only the blank lines in front of the first line with text stay the phase's in that case. I know of no phase that does this to lines above a part; no test covers it.

## Architecture findings
_None._

## Follow-up candidates
_None._
