Role: implementer
Commit: 0cca9deb (code in 677eb121 and 0cca9deb)
Verdict: test disputed

Repair round 2. My prompt named decisions 22, 23, 24, and 26 and the failing tests in `19-test-implementer.md`. It carried no suspected cause and no hoped-for verdict; I worked from `00-lead.md`, `17-auditor.md`, `18-spec-author.md`, `19-test-implementer.md`, and FMT-PIPE-035 as amended. Every test of 19 passes. One existing test, which passed before this round, now fails. It asserts the raw-string alignment that FMT-PIPE-035 now replaces inside a part (see *Disputed tests or scope*).

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Formatter/Pipeline/Core/Utilities/KeptParts.cs` | Decision 22: `IsLineBreakMovingToken` and its token-kind list are deleted. `MarkJoinedGaps` now treats a removed line break as a move when the rewriter wrote a line break into the neighbouring gap on either side, whatever the token between them. It reads only the rewriter's result. Decision 24: `Mark` assigns tokens to parts in one walk of the target (`GetTokensBySpan`) and finds the outermost nodes in one pruned walk (`GetOutermostNodes`, binary search `FindContainingPart`). Before, it ran `DescendantTokens(span)`/`DescendantNodes(span)` once per part. `Mark`, `RemoveMarks`, `Restore`, and `KeepBlankLinesBetweenParts` now rewrite through `TokenRewriter` in one walk, where they used `ReplaceSyntax`/`ReplaceTokens` with one entry per token. New `TryGetOriginalColumn(SyntaxToken)` reads a part token's written column from its annotation. Summaries updated. | FMT-PIPE-035 (*Joins inside a part*), FC-046 |
| `src/Reihitsu.Formatter/Pipeline/Core/Rewriter/TokenRewriter.cs` | The existing one-walk token rewriter gains an optional node rewrite (`RewriteTokensAndNodes`, `Visit` override), so `KeptParts` can annotate or unannotate nodes in the same walk. No parallel rewriter was added. | FC-046 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/KeptPartLayout.cs` | Decision 23: the class is the only owner of a later line's column inside a part. A token-start line is classified by the innermost interpolated string inside the part that it starts in a hole of. In a hole of a raw string, the line moves with the literal's first token (`GetLineAnchor`). In a hole of any other interpolated string, it keeps its column and its whitespace. Comment, directive, and disabled-text lines that keep their column (or that stand in a non-raw hole) are set with `SetKeepingWhitespace`, so a directive keeps its column and a tab in front of it (decision 26). New `GetKeptColumnReader` gives the raw-string move the written column of a part's token. New `RecordRawStringLinesLeftOfTarget` counts the content and closing lines of a multi-line raw string inside a part toward *A part that cannot keep its lines*, because they now move by the shift. The class summary was rewritten. | FMT-PIPE-035 (*The later lines of a part*, *cannot keep*), SHARED-FIX-013 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/RawStringLineShifts.cs`, `RawStringLiteral.cs`, `LayoutComputer.cs` | A multi-line raw string literal whose first token is a token of a part moves its lines by the distance its opening quotes move from their written column, not by the distance to its closing marker. `RawStringLiteral.ClosingColumn` becomes `BaseColumn`: either the closing marker's whitespace width, or the written opening-quote column. The outer-literal accounting in `GetDistance` is unchanged, so nested literals add up as before. The FMT-RAW-001/007 alignment still applies outside parts. | FMT-PIPE-035, FMT-RAW-001 (clarified by 18) |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Utilities/LayoutModel.cs`, `IndentationRewriter.cs` | New `SetKeepingWhitespace`/`KeepsWhitespace`. On such a line, the rewriter writes the whitespace as written, before it handles the column 0 of a non-region directive (FMT-INDENT-009), and records no placed column for the raw-string move. | FMT-PIPE-035, FMT-INDENT-009 (clarified by 18) |

## Policy owners
- **Whether a removed line break is a join or a move.**
  - `rg -n "IsLineBreakMovingToken|MarkJoinedGaps" src -g '*.cs'` finds only `KeptParts.MarkJoinedGaps`. The private token list is gone.
  - The behavior stays with the line-break rewriters (`BinaryOperatorLineBreakRewriter`, `LineBreakListRewriter`, `TernaryLineBreakRewriter`). `MarkJoinedGaps` reads their result and predicts nothing.
- **The column of a later line of a part.**
  - `rg -n "KeepsWhitespace|SetKeepingWhitespace|GetKeptColumnReader|BaseColumn" src -g '*.cs'` finds them in `KeptPartLayout` (the decision), `LayoutModel` (storage), `IndentationRewriter` (it obeys the stored decision), and `RawStringLineShifts`/`RawStringLiteral`/`LayoutComputer` (the raw-string move reads the written column through `KeptPartLayout.GetKeptColumnReader`). `BaseTypeListContributor` matched only on its unrelated `firstBaseColumn`.
  - The raw-string move still writes the lines, as it does outside parts. Inside a part, `KeptPartLayout` decides only its distance.
- **Which lines keep their column.** `SyntaxIndentationUtilities.KeepsItsColumn` is still the one owner. It is reused, not copied.
- **One-walk token replacement.**
  - `rg -ln "TokenRewriter\.Rewrite" src` finds `CleanupPhase`, `TabReplacementPhase`, `IndentationRewriter`, and now `KeptParts`. It is extended rather than copied.
  - `rg -n "ReplaceTokens|ReplaceSyntax" KeptParts.cs KeptPartLayout.cs` finds nothing.

## Production diff size
- This round: 8 files changed, 441 insertions(+), 111 deletions(-). All of it is in `src/Reihitsu.Formatter`.
- Run total: `git diff --shortstat origin/main...HEAD -- src` gives 64 files changed, 2131 insertions(+), 178 deletions(-).
- No new type. New members:
  - `KeptParts.TryGetOriginalColumn`;
  - `TokenRewriter.RewriteTokensAndNodes`;
  - `LayoutModel.SetKeepingWhitespace` and `KeepsWhitespace`;
  - `KeptPartLayout.GetKeptColumnReader`;
  - a new parameter on the `RawStringLineShifts` constructor.

  All of them are internal.

## Deleted special cases
_N/A._ No shape is declared unsupported. `KeptParts.IsLineBreakMovingToken` was deleted by decision 22, not as a special case under a change doc.

## Tests run
- Focused: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests|FullyQualifiedName~RH5308…|FullyQualifiedName~RH5403…|FullyQualifiedName~RH5404…"`: Failed: 0, Passed: 411.
  - After decision 22 alone, 16 rows were still failing, which were the #2 rows. After decision 23, none were.
