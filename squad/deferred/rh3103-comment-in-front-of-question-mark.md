# The RH3103 fix writes a comment in front of the `?`, which the formatter refuses

| | |
|---|---|
| Kind | rare shape |
| Component | RH3103 code fix |

## Input

```csharp
return typeof(Nullable<int /* b */>);
```

## Output today

```csharp
return typeof(int /* b */?);
```

Observed with `scripts/apply-fix.sh RH3103`. The comment is kept and the result compiles, but the formatter leaves a file with a comment in front of the `?` of a nullable type unchanged and reports it.

## Question

A (recommended): keep the fix. B: withhold it where a comment stands behind the type argument.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | issues #2105, #2106 | #2402 |
