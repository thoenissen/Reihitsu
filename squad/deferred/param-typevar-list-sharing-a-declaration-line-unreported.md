# No rule reports a `param:` or `typevar:` list on a declaration or accessor that shares a line with what follows it

| | |
|---|---|
| Kind | rare shape |
| Component | RH5513, RH5530 and the other owner placement rules (SHARED-ATTR-028 exempts these lists); formatter FMT-BREAK-027, FMT-BREAK-032 |

## Input

```csharp
using System;
using System.Diagnostics.CodeAnalysis;

class A : Attribute
{
}

class C
{
    string _v = "";

    [param: A] void M()
    {
    }

    [AllowNull]
    string P
    {
        get => _v;
        [param: AllowNull] set => _v = value ?? "";
    }
}
```

## Output today

`scripts/format.sh` puts each list on its own line (`[param: A]⏎void M()`, `[param: AllowNull]⏎set => …`), as for a list of any other target. `scripts/apply-fix.sh --diagnostics-only` with RH5513, RH5523, and RH5530 reports nothing on the input: SHARED-ATTR-028 exempts a `param:` or `typevar:` list whose owner is neither a parameter nor a type parameter from every attribute-target rule, and RH5530-001 checks only lists that resolve to the method target. Closing the gap needs a new rule or a wider owner rule. The formatter does more than the analyzers here (P11). No damage; no corpus hit: neither `src/` nor `thoenissen/Scruffy` holds a `param:` or `typevar:` list.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-19 | issues #1557, #1131 | #2329 |
