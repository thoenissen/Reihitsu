# Skipping spaces and tabs forward and walking back over them are private copies without one owner

| | |
|---|---|
| Kind | cleanup |
| Component | Reihitsu.Core `FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart`, `SyntaxIndentationUtilities`, and private copies in code fixes and the analyzer core |

## Input

Forward skip over spaces and tabs. `AdjacentTokenSpacingUtilities.GetWhitespaceBehind` (`src/Reihitsu.Core/AdjacentTokenSpacingUtilities.cs`, line 71) owns it behind a token for the spacing rules; no Core owner takes a position:

- `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3201CommentsMustContainTextCodeFixProvider.cs`: `SkipSpacesAndTabs` (line 77)
- `src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH3004UseLambdaSyntaxCodeFixProvider.cs`: `SkipIndentation` (line 582)
- `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.cs`: `SkipTrailingHorizontalWhitespace` (line 214), through `IsHorizontalWhitespace` (line 182)
- `src/Reihitsu.Core/SyntaxIndentationUtilities.cs`: private `GetIndentationEnd` (line 820)

Backward walk to the start of the run in front of a position, against the owner `FormattingTextAnalysisUtilities.GetLeadingWhitespaceRunStart` (`src/Reihitsu.Core/FormattingTextAnalysisUtilities.cs`, line 245):

- `RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider.SkipLeadingHorizontalWhitespace` (line 194)
- the loop in `src/Reihitsu.Analyzer/Core/SameLinePrecedingWhitespaceAnalysis.cs`, `GetSpan` (line 35), bounded by the line start

## Output today

The copies agree: every one of them skips exactly `' '` and `'\t'`, nothing else (no form feed or other whitespace), and stops at its bound. Checked by reading all seven on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-10 | issue #2207 | #2199 |
| 2026-12-23 | issue #1078 — the analyzers' own forward loops were replaced by `GetWhitespaceBehind`; the copies above stay | #2440 |
