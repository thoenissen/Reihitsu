# A later `///` line in an attribute value that breaks at its first space keeps its column

| | |
|---|---|
| Kind | rare shape |
| Component | `DocumentationCommentUtilities.GetContinuationExteriorMarkers` (FMT-INDENT-008) |

## Input

```csharp
class C
{
    /// <param name="A
  /// B"
  /// /> x
    void M(int a)
    {
    }
}
```

## Output today

```csharp
class C
{
    /// <param name="A
  /// B"
    /// /> x
    void M(int a)
    {
    }
}
```

Produced with `scripts/format.sh`. The third `///` moves to the comment's column, the second stays: the parser files its marker behind a token, and the helper reads only the markers in front of one. Reading `GetExteriorMarkers` of the same class would find it. No user code is damaged; no hit in `src/`, and `thoenissen/Scruffy` was not searched.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | tabs-region-repeated-spaces | #2508 |
