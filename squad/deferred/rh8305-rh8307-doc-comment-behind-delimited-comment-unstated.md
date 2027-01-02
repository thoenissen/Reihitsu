# The specs of RH8305 and RH8307 do not state the withheld fix for a `///` comment behind a delimited comment

| | |
|---|---|
| Kind | rare shape |
| Component | RH8305-005, RH8307-005 (`DocumentationCommentUtilities.IsWrittenBehindSource`) |

## Input

```csharp
class C
{
    /* c */ /// <summary>Text</summary>
    void M()
    {
    }
}
```

```csharp
class C
{
    /* c */ /// <summary>
    /// Doc
    /// </summary>
    /// <remarks>Text
    /// </remarks>
    void M()
    {
    }
}
```

## Output today

RH8305 reports the first input and RH8307 the second; neither offers a fix (`scripts/apply-fix.sh RH8305` and `scripts/apply-fix.sh RH8307`: `no-fix-offered`). Both requirements withhold the fix only where the first `///` "follows a token on the same line", so they do not state this case. The code counts any text in front of the `///`. No user code is damaged; no corpus hit is known.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-27 | tabs-region-repeated-spaces | #2508 |
