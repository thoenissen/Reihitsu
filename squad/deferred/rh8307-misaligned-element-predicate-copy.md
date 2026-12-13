# RH8307 and the documentation-comment phase each keep a copy of the "element is misaligned" predicate

| | |
|---|---|
| Kind | cleanup |
| Component | RH8307 analyzer, formatter documentation-comment phase (`DocCommentElementNormalizer`) |

## Input

- `src/Reihitsu.Analyzer/Rules/Documentation/RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer.cs`: `ViolatesRule` and the two `TryGetFirstMeaningfulContentPosition` overloads.
- `src/Reihitsu.Formatter/Pipeline/DocumentationComments/Utilities/DocCommentElementNormalizer.cs`: `NeedsLineAlignmentNormalization` and its own two `TryGetFirstMeaningfulContentPosition` overloads.

The RH8307 fix lays out the reported element through the formatter, so it depends on the copies agreeing; if they drift, the fix becomes a no-op action (SHARED-FIX-005) or the diagnostic stays unfixed.

## Output today

The copies agree: the same logic (first non-white-space character of the first text node, or the first non-text node; misaligned when that content is on the start tag's line and the end tag is on another line), the analyzer adding only cancellation checks. Checked by reading both on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-12 | issue #1682 | #1679 |
