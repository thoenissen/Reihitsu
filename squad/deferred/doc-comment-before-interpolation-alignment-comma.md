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
        return $"{a

            /** d */,5}";
    }
}
```

A second run refuses this file: `unsupported syntax: a comment or directive between a list element and the comma behind it`. Produced by running `scripts/format.sh` twice. With `/* d */` the comment stays on its line.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | comment-touches-code | #2451 |
