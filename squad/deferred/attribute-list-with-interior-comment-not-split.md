# An attribute list with several attributes and a comment between its brackets is not split

| | |
|---|---|
| Kind | rare shape |
| Component | formatter attribute-list split (FMT-STRUCT-028), the one-attribute-per-list rules and their fixes (SHARED-ATTR-019, e.g. RH5514) |

## Input

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    [A /* c */, B] void M()
    {
    }
}
```

## Output today

```csharp
using System;

class A : Attribute;

class B : Attribute;

class C
{
    [A /* c */, B]
    void M()
    {
    }
}
```

The list is placed on its own line but stays one list; a second pass changes nothing. RH5514 reports the list on that output, and `scripts/apply-fix.sh RH5514` gives `no-fix-offered` under LF and CRLF, so the formatted output is not clean for the one-attribute-per-list rule. Observed on the branch of issue #2063 at `7c012bf` with `scripts/format.sh --force` and `scripts/apply-fix.sh RH5514` on a fixture outside the repository. The output damages no user code; no corpus file holds the shape; RH5044 reports the comment.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-19 | issue #2063 | #2337 |
