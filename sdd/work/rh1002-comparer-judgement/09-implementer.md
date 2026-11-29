Role: implementer
Commit: see `git log -1 -- sdd/work/rh1002-comparer-judgement/09-implementer.md` (production change and handover in one commit)
Verdict: tests pass

Follow-up that carries maintainer answer 4 of `00-lead.md` (batch 3, A) into the code. Inputs: `00-lead.md`, `06-implementer.md`, `07-spec-author.md`, `08-test-implementer.md`, `git diff 164e37a HEAD -- sdd/specs` (SHARED-EQUAL-005). The prompt named only the answer and the tests to make pass; it carried no intended fix, suspected cause, or hoped-for verdict. No test assertion, input, or expected output was changed.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Base/EqualityComparerArgumentUtilities.cs` | `IsNullLikeDefaultType` counts a type parameter as null-like exactly when Roslyn's `ITypeParameterSymbol.IsReferenceType` is true. That property is the compiler's own criterion: a `class`/`class?` constraint, or a class-type constraint reached directly or through constraint type parameters; a `class`-only constraint on another type parameter does not count. The private recursion `IsKnownReferenceType` (which also accepted a chain through a `class`-constrained type parameter, decision 2) is deleted. The XML summary of `IsNullLikeDefaultType` describes the new criterion (FC-031) | SHARED-EQUAL-005 |

## Policy owners
- `rg -n "IsReferenceType|IsNullLikeDefaultType|IsKnownReferenceType" src --type cs`: the `default`-of-a-type-parameter judgement has one owner, `EqualityComparerArgumentUtilities.IsNullLikeDefaultType`; `IsKnownReferenceType` no longer exists. Other `IsReferenceType` hits belong to unrelated decisions.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src` after this commit: `4 files changed, 297 insertions(+), 276 deletions(-)`. Delta of this round: 1 file, 5 insertions, 15 deletions. No new type or member.

## Deleted special cases
_N/A._

## Tests run
```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Performance.RH100"
# Passed!  - Failed: 0, Passed: 119, Skipped: 0, Total: 119   (the three tests 08-test-implementer.md names included)
scripts/test.sh --configuration Debug --project analyzer
# Passed!  - Failed: 0, Passed: 12594, Skipped: 0, Total: 12594
```
`scripts/format.sh` over the changed file: `Formatted 0 of 1 file(s).`

## Disputed tests or scope
- The Release build break that `08-test-implementer.md` reports (`RH1001…Analyzer.cs(178,58): error S3358`, nested ternary in `HasExplicitEqualityComparerInitializer`, from a1dae1e) is untouched: it is an analyzer warning, which is the cleaner's. The cleaner must fix it before any Release run.

## Architecture findings
_None._

## Follow-up candidates
_None._
