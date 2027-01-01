Role: implementer
Commit: 370f2c4
Verdict: tests pass

Repair round 3, worklist item 3. The prompt carried no intended fix beyond the lead's recorded decisions.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH5309…CodeFixProvider.cs` | New private `KeepsColumnOfIs`: the `is` stands on the line of the tested expression's first token as written and in the output of `ReihitsuFormatter.FormatNode` for the `is` expression, without a maximum line length. It asks the existing `StandsBelowTestedExpression` twice. The unsupported-shape query now runs first, because the formatter returns a refused node unchanged | RH5309-008 |
| `src/Reihitsu.Analyzer/Rules/Layout/RH5309…Analyzer.cs` | The joined-construct fact is asked only for a chain with no line break next to a combinator and a multi-line pattern next to one, and each node a search has passed keeps its answer in a weak table | RH5309-004, FC-046 |
| `src/Reihitsu.Core/JoinedConstructScopeUtilities.cs` | One step of the search of `IsInJoinedConstruct` is the new public member `DecideFromParent`, so the analyzer does not copy the conditions. `IsInJoinedConstruct` loops over it and gives the same answers | FMT-PIPE-024 |

The guard lists no shape and predicts nothing: it reads the formatter's output. It adds no type and no formatter fact. The code fixes of RH5401 and RH5419 decide their offer from the output of `FormatNode` in the same way. Its cost is one more formatting of the `is` expression per offered fix, and only when the `is` stands on the first line as written.

`FormatNode` does not read the code around the `is` expression. For an expression on one line this makes no difference that I found: a tuple and a `for` header only remove authored line breaks. `scripts/format.sh` spread the tested expression of nine such statements as usual (a nested conditional, a query, an object initializer, a block lambda, an anonymous object, and a nested conditional in a lambda in a tuple; a nested conditional and two queries in a `for` header).

## Policy owners
- Joined construct: `rg "IsInJoinedConstruct|DecideFromParent|IsTuple\(|IsBetweenBraces\(" src` — `JoinedConstructScopeUtilities` states the conditions; the analyzer's private `IsInJoinedConstruct` only keeps its answers, and `WidthConstructSurroundings` and the formatter's other callers are unchanged.
- Column of the `is`: `rg "StandsBelowTestedExpression|KeepsColumnOfIs" src` — the RH5309 code fix alone.

## Production diff size
` 17 files changed, 809 insertions(+), 266 deletions(-)`. Delta of the round: ` 3 files changed, 96 insertions(+), 25 deletions(-)`. No new type.

## Deleted special cases
_N/A._

## Tests run
Debug, `--no-build` after `scripts/build.sh --configuration Debug` (0 errors, 0 warnings).

- Before the change, filter `FullyQualifiedName~RH5309`: `--project analyzer` 30 failed, 273 passed; `--project cost` 2 failed, 6 passed, as the handover says.
- `--project analyzer --filter "FullyQualifiedName~RH5309"`: 303 passed, 0 failed.
- `--project cost --filter "FullyQualifiedName~RH5309"`, on an idle machine: 8 passed, 0 failed.
- `--project formatter`, filter `BinaryOperator`, `Pattern`, `Joined`, `Tuple`, `ForHeader`, `WidthWrap`, `NodeInDocument`: 1941 passed, 0 failed.
- `--project architecture`: 375 passed, 0 failed.
- `--project selfhosting --filter "Name~RH5309|Name~RH2008|Name~RH2111"`: 38 passed, 0 failed.

The cost tests repeat calls whose answers the recording has already stored, so they do not measure the first search. A temporary test, now deleted, measured the analyzer's `IsInJoinedConstruct` for every chain of fresh trees with the tuple input: 300 chains 0.7 ms (3.3 ms in the first run), 2400 chains 5 ms, 9600 chains 17 to 21 ms, so the first search is linear too.

Not run: a Release build, whole test projects.

## Disputed tests or scope
- No test is disputed.
- Scope: one new public member in `Reihitsu.Core`, `JoinedConstructScopeUtilities.DecideFromParent`. Without it, the analyzer would need a second copy of the conditions.

## Architecture findings
_None._ The auditor's finding on the column of the `is` is answered by decision 13; the guard now reads the same source as the fix, the formatter's layout.

## Follow-up candidates
_None._
