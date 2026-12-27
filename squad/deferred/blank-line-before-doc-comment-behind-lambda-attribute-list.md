# A `/** */` comment between a lambda's attribute lists starts a new line with a blank line in front

| | |
|---|---|
| Kind | rare shape |
| Component | Documentation-comment phase (FMT-DOC-001) and blank-line phase |

## Input

```csharp
using System;

class A : Attribute;
class B : Attribute;

class C
{
    void M()
    {
        Func<int, int> f = [A] /** d */ [B] (int x) => x;
    }
}
```

## Output today

`scripts/format.sh` leaves the line as written: `Func<int, int> f = [A] /** d */ [B] (int x) => x;`. The comment documents nothing and stays on its line (FMT-DOC-014). The new line and the blank line this entry was written for no longer occur. No corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-18 | attribute-list-line-breaks | #2325 |
| 2026-12-25 | undocumenting-comment-own-line: the shape no longer misbehaves | #2486 |
