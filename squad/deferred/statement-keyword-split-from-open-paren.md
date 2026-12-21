# A statement or expression keyword split from its `(` is kept

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase (`JoinedGapUtilities.GetGap`) |

## Input

```csharp
class C
{
    void M(int x)
    {
        if
            (x > 0)
        {
            x++;
        }

        while
            (x > 0)
        {
            x--;
        }

        var t = typeof
            (int);
        var d = default
            (int);
    }
}
```

## Output today

Unchanged: each keyword stays alone at the end of its line, its `(` on a continuation line.

```csharp
        if
            (x > 0)
        {
            x++;
        }

        while
            (x > 0)
        {
            x--;
        }

        var t = typeof
            (int);
        var d = default
            (int);
```

Observed at `f841f98` with `scripts/format.sh` on a fixture outside the repository. `N(ref⏎y)` in an argument list is already joined to `N(ref y)`. Damages no code; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | token-alone-joins (issues #2103, #2104, #2108) | #2382 |
