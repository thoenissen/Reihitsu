Role: auditor
Commit: 77445baad5126b7d55da12cda6a9774cc75e356d
Verdict: findings

Prompt check: the prompt named the issue, slug, lane, repair round, the audited SHA, the `origin/main` SHA, and the task (audit the repair, including whether moving the between-operators check into `OnSyntaxTree` is equivalent and what it costs). It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta against `5211b97` (the first audit, `07-auditor.md`). Head `77445ba`, checkout clean on `claude/happy-ride-yxw4x8`. `origin/main` is `5b674b5`, as the prompt says and as `git ls-remote` confirms, and it is an ancestor of head. The delta matches the handovers: `RH3002OperatorSpanUtilities.cs` and `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` (implementer, `770b1a2`), three tests in `…BetweenOperatorsTests.cs` (test implementer, `16aeba9`), and `sdd/work/`. The spec, the change doc, and the rule page are unchanged, so scope did not grow. `scripts/lane-check.sh behavior-change` confirmed the lane.

The evidence was gathered outside the repository, under `/tmp/aud9/`:
- `head/`, `prev/`: `git archive` of `77445ba` and `5211b97`. `/tmp/aud/base` is the first audit's archive of `5b674b5`.
- `{h,hp,hb}/dump.cs` list the RH3002 and AD0001 diagnostics of each file, built against head, the previous head, and base.
- `{h,hp,hb}/t2.cs` time one analyzer run (the first audit's `time.cs`, with 2 runs instead of 3; the second run is reported).
- The corpus has 2040 files: 673 sources extracted from the RH3002 test files (markup stripped), 400 random files from `scripts/gen.py` (nested `<`, `>` followed by `(`, `[`, `^`, `&`, tuples, argument lists, lambdas, collection expressions, element access, `??`, and parentheses), the first audit's `fx/` and `fx2/`, and every `.cs` file under `src/`.
- Performance fixtures are in `/tmp/aud9/perf/` and `/tmp/aud/perf/`.

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every member it listed (width of one span) is now linear and matches base. Each timing is head vs base: `t2000` 174 vs 132 ms, `p1_init` (5000 × `(a)`) 974 vs 1036 ms, `i1000` 91 vs 91 ms. New width fixtures: 2000 pairs between the operators of one argument list take 72 ms at head, 4356 ms at the previous head, and 4361 ms at base. 2000 tuple elements between the operators take 21, 4977, and 19297 ms. The pre-seeded decision now also spares the other guards. The depth axis, which #1 did not name, still fails: see #5. |
| 2 | closed | The three new tests put the pair inside a tuple between the operators of a local-declaration statement, a `return` statement, and an expression-bodied method. Traced at head: under the mutation `(opener != default)`, no ancestor reaches the holder span. The tuple's own span holds no operator, and the block's or class's `{` span skips the holder. So all three report `(a)` and `(b)`, which is the 3-failure result the test implementer measured at `37be3a1`. The condition is unchanged apart from the removed disjunct (#3). |
| 3 | closed | The `node.Parent == null` disjunct is removed, and the method summary gives the reason (the root's own span holds only usings, attribute lists, and holders). |
| 4 | closed | The class summary now names the span and both readers. |

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 5 | medium | `RH3002OperatorSpanUtilities.StandsBetweenJoiningOperators`: the walk `parenthesizedExpression.Ancestors(ascendOutOfTrivia: false)` and the `Parent?.FirstAncestorOrSelf<ParenthesizedExpressionSyntax>` lookup. Called for every pair of the tree from `GetPairsBetweenJoiningOperators` in `OnSyntaxTree`. | — (check 7, a performance trap on a hot path); FC-031 for the summary | #1 | PR-introduced | **Analyzer time is quadratic in the depth of the expression above the pairs.** Every pair walks every ancestor up to the root. The two caches make each step cheap, but they do not shorten the walk. The class has one axis: how many non-bracket, non-holder ancestors stand above each pair. Members measured (head vs base, one tree, 0 diagnostics each, so the parse check is not involved): a left-nested binary chain `return ((int)a) + ((int)a) + …;` takes 216 vs 11 ms at 2000 terms, 821 vs 25 ms at 5000, and 3248 vs 67 ms at 10000 (×2 terms gives ×4 time). `return (a + b) * (a + b) * …;` takes 768 vs 131 ms at 5000 and 3237 vs 358 ms at 10000. A fluent chain `x.Add(((int)a)).Add(…)…` with 5000 calls takes 1802 vs 40 ms. A conditional chain `c ? ((int)a) : c ? … : 0` with 5000 arms takes 878 vs 38 ms. String concatenation chains are the same member. At depth 1000 the extra cost is tens of milliseconds. The repair made the cast-chain member worse: the previous head checked only the pairs that got past `IsUnnecessary`'s early `return false` (cast, lambda, and switch contents), so `castchain10000` took 42 ms there. The repair made the necessary-pair member much better: `sumchain10000` took 67685 ms at the previous head, so the first audit's enumeration missed this axis. The member that holds is a pair under a shallow chain: width in one span, measured under #1. The new method summary of `GetPairsBetweenJoiningOperators` says the cost "is linear in the size of the tree rather than in the number of pairs times the size of their spans". That is not true along this axis. | Bound each pair's walk by the number of bracket and holder ancestors, not by expression depth. For example, memoize for each node the nearest ancestor that owns a bracket or is a span holder, and do the same for the nearest enclosing parenthesized expression. Or make one top-down pass that carries the open spans. Then correct the summary's cost claim. This repeats #1's class, so the lead decides under *Architecture findings*. The owner re-derives the fix. |
| 6 | low | `RH3002OperatorSpanUtilities.GetOwnBrackets` (the kind filter) next to `GetEnclosingOpeningBracket` and `PushNodesOfSpan` | FC-015 | – | PR-introduced | **A third inline statement of the bracket-kind set.** The filter `( [ { ) ] }` in `GetOwnBrackets` has to stay a superset of the kinds `GetEnclosingOpeningBracket` reacts to. Otherwise the cached path and the operator path (`GetInnermostOpeningBracket`, which passes `node.ChildTokens()`) find different openers for the same node. The three sets match today, so parity holds and nothing breaks. On `main` the set was already stated twice (`PushNodesOfSpan`, `GetEnclosingOpeningBracket`). | One pair of predicates, opening bracket and closing bracket, used by all three places. |

#5 changes compiled behavior (cost), and #6 is code, so the verdict is `findings`. #5 repeats #1's class, so it goes to the lead as an architecture signal (`findings.md`, *A repeated class is an architecture signal*), not as an ordinary repair item.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Between check moved from the end of `IsUnnecessary`'s guard chain to seeding `decisions` as `false` in `OnSyntaxTree` | The same pairs. `GetPairsBetweenJoiningOperators` gets every `ParenthesizedExpressionSyntax` of the tree, trivia included, which is exactly the list `OnSyntaxTree` visits. Every pair `ShouldReport` can be asked about (through `GetTokensWithoutParentheses`, `IsPrimaryContent`, `IsSafeAssignmentTarget`, and `RH3002TypeArgumentListUtilities:126`) is a node of that tree, so it is in the list. | `ShouldReport` → `IsUnnecessary` | Equivalent. Every path of `IsUnnecessary` before the guard chain, and the chain itself, returns `false`. So at the previous head `IsUnnecessary(p)` was `false` for every between pair, as the seed now is. `ShouldReport` memoizes a pure value, and there is no in-progress marker or cycle, so the order of evaluation does not matter. `rg` shows no other caller: the code fix passes `null` to `GetTokensWithoutParentheses` and never calls `ShouldReport`. Differential run of 2040 files: the RH3002 and AD0001 diagnostics at head are identical to the previous head's. The same corpus differs from base in 172 of the 400 random files (14769 vs 15077 diagnostics), so the check fires throughout the corpus. | holds |
| `HasJoiningOperatorsAround` on cached positions | `LatestJoiningGreaterThan > position`, and the first `<` at or after `enclosingOpener + 1` is before `position` (binary search) | The previous loop: exists a joining `>` after `position`, and exists a `<` in `(enclosingOpener, position)` | Equivalent. Operator positions are distinct, and `enclosingOpener` of -1 searches from 0. | holds |
| `GetEnclosingOpeningBracket` on `GetOwnBrackets` instead of `ChildTokens()` | Only the six bracket kinds | `GetInnermostOpeningBracket` (operator path, still `ChildTokens()`) | Equivalent. Non-bracket tokens change no state, and the `SpanStart >= position` break only skips later tokens, which are all after `position`. The filter must stay in step with the kinds the method reacts to (#6). | holds |
| Span cache key `(BracketOwner, Opener)` | A holder's own span is keyed by `(holder, default)`, and a bracket span by `(owner, opener token)` | `GetRelationalOperatorsOfSpan(bracketOwner, opener)` | One key per span enumeration, and the root key is never asked for (#3). Each node is visited in one span scan, because the scan stops at nested brackets and holders, so the scans together are linear. | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Bracket kinds `( [ {` / `) ] }` for spans | `RH3002OperatorSpanUtilities`: `PushNodesOfSpan` (lines 271–275), `GetEnclosingOpeningBracket` (358–362), and new `GetOwnBrackets` (383–388). `RH3002TypeArgumentListUtilities.cs:481` decides type-argument-list followers, which is unrelated. | three statements in one class (#6) |
| Between check | `RH3002OperatorSpanUtilities.StandsBetweenJoiningOperators` (now private), reached only through `GetPairsBetweenJoiningOperators` from `OnSyntaxTree` | single owner; `IsUnnecessary` no longer holds a call |
| Joining follower, holder kinds, span enumerator | Unchanged from `07-auditor.md`: `IsFollowedByJoiningToken`, `IsSpanHolder`, `GetRelationalOperatorsOfSpan` | single owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `TupleElementsBetweenLessThanAndGreaterThanInLocalVariableInitializerAreNotReported` | No RH3002 diagnostic on `var x = u < ((a), (b)) > (w ?? u);`, and the input compiles | `(a)` or `(b)` reported. They are, under the holder-branch mutation. | `Verify(source)` | adequate |
| `TupleElementsBetweenLessThanAndGreaterThanInReturnStatementAreNotReported` | The same for `return …;` | The same | `Verify(source)` | adequate |
| `TupleElementsBetweenLessThanAndGreaterThanInExpressionBodyAreNotReported` | The same for a method's `=> …;` | The same | `Verify(source)` | adequate |

The other side of the boundary (pairs at a holder-level span in front of the `<` or behind the `>` are reported) is held by the existing statement-level operand tests named in `07-auditor.md`. No expected value changed. The new tests assert "not reported", which maintainer answer 1A covers (check 10).

## Failure classes dismissed
The repair changes no reported pair: the differential run is identical, so the dismissals of `07-auditor.md` for behavior still hold. FC-003, FC-004–FC-007, FC-009–FC-014, FC-019–FC-026, FC-028–FC-030, FC-032–FC-044, and the matrices: unchanged evidence, reused. Only the classes the repair moves are re-checked:
- FC-001, FC-002: the inspected span and the qualifiers (between, same span, shielded by an enclosing pair, directive condition) are unchanged; only the evaluation is cached (Guard scope).
- FC-008: the decisions are identical to the previous head's, so Fix All sets are too.
- FC-016, FC-027 (*Parents of the handled node*): the new tests cover three holder parents. An accessor body, a field initializer, and an attribute argument reach the same `IsSpanHolder` disjunct (`AccessorDeclarationSyntax`, `MemberDeclarationSyntax`, `AttributeSyntax`), traced.
- FC-017: the new tests are as strong as the guarantee (Assertion adequacy).
- FC-031: the summaries of `ShouldReport`, `OnSyntaxTree`, `StandsBetweenJoiningOperators`, `HasJoiningOperatorsAround`, `GetOperatorPositionsOfSpan`, `GetEnclosingOpeningBracket`, `GetOwnBrackets`, and the guard-chain comment describe the new code. The exception is the cost claim of `GetPairsBetweenJoiningOperators` (#5).

## Architecture findings
#5 repeats #1's class: the cost of the between check grows faster than the tree, in one component (`StandsBetweenJoiningOperators`). It has none of the structural causes `findings.md` lists, since no decision has two owners and nothing is predicted or stated twice. It is an architecture finding only by being a repeat, so the lead decides it under *Architecture findings*. Refusing the class does not fit a cost defect; the narrow fix is the one in #5's suggested change.

## Hints
- `ShouldReport` now depends on a precondition its signature does not enforce: `decisions` has to be seeded from `GetPairsBetweenJoiningOperators`. A future caller that passes a fresh dictionary would silently lose RH3002-004's second paragraph. The summary of `ShouldReport` says this, and today every dictionary comes from `OnSyntaxTree`.
- The `OnSyntaxTree` summary has one line of about 160 characters (`…kept, with one scan of each span for all of them. The pairs are visited innermost first, …`), where the neighboring lines wrap at about 120. This is cosmetic.
- Some pairs that other guards found expensive now skip those guards: 2000 arguments between the operators drop from 4.4 s at base to 72 ms.

## Follow-up candidates
- Unchanged from `00-lead.md`: the quadratic parse check of RH3002 (`ParsesAsWrittenWithoutParentheses`). It dominates `chain2000` (2000 reported `(a)` operands: 14.1 s at head, 13.4 s at base), `stmts2000`, and `p2_args`, the same at head and base. Its structural cause is none.
