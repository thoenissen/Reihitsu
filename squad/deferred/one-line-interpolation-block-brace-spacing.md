# Before C# 11, a block written inside a one-line interpolation gets no space behind its opening brace

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, a local function's expression body converted inside a `$"..."` interpolation (C# 10 and earlier) |

## Input

```csharp
var b = $"{xs.Count(z => { bool F() => true; return F(); })}";
```

## Output today

```csharp
var b = $"{xs.Count(z => { bool F() { return true; } return F(); })}";
```

Observed with `scripts/format.sh --lang-version 10`. The code keeps its meaning. The space behind the brace is written now, so nothing is left open.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | issues #2105, #2106 | #2402 |
| 2027-01-01 | spacing-token-pairs, which writes the space | #2570 |
