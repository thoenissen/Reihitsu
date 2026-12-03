Role: auditor
Commit: f2461aa2de3893e9084397e4acda7315af860f50
Verdict: findings

One issue, thoenissen/Reihitsu#1278. This audit covers the CI repair only. My prompt gave the head, the base, the branch, the build state, and the scope. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head `f2461aa`, base `origin/main` `2cd52bd`. The checkout is the head, the working tree is clean, the base is merged (`git merge-base --is-ancestor`), and the local `origin/main` matches the SHA in my prompt. `scripts/lane-check.sh behavior-change` confirms the lane.
- This is the repair delta against the last audited head `6c35694` (audit 24, verdict pass). Between `6c35694` and `1edfee5`, only the run note and `sdd/work/` changed. `git diff 1edfee5 HEAD` holds the two production files, plus handovers 00 to 02. It matches the implementer's handover:
  - the new `internal static StartsWithToken` in the analyzer class;
  - its use in `OpensDeclarationPosition`;
  - its use in `RH3002TypeArgumentListUtilities.WouldJoinTypeArgumentListAcrossOperands`.
  No test, spec, change doc, or rule page changed. Scope did not grow.
- I took the evidence below from two throwaway worktrees outside the repository, both since removed: one of the head and one of `origin/main`. Each held a probe test class that times `CompilationWithAnalyzers` with RH3002 alone, in a Debug build. I ran it with `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~ProbeAud03"`.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Closed in audit 2. The repair touches neither the type-argument-list span nor its tests. |
| 2 | closed | Closed in audit 2. Unchanged. |
| 3 | closed | Closed in audit 24. `GetSpanHolder`, `GetInnermostOpeningBracket`, and `HasJoiningOperator` are unchanged. The repair changes only the loop's exit test in `WouldJoinTypeArgumentListAcrossOperands`, and that test is equivalent to the old one (Guard scope). |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 4 | medium | `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs`, `ParenthesesAroundTheOperandAtTheDeepEndOfABinaryChainAreReported` | FC-017 | – | PR-introduced | The repair claims that the first-token checks are linear in the chain depth. The only test of that shape cannot falsify a return to quadratic time. With the quadratic loops, the 20000-operand chain took 11.3 s locally. That is under the 30 s bound, so the test passed in the implementer's and the validator's runs and failed only under CI coverage instrumentation. Undoing `StartsWithToken` would again pass every local run. `AssertAnalyzedWithinBoundAsync` says itself that its bound guards only against exponential growth. The right-end shape already has a five-times-deeper twin (`ParenthesesAtDeepEndOfLongerBinaryChainAreReported`) for exactly this purpose, but the left-end operand shape has none. Measured at the head, with a 100000-operand `var s = (a) + a + … ;`: 329 ms, one RH3002. The `origin/main` analyzer took 137 s on the same input. Quadratic loops would take about 25 × 11 s. | Add a 100000-operand twin of the left-end test, the same way the right-end shape has one. Optionally, reword the helper's summary so it names what the deeper twins guard. |
| 5 | low | `RH3002TypeArgumentListUtilities.WouldJoinTypeArgumentListAcrossOperands` (the loop the repair changed), through `HasJoiningOperator` | FC-016 | – | PR-introduced | The repair made only the loop's exit test constant. At every `<` level of the walk, the loop still calls `HasJoiningOperator`. That call runs `GetSpanHolder` (an ancestor walk) and `DescendantNodesAndSelf()` over the whole span holder. So a pair at the deep end of a `<` chain still costs time quadratic in the depth. Example: `var s = (a) < a < a < … ;` with 2000 operands took 2.2 s at the head (390 ms on `origin/main`), and with 10000 operands 47.5 s (3.4 s on `origin/main`). That is worse than the 20000-operand `+` chain that failed CI. The input is rare: `a < b < c` does not compile with built-in operators (CS0019), and only user-defined comparison operators that return a comparable type make such a chain compile. No test needs it. | Refuse the class cheaply, or decide the `<` levels of one chain once. In a left-deep chain, every `>` behind a higher `<` of the same span also stands behind the innermost `<`, so once the innermost `<` level has no joining `>`, the higher levels cannot have one either. Let the owner re-derive this. Filing a follow-up is equally acceptable for a non-compiling input. |

