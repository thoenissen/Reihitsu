# RH5303 computes its `new`-head part privately

| | |
|---|---|
| Kind | cleanup |
| Component | `RH5303CollectionInitializerShouldBeFormattedCorrectlyCodeFixProvider`, `ConstructPartsCodeFixUtilities.GetTokenRunPart` |

## Input

`RH5303CollectionInitializerShouldBeFormattedCorrectlyCodeFixProvider` computes the part in front of the initializer as `TextSpan.FromBounds(objectCreation.SpanStart, initializer.OpenBraceToken.GetPreviousToken().Span.End)`. `ConstructPartsCodeFixUtilities.GetTokenRunPart(objectCreation, default, initializer.OpenBraceToken)` gives the same token run.

## Output today

The two agree today: the span is the same token run and the fix's output is the same. Checked by reading both at `372f745` on the branch of PR #2316.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-13 | fix-scope-p9 (issue #1140) | #2316 |
