Role: implementer
Commit: 84496e4
Verdict: tests pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. This handover works from `00-lead.md`, `01-skeptic.md`, `02-spec-author.md`, `03-test-implementer.md`, and `sdd/specs/analyzer/RH3005.md`.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3005UseReadableConditionsCodeFixProvider.cs` | The fix now formats through the formatter. `ApplyCodeFixAsync` first moves each operand's later lines with its first token (`TryMoveOperand`, which calls `SyntaxIndentationUtilities.TryShiftWrappedLines` and re-parses the operand), builds the swapped comparison from the moved operands, and then calls `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` with the comparison as the target and its two operands as parts. The right operand moves to the comparison's start column. The left operand moves to the column behind ` op ` on the right operand's last line, as the fix writes it. If an operand's later line would have to start left of column 0, the operand is not passed as a part. `BuildSwappedExpression` gained an overload that takes the operands. `FormatsThroughFormatter => true`. New registration guards: `HoldsTabInFrontOfALineOfAPart` over both operands, and `ReihitsuFormatter.FindUnsupportedSyntax` on the built swap. | RH3005-009, SHARED-FIX-007, SHARED-FIX-013, SHARED-FIX-011, SHARED-FIX-010 |
| `src/Reihitsu.Core/SyntaxIndentationUtilities.cs` | Doc comment only: `TryShiftWrappedLines` now also names the RH3005 operand as a caller. | FC-031 |

Why the fix moves the lines before it formats: the layout-only mode measures a part's shift from where the part's first token stands in the document it receives (`KeptParts.Mark` records `ComputeDocumentColumn` of each token). Once the swap is applied, the first token already stands in its new column, but the later lines are still in their old ones. Formatting the plain swap therefore changed nothing: the first attempt, which only routed through `FormatAroundPartsAsync`, left `_a)` in column 25. Moving the later lines first gives the formatter a part whose lines stand to each other as written. The formatter then lays out everything else on top of that: joins (F03), the case where a later line would start left of the statement, and the positions behind the parts. The fix does not compute a column the formatter writes. The only columns it computes are where its own text puts each operand's first token in the intermediate document.

Fallback when a left shift is larger than a later line's whitespace: that line would start left of column 0, so it lies left of every line indentation. FMT-PIPE-035 (*A part that cannot keep its lines*) then lays the operand out as no part, so the fix passes it as no part. I checked this with `scripts/apply-fix.sh RH3005` on a fixture whose block `{` is in column 2 behind `var b = 1000000 < Run(() =>`. Under LF and CRLF, the block lands at column 20, the formatter's layout. No test in the run covers this path (see *Disputed tests or scope*).

## Policy owners
- Moved-lines classification: `rg -n "TryShiftWrappedLines|TryShiftMovedLines" src --type cs` finds the owner `SyntaxIndentationUtilities.TryShiftLines` (Core). Its callers are `RH7004…CodeFixProvider`, `RH3004…CodeFixProvider`, `OrderingMoveSafety`, and now RH3005. RH3005 reuses the owner and adds no private copy.
- Construct/parts layout: `rg -n "ConstructPartsCodeFixUtilities" src --type cs` finds the owner `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` / `HoldsTabInFrontOfALineOfAPart`. RH3005 reuses both.
- Column of a position: `rg -n "static int GetColumn\(SourceText|GetLinePosition\(.*\)\.Character" src --type cs` finds a private `GetColumn` in RH3004. RH3005 inlines `text.Lines.GetLinePosition(…).Character` instead of adding a second copy.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 132 insertions(+), 14 deletions(-). No new type and no new public member.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3005UseReadableConditionsAnalyzerTests"`: `Passed! - Failed: 0, Passed: 127, Skipped: 0, Total: 127`. Before the change, 61 failed, as the handover says.
- `scripts/test.sh --configuration Debug --project analyzer`: `Passed! - Failed: 0, Passed: 15823, Skipped: 0, Total: 15823`
- `scripts/test.sh --configuration Debug --project architecture`: `Passed! - Failed: 0, Passed: 295, Skipped: 0, Total: 295`
- `scripts/test.sh --configuration Debug --project core`: `Passed! - Failed: 0, Passed: 1013, Skipped: 0, Total: 1013`

## Disputed tests or scope
- **Untested fallback.** When an operand's later line would have to move left of column 0, the fix passes that operand as no part (see *Changes*). I verified this by hand with `scripts/apply-fix.sh`, but no test pins it. It is reachable with the input above. The test implementer could add it next to `FixLaysOutARightOperandAsFormattingDoesWhenALaterLineWouldStartLeftOfTheStatement`, with the block `{` written in column 2.
- **Withholding cells.** `FindUnsupportedSyntax` is asked about the swap built without the moved lines. Its outcome depends only on comments and directives, and the swap differs from the moved one only in whitespace on later lines, so the answer is the same. The tab guard reads the operands as they stand in the original document. Both are cheap syntactic checks.

## Architecture findings
- **Components:** `SyntaxIndentationUtilities.TryShiftWrappedLines` / `MovesWithWrappedCode` (Core), which the fix now uses to move an operand's later lines, and `KeptPartLayout` (formatter), which moves a kept part's later lines by its shift.
- **Shared decision:** which later lines of a moved piece of code move and which keep their column (SHARED-FIX-007 *Moved code*, FMT-PIPE-035 *The later lines of a part*). Raw-string lines move with their opening quotes. Verbatim and non-raw interpolated lines keep their column. A line in a non-raw hole nested in a raw string moves.
- **Classifiers:** `MovesWithWrappedCode` classifies by syntax position. `KeptPartLayout` classifies with its own interpolated-string and raw-string walk (lines 120-145 and 247-260) together with `KeepsItsColumn`.
- **Why this run depends on both:** the layout-only mode reads a part's shift from where the caller leaves its first token. A fix that moves a part's first token itself, as a swap does, must therefore move the part's later lines first.
- **Evidence:** no disagreement observed. The string cells A09, A10, A11, J01, B02, and B03 pass. A divergence would show on an operand whose classification the two disagree on. The nested-hole case is the candidate. It is not tested here.
- **Structural alternatives** (each needs a formatter API change, a new public member): the layout-only mode could accept a part's written first-token column, or the part's tokens from the original document.

## Follow-up candidates
- RH3004 keeps a private `GetColumn(SourceText, int)`, which is a one-liner. No shared owner exists. This is cosmetic.
- The SHARED-FIX-007 class in RH3105, RH3001, and RH3002 is already recorded in `00-lead.md`.
