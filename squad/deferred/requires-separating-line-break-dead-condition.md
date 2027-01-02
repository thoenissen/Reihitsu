# The last condition of `RequiresSeparatingLineBreak` can only return `true`

| | |
|---|---|
| Kind | cleanup |
| Component | `UsingTrailingTriviaBuilder.RequiresSeparatingLineBreak` |

## Input

`src/Reihitsu.Formatter/Pipeline/UsingDirectives/Utilities/UsingTrailingTriviaBuilder.cs`, the last statement of `RequiresSeparatingLineBreak` and its parameter `wereSourceNeighbors`.

## Output today

The condition returns `false` only for source neighbors where the successor's leading trivia spans a line although no line break stands in front of its first comment. A documentation comment on the directive's line was the one such case, and it is settled into the trailing trivia before. Checked by reading the callers and with 18 inputs built to reach it, whose output is the same with and without the condition.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | doc-comments-behind-code | #2452 |
