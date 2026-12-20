# Formatter line-break phase: batch `ReplaceTokens` calls whose replacement set grows with a list or chain

| | |
|---|---|
| Kind | rare shape |
| Component | formatter line-break phase: `LineBreakTriviaUtilities.JoinGaps`, `LineBreakListRewriter` (the call over `tokensToReplace`), `BinaryOperatorLineBreakRewriter.NormalizePatternChain`, `GenericConstraintLineBreakRewriter.PlaceOneConstraintPerLine` |

## Input

Generated files with one wrapped construct of N elements, written so that only the first gap holds a line break and the rewriter has to break every other gap:

- an argument list: `N(a,` + line break + `a, a, a, …);`
- one constraint clause: `where T : I0,` + line break + `I1, I2, I3, …`
- a pattern chain: `return x is 0 or` + line break + `1 or 2 or 3 …;`

## Output today

Each input is laid out one element per line. Wall time, start-up of about 0.2 s included, lowest of three runs:

| Input | N | 2N | 4N |
|---|---|---|---|
| argument list (N = 2000) | 0.54 s | 0.78 s | 1.42 s |
| constraint clause (N = 2000) | 0.50 s | 0.72 s | 1.23 s |
| pattern chain (N = 500) | 0.40 s | 0.78 s | 2.52 s |

Net of start-up, the argument list and the constraint clause grow about linearly (about 2 times per doubling); the pattern chain takes about 4 times as long from 1000 to 2000 elements. Which phase the pattern chain's time is spent in was not traced. `JoinGaps` was not measured on its own. Observed on `main` at `e2e198d0` with `scripts/format.sh --dry-run Input.cs`.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-12 | issue #2272 | #2255 |
