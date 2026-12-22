# A list's "spans several lines" judgment replays rewriters that run after it

| | |
|---|---|
| Kind | cleanup |
| Component | `LineBreakListRewriter.SpansLinesAfterThisPass`, `AttributeTargetFormattingRewriter`, `ChainLineBreakRewriter`, `KeptParts` |

## Input

`LineBreakListRewriter.SpansLinesAfterThisPass` runs the attribute and chain rewriters over an element to predict the line breaks they will write. `KeptParts`, which keeps a part's own lines in the layout-only mode, takes such a line break back without the judgment knowing.

## Output today

They disagree for an element on one line that holds an attributed local function inside a kept part: the list or clause around it is judged as spanning lines and is not joined. FMT-PIPE-035 states this as an exception. Checked with the RH5403 fix.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | issues #2105, #2106 | #2402 |
