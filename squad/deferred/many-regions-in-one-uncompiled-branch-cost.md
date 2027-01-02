# Formatting many regions in one uncompiled branch may take more than linear time

| | |
|---|---|
| Kind | rare shape |
| Component | Formatter |

## Input

One uncompiled branch with many regions, `<n>` counting up:

```csharp
class C
{
#if NEVER
    #region A<n>
    int _a<n>;
    #endregion // A<n>
#endif
}
```

## Output today

The output is correct; the question is the time. Two measurements disagree:

- In a formatter cost test, one run each, 1600 regions took about 1.1 s, 51 times as long as 200 regions.
- With `reihitsu-format --check`, one run each and start-up included, 400, 800, and 1600 regions took 0.6 s, 1.2 s, and 2.1 s, which is close to linear.

The cause of the first was not looked for. No corpus file holds the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-28 | excluded-string-region-lines | #2528 |
