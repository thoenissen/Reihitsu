Role: implementer
Commit: f2b476f
Verdict: tests pass

This round carries out decision 17, the architecture finding from audit 17, finding 3. It is not a repair round. My prompt asked me to make handover 19's failing tests pass by following the spec, to keep any new check cheap and syntactic, and to keep the cost tests green. It carried no suspected cause or hoped-for verdict beyond that. I worked from RH3002-013 and RH3002-014 as they read at d6096ba.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | `ParsesAsWrittenWithoutParentheses`, the `InsufficientExecutionStackException` catch: it no longer keeps a pair just because of its position. It keeps the pair (returns `false`) only when `StartsElementAsSpreadOrWithElement` or `KeepsQueryFromTakingInInto` holds. Any other pair keeps the guards' decision, as on `main`. Its summary and `<returns>` are rewritten to match (FC-031). | RH3002-013, RH3002-014 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002ReadingChangeUtilities.cs` (new, `internal static`) | `StartsElementAsSpreadOrWithElement`: the token before `(` is the `[` or a `,` of a `CollectionExpressionSyntax` (the old position check), **and** the first token of the content, after `GetUnparenthesizedExpression`, is `..`, or is the identifier `with` followed by `(`. `KeepsQueryFromTakingInInto`: the token after `)` is an `into` whose parent is `QueryContinuationSyntax` or `JoinIntoClauseSyntax` (the old position check), **and** the content, after `GetUnparenthesizedExpression`, is a query or ends in one. The walk follows only the four arms RH3002-014 lists: binary right operand, conditional `WhenFalse`, assignment right side, lambda `ExpressionBody`. A pair along the spine ends the walk, because its `)` closes the query. | RH3002-013, RH3002-014 |

Cost: both checks are syntactic, and each runs only for a pair whose re-parse was refused.
- First, an O(1) token-position test.
- Then, only at an element start, `GetFirstToken()` down the content's left spine.
- Or, only in front of `into`, an iterative walk down the content's right spine.

Neither walk recurses, so a deeply nested content cannot overflow the stack inside the catch. Neither walks up the tree. That upward walk was the quadratic shape that round 13 had to remove.

## Policy owners
- `rg -n "InsufficientExecutionStackException" src`: the catch in `ParsesAsWrittenWithoutParentheses` is the only one in the analyzers. The formatter and Core hits are their own stack guards.
- `rg -n "QueryExpressionSyntax|WhenFalse" src`: `RH3002TypeArgumentListUtilities.GetTrailingOperand` and `IsSafeAssignmentTarget` also walk a right spine. They serve other decisions (a joining `>`, a following assignment operator) and follow more arms (prefix, cast, await, throw, range, pattern). RH3002-014 names exactly four arms, so reusing either walk would widen the kept set beyond the spec. The new walk has the spec's arms only.
- `rg -n "DotDotToken|\"with\"" src/Reihitsu.Analyzer src/Reihitsu.Core`: no other owner of the "element starts with `..` or `with (`" reading.
- The parse-safety decision keeps one owner (decision 11). The re-parse decides whenever it runs. The two new methods are read only where it is refused, and they state the two requirements' own conditions, not a position.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`: 2 files changed, 148 insertions(+), 8 deletions(-).
- This round: 94 insertions(+), 6 deletions(-).
- New type: `RH3002ReadingChangeUtilities`, an `internal static` class used only by RH3002, like `RH3002OperatorSpanUtilities` and `RH3002TypeArgumentListUtilities`. Neither of those is named under a spec's `Code owners`, so this one is not either. See *Disputed tests or scope*.

## Deleted special cases
_N/A._

## Tests run
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: Passed 549, Failed 0, of 549. This includes `…AnalysisCostTests` and the deep-chain tests of `…AmbiguousShapeTests`.
- `DOTNET_TieredCompilation=0 scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~DeepStatementTests"`: Passed 30, Failed 0.
- `scripts/test.sh --project analyzer` (Release): Passed 15401, Failed 0, of 15401.
- `scripts/test.sh --project architecture`: Passed 282, Failed 0.
- `scripts/format.sh` on both changed files: it formatted the new file, and the result is committed.

## Disputed tests or scope
- **New type (scope).** I first put the two checks into the analyzer class. That pushed the class to 541 lines of code, over the repository's 500-line RH2111 limit (Debug build warning). Inline, the code cannot be made 41 lines shorter without losing readability, so I moved both checks into `RH3002ReadingChangeUtilities`. This follows the existing pattern of rule-private RH3002 utility classes. It adds no public member and no dependency, and it has no other consumer. The alternative is to keep the checks in the analyzer and let the cleaner split the class some other way. The lead decides.

## Architecture findings
_None._ The fallback no longer states the decision by position. It reads the same content conditions that RH3002-013 and RH3002-014 state. Those conditions agree with the re-parse at ordinary depth: every `DataRow(2)` cell passes, and so does its `DataRow(100000)` twin.

## Follow-up candidates
_None._
