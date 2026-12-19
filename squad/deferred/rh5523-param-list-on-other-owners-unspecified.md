# RH5523 and RH5524 report a `param:` list on an owner other than a parameter, which their specs do not name

| | |
|---|---|
| Kind | rare shape |
| Component | RH5523, RH5524 analyzers and their specs; SHARED-ATTR-002 |

## Input

```csharp
using System;

class A : Attribute
{
}

class C
{
    [param: A]
    void M(int a)
    {
    }

    int P
    {
        get;
        [param: A]
        set;
    }
}
```

## Output today

`scripts/apply-fix.sh --diagnostics-only RH5523` reports both lists, LF and CRLF:

```text
a.cs(9,5)-(9,15): RH5523: Parameter attributes must stay inline
a.cs(17,9)-(17,19): RH5523: Parameter attributes must stay inline
```

The specs of RH5523 and RH5524, and SHARED-ATTR-002, name only a parameter's lists, so reporting a `param:` list on a method, a setter, a finalizer (`[param: A]⏎~C()`), or an event field (`[param: A]⏎event Action E1;`) is behavior no requirement states. The formatter places such a list on the line of the token behind it (FMT-BREAK-027), which clears these reports, so the surfaces agree. No damage; no corpus hit: neither `src/` nor `thoenissen/Scruffy` holds a `param:` or `typevar:` list.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-19 | issues #1557, #1131 | #2329 |
