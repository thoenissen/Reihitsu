# No rule reports the column of a wrapped attribute argument

| | |
|---|---|
| Kind | rare shape |
| Component | a new rule next to RH5203; RH5126 and RH5127 leave the column to the formatter |

## Input

```csharp
using System;

class C
{
    [A(1,
          2)]
    void M()
    {
    }
}

[AttributeUsage(AttributeTargets.All)]
class A(params object[] values) : Attribute
{
}
```

## Output today

Not reported (`scripts/apply-fix.sh --diagnostics-only RH5203 <fixture-dir>`: `no-diagnostic` under LF and CRLF); RH5203 covers the arguments of calls. `scripts/format.sh` aligns the argument:

```csharp
[A(1,
   2)]
```

No file of `src/` or `thoenissen/Scruffy` holds the shape.

## Question

**New rule · the column of a wrapped attribute argument**

After, A (recommended): a rule of its own, as RH5203 for calls, reports `2` and aligns it under `1`.

After, B: not reported, as today.

Why A: the wrapped arguments of a call are checked this way, and the formatter already aligns an attribute's.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-02 | attribute-argument-lines | #2587 |
