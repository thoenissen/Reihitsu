Role: implementer
Commit: 2b6fafbee2cb50b8574fa3a2ac725dec929cebdc
Verdict: test disputed

Repair round 3, worklist item `00-lead.md` decision 3 (auditor finding #5). My prompt named the test to make pass and the constraints; I worked from the handovers and the spec (RH3002-004), not from the auditor's suggested change, and re-derived the invariant below myself.

The production repair is done: the scan is now linear, and the analysis of the test input dropped from about 65 s to about 0.2 s. The test still fails its bound in the full analyzer run, because about 95 % of the time it measures is Roslyn parsing the test's own input. See *Disputed tests or scope*.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002TypeArgumentListUtilities.cs` | `WouldJoinTypeArgumentListAcrossOperands` no longer scans the span on every `<` or `>` level of the walk. Every operator whose expression starts with the pair's `(` has the same span holder and the same innermost bracket pair. So the positions of the latest joining `>` and the earliest `<` of that span are collected once and compared with each level's operator position. The one level whose binary does not start with the `(` (the pair is its right operand) still collects its own span. `HasJoiningOperator` is removed. The level predicate moved to the new private `CanBracketTypeArgumentList` (RH2009: the loop's complexity was 17). | RH3002-004 (unchanged outcome), RH3002-002 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002OperatorSpanUtilities.cs` (new type) | Owns the span: `GetJoiningOperatorPositions` (new), `IsFollowedByJoiningToken`, `GetSpanHolder`, `GetInnermostOpeningBracket`, and `GetEnclosingOpeningBracket` (all three moved unchanged). The new method walks the bracket owner once with an explicit stack. It skips each subtree under another holder (statement, member or accessor declaration, attribute), and each child that another non-parenthesized node's own open bracket stands around. At the bracket owner, it keeps only the children that the span's own opener stands around. This is the old per-candidate `GetSpanHolder(...) == holder && GetInnermostOpeningBracket(...) == opener`, decided top-down. | same |

Why the levels share the span: every node from the pair up to the last level is an `ExpressionSyntax`, so no holder kind stands between them, and all levels share one holder. A node that starts with the pair's `(` holds the pair in its first child. So none of its own tokens precedes any operator inside that child, and `GetEnclosingOpeningBracket` finds nothing until the walk leaves those nodes. Above them, a node's own tokens before an operator are exactly its own tokens before the child that holds all levels, so every level gets the same opener and owner.

Why a new type: with the traversal inlined, `RH3002TypeArgumentListUtilities` grew to 537 lines of code (RH2111, limit 500 from `reihitsu.json`). Moving the span helpers out brings it back under the limit. See *Disputed tests or scope*.

Equivalence: a throwaway harness, kept outside the repository, compared the HEAD implementation of `WouldJoinTypeArgumentListAcrossOperands` with the new one (Debug build, called by reflection) on every `ParenthesizedExpressionSyntax`, trivia included. The inputs were:
- every `.cs` file under `src/` and `tests/`, plus two randomly truncated copies of each;
- the contents of the raw and interpolated test-source strings;
- 200 000 random nested expressions and 100 000 random left-deep chains of up to 30 operators (`<`, `>`, `+`, `&`, `^`, `==`). The operands are atoms, invocations, element accesses, lambdas with block bodies, and array initializers, placed in local declarations, arguments, attributes, accessors, `if` conditions, and indexers.

Result: 3 367 487 checks, 404 576 of them `true`, and 0 mismatches.

## Measurements
Release builds. HEAD = `c58a297`, built in a temporary worktree that has since been removed.

`WouldJoinTypeArgumentListAcrossOperands` alone, for the deep-end pair:

| Input | HEAD | After |
|---|---|---|
| `(a) < a < …`, 2000 / 10000 / 20000 operands | 435 ms / 14.1 s / 69.2 s | 6 ms / 10 ms / 17 ms |
| `(a) > (a) > …`, 2000 / 10000 (the same scan on `>` levels, which the auditor had not measured) | 679 ms / 20.4 s | 22 ms / 18 ms |
| `(a) + a + …`, 20000 | 4 ms | 4 ms |

The exact test input, `CSharpSyntaxTree.ParseText` and then `CompilationWithAnalyzers` with RH3002 on a thread-pool thread, as in `AssertAnalyzedWithinBoundAsync`. Two runs each:

| Input | Parse (Roslyn) | Analysis, HEAD | Analysis, after |
|---|---|---|---|
| test input, `a` operands, 20000 | 8.6–10.4 s | 61.9 / 68.4 s | 0.16 / 0.50 s |
| same with `1` operands, 20000 | 20–24 ms | 62.0 s | 0.17 s |
| `a` operands, 5000 | 0.5 s | 8.2 s | 4.6 s |
| `a` operands, 10000 | 2.0 s | 31.2 s | 18.2 s |

At 5000 and 10000 operands, the time left after the repair is the parse check in `ParsesAsWrittenWithoutParentheses`: re-parsing `a < a < …` without the pair took 4.7 s and 19.0 s when measured directly. At 20000 operands, `root.ReplaceNodes` hits Roslyn's stack guard, so the check is refused, as its summary describes, and the analysis stays fast.

## Policy owners
- `rg -n "GetSpanHolder|GetInnermostOpeningBracket|HasJoiningOperator|DescendantNodesAndSelf\(\)" src/Reihitsu.Analyzer/Rules/Clarity/` finds only `RH3002OperatorSpanUtilities`. "Same span" has one owner, and `HasJoiningOperator` no longer exists.
- `IsFollowedByJoiningToken` has one owner, now in `RH3002OperatorSpanUtilities`, and both callers (`WouldJoin…` and `CanCloseTypeArgumentList`) use it.

## Production diff size
- `git diff --shortstat origin/main...HEAD -- src`, before this round: 3 files changed, 398 insertions(+), 55 deletions(-).
- This round: 2 files changed, 239 insertions(+), 139 deletions(-). Most of it is the move of the four existing span helpers into the new file.
- New type: `RH3002OperatorSpanUtilities` (internal static).

## Deleted special cases
_N/A._

## Tests run
All runs are in Release unless noted.
- Before: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~DeepEndOfALessThanChain|FullyQualifiedName~DeepEndOfABinaryChain|FullyQualifiedName~DeepEndOfALongerBinaryChain"` gave `Failed: 1, Passed: 2`. The `<` test failed with "The analysis did not finish within the bound." after 30 s.
- After, run alone: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~DeepEndOfALessThanChain"` gave `Passed: 1`, Duration 11 s. Almost all of that time is Roslyn parsing the input.
- After, with the other deep-end tests: `--filter "FullyQualifiedName~DeepEnd"` gave `Passed: 5`.
- RH3002 and RH3003: `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Clarity.RH3002|FullyQualifiedName~Clarity.RH3003"` gave `Failed: 0, Passed: 477, Total: 477`.
- Whole analyzer project: `scripts/test.sh --project analyzer` gave `Failed: 1, Passed: 13303, Total: 13304`. The failure is `ParenthesesAroundTheOperandAtTheDeepEndOfALessThanChainAreReported` at 30 s, under the full suite's parallel load on 4 cores.
- `scripts/build.sh --configuration Debug` reports 0 warnings and 0 errors.
- `scripts/format.sh` on both files changed nothing.

## Disputed tests or scope
- **Test disputed: `ParenthesesAroundTheOperandAtTheDeepEndOfALessThanChainAreReported`** (`tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs`).
  - What it asserts: one RH3002 for `(a) < a < …` with 20000 `a` operands, with parsing and analysis inside a 30 s bound.
  - What it is meant to guard, per RH3002-002 and FC-016: the analyzer's time must grow linearly with the depth of the `<` chain.
  - Why the two disagree: `AssertAnalyzedWithinBoundAsync` runs `CSharpSyntaxTree.ParseText` inside the bound. Roslyn's parser takes 8.6–10.4 s on this input on its own, because its type-argument-list scan after each `identifier <` is superlinear. RH3002's analysis takes 0.16–0.5 s. Alone, the test passes in 11 s. In the full analyzer run, it failed the 30 s bound, so it fails under load for a reason no analyzer change can reach.
  - The same input with literal operands (`(a) < 1 < 1 < …`, 20000) has the same `<` chain shape for the guard. It parses in about 20 ms, and the analysis takes 62 s at HEAD versus 0.17 s after the repair, so it separates the two implementations by a factor of more than 300 without depending on the parser.
  - Smaller identifier chains (5000 or 10000) are no way out: there, the parse check re-parses `a < a < …`, which takes 4.6 s or 18.2 s after the repair, through the same Roslyn cost.
  - This goes to the test implementer. I changed no test.
- **Scope: new type `RH3002OperatorSpanUtilities`.** The linear traversal does not fit in `RH3002TypeArgumentListUtilities` under RH2111's 500-line limit. The new type takes the span helpers that only `WouldJoinTypeArgumentListAcrossOperands` and `CanCloseTypeArgumentList` use. It has no public members and no new dependency.
- **The `>` member of the same class** (`(a) > (a) > …`, where every `>` is followed by `(`) was quadratic through the same per-level scan: 20.4 s at 10000 operands in the function alone. The same change repairs it. No test covers it.

## Architecture findings
_None._

## Follow-up candidates
- The parse check in `ParsesAsWrittenWithoutParentheses` costs as much as Roslyn's parse of the rewritten text: 4.6 s for `(a) < a < …` at 5000 operands, and 18.2 s at 10000 operands, for a single reported pair. This is the mechanism behind decision 4's follow-up, here with a single pair, and it adds to that follow-up rather than forming a new one.
