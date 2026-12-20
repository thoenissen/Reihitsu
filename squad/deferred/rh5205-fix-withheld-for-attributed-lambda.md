# RH5205's fix is withheld for a lambda with its own attribute list, which may no longer need the special case

| | |
|---|---|
| Kind | rare shape |
| Component | RH5205 code fix (RH5205-004) |

## Input

```csharp
using System;

class A : Attribute;

class C
{
    void M()
    {
        Func<int, int> f = [A] (int x) =>
            {
                return x;
            };
    }
}
```

## Output today

RH5205 is reported and no fix is offered (`scripts/apply-fix.sh RH5205`: `no-fix-offered` under LF and CRLF). RH5205-004 withholds the fix because the lambda's column behind an attribute list depended on how the formatter laid out the list. A lambda's own attribute list now stays on the lambda's line like a modifier, which the fix already handles, so the withholding may no longer be needed. Not verified by running a lifted fix.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-18 | attribute-list-line-breaks | #2325 |
