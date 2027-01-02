# Formatting time grows faster than the number of documentation comments behind declarations

| | |
|---|---|
| Kind | rare shape |
| Component | formatter documentation-comment phase, `MoveDocumentationToItsOwnLine` and `NormalizeDocumentationText` |

## Input

A type with N fields of the form `int _a; /// <summary>x</summary>`.

## Output today

The output is right. 8,000 fields take 9.3 s and 16,000 take 30.8 s with `Reihitsu.Cli` in Release, start-up included; both phases replace all comments with one `ReplaceTokens` and one `ReplaceTrivia` call. Which of the two costs the time was not measured. The same on `main`. No code is damaged; no corpus file is near that size.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | doc-comments-behind-code | #2452 |