### Class enumeration for the repaired defect (check 3)

The defect: the walk up the ancestors of a pair whose `(` starts them does work per level that is not constant, so the analysis time is quadratic in the chain depth. The axes are which per-level work is done, the chain operator, and where the pair stands. I measured every cell at the head except the last two, which I traced:

| Cell | Observed at the head | Verdict |
|---|---|---|
| `(a) + a + …` (left-deep `+`), 20000 / 100000 | 725 ms / 329 ms, one RH3002 (`origin/main`: 6.2 s / 137 s, no diagnostic) | holds |
| `(a).ToString();` in front of the same statement (statement-start `OpensDeclarationPosition`), 20000 / 100000 | 250 ms / 295 ms, both pairs reported | holds |
| `(a).GetHashCode().GetHashCode()…` (member and invocation chain), 2000 / 10000 | 29 ms / 61 ms | holds |
| `(a) < a < …` (`HasJoiningOperator` per level), 2000 / 10000 | 2.2 s / 47.5 s | fails: finding #5 |
| `(a) > a > …` | traced: `IsFollowedByJoiningToken` is false behind each `>` (an identifier follows), so `HasJoiningOperator` is never reached | holds |
| The pair at the right end of a chain (`F((a)) + …`) | covered by the existing 20000 and 100000 tests; the walk stops at the first level | holds |
| `WouldLeaveCast` | traced: its per-level work is constant on ancestors that are not parenthesized expressions | holds |

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| The ancestor's first token is the pair's `(` (`StartsWithToken`, used by both loops) | Whether the start of `openParenToken.GetPreviousToken()` lies in the ancestor's full span, or there is no previous token; a `(` of zero width falls back to `GetFirstToken() == token` | `SyntaxNode.GetFirstToken()` with its default flags, the predicate both loops used before | Both use the same default flags, so neither sees zero-width, skipped, directive, or documentation-comment tokens. A token with width is the first token exactly when no such token of the node precedes it, and that holds exactly when the previous such token lies outside the node. Every ancestor contains the `(`, which the parameter documents. A previous token outside the node ends before the node's full span begins, because the node's leading trivia follows that token's trailing trivia. I traced a pair inside `#if` directive trivia (`descendIntoTrivia: true`): the previous token is `if`, inside the directive. Missing tokens in front of the node are skipped on both sides. The implementer's harness found 0 mismatches in about 15.8 million checks, including truncated files. | agree |
| The loop bounds | `OpensDeclarationPosition` still stops at `null`. `WouldJoin…` still stops at the first parent that is not an `ExpressionSyntax`, or that the `(` does not start. | Pre-repair loops | Unchanged | agree |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| "Does this token start this node" | `rg -n "GetFirstToken\(\) (==\|!=)" src` finds one-off comparisons in `DocumentationCommentUtilities:308`, `BlankLineCodeFixUtilities:184/388/403`, `CasingRenameSafetyUtilities:659`, `CommentPositionUtilities:105/315`, `ListElementInteriorJoinRewriter:117`, `PrecheckPhase.RegionInsideMember:80`, `RH5204:184`, and `RH5036:46`, plus the fallback inside `StartsWithToken`. `StartsWithToken` is used only at `RH3002…Analyzer.cs:284` and `RH3002TypeArgumentListUtilities.cs:224`. | One owner within RH3002, and both RH3002 loops use it. The other comparisons belong to unrelated rules and are each a single call on their own decision, not a copy of this helper. `RH3002TypeArgumentListUtilities` already calls into the analyzer class at four other places, so the call direction is not new coupling. The reason for placing the helper there checks out: the repository `reihitsu.json` sets `maximumTypeLines` to 500 for RH2111. |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ParenthesesAroundTheOperandAtTheDeepEndOfABinaryChainAreReported` (unchanged, the CI failure) | Analysis of a pair at the deep left end of a 20000-operand chain finishes, and reports exactly one RH3002 and nothing else | Analysis takes more than 30 s, or the diagnostic list differs | `AssertAnalyzedWithinBoundAsync`: compares the exact list of diagnostic IDs, 30 s bound | The ID list is adequate. The time bound is weaker than the repair's guarantee: the quadratic version stays under it outside CI coverage (finding #4). |
| RH3002 and RH3003 tests (475), and the analyzer suite (13302) | What RH3002 reports is unchanged | Any changed diagnostic | Existing verifiers | Adequate for an equivalence-preserving change. The implementer ran them, and I did not re-run them. |

## Failure classes dismissed

- FC-001, FC-002: the new predicate decides exactly what the old one did (Guard scope). It neither narrows nor widens anything.
- FC-003: the boundary is whether the previous token lies inside or outside the node. Every RH3002 test where the walk continues or stops at a level exercises both sides, and the zero-width side keeps the old comparison.
- FC-004, FC-005, FC-019 to FC-021: no edit and no gap guard changed. The trivia flags of the two navigation calls agree (Guard scope).
- FC-006 to FC-009, FC-018, FC-030: the code fix and its replacement are unchanged.
- FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043: no formatter, code-fix, CLI, or precheck change.
- FC-015: see Policy ownership.
- FC-016: enumerated above. The `<` member fails (finding #5), and every other member holds.
- FC-022 to FC-027, FC-036: the set of reported pairs is unchanged.
- FC-031: the new summary describes the new check. It also states the precondition (the node contains the token) and the reason for the zero-width fallback. The summary of `OpensDeclarationPosition` does not name the comparison, and the inline comment in `WouldJoin…` ("Only an operand whose first token is the opening parenthesis…") still describes the code. The repair adds no `TODO`, no commented-out code, and no tracker number.
- FC-032: the CI repair re-ran the analyzer suite after the compiled change.
- FC-033 to FC-035: no new tests.
- FC-037: not a text-only claim.
- FC-044: nothing computed by the compiler is modelled. The helper reads Roslyn's own token navigation.

## Architecture findings

_None._ Both RH3002 loops share one helper. The remaining cost in finding #5 is local to one loop.

## Hints

- The `token.Span.IsEmpty` fallback in `StartsWithToken` cannot be reached from its two callers. The parser builds a `ParenthesizedExpressionSyntax` only behind a real `(`. The branch keeps the helper correct for its whole documented contract and costs one line, so it is not a finding.

## Follow-up candidates

- RH3002 analysis time grows faster than linearly with the number of reported pairs in a member, and in a file. For every pair the guards report, `ParsesAsWrittenWithoutParentheses` calls `root.ReplaceNodes`, and `RewriteParseUtilities.ParsesAsWritten` compares the trees down to the changed member and re-parses that member. The cost per pair therefore grows with the size of the member and of its containing type. All timings below are from one statement or member, at the head unless marked:
  - 1000 and 2000 reported operand pairs (`(a) + (a) + …`): 5.3 s and 15.5 s;
  - 5000 operand pairs: 116 s;
  - 2000 statements `s = (a);` in one member: 9.9 s at the head, 8.5 s on `origin/main`;
  - 2000 one-pair members in one class: 3.2 s on `origin/main`; 4000 pairs in 2000 members: 5.4 s at the head.

  The mechanism predates this PR. The PR exposes it to more pairs, because it reports operand pairs (`origin/main` reports none in the operand probes). The inputs need thousands of redundant pairs per member or type, so it is not a defect of the run. Structural cause: the parse check is per pair and its cost scales with the enclosing member and type, so it is not bounded by the pair.
