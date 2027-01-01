# RH6009 reports the `{` directly behind the `(` of a parenthesized pattern, which the formatter leaves

| | |
|---|---|
| Kind | rare shape |
| Component | RH6009 |

## Input

```csharp
class C
{
    int A;

    bool M(object o)
    {
        return o is ({ A: 1 });
    }
}
```

## Output today

RH6009 is reported on the `{`; the formatter leaves the line as it is. Observed on `main` at `17874287` and with this run's change. No corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issues #2229, #2230 | #2431 |
| 2027-01-01 | spacing-token-pairs: for `o is ({A: 1 })` the RH6009 fix writes `( { A: 1 }`, whose space RH6006 reports and its fix removes again | #2570 |
