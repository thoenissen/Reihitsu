# A `typevar:` list on a parameter is joined onto the parameter's line, and no rule reports it

| | |
|---|---|
| Kind | rare shape |
| Component | formatter FMT-BREAK-027 (parameter lists stay inline); RH5523, RH5529 |

## Input

```csharp
using System;

class A : Attribute
{
}

class C
{
    void M([typevar: A]
        int b)
    {
    }
}
```

## Output today

`scripts/format.sh` joins the list onto the parameter's line, `void M([typevar: A] int b)`, as for any parameter list. `scripts/apply-fix.sh --diagnostics-only` with RH5523 and RH5529 reports nothing. The specifier names a target the parameter does not have (the compiler warns CS0657 and ignores the list); the crossed case `param:` on a type parameter is reported by RH5523 and RH5524, and `typevar:` on a parameter by RH5529 only when it is a second list of the target. No damage; no corpus hit (`src/` and `thoenissen/Scruffy`).

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-19 | issues #1557, #1131 | #2329 |
