# The RH5304 fix leaves its diagnostic where an `#if` group stands between the member name and its `=`

| | |
|---|---|
| Kind | rare shape |
| Component | RH5304 code fix |

## Input

```csharp
using System.Collections.Generic;

class C
{
    List<int> L { get; } = new List<int>();

    void M()
    {
        var a = new C
                {
                    L
#if DEBUG
#endif
                    = { 1 }
                };
    }
}
```

## Output today

RH5304 is reported and its fix is offered. It rewrites the braces, but the `=` cannot move onto the line of the name, so the diagnostic stays:

```csharp
using System.Collections.Generic;

class C
{
    List<int> L { get; } = new List<int>();

    void M()
    {
        var a = new C
                {
                    L
#if DEBUG
#endif
                        = {
                              1
                          }
                };
    }
}
```

Run with `scripts/apply-fix.sh RH5304` (`no-progress`, LF and CRLF). No code is damaged.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-28 | excluded-string-region-lines | #2528 |
