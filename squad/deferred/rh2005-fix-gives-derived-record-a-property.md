# RH2005's fix on a base record's field that a derived record's positional parameter is named after

| | |
|---|---|
| Kind | rare shape |
| Component | RH2005, code fix |

## Input

```csharp
public record B
{
    public int X;
}

public record D(int X) : B;
```

## Output today

RH2005 is reported on `B.X`, and the fix is offered: `scripts/apply-fix.sh RH2005 <fixture-dir>`.

```csharp
public record B
{
    private int X;
}

public record D(int X) : B;
```

The result compiles. While `B.X` is `public`, `D` declares no property for its parameter, and the parameter is unused. Once `B.X` is `private`, the compiler declares a property `X` in `D`. Run as a program, `new D(5)` prints `D { X = 0 }` before the fix and `D { X = 5 }` after it, and `new D(5) == new D(6)` is `True` before and `False` after. No reference to the field exists, so the check for references outside the containing type does not withhold the fix.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | rh2005-required-field | #2581 |
