# Before C# 11, an element initializer is split because of a line break that a one-line interpolation never gets

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase: `LineBreakInitializerRewriter` (C# 10 and earlier) |

## Input

An element that holds an object initializer, a collection initializer, or a switch expression inside a `$"..."` interpolation:

```csharp
var a = new Dictionary<int, int> { { 1, $"{N(new D { X = 1, Y = 2 }.X, 1)}".Length }, { 2, 3 } };
```

## Output today

```csharp
var a = new Dictionary<int, int>
        {
            {
                1,
                $"{N(new D { X = 1, Y = 2 }.X, 1)}".Length
            },
            { 2, 3 }
        };
```

The interpolation stays on one line, so `{ 1, … }` could stay on one line too. The rewriter judges the element with the line breaks it wrote before `SingleLineInterpolationUtilities.RunKeepingSingleLineInterpolations` takes them back. Observed with `scripts/format.sh --lang-version 10`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | issues #2105, #2106 | #2402 |
