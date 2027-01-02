# Queries nested in each other's `select`, each with a wrapped `orderby` clause, take about four formatter runs per level

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, wrap by width (`WidthWrapper`) |

## Input

A generated file with `depth` nested queries on one line over the maximum line length:

```csharp
return from y1 in a orderby y1.A, y1.B select (from y0 in a orderby y0.A, y0.B select (x));
```

## Output today

Every query is laid out, one ordering per line. A line break in front of a clause takes the clause's mark, so the clause is joined and measured again.

| Depth | Wall time, start-up included |
|---|---|
| 10 | 0.6 s |
| 20 | 1.5 s |
| 40 | 3.0 s |
| 100 | 8 to 10 s (386 runs of the phases) |
| 200 | 40 s |

Depth 25 takes 2.7 s on `main` at `17874287` and 1.8 s with this run's change. Observed with the command-line tool on generated files. No corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issues #2229, #2230 | #2431 |
