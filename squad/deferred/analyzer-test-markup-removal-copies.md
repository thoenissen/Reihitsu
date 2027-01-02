# `FormatterTestsBase` removes test markup with a regular expression instead of calling `AnalyzerTestsBase.RemoveMarkup`

| | |
|---|---|
| Kind | cleanup |
| Component | Reihitsu.Analyzer.Test: `FormatterTestsBase<TAnalyzer>.StripMarkup`, `AnalyzerTestsBase<TAnalyzer, TCodeFix>.RemoveMarkup` |

## Input

- `tests/Reihitsu.Analyzer.Test/Base/FormatterTestsBase{TAnalyzer}.cs`: `StripMarkup` (line 91) replaces the matches of its own `MarkupRegex`, `{|ID:text|}` and `[|text|]`.
- `tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`: `RemoveMarkup` (line 131) takes the text without markup from Roslyn's `TestFileMarkupParser.GetSpans`.

## Output today

Both remove the plain forms above. They are not equal by design: the regular expression makes one pass and does not handle markup inside markup, which Roslyn's parser does. Checked by reading both; no test fails because of it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-02 | roslyn-512-toolset | #2591 |
