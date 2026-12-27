# The RH5308 fix spreads a conditional without a line break left in it when a kept part holds a one-line conditional with a nested one

| | |
|---|---|
| Kind | rare shape |
| Component | RH5308 code fix (RH5308-004, FMT-PIPE-035) |

## Input

The nested conditional stands deeper in the part than as a branch of the reported conditional, here inside an argument:

```csharp
using System;

class C
{
    int M(bool a, bool b, string s)
    {
        return a ? s
            .Length : Math.Abs(b ? 1 : a ? 2 : 3);
    }
}
```

## Output today

`scripts/apply-fix.sh RH5308`, LF and CRLF:

```csharp
        return a
                   ? s.Length
                   : Math.Abs(b ? 1 : a ? 2 : 3);
```

RH5308-004 and FMT-PIPE-035 judge whether the conditional spans lines on the parts as the fix writes them, and no line break is left in them, so they give one line:

```csharp
        return a ? s.Length : Math.Abs(b ? 1 : a ? 2 : 3);
```

With a one-line switch expression in place of the nested conditional, the fix writes one line. The same happens in a tuple with a `?` that stands alone on its line. Only the layout differs; no code is damaged. No corpus file holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issue #1273 | #2467 |
