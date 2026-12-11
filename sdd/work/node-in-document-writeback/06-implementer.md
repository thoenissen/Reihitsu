Role: implementer
Commit: 5166da9 (base; the production change and this handover are committed on top of it)
Verdict: tests pass

My prompt carried no intended fix, suspected cause, or hoped-for verdict to set aside.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Data/FormattingContext.cs` | New plain-value fact `RootElseIfLine` (bool, default `false`), constructor parameter `rootElseIfLine`, carried by `WithKeptParts` | FMT-PIPE-024 (*Else-if line*) |
| `src/Reihitsu.Formatter/Utilities/ReihitsuFormatterHelpers.cs` | New `ComputeElseIfLine(SyntaxNode)`: the root is an `IfStatementSyntax` whose parent is an `ElseClauseSyntax`, and the `else` keyword and the `if`'s first token stand on the same document line (so `else /* a⏎ b */ if` and `else // c⏎ if` give `false`) | FMT-PIPE-024, FMT-PIPE-036 |
| `src/Reihitsu.Formatter/ReihitsuFormatter.cs` | `FormatNodeInDocumentAsync` passes `rootElseIfLine: ComputeElseIfLine(targetNode)`; comment updated. `FormatNodeInDocumentWithContextAsync` and `FormatNode` pass nothing (table: "none") | FMT-PIPE-024, FMT-PIPE-036 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/LayoutComputer.cs` | `ShiftToRootFirstTokenColumn`: when the fact holds and a line-start column is given, lines up to the first token's line keep the first-token shift, every later line is shifted by `lineStartColumn - placedColumn` instead. The shift runs before the alignment contributors, so anchored condition lines still follow their anchor and continuation lines still use FMT-INDENT-034. XML summary updated (FC-031) | FMT-PIPE-017, FMT-PIPE-036 |

The change extends the existing shift step of the indentation phase; no new path, phase, or type.

## Policy owners
- Line-start column: `rg -n "LineStartColumn" src` — one owner `ReihitsuFormatterHelpers.ComputeDocumentLineStartColumn` (reused; analyzer-side `CommentPositionUtilities.GetLineStartColumn` and RH5201's private copy are analyzer-only, not touched).
- "Is the `if` of an `else` clause": `rg -n "IsElseIf|ElseIf\(" src` found nothing; `rg -n "Parent is ElseClauseSyntax|ElseClauseSyntax \{" src` found only code-fix, analyzer, Core indentation, and structural-transform sites that ask other questions (brace placement, token behind an if). No existing owner of the else-if-line fact; the new helper is the one.
- Root shift: `rg -n '"RootFirstTokenColumn"' src` — one owner, `LayoutComputer.ShiftToRootFirstTokenColumn`, which now carries the exception.

## Production diff size
`git diff --shortstat` (src, uncommitted before this commit): 4 files changed, 58 insertions(+), 4 deletions(-). `origin/main...HEAD -- src` was empty before. No new type; one new internal helper method and one new public-on-internal-type property (`FormattingContext` is internal-facing data, same shape as `RootLineStartColumn`).

## Deleted special cases
_N/A._

## Tests run
- Before the change: `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Unit.ReihitsuFormatterDetachedRootTests"` — Failed: 3, Passed: 32 (as 05 states).
- After: same filter — Passed: 35, Failed: 0.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH5403StatementMustNotBeOnSingleLineAnalyzerTests"` — Passed: 142, Failed: 0.
- `scripts/test.sh --configuration Debug --project analyzer` — Passed: 14939, Failed: 0.
- `scripts/test.sh --configuration Debug --project formatter` — first run Failed: 1 (`LongExpressionCostTests.ParenthesizedConditionalChainGrowsLinearly`, a wall-clock growth test on whole-document formatting that never sets the new fact); passed twice in isolation, and the full rerun gave Passed: 9154, Failed: 0.
- `scripts/test.sh --configuration Debug --project architecture` — Passed: 282, Failed: 0.
- `scripts/format.sh` over the four changed files: 0 of 4 changed.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None_ beyond those in `00-lead.md`.
