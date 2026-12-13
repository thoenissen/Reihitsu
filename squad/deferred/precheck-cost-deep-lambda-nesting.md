# Lambdas nested through local declarations, hundreds deep: the precheck costs time quadratic in the depth

| | |
|---|---|
| Kind | rare shape |
| Component | formatter precheck, `ReihitsuFormatter.FindUnsupportedSyntax` (`PrecheckPhase`) |

## Input

A field whose initializer nests D lambdas; each lambda holds 100 statements and then assigns the next lambda to a local:

```csharp
class C { System.Func<int> f = () => { int v0 = 0; v0++; /* … 98 more … */ System.Func<int> g0 = () => { /* … next level … */ }; return g0(); }; }
```

The deepest lambda nesting in the corpus is 4.

## Output today

`FindUnsupportedSyntax` on the compilation unit, Release, warm, best of three:

| Depth | Time |
|---|---|
| 4 | 5 ms |
| 50 | 75 ms |
| 100 | 341 ms |
| 200 | 889 ms |
| 300 | 2,248 ms |

At depth 400 this shape no longer parses (CS8078, expression too complex), so the issue's 12.6 s at 400 was not reproduced. The same nesting written as `return ((Func<int>)(() => { … }))();` instead of a local declaration does not grow: 79 ms at depth 100, 56 ms at 200.

Measured on `main` at `e2e198d0` with a file-based harness that references `Reihitsu.Tooling` and calls `ReihitsuFormatter.FindUnsupportedSyntax`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2301 | #2278 |
