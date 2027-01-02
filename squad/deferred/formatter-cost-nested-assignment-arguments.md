# Formatting time doubles with each level of assignments nested in arguments with a line break behind each `=`

| | |
|---|---|
| Kind | rare shape |
| Component | formatter; the phase was not traced |

## Input

Generated, N levels deep:

```csharp
F(a =
F(a =
F(a =
1)));
```

## Output today

About 0.3 s at depth 10, 1.1 s at depth 20, and more than 12 s at depth 30, start-up excluded. The output is right. Observed with `scripts/format.sh`, on `main` at `68909056` too.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-22 | issues #2105, #2106 | #2402 |