- `RH5101FirstArgumentShouldBeOnSameLineCodeFixCostTests`: passed.
  - LF: ratio per application 8.0 (processor) and 8.4 (wall clock).
  - CRLF: 8.8 and 9.4.
  - The bound is 20. Before this round it was 45.4. Linear growth gives 8.
- `scripts/test.sh --configuration Debug --project formatter`: Failed: 0, Passed: 9093. Rerun after 0cca9deb with the same result. After 0cca9deb, `--project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting"` gave Failed: 1 (the disputed test) and Passed: 7265.
- `--project core`: Failed: 0, Passed: 1003.
- `--project cli`: Failed: 0, Passed: 482, Skipped: 1.
- `--project architecture`: Failed: 0, Passed: 282.
- `--project analyzer`: Failed: 1, Passed: 14218. The failure is the disputed test below.
- `scripts/build.sh` (Release): 0 warnings, 0 errors.
- `scripts/format.sh` over the changed files: no change.
- `scripts/lane-check.sh behavior-change --head worktree`: confirmed.

## Disputed tests or scope
- **`RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests.FixLaysOutARawStringLiteralArgumentAsTheFormatterDoes`** (no requirement tag).
  - **What it asserts.** The fix result equals whole-document formatting of the input, through `VerifyCodeFixMatchesFormatter`, under LF and CRLF.
  - **Input.** `M(1, """⏎    a⏎    """)`. The opening quotes are in column 13; `a` and the closing quotes are in column 12, one column left of them.
  - **Expected.** The formatter aligns the literal under its opening quotes: `"""` at 10 and `a` at 10.
  - **Actual.** The argument is a part of the RH5102 fix, and its first token moves from 13 to 10, so the part's shift is −3, and `a` and `"""` go to 9.
  - **What the spec says.** FMT-PIPE-035, *The later lines of a part* (amended by 18, decision 23): "A line that starts inside a raw string literal moves by the shift … also where its closing quotes do not stand in the column of its opening quotes". It also says the FMT-RAW-001/FMT-RAW-007 alignment does not apply inside a part. This is the same case as 19's `RH5403…FixMovesTheLinesOfARawStringByTheShiftOfItsStatement`, which expects the shift.
  - **Why they disagree.** The test predates the amendment. It passed only because the raw-string alignment still owned these lines, which was finding #2a.
  - **Route.** The test implementer re-expects it under FMT-PIPE-035 (`a` and `"""` at column 9) or replaces it with an exact-output test. Its LF and CRLF inputs are otherwise unchanged.
  - **Decision for the lead.** The test is the only member of the class I found that the analyzer suite covers. Whether a single-token raw-string part (here the whole argument is one token) follows the part rule is already stated by the spec ("Every later line of a part"), so this is not an open output question.
- **Scope.**
  - `KeptPartLayout.RecordRawStringLinesLeftOfTarget` is new. It applies FMT-PIPE-035 *A part that cannot keep its lines* to raw-string content lines, which now move by the shift. Before, they never moved left of the target, because they were aligned under their opening quotes.
  - No test covers it. The test implementer may add one, for example a raw-string argument whose content is written left of the statement, with the part's shift moving it further left.
  - It applies to single-token parts as well: `Place` now visits every part, not only parts with more than one token (0cca9deb). The raw-string move applies to every part token, whether the part has one token or many.
  - It is about 40 lines.

## Architecture findings
_None._ This round carries out A (decision 22) and B (decision 23).

## Follow-up candidates
_None._
