# Formatting cost grows faster than linearly with the nesting depth of argument lists in lambda bodies

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase, the list-layout rewriters that judge each element per nesting level; `LongExpressionCostTests` |

## Input

A method body holding `depth` argument lists nested in lambda bodies around a two-parameter lambda whose first parameter wraps, the generator of `LongExpressionCostTests.CreateArgumentListsNestedAroundLambda`:

```csharp
M(M(x0 => M(x1 => /* … depth levels … */ N((int
            a, int b) => a, 1) /* … */, 1), 1), 1);
```

Measured at depth 25 and 200 (growth factor 8; the tests bound linear growth at a ratio of 16). A variant whose lists stay wrapped writes `int // c⏎a` for the first parameter.

## Output today

Whole-document formatting (`ReihitsuFormatter.FormatSyntaxTree`, the cheapest of five runs after a warm-up; time ratios from four runs of the program):

| Input | Memory, depth 25 → 200 | Ratio | Time ratio |
|---|---|---|---|
| `int⏎a` (lists joined) | 0.95 MB → 17.5 MB | 18.4 | 3.6 to 5.7 |
| `int // c⏎a` (lists stay wrapped) | 2.8 MB → 134 MB | 47.3 | 16.4 to 47.6 |

The memory ratio of the joined input matches the issue's 18.6; the time ratio of that input stays inside the bound because fixed costs dominate at depth 25. As whole files, the joined input takes 0.25 s → 0.34 s and the wrapped one 0.25 s → 0.96 s wall time, start-up included. The corpus nests argument lists in lambda arguments at most 3 deep. `formatter-cost-long-wrapped-lists-and-deep-nesting.md` holds the related cost of long wrapped lists and of nested wrapped argument lists without lambdas.

Observed on `main` at `e2e198d0` with a scratch program that generated both inputs and timed the formatter in process, and with `scripts/format.sh --dry-run Input.cs` on the generated files.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-08 | issue #2174 | #2167 |
