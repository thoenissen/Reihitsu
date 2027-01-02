# A switch expression with thousands of arms on one line: placing the arms costs time quadratic in the arm count

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase, `LineBreakInitializerRewriter.VisitSwitchExpression`, which places each arm on its own |

## Input

A method returning one switch expression whose arms all stand on one line, generated at several sizes:

```csharp
class C
{
    string M(int x)
    {
        return x switch { 0 => "a", 1 => "a", /* … N arms … */ _ => "z" };
    }
}
```

The largest switch expression in the corpus has 83 arms (`Scruffy.Services/GuildWars2/DpsReportAnalyzer.cs:198`).

## Output today

`ReihitsuFormatter.FormatSyntaxTree` on the whole file, Release, warm, best of three:

| Arms | Time |
|---|---|
| 83 | 18 ms |
| 1,000 | 144 ms |
| 2,000 | 328 ms |
| 4,000 | 1,399 ms |
| 8,000 | 8,028 ms |

Doubling from 4,000 to 8,000 arms multiplies the time by about 5.7. An enum with the same number of members on one line (FMT-BREAK-065, one walk) takes 110 ms at 4,000 and 151 ms at 8,000.

Measured on `main` at `e2e198d0` with a file-based harness that references `Reihitsu.Tooling` and calls `ReihitsuFormatter.FormatSyntaxTree`; the phase was not isolated.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2286 | #2281 |
| 2026-12-27 | comment-closing-line: `TokenGapNormalizer.EnsureTokenStartsLine` is gone, the arms are still placed one by one; the times were not measured again | #2506 |
