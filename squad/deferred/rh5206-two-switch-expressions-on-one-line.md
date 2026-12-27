# The RH5206 fix lays out only the inner one of two switch expressions behind each other on one line

| | |
|---|---|
| Kind | rare shape |
| Component | RH5206 code fix |

## Input

```csharp
class C
{
    int M(int o)
    {
        return o switch { _ => 1 } switch { _ => 2 };
    }
}
```

## Output today

`scripts/apply-fix.sh RH5206` ends with `no-progress (2 iteration(s))` under LF and CRLF: the diagnostic on the outer switch expression stays, and applying the fix again changes nothing. Formatting the document lays out both. No user code is damaged. No corpus hit.

```csharp
class C
{
    int M(int o)
    {
        return o switch
               {
                   _ => 1
               } switch { _ => 2 };
    }
}
```

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-24 | issues #1097, #1098 | #2453 |
