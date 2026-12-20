# The blank line between a documentation comment and a region directive behind it is removed by one blank-line rewriter and restored by another

| | |
|---|---|
| Kind | cleanup |
| Component | formatter blank-line phase: `BlankLineTokenCleanupRewriter`, `BlankLineRegionDirectiveRewriter` (FMT-BLANK-010) |

## Input

- `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineTokenCleanupRewriter.cs`: `RemoveBlankLinesAfterLeadingDocumentationComments` removes the blank lines behind a documentation comment.
- `src/Reihitsu.Formatter/Pipeline/BlankLines/Rewriter/BlankLineRegionDirectiveRewriter.cs`: runs later and, through `BlankLineEditor.EnsureBlankLineBeforeRegionDirectives`, puts the blank line SHARED-BLANK-005 requires back in front of the `#region` or `#endregion`.
- `src/Reihitsu.Formatter/Pipeline/BlankLines/BlankLinePhase.cs`: the rewriter order the result depends on.

## Output today

The output is correct: exactly one blank line between the documentation comment and the directive. Checked with `scripts/format.sh --dry-run` on a `///` summary directly above `#region Fields` (one blank line inserted), the same with two blank lines in between (one removed), and a `///` summary directly above `#endregion // Fields` (one blank line inserted). Observed on `main` at `e2e198d0`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-11-14 | issue #1713 | #1700 |
