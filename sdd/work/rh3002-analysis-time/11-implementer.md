Role: implementer
Commit: see the commit that adds this handover (production change and handover in one commit)
Verdict: tests pass

Repair round 1. The prompt carried the auditor's suggested change for finding 1 and asked me to re-derive it. I did; the change below follows neither suggestion literally (reason under #2077).

## thoenissen/Reihitsu#2077

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | `IsFollowedByCastOperand` reads, for the `[` case, only the first and the last remaining token of the content, through `GetRemainingToken`, with two memo dictionaries that `GetPairsThatWouldLeaveCast` creates once per tree. It no longer builds a list of every token of the content. The summaries of both methods describe the new cost. | FC-046 (cost on the analyzer path, axis expression nesting depth), audit finding 1; FC-031 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002TypeArgumentListUtilities.cs` | New `internal static GetRemainingToken`: it returns the first or last token of a pair's content as `GetTokensWithoutParentheses(content, null)` would. It walks the first or last child down the content, passes a nested pair to its own content, and records the result for every pair it passed. A later pair stops at the first recorded nested pair. A private fallback, `GetRemainingTokensOneByOne`, handles a node without children, which a parsed tree does not contain. It reads each walked pair's own tokens, so the result stays exact. The class summary names the new reader. | same |

**Why I did not use the auditor's suggestions as written.** Reading only the first and last token without memoizing is still quadratic for this shape. Pair k's content begins with the k−1 opening parentheses of the pairs nested inside it, and its leftmost path is about 3k nodes long. Any reader that starts fresh at each pair, including `GetFirstToken`, walks that path again for every pair. Deciding `IsTypeShaped` first has the same problem: its lazy scan has to skip those leading parentheses before it reaches `a + …`. The memo makes each node on a leftmost or rightmost path walked once for all pairs above it. The walk is iterative because `parenthesizedExpressions` is in document order (outermost first), so a recursive walk would go as deep as the nesting.

**Equivalence.** A removed token is the opening or closing parenthesis of a `ParenthesizedExpressionSyntax`. The walk enters such a node only through its `Expression`, and it ends on a token whose parent is not a parenthesized expression, so it never returns a removed token. That token is the first or last token in document order of the content's tokens that remain. A missing token is a child in `ChildNodesAndTokens` and in `DescendantTokens` alike. The memo is a function of the node alone (decisions `null`), so sharing it across pairs is exact. The previous `tokens.Count > 0 && …` maps to the default token, whose `IsKind` is false.

### Policy owners
- `rg -n "GetTokensWithoutParentheses\(.*null\)" src --glob '*.cs'` finds `IsTypeShaped` (`RH3002TypeArgumentListUtilities.cs:102`) and the fallback (`:315`). The old list in `IsFollowedByCastOperand` is gone, and `GetRemainingToken` has no other copy.
- `rg -n "RemainingToken" src --glob '*.cs'` finds only the new reader and its one caller.
- Related but a different policy: `WouldDetachTypeArgumentList` walks back from the last token over the pairs that `ShouldReport` reports (decisions, not `null`). It decides a different thing and was left unchanged.

### Production diff size
- This round: `git diff --shortstat -- src` gives 2 files changed, 104 insertions(+), 9 deletions(-). It adds no new type. It adds one internal method (`GetRemainingToken`) and one private method.
- Run against `origin/main`: 3 files changed, 260 insertions(+), 213 deletions(-).

### Deleted special cases
_N/A._

### Tests run
- Before the change: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~NestedInEachOther"` gave `Failed: 1, Passed: 1`. The finding-1 cell failed with LF ratio 82.3 / 70.6, as handed over.
- After the change: `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~NestedInEachOther|FullyQualifiedName~KeptOperandPairsAlongOneAdditionChain"` gave `Passed: 3`. Ratios:
  - `…FollowedByAnElementAccess…`: LF 6.1 / 6.1, CRLF 6.4 / 6.3.
  - `…FollowedByAMemberAccess…`: LF 7.0 / 7.3, CRLF 8.9 / 7.4.
  - `KeptOperandPairsAlongOneAdditionChain…`: LF 18.7 / 10.9, CRLF 12.4 / 14.8. The test passes on the minimum of the two ratios. The processor ratio of 18.7 was one sample on a loaded machine, and 10 gave 11.3–13.2 on the same head before this round.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3002"`, five runs: three gave `Passed: 472`. Two gave `Failed: 1, Passed: 471`, both on `KeptPairsInNestedIfStatementsAreAnalyzedInLinearTime` in the test's own `Parse` step (see *Disputed tests or scope*).
- `scripts/test.sh --configuration Debug --project analyzer` (whole project) gave `Passed! - Failed: 0, Passed: 14600`. Every RH3002 diagnostic and code-fix test passes, so no reported diagnostic or fix output changed.
- `scripts/build.sh --configuration Debug`: Build succeeded with no warnings. The first version of this change raised RH2111 (type over 500 lines), RH2009 (complexity 20), S3358, and RH7110. Moving the reader into `RH3002TypeArgumentListUtilities`, splitting off the fallback, and ordering it among the private members removed all four.
- `scripts/format.sh` on both files changed nothing.

### Disputed tests or scope
- **Pre-existing intermittent failure, not this round:** `KeptPairsInNestedIfStatementsAreAnalyzedInLinearTime` (#2092 cell, from b2a08cd). It sometimes fails before any analysis runs, in `Parse` (`…AnalysisCostTests.cs:482`), with "The input must parse without a syntax error". The input nests 2000 `if` statements at base size 250 × 8, and Roslyn's parser likely reports a nesting-depth error when the test thread's stack runs short. The failure occurred in 2 of 5 runs with this change and in 1 of 4 runs with this change stashed (pre-repair head), so it predates this round and does not depend on production code. The fix belongs to the test implementer (for example a smaller nesting depth or a larger stack for the parse); I changed no test.
- The new `internal` method `GetRemainingToken` is in `RH3002TypeArgumentListUtilities` rather than private in the analyzer, which keeps the analyzer type under RH2111's 500-line limit. It has one consumer.

### Architecture findings
_None._

### Follow-up candidates
- `IsTypeShaped`, called by the pre-pass for every outermost pair followed by `(`, `!`, or `with`, still starts its lazy scan from scratch. For nested pairs whose content begins with many parenthesized pairs, it skips those leading parentheses once per pair, which is quadratic in principle. The auditor measured `(` / `!` / `with` followers as flat up to 3200. No test covers this, and this round did not change it. It is a possible further member of the D class if a cell shows it.

## thoenissen/Reihitsu#2092

### Changes
None in this round.

### Disputed tests or scope
See the `KeptPairsInNestedIfStatementsAreAnalyzedInLinearTime` note under #2077: it is this issue's test, and it fails intermittently in its input parse.

## thoenissen/Reihitsu#2093

### Changes
None in this round.
