# A region directive behind a `/** */` comment on a member's line gets its blank line only in the second pass

| | |
|---|---|
| Kind | rare shape |
| Component | formatter blank-line phase (FMT-PIPE-004, FMT-BLANK-010) |

## Input

```csharp
class C
{
    int q; /** a */ #region a
    int r;
    #endregion
}
```

## Output today

```csharp
class C
{
    int q;

    /** a */
    #region a

    int r;

    #endregion // a
}
```

A second run adds a blank line between `/** a */` and `#region a`. Produced with `scripts/format.sh`; the same on `main`. No code is damaged; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | doc-comments-behind-code | #2452 |
| 2026-12-26 | directive-behind-moved-comment, with `} /** x */ #endregion` behind a method and behind a type at the end of the file | #2503 |
| 2026-12-26 | comment-line-ends, with a `/** */` comment behind code in front of `#endregion` | #2496 |
| 2027-01-01 | spacing-token-pairs, with `} /** */ #endregion // r` behind a class at the end of the file | #2570 |
