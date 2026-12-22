Role: implementer
Commit: ab73924
Verdict: tests pass

Final round, decision 16: finding 6 of `24-auditor.md`. The decision and the audit name an intended fix (a check in `SpansLinesAfterThisPass`); the change was derived from the requirements and the tests instead. It makes the check at the interpolation, because an element can hold attribute lists both inside and outside one.

## Changes
| File (below `src/Reihitsu.Formatter/Pipeline/LineBreaks/Rewriter/`) | What changed | Requirement |
|---|---|---|
| `AttributeTargetFormattingRewriter.cs` | `VisitInterpolation` leaves an interpolation that cannot hold a line break unvisited, so the judgment sees no attribute line break there | FMT-BREAK-044, FMT-BREAK-073, FMT-BREAK-012 to FMT-BREAK-014 |
| `LineBreakListRewriter.cs` | The same override, so a list inside the interpolation is not split before the list around the string is judged; summary of `SpansLinesAfterThisPass` | as above |

The phase's own output inside such an interpolation is unchanged: `RunKeepingSingleLineInterpolations` puts it back behind each rewriter anyway.

The second override covers a member of the class that finding 6 does not list: a list with several elements inside the interpolation.

```csharp
var a = from y in xs orderby $"{N(xs.Count(z => { [Obsolete] bool F() { return true; } return F(); }), 1)}".Length, -y select y;
```

With the first override alone, a fixture run under C# 10 still splits this clause and the same argument list. With both, the clause and the argument list stay on one line and a wrapped index list is joined.

## Policy owners
Which interpolation cannot hold a line break: `rg -n "InterpolatedStringStartToken|IsInsideSingleLineInterpolation" src -g '*.cs'`. The owner is `StringInterpolationUtilities.IsInsideSingleLineInterpolation`; both overrides call it.

## Production diff size
Whole run: 12 files changed, 226 insertions(+), 38 deletions(-). This round: 2 files changed, 29 insertions(+), 1 deletion(-). No new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --configuration Debug --project formatter --filter "FullyQualifiedName~InterpolatedAttributeListLayoutTests"`: 21 passed.
- The same project, filter on `LineBreaks`, `Interpolat`, `NodeColumn`, `PipelineInvariant`, `PhaseTree`, `PhaseAnnotation`, `KeptPart`: 2863 passed.
- `scripts/test.sh --project cost --filter "FullyQualifiedName~Reihitsu.Formatter.Test"`: 30 passed.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5403"`: 231 passed.
- `scripts/test.sh --configuration Debug --project architecture`: 331 passed.

## Disputed tests or scope
No test is disputed. Missing test: nothing pins the override in `LineBreakListRewriter`; removing it leaves all 21 rows green. The input under *Changes*, as a clause, an argument list, and an index list under C# 10, pins it. This is for the test implementer.

## Architecture findings
None new. The structure `24-auditor.md` describes stays: `SpansLinesAfterThisPass` replays two later rewriters.

## Follow-up candidates
_None._
