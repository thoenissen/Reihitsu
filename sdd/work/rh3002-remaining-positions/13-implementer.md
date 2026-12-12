Role: implementer
Commit: 0c42dea
Verdict: test disputed

Repair round 1, audit 10 finding 1 (decisions 12 and 15; RH3002-013 and RH3002-014, stack-depth paragraphs). My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond "make the failing tests pass, following the spec". The code now follows the spec. Three of the new deep-statement tests still fail under a full project run. They do not reach the condition they test; see *Disputed tests or scope*.

## Changes

| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | `ParsesAsWrittenWithoutParentheses`: the `InsufficientExecutionStackException` catch no longer returns `true` unconditionally. It returns `false` (keeps the pair) in two cases. The first is when the token before `(` is the `[` or a `,` of a `CollectionExpressionSyntax`, so the pair starts an element. The second is when the token after `)` is an `into` whose parent is `QueryContinuationSyntax` or `JoinIntoClauseSyntax`. Both are O(1) token checks. An earlier version walked up through `GetFirstToken()`, which was quadratic on a 100 000-operand chain and timed out `ParenthesesAroundTheOperandAtTheDeepEndOfALongerBinaryChainAreReported`, so I replaced it. | RH3002-013, RH3002-014 |
| same | XML summary and `<returns>` of `ParsesAsWrittenWithoutParentheses` now describe the two kept positions (FC-031). | — |

Every other refused pair still gets the guards' decision, so `ParenthesesAtDeepEndOfBinaryChainAreReported` and its siblings keep their outputs (decision 12).

## Policy owners

- `rg -n "InsufficientExecutionStackException" src`: the only catch in the analyzers is this one. The formatter and Core hits are other components' own stack guards.
- The parse-safety decision keeps a single owner, `ParsesAsWrittenWithoutParentheses` (decision 11). The new check lives only in its refusal branch, so no second owner was added.

## Production diff size

- `git diff --shortstat origin/main...HEAD -- src`: 1 file changed, 60 insertions(+), 8 deletions(-).
- This round: 10 insertions(+), 3 deletions(-).
- No new type or member. I wrote the check inline so the class stays under RH2111's 500-line limit; two helper methods put it at 511 lines. Debug build: 0 warnings, 0 errors.

## Deleted special cases

_N/A._

## Tests run

- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"`: Passed 528, Failed 0.
- `scripts/test.sh --configuration Debug --project analyzer`, run twice: Failed 3, Passed 15377, Total 15380. All three failures are disputed below.
- `DOTNET_TieredCompilation=0 scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~DeepStatementTests"`: Failed 3, Passed 6. This reproduces the same three failures deterministically.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282, Failed 0.
- `scripts/format.sh` on the changed file: 0 of 1 file(s) formatted.

## Disputed tests or scope

**`RH3002StatementMustNotUseUnnecessaryParenthesesDeepStatementTests`: `PairAtTheStartOfAnElementIsNotReportedInADeepStatementWhateverItsContent`, `PairInFrontOfIntoIsNotReportedInADeepStatementWhateverItsContent`, `PairThatDoesNotStartAnElementIsReportedInADeepStatement`**

- **What they assert:** at `ChainLength = 20000`, the pairs that RH3002-013 and RH3002-014's stack-depth paragraphs keep are not reported: `[(a), (a + b), (a).ToString()]`, `select (p + 1) into`, `join … equals (q) into`, and the outer `((a))`.
- **What the spec says:** those paragraphs apply only "where the analyzer cannot read the code without a pair because the code around it is nested more deeply than its stack allows". When the re-parse does run, RH3002-001 and RH3002-002 require these pairs to be reported, because their removal keeps parse and meaning. `PairsAtTheStartOfAnElementAndInFrontOfIntoAreReportedInAShallowStatement` pins that side.
- **Why they disagree:** whether 20 000 operands exhaust the stack depends on the JIT tier.
  - A focused run executes mostly tier-0 code, whose frames are larger. Roslyn's stack guard throws, the refusal applies, and the tests pass.
  - In a full project run, and with `DOTNET_TieredCompilation=0`, the optimized frames are smaller. The re-parse completes, no refusal happens, and the pairs are reported, correctly by RH3002-001: actual `RH3002 (a) | RH3002 (a + b) | RH3002 (a)`, `RH3002 (p + 1) | RH3002 (q)`, and `… | RH3002 ((a)) | …`.
  - The other six tests of the class pass either way, because the re-parse itself keeps or reports their pairs.
  - Making the three pass at 20 000 would mean keeping these pairs even when the re-parse succeeds. That would contradict RH3002-001 and the shallow test.
- **Probe:** I temporarily set `ChainLength = 100000`, the depth `ParenthesesAroundTheOperandAtTheDeepEndOfALongerBinaryChainAreReported` already uses, and ran it with `DOTNET_TieredCompilation=0`. All 9 tests passed in about 3 s. I reverted the edit before committing.
- **Suggested routing:** test implementer. Make the chain deep enough that the refusal fires with optimized code too (100 000 operands is shown to do so), so the tests reach the condition they pin.

## Architecture findings

_None._

## Follow-up candidates

_None._
