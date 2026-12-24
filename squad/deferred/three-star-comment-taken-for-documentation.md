# RH5034 does not report a comment that starts with `/***`

| | |
|---|---|
| Kind | rare shape |
| Component | RH5034, through `DocumentingCommentUtilities.IsDocumentationComment` |

## Input

```csharp
class C
{
    /// <summary>M</summary>
    /*** note ***/
    void M() { }
}
```

## Output today

Not reported. With `/* note */` in the same place, RH5034 reports the comment. The compiler reads a comment that starts with `/***` as an ordinary comment, not as documentation; the helper takes it for documentation by its text. Checked with `scripts/apply-fix.sh --diagnostics-only RH5034`. The cause is the cleanup in [`documentation-comment-text-rule-copies.md`](documentation-comment-text-rule-copies.md).

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | rh5104-comment-kinds | #2441 |
| 2026-12-24 | comment-touches-code | #2451 |
