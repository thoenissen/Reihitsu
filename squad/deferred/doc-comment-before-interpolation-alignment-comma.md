# The formatter refuses its own output for a `/** */` comment in front of an interpolation's alignment comma

| | |
|---|---|
| Kind | rare shape |
| Component | `Reihitsu.Formatter`, blank-line and line-break phases inside an interpolation hole, and the precheck |

## Input

```csharp
class C
{
    string M(int a)
    {
        return $"{a/** d */,5}";
    }
}
```

## Output today

```csharp
class C
{
    string M(int a)
    {
        return $"{a /** d */,5}";
    }
}
```

The comment documents nothing, so it stays where it is written, like `/* */` (FMT-DOC-003, FMT-DOC-014). Produced with `scripts/format.sh`; stable on a second pass. The formatter no longer refuses its own output.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | comment-touches-code | #2451 |
| 2026-12-24 | doc-comments-behind-code | #2452 |
