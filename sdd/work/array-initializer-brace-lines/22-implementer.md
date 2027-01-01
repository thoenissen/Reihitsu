Role: implementer
Commit: 13f94ca1de873b8733c64302a40020e9829cc717
Verdict: tests pass

Repair round 2, finding 1 of `21-auditor.md`, as decided in row 13 of *Decisions taken*. The finding and the decision name the solution (one owner in `Reihitsu.Core`); that is the change asked for.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Core/ArrayInitializerUtilities.cs` | Moved from `src/Reihitsu.Analyzer/Core/` with both methods, `IsRow` and `SpansSeveralLines`; now public, in the namespace `Reihitsu.Core`; method bodies unchanged | RH5310-002, RH5310-003, FMT-INDENT-023 |
| `src/Reihitsu.Formatter/Pipeline/Indentation/Contributors/ObjectInitializerContributor.cs` | Private `IsRow` deleted; calls `ArrayInitializerUtilities.IsRow` | FMT-INDENT-023 |
| RH5310 analyzer and code fix | `using` directives only | - |

The deleted copy had the same condition as the shared method, so no output changes.

**For the spec author:** `ArrayInitializerUtilities` still exists under the same name, now only in `src/Reihitsu.Core/ArrayInitializerUtilities.cs`. The code owner named in `sdd/specs/analyzer/RH5310.md` and in its row of `sdd/specs/README.md` stays valid; `SpecConsistencyTests` passes. Since this commit, `ObjectInitializerContributor` also decides FMT-INDENT-023 through it; `sdd/specs/formatter/indentation.md` and its index row do not name it.

The whole type moved, not only `IsRow`: otherwise `SpansSeveralLines` would have stayed behind in a second type for the same subject.

## Policy owners
- What a row is, `rg "IsRow|ArrayInitializerExpression" src -g '*.cs'`: `ArrayInitializerUtilities.IsRow` is the only predicate, used by the analyzer, the code fix, and `ObjectInitializerContributor`. One loop in `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer` climbs from a row to the outermost initializer with the same parent test written inline. It is not from this run and belongs to another rule, so I left it.
- When an array initializer spans several lines, as written: `ArrayInitializerUtilities.SpansSeveralLines`; the formatter's `IsMultiLineArrayInitializer` is unchanged.

## Production diff size
` 10 files changed, 373 insertions(+), 34 deletions(-)`; this round: ` 4 files changed, 12 insertions(+), 22 deletions(-)`. No new type; two members of a moved type became public.

## Deleted special cases
_N/A._

## Tests run
All in Debug; the build has 0 warnings.

- `--project analyzer --filter "FullyQualifiedName~RH5310"`: 111 passed.
- `--project formatter --filter "FullyQualifiedName~ArrayInitializer|FullyQualifiedName~ObjectInitializerContributor|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.Indentation.IndentationTests|FullyQualifiedName~InitializerLeadingComma|FullyQualifiedName~AssignedInitializerBraceJoin"`: 308 passed.
- `--project architecture`: 375 passed.

## Disputed tests or scope
`ArrayInitializerUtilities` has no direct test in `tests/Reihitsu.Core.Test`; the RH5310 and formatter tests cover it through its callers. Whether it gets one is the lead's decision.

## Architecture findings
_None._

## Follow-up candidates
- `register` (cleanup) — the inline parent test in `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer` named under *Policy owners* could read `ArrayInitializerUtilities.IsRow`. It behaves the same today and damages no code.
