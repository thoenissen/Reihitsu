# `else⏎if` keeps the `if` on its own line at the `else`'s column

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase and indentation (the `if` of an `else` clause) |

## Input

```csharp
class C
{
    void M(int x)
    {
        if (x > 0)
        {
            x++;
        }
        else
            if (x < 0)
            {
                x--;
            }
    }
}
```

## Output today

```csharp
        if (x > 0)
        {
            x++;
        }
        else
        if (x < 0)
        {
            x--;
        }
```

The line break is kept and the `if` is placed at the `else`'s column. Observed at `f841f98` with `scripts/format.sh` on a fixture outside the repository. Damages no code; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | token-alone-joins (issues #2103, #2104, #2108) | #2382 |
