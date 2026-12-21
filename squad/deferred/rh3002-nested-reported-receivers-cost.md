# RH3002 pairs nested as receivers, hundreds deep: the analysis costs time faster than the square of the depth

| | |
|---|---|
| Kind | rare shape |
| Component | RH3002, `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer` (`ParsesAsWrittenWithoutParentheses`) |

## Input

A pair that is the receiver of an element access inside the next pair, D deep; every pair is reported:

```csharp
class C
{
    void M(dynamic a)
    {
        var s = (((a)[0])[0])[0]; // … D levels …
    }
}
```

The check of each pair also removes the reported pairs nested inside it. The cause of the growth is not traced further. No corpus file was searched for; the shape needs hundreds of nested pairs.

## Output today

Every pair is reported. `scripts/apply-fix.sh --diagnostics-only RH3002 <dir>`, one run each, start-up and one analysis for each of LF and CRLF included:

| Depth | Diagnostics per run | Time |
|---|---|---|
| 100 | 100 | 7.0 s |
| 200 | 200 | 11.2 s |
| 400 | 400 | 66.1 s |

The analysis alone, one run each: 0.7 s, 2.8 s, and 29.0 s.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-21 | rh3002-parse-check-cost | #2409 |
