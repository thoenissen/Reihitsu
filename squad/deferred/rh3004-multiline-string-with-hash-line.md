# RH3004: an anonymous method whose string spanning lines holds a line that starts with `#`

| | |
|---|---|
| Kind | rare shape |
| Component | RH3004 code fix (RH3004-008) |

## Input

```csharp
using System;

class C
{
    void M()
    {
        Func<string> f = delegate()
        {
            return @"a
#nullable enable
b";
        };
    }
}
```

## Output today

Reported; no fix offered (`no-fix-offered`).

Observed on `main` at `e2e198d0` with `scripts/apply-fix.sh RH3004 <fixture-dir>`, under LF and CRLF.

The same input with `nullable enable` in place of `#nullable enable` is fixed in one iteration to `Func<string> f = () => @"a`, with the string's later lines kept as written. The RH7004 fix is offered for the same string with its `#nullable enable` line behind `using var s = new MemoryStream();` and keeps the line as written (`scripts/apply-fix.sh RH7004 <fixture-dir>`).

## Question

**RH3004 · Use lambda syntax — a verbatim string over several lines with a `#nullable enable` line**

Input:
```csharp
Func<string> f = delegate()
{
    return @"a
#nullable enable
b";
};
```

Before (`main`): no fix offered.

After, A (recommended): the fix is offered, as the RH7004 fix is for the same string. Derived from the fix's output on the neighbour without `#`:
```csharp
Func<string> f = () => @"a
#nullable enable
b";
```

After, B: unchanged, no fix offered; the diagnostic stays.

Why A: the `#` line sits inside a string that no directive can hide, and the RH7004 fix already offers its fix for it.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-11 | issue #2242 | #2223 |
