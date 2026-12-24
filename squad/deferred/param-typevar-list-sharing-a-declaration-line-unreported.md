# No rule reported a `param:` or `typevar:` list on a declaration or accessor that shares a line with what follows it

| | |
|---|---|
| Kind | rare shape |
| Component | RH5513, RH5530 and the other owner placement rules (SHARED-ATTR-028 exempted these lists); formatter FMT-BREAK-027, FMT-BREAK-032 |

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

`scripts/format.sh` puts each list on its own line (`[param: A]⏎void M()`, `[param: AllowNull]⏎set => …`), as for a list of any other target, and the declaration's own rules now report the lists: RH5513 the one on `M`, RH5530 the one on the setter (`scripts/apply-fix.sh --diagnostics-only`, LF and CRLF alike), by SHARED-ATTR-028 and an answer of the maintainer. The gap of this entry is closed; it waits for the maintainer to drop it. No damage; no corpus hit: neither `src/` nor `thoenissen/Scruffy` holds a `param:` or `typevar:` list.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-19 | issues #1557, #1131 | #2329 |
| 2026-12-24 | issue #1445 | #2479 |
