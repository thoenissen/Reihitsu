# The precheck tests a gap for a line break with its own two characters instead of the shared line-terminator fact

| | |
|---|---|
| Kind | cleanup |
| Component | `PrecheckPhase` |

## Input

- `src/Reihitsu.Formatter/Pipeline/Precheck/PrecheckPhase.cs`: private `VisitGapTrivia` tests the text of each trivia for `\n` and `\r`.
- The shared fact is `LineEndingUtilities.ContainsLineTerminator` in `Reihitsu.Core`.

## Output today

The two do not agree: the private test lacks U+0085, U+2028, and U+2029. Two inputs with U+2028 behind a comment showed no damage: the gap of a cast is still refused, and a wrapped argument list keeps its comment. Other gaps were not run, and the corpus was not searched for the shape.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2027-01-01 | issue #2001 | #2571 |
