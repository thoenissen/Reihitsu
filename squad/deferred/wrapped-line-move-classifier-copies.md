# Which later lines of moved code move is decided in Core for the fixes and again in the formatter's layout-only mode

| | |
|---|---|
| Kind | cleanup |
| Component | `Reihitsu.Core` `SyntaxIndentationUtilities`; formatter `KeptPartLayout` (FMT-PIPE-035); RH3005, RH7004, RH3004 code fixes (SHARED-FIX-007) |

## Input

- `src/Reihitsu.Core/SyntaxIndentationUtilities.cs`: `MovesWithWrappedCode` and `TryShiftWrappedLines`, which the RH3005, RH7004, and RH3004 fixes call to pre-shift the later lines of a part they move before the formatter's layout-only mode measures the part's shift. `MovesWithWrappedCode` works on lines and walks up the ancestors to the enclosing member declaration, recursing to the line of a raw string's opening quotes.
- `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/KeptPartLayout.cs`: its own interpolated-string and raw-string walk on tokens (`GetEnclosingInterpolatedString`, `IsRawString`, `GetLineAnchor`, `RecordRawStringLinesLeftOfTarget`); `GetEnclosingInterpolatedString` walks up the ancestors only while they lie inside the span of the part.

Both call `SyntaxIndentationUtilities.KeepsItsColumn` for comment, directive, and disabled-text lines; the string classification (the innermost raw string literal around a line decides its move: raw-string lines move with their opening quotes, verbatim and non-raw interpolated lines keep their column, a line in a non-raw hole inside a raw string moves) is written twice, and the two walks stop at different boundaries (the part's span against the member). #2294 adds a way to remove the Core copy: let the layout-only mode take a part's original first-token column, so a fix that moves a part need not pre-shift its later lines.

## Output today

The copies agree on the cells tried; no input on which the different walk boundaries make them disagree is known. The RH3005 fix on `100 < Get(value, $"""…{value}…""")` and on `100 < Get(value, @"a⏎b")`, each with the string on later lines, moves the raw string's lines with `Get(` and keeps the verbatim line in column 0; formatting the fix result changes nothing. Checked on `main` at `e2e198d0` with `scripts/apply-fix.sh RH3005 <fixture-dir>` and `scripts/format.sh --dry-run` on its result; the rest by reading both.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-11 | issue #2243 | #2223 |
| 2026-12-12 | issue #2294 | #2282 |
