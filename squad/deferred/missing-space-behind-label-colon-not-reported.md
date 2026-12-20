# No analyzer reports a missing space behind a label's colon

| | |
|---|---|
| Kind | rare shape |
| Component | a new spacing rule (RH6021's non-goals exclude a label's colon); the formatter writes the space (FMT-SPACE-042) |

## Input

```csharp
class C
{
    void M(int x)
    {
        goto J;
        J:M(x);
    }
}
```

## Output today

No diagnostic of RH5xxx or RH6xxx is reported on `J:M(x);` (checked with `scripts/apply-fix.sh --diagnostics-only` for every RH5 and RH6 rule); the formatter writes `J: M(x);`. No corpus file holds a goto label with its statement on the same line.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-20 | issues #1559, #1550 | #2375 |
