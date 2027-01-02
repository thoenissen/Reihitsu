# A `case` label's value, or a `default` label's colon, on its own line is kept

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase (`JoinedGapUtilities.GetGap`, FMT-BREAK-070's neighbours) |

## Input

```csharp
class C
{
    int M(int x)
    {
        switch (x)
        {
            case
                1:
                return 1;
            default
                :
                return 0;
        }
    }
}
```

## Output today

Unchanged: `case` and `default` stay alone on their lines, the value and the colon on a continuation line.

```csharp
            case
                1:
                return 1;
            default
                :
                return 0;
```

Observed at `f841f98` (branch of the token-alone joins, which joins `goto⏎case` but not a label's `case⏎1`) with `scripts/format.sh` on a fixture outside the repository. Damages no code; no corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | token-alone-joins (issues #2103, #2104, #2108) | #2382 |
