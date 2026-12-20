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

`scripts/format.sh`:

```csharp
        Func<int, int> f = [A]

            /** d */ [B] (int x) => x;
```

The documentation-comment phase starts a new line in front of the `/** */` comment because the token behind it opens a node, and the blank-line phase then adds a blank line. FMT-DOC-001 leaves positions inside an expression undecided. No corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-18 | attribute-list-line-breaks | #2325 |
