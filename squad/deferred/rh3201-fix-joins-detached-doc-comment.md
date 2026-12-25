# An empty comment that detaches a `///` comment from the documentation of a member (RH3201 fix)

| | |
|---|---|
| Kind | rare shape |
| Component | RH3201 code fix |

## Input

```csharp
class C
{
    /// <summary>Old.</summary>
    //
    /// <summary>New.</summary>
    int _a;
}
```

The empty `//` is reported, as RH3201-001 requires, because the line below it documents a declaration. It also detaches `Old.`, which therefore documents nothing.

## Output today

`scripts/apply-fix.sh RH3201 <fixture-directory>` reports the empty comment and offers no fix (`no-fix-offered`), so `Old.` stays detached. RH3201-009 withholds the fix wherever removing the empty comments would change which comments document the declaration, also where a comment that starts with `/***` stands further down. No corpus file in `src/` or `thoenissen/Scruffy` holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | rh3201-comment-kinds | #2443 |
| 2026-12-25 | three-star-comment-verdict | #2488 |
