# A long row of invocations of invocations in a `for` header wraps one list per formatter run

| | |
|---|---|
| Kind | rare shape |
| Component | formatter, wrap by width (`WidthWrapper`, `keepsBreakPointsInFront`) |

## Input

A generated `for` header with a row of `calls` argument lists on one line over the maximum line length:

```csharp
for (var i = f(a, b)(a, b)(a, b) /* … */; i < 1; i++)
```

A line with an `orderby` clause takes the same path.

## Output today

The header is laid out and stable. Every run of the phases breaks only the last list, so the cost grows with the square of the calls:

| Calls | Wall time, start-up included | Memory allocated |
|---|---|---|
| 50 | 1.1 s | – |
| 100 | 2.1 s | – |
| 200 | 4.5 s | about 1,360 MB |

With a comment in every list, 200 calls allocate about 3,030 MB. The same row of 200 calls in an `if` header takes 0.4 s. Observed with the command-line tool on generated files; the memory was measured in process. No corpus hit.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-23 | issues #2229, #2230 | #2431 |
