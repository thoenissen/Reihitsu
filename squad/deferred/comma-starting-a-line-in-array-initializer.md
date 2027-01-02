# A comma that starts a line in an array initializer: no rule reports it, although the formatter moves it

| | |
|---|---|
| Kind | rare shape |
| Component | a rule for the commas of array initializers (none exists); the formatter moves the comma under FMT-BREAK-038, and RH5305 reports the same shape in a collection expression |

## Input

```csharp
internal class C
{
    private void M()
    {
        var a = new[]
                {
                    1
                    , 2
                };
    }
}
```

No corpus file holds the shape. It damages no code.

## Output today

No rule reports the comma: `scripts/apply-fix.sh --diagnostics-only <rule> <fixture-dir>` gives no diagnostic for RH5107, RH5305, RH5310, RH5410, and RH6002. `scripts/format.sh` moves it:

```csharp
internal class C
{
    private void M()
    {
        var a = new[]
                {
                    1,
                    2
                };
    }
}
```

The RH5310 fix moves such a comma as well when a brace of the same array is reported.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | issue #2001 | #2571 |
