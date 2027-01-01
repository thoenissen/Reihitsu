Role: implementer
Commit: 9bed035
Verdict: tests pass

Repair round 1, worklist item 3. The prompt carried no intended fix beyond the lead's recorded decisions.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Layout/RH5309…Analyzer.cs`, `CheckChain` | "On the same line" is now: no line break separates the tokens next to the combinator, instead of a comparison of line numbers. A line break inside a comment separates nothing (decision 10, batch 3) | RH5309-001 to RH5309-004, SHARED-COMMENT-012 |
| same | The start of a pattern's span is no longer read per combinator; Roslyn searches it through every left pattern of the chain, which made the check quadratic (decision 11) | FC-046 |

The shared types in `Reihitsu.Core` and `Reihitsu.Formatter` are untouched, so the formatter tests were not run again.

## Policy owners
- Line break between two tokens: `rg "AreSeparatedByEndOfLine" src` — `SyntaxTriviaUtilities` (Core) owns it; `PatternChainUtilities.HasLineBreakNextToCombinator` and now the analyzer call it for the same two gaps, so the "wrapped" answer and the report agree.

## Production diff size
` 17 files changed, 738 insertions(+), 266 deletions(-)`. Delta of the round:` 1 file changed, 10 insertions(+), 8 deletions(-)`. No new type.

## Deleted special cases
_N/A._

## Tests run
Debug, `--no-build` after `scripts/build.sh --configuration Debug` (0 errors, 0 warnings).

- Before the change, `--project analyzer --filter "FullyQualifiedName~RH5309&TestCategory!=Cost"`: 23 of 243 failed, as the handover says. The failing cost tests were not run again before the change.
- `--project analyzer --filter "FullyQualifiedName~RH5309"`: 243 passed, 0 failed.
- `--project cost --filter "FullyQualifiedName~RH5309"`: 6 passed, 0 failed, on an idle machine. Two more runs of the same built test assembly with the ratios printed also passed: the ratio a test is judged by (the cheaper of the two, bound 20) was 7.1 to 9.5 in every test, LF and CRLF.
- `--project architecture`: 375 passed, 0 failed.
- `--project selfhosting --filter "Name~RH5309"`: 22 passed, 0 failed.

Not run: a Release build, whole test projects.

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
