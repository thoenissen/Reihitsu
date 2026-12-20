# The blank-line phase can still write a line break that ends a line, for a token behind a multi-line comment's closing line

| | |
|---|---|
| Kind | cleanup |
| Component | formatter blank-line phase (`BlankLineEditor.InsertBlankLineBeforeToken`), FMT-PIPE-025 |

## Input

`src/Reihitsu.Formatter/Pipeline/BlankLines/Utilities/BlankLineEditor.cs`: `InsertBlankLineBeforeToken` inserts `TokenGapAnalysis.RequiredLineBreakCountForBlankLine` line breaks, which is 2 when the gap in front of the token does not end its line. Its callers are `EnsureBlankLineAfterClosingBrace` and `EnsureBlankLineUnlessPrecededByDirective` (statements and switch sections). Since the line-break phase runs first, the only gap left that does not end its line is a token behind the closing `*/` of a multi-line comment, which the formatter keeps on that line. FMT-PIPE-025 gives line-ending breaks to the line-break phase.

## Output today

The output is correct. With `scripts/format.sh --dry-run`, a statement behind a closing brace, a `return` behind a statement, and a switch section behind a `break;`, each written behind a multi-line comment's closing line:

```csharp
            }
            /* one
               two */ A();
```

get exactly one blank line inserted above the comment, and the code behind `*/` stays where it is. By reading, the gap analysis there yields 2 line breaks, both inserted in front of the comment (insert index 0), so the path is still reached; the second line break becomes a second blank line, which `BlankLineCollapser`, the last blank-line rewriter, removes. Not confirmed with a trace of the sub-rewriters. Observed on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-02 | issue #1571 | #1570 |
