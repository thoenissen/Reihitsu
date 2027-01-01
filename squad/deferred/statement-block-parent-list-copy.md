# A second list of the statements that own an embedded statement

| | |
|---|---|
| Kind | cleanup |
| Component | analyzer `StatementBlockParentPolicy.IsCovered`, `Reihitsu.Core` `SyntaxNodeUtilities.GetEmbeddedStatement` |

## Input

`src/Reihitsu.Analyzer/Core/StatementBlockParentPolicy.cs` (`IsCovered`) lists the node kinds of `while`, `for`, `foreach`, `using`, `lock`, `fixed`, and `do`, which `src/Reihitsu.Core/SyntaxNodeUtilities.cs` (`GetEmbeddedStatement`) owns, and adds `if` and `else`.

## Output today

The two agree on the seven statements. Checked by reading both. No defect today.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | embedded-statement-own-line | #2567 |
