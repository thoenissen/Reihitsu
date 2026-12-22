# A line break inside a function pointer type's head is kept

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase |

## Input

```csharp
unsafe class C
{
    void M()
    {
        delegate
            *<int, void> p = null;
        delegate*
            <int, void> q = null;
        delegate* unmanaged
            <int, void> r = null;
        delegate*
            unmanaged<int, void> s = null;
        delegate* unmanaged
            [Cdecl]<int, void> t = null;
    }
}
```

## Output today

Unchanged; each line break is kept. Observed with `scripts/format.sh`.

## Question

A (recommended): join each gap (`delegate*<int, void> p`, `delegate* unmanaged[Cdecl]<int, void> t`), as the other gaps of a type are joined. B: keep them as written.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | issues #2105, #2106 | #2402 |
