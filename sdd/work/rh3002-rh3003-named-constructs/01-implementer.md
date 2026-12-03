Role: implementer
Commit: ee9060c
Verdict: tests pass

CI repair for `RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.ParenthesesAroundTheOperandAtTheDeepEndOfABinaryChainAreReported` (30 s bound, 20000-operand `+` chain). No test changed. What RH3002 reports is unchanged (equivalence check below).

## Where the time went

Sampled with `dotnet-trace` on a stand-alone harness (outside the repository) that runs `CompilationWithAnalyzers` with RH3002 on the test's input. On the analysis thread, nearly all the time was in `SyntaxNavigator.GetFirstToken`, called from two loops that walk up the ancestors of the pair while each ancestor's first token is the pair's `(`:

- `OpensDeclarationPosition` (analyzer): `node.GetFirstToken() == openParenToken` on every level;
- `RH3002TypeArgumentListUtilities.WouldJoinTypeArgumentListAcrossOperands`: `parent.GetFirstToken() != openParenToken` on every level.

The `(a)` stands at the leftmost leaf of a left-deep chain of 20000 binary expressions. Each `GetFirstToken` walks down the whole left spine, so the walk up took time quadratic in the depth. Re-parsing in `ParsesAsWrittenWithoutParentheses` took under 1 % of the time.

## Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | New `internal static StartsWithToken(node, token, previousToken)`: a token with a width is a node's `GetFirstToken()` exactly when the token `GetPreviousToken()` returns for it (same default navigation flags) is the default token or lies outside the node's full span. This is a constant-time check. A token without a width falls back to `GetFirstToken() == token`. `OpensDeclarationPosition` computes the previous token once and uses the helper in its loop condition | Performance only. Keeps the bounded tests of RH3002-001 passing |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002TypeArgumentListUtilities.cs` | `WouldJoinTypeArgumentListAcrossOperands` computes the previous token once and uses the helper instead of `parent.GetFirstToken() != openParenToken` | Performance only |

The helper lives in the analyzer class, not the utilities class, because adding it to `RH3002TypeArgumentListUtilities` pushed that type to 502 lines and raised RH2111 (limit 500).

Equivalence: a throw-away harness compared `node.GetFirstToken() == token` with `StartsWithToken(node, token, token.GetPreviousToken())` for every token (directive trivia included, `descendIntoTrivia: true`) and every ancestor. The corpus was every `.cs` file under `src/` and `tests/Reihitsu.Analyzer.Test/Clarity/`, plus three randomly truncated copies of each file to produce missing and zero-width tokens. Result: 14 201 439 + 1 622 313 checks, 0 mismatches.

## Measurements
Harness, Release build of the harness against the Debug analyzer, test input, two runs each (first includes JIT):

| Input | Before (1edfee5) | After (ee9060c) | `origin/main` analyzer |
|---|---|---|---|
| `+` chain, 5000 operands | 1356 / 790 ms | 619 / 101 ms | – |
| `+` chain, 10000 operands | 3875 / 2770 ms | 718 / 142 ms | – |
| `+` chain, 20000 operands | 11680 / 11275 ms | 822 / 130 ms | 5700 / 5050 ms, no diagnostic |
| `else if` chain, 20000 branches | 1277 / 348 ms | 1088 / 308 ms | 1092 / 366 ms |

The two bounded tests together took 11 s of test duration before the change and 900 ms after.

## Policy owners
`rg -n "GetFirstToken\(\) (==|!=)" src`: the two RH3002 loops changed here. Other owners of a first-token comparison: `CasingRenameSafetyUtilities`, `CommentPositionUtilities`, `DocumentationCommentUtilities`, `BlankLineCodeFixUtilities`, `ListElementInteriorJoinRewriter`, `PrecheckPhase.RegionInsideMember` (an ancestor walk), `RH5204`, and `RH5036`. None of them is a shared helper RH3002 could reuse, so none was changed. The one remaining comparison in RH3002 (`GetDeclarationEnd`) is a single call, not a loop.

## Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 372 insertions(+), 54 deletions(-). This round: 2 files, 27 insertions(+), 2 deletions(-). One new internal method, no new type.

## Deleted special cases
_N/A._

## Tests run
- `scripts/test.sh --no-build --configuration Debug --project analyzer --filter "FullyQualifiedName~DeepEndOfABinaryChain|FullyQualifiedName~DeepElseIfChain"`: Passed 2 of 2, duration 900 ms (11 s before)
- `scripts/test.sh --no-build --configuration Debug --project analyzer --filter "FullyQualifiedName~Clarity.RH3002|FullyQualifiedName~Clarity.RH3003"`: Passed 475 of 475
- `scripts/test.sh --no-build --configuration Debug --project analyzer`: Passed 13302 of 13302
- `scripts/format.sh` on both changed files: formatted 0 of 2

## Disputed tests or scope
_None._

## Architecture findings
_None._

## Follow-up candidates
_None._
