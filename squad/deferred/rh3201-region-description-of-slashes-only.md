# RH3201 takes the `//` of a `#region //` line for an empty comment

| | |
|---|---|
| Kind | rare shape |
| Component | RH3201 and its code fix |

## Input

```csharp
class C
{
    #region //

    private int _a;

    #endregion // //
}
```

The fix of RH7306 can write this line: it removes the forbidden word from `#region // Implementation`.

## Output today

`scripts/apply-fix.sh RH3201` reports the `//` and removes it:

```csharp
class C
{
    #region

    private int _a;

    #endregion // //
}
```

SHARED-REGDESC-001 reads the `//` as the description of the region, so the `#endregion` no longer matches afterwards. No corpus file holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | region-description-slashes | #2525 |
