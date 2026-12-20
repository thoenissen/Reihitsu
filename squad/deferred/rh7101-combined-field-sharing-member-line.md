# RH7101: a combined field that shares a line with another member keeps the fix's shared-line write-back

| | |
|---|---|
| Kind | rare shape |
| Component | RH7101 code fix, `ReihitsuFormatter.FormatSplitFieldInContext` (FMT-PIPE-029, FMT-PIPE-039) |

## Input

```csharp
class C
{
    private int _p; private int _x, _y;
}
```

Withholding the RH7101 fix for this shape (a local, silent refusal) would delete the shared-line write-back of FMT-PIPE-029 and the keeping of same-line members in FMT-PIPE-039. Declaring the shape unsupported was rejected by the maintainer; withholding the fix alone was not asked.

## Output today

`scripts/apply-fix.sh RH7101` on the input, under LF and CRLF: `fixed`.

```csharp
class C
{
    private int _p;
    private int _x;
    private int _y;
}
```

The fix damages no code; no corpus file holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-18 | rh7101-fix-type-shapes | #2324 |
