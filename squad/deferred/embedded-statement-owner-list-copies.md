# Two private lists of the statements that own an embedded statement

| | |
|---|---|
| Kind | cleanup |
| Component | `Reihitsu.Core` `SyntaxIndentationUtilities.GetEmbeddedStatement`, formatter `LineBreakContainedBlockRewriter.GetEmbeddedStatement` |

## Input

`src/Reihitsu.Core/SyntaxIndentationUtilities.cs` (`GetEmbeddedStatement`) and `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/LineBreakContainedBlockRewriter.cs` (`GetEmbeddedStatement`) each list the statements whose body is an embedded statement.

## Output today

They agree on `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do`; the Core copy also lists `if` and `else`. Checked by reading both switch expressions. No defect today.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | embedded-statement-lines | #2383 |
| 2026-12-30 | brace-embedded-statements | #2546 |
