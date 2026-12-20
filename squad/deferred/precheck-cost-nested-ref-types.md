# `ref` types nested in `ref` types, thousands deep: the precheck costs time quadratic in the depth

| | |
|---|---|
| Kind | rare shape |
| Component | formatter precheck, `PrecheckPhase.FindTriviaInsideDeclarationType` (FMT-UNSUP-024) |

## Input

A `ref` type nested through the type arguments of `ref` types, D deep, with a comment at the innermost level:

```csharp
class C { object M() => typeof(ref A<ref A<ref A</* … D levels … */ ref /* c */ int>>>); }
```

Every `ref` type walks the tokens of its whole subtree, so a nested `ref` type is walked once per enclosing `ref` type. Only code the compiler rejects (CS1073) holds the shape; no corpus hit.

## Output today

The file is refused (FMT-UNSUP-024). Whole-document `scripts/format.sh`, where a trivial file takes 1.7 s:

| Depth | Time |
|---|---|
| 1500 | 3.7 s |
| 3000 | 7.2 s |
| 6000 | 23.7 s |
| 6000, only the innermost `ref` | 2.5 s |

At depth 400 the extra time is milliseconds.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-17 | declaration-head-joins | #2319 |
