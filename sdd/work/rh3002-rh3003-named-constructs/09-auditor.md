Role: auditor
Commit: ca8b178f93a6cc4652e0189e9c4ed5be2dc2c102
Verdict: pass

One issue, thoenissen/Reihitsu#1278. This audit covers repair round 3 only. My prompt gave the head, the base, the branch, the lane, the diff range, and the handovers to read. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- Head `ca8b178`, base `origin/main` `2cd52bd`. The checkout was the head when I started. `origin/main` matches the SHA in my prompt and is merged (`git merge-base --is-ancestor`). `scripts/lane-check.sh behavior-change` confirms the lane, and the new file `RH3002OperatorSpanUtilities.cs` is classified as production. While I worked, the validator committed `93f83a9` (`10-validator.md` only). No compiled file changed, so the audited tree is still `ca8b178`.
- This audit is the repair delta against `2e32ccd`, the handover of audit 03 on `f2461aa`. `git diff 2e32ccd ca8b178` holds:
  - `RH3002TypeArgumentListUtilities.cs`: the rewritten `WouldJoinTypeArgumentListAcrossOperands`, the new `CanBracketTypeArgumentList`, and the span helpers moved out;
  - the new `RH3002OperatorSpanUtilities.cs`: the new `GetJoiningOperatorPositions` and `PushNodesOfSpan`, plus `IsFollowedByJoiningToken`, `GetSpanHolder`, `GetInnermostOpeningBracket`, and `GetEnclosingOpeningBracket`, moved without change;
  - three tests in `RH3002StatementMustNotUseUnnecessaryParenthesesAmbiguousShapeTests.cs`;
  - handovers 04 to 08 and `00-lead.md`.

  This matches handovers 05 to 08 and `00-lead.md` decisions 2, 3, 5, and 6. No spec, change doc, rule page, or resource changed. The scope did not grow. The new type is the file split recorded as decision 5.
- Evidence: I used one throwaway worktree, outside the repository and since removed. It held a probe class marked as generated code, which timed `CompilationWithAnalyzers` with RH3002 alone in a Debug build (`scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~ProbeAud09"`). I ran it once at the head, and once with the production files of `2e32ccd`, which are the code before the repair. A validator ran in parallel, so the absolute times are noisy. The ratios are what count.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1, 2, 3 | closed | These were closed in earlier audits. The repair moves `GetSpanHolder`, `GetInnermostOpeningBracket`, and `GetEnclosingOpeningBracket` byte-identically, and it decides the same span (Guard scope). |
| 4 | closed | `ParenthesesAroundTheOperandAtTheDeepEndOfALongerBinaryChainAreReported` analyzes a 100000-operand `var s = (a) + a + …;` within the bound and asserts exactly one RH3002. `05-test-implementer.md` records that the test fails the bound when `StartsWithToken` is reverted to `GetFirstToken() == token`, while the 20000-operand test still passes against that revert. That is exactly the gap #4 named. |
| 5 | closed | Both members that #5's class enumeration and `06-implementer.md` named, the `<` levels and the `>` levels, now collect the span once per pair. Probe with 20000 operands, pre-repair code against the head: `(a) < 1 < …` took 80.2 s against 82 ms, and `(a) > (Item)a > …` took 112.1 s against 72 ms. Each run reported exactly one RH3002. Two new tests pin both members. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|

_None._

### Class enumeration for the repaired defect (check 3)

The class: work done per level of the walk from a pair up through the expressions its `(` starts that is not constant, so the time is quadratic in the chain depth. These are the members after this repair:

| Cell | Evidence | Verdict |
|---|---|---|
| `(a) + a + …` (first-token checks), 20000 and 100000 operands | The tests pass at the head, and the 100000-operand test fails on a revert (`05-test-implementer.md`) | holds |
| `(a) < … < …` (span scan at every `<` level) | Probe: 82 ms at the head, 80.2 s before the repair. A new test covers it | holds |
| `(a) > (Item)a > …` (span scan at every `>` level whose token behind is `(`) | Probe: 72 ms at the head, 112.1 s before the repair. A new test covers it | holds |
| `(a) > a > …` (`>` levels that are not followed by a joining token) | Traced: `CanBracketTypeArgumentList` is false, so nothing is collected | holds |
| The level where the walk stops (the pair is not the first token of the parent) | Traced: one fresh collection, then `break`. Linear | holds |
| `GetSpanHolder` and `GetInnermostOpeningBracket` of the first collected level | Traced: one ancestor walk each, once per pair | holds |
| `WouldLeaveCast`, the member and invocation chain, and `OpensDeclarationPosition` | Unchanged since audit 03, where they held | holds |

A neighbouring axis is the number of operand pairs in one span, as opposed to the depth for one pair. It is not a member of this class. It belongs to the per-pair cost that `00-lead.md` decision 4 already sends to a follow-up (Hints, Follow-up candidates).

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Which `<` and `>` belong to the span of an operator (`GetJoiningOperatorPositions`) | Top-down from the node that owns the bracket pair: at that node, only the children where its own last open bracket is the operator's opener; below it, only the children where no own bracket of a non-parenthesized node is open, with every child of a parenthesized expression included; each subtree rooted at a statement, member, accessor declaration, or attribute is skipped | The old per-candidate `GetSpanHolder(opp) == holder && GetInnermostOpeningBracket(opp, holder) == opener` over `bracketOwner.DescendantNodesAndSelf()` | Traced. A candidate's innermost holder is the pair's holder exactly when no holder kind stands between it and the owner, which is the skip rule. Its innermost opener is the pair's opener exactly when no non-parenthesized node below the owner has an own bracket open at its position, and the owner's open bracket at its position is the opener, which is the push rule. `PushNodesOfSpan` and `GetEnclosingOpeningBracket` keep the same "last opener, reset by any closer" state over the same own tokens, and a child node lies wholly before or after each own token. Neither walk enters structured trivia. The owner itself is never a binary expression. The implementer's differential harness found 0 mismatches in 3 367 487 checks (`06-implementer.md`) | agree |
| `<` against a later joining `>`, and `>` against an earlier `<` | The latest joining `>` or the earliest `<` of the span, compared with the level's operator position | The old `Any(… SpanStart > position && IsFollowedByJoiningToken …)` and `Any(… SpanStart < position …)` | The existence checks are identical: some later joining `>` exists exactly when the latest one lies after the operator, and the same holds for the earliest `<` | agree |
| Sharing the collected positions across levels (`sharedPositions`) | Levels whose parent starts with the pair's `(` | A fresh `GetJoiningOperatorPositions` per level, as before the repair | Traced. All such levels are an unbroken chain of `ExpressionSyntax` ancestors, so they share one holder. For every level `P_i` and every higher `P_m`, the operator of `P_i` lies inside the first child of `P_m`, so no own token of `P_m` precedes it. Above the chain, the operators of all levels lie in the same child of each ancestor. So the opener and the owner are the same. A zero-width own `(` could only be a missing `(` of a parenthesized expression, which both walks skip. The level where the walk stops still collects its own positions | agree |
| `CanBracketTypeArgumentList` | Its kind, `Left == operand`, and the token behind the `>` | The old inline conditions: `<` with any operand, and `>` with `Left == node` and `IsFollowedByJoiningToken` | Same terms. The check now runs before the `break` test, which has no side effects | agree |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| What holds a span (the holder kinds) | `RH3002OperatorSpanUtilities.cs:47` (skip in the traversal) and `:136` (`GetSpanHolder`). `rg "AccessorDeclarationSyntax or AttributeSyntax" src` finds no other place | Two statements of one list in one class, one for each direction of the walk. The diff justifies the two directions (linear time), and both the trace and the harness show parity. That meets check 5's exception, so this is not a finding. See Hints |
| Which own bracket is open | `PushNodesOfSpan` (child-based) and `GetEnclosingOpeningBracket` (position-based), both in `RH3002OperatorSpanUtilities` | Same justification and parity as the row above. See Hints |
| Span collection, `HasJoiningOperator` | `rg "GetSpanHolder\|GetInnermostOpeningBracket\|HasJoiningOperator\|GetJoiningOperatorPositions" src tests` finds only `RH3002OperatorSpanUtilities` and the two calls in `WouldJoinTypeArgumentListAcrossOperands`. `HasJoiningOperator` is gone | one owner |
| `IsFollowedByJoiningToken` | Defined in `RH3002OperatorSpanUtilities:81`, and used at `:61`, at `RH3002TypeArgumentListUtilities:249` (`CanBracketTypeArgumentList`), and at `:710` (`CanCloseTypeArgumentList`) | one owner |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `ParenthesesAroundTheOperandAtTheDeepEndOfALongerBinaryChainAreReported` | The first-token walk is linear in the depth of a left-deep `+` chain, and the deep-end pair is reported alone | The analysis takes more than 30 s (quadratic: about 25 × 11 s, per audit 03), or the ID list differs | `AssertAnalyzedWithinBoundAsync`: the exact list of diagnostic IDs and a 30 s bound | Adequate. It fails on a revert (`05-test-implementer.md`) |
| `ParenthesesAroundTheOperandAtTheDeepEndOfALessThanChainAreReported` | The span is collected once over the `<` levels, and a `<` with no joining `>` keeps the pair reported (RH3002-002, RH3002-004) | Probe before the repair: 80.2 s, so the bound fails. It also fails if the pair goes unreported or another diagnostic appears | same | Adequate. The literal operands keep Roslyn's own parse out of the bound (decision 6), and `Item < int` keeps the input compilable |
| `ParenthesesAroundTheOperandAtTheDeepEndOfAGreaterThanChainAreReported` | The same for `>` levels that are each followed by `(`. The cast operands are no pairs, so the deep-end pair is the only diagnostic | Probe before the repair: 112.1 s, so the bound fails | same | Adequate |
| RH3002 and RH3003 tests (477), and the analyzer project (13305) | Reported outcomes are unchanged by the rewrite | Any changed diagnostic | existing verifiers | Adequate for an equivalence-preserving rewrite. The roles ran them (`06`, `07`), and I did not re-run them |

Check 10: the three expected values (one RH3002 each) follow from RH3002-002 and RH3002-004 as the change doc's *Decisions* record them. Batch 2 says operands are reported. The sections on pairs that a `<` and a later `>` could join, and on the span stated by tokens, say that no joining `<`/`>` pair in the span means no exemption. No rule page changed.

## Failure classes dismissed

- FC-001, FC-002, FC-003: the predicates decide what they decided before (Guard scope). The repair narrows or widens nothing. Both sides of each boundary (a joining `>` present or absent, a level that starts or does not start with the pair) are exercised by the 477 RH3002 and RH3003 tests that pin the span outcomes.
- FC-004, FC-005, FC-019, FC-020, FC-021: no edit and no gap guard changed. The trivia that the traversal skips is the same as before (no structured trivia on either side).
- FC-006 to FC-009, FC-018, FC-030: no code-fix change.
- FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043: no formatter, CLI, or precheck change.
- FC-015: see Policy ownership. Each two-statement case has a justification and parity evidence.
- FC-016: enumerated above. All members hold.
- FC-017: see Assertion adequacy. Each new test fails on the code it guards against.
- FC-022 to FC-027, FC-036: the set of reported pairs is unchanged.
- FC-031: the new summaries describe the new code. `WouldJoinTypeArgumentListAcrossOperands` keeps a summary that still holds. The inline comment "Only an operand whose first token…" now sits above `startsWithParentheses`, which still describes it. The new inline comments ("Every operator whose expression starts…", "The parentheses of a parenthesized expression…") describe the code. The `IsFollowedByJoiningToken` summary names the private `IsTypeArgumentListFollower` as `<c>`, because it is no longer in scope for a `cref`. There is no `TODO`, no commented-out code, and no tracker number. Wording hints are below.
- FC-032: the analyzer project was run after the last compiled change (`07-test-implementer.md`, 13305/13305). The cleaner's build at `934ada3` and the validator's run at the head follow it.
- FC-033, FC-034: the tests build the shapes they guard directly.
- FC-035: the expected values (one RH3002) are the rule's outcome, which the test implementer measured on the code before the repair, not taken from a patched copy.
- FC-037: not a text-only claim.
- FC-044: nothing the compiler computes is modelled.

## Architecture findings

_None._

## Hints

- **The trade-off of the full span scan.** The old `HasJoiningOperator` stopped at the first matching candidate. `GetJoiningOperatorPositions` always visits the whole span, once per pair. When a span holds many operand pairs, both versions are quadratic in the number of pairs, but the repair raised the constant. Probe times, pre-repair code against the head:
  - `var s = (a) < (a) < … > (b);` with 1000, 3000, and 6000 operands, every `<` pair kept: 0.65, 0.73, and 2.2 s against 1.1, 3.8, and 14.9 s;
  - `new[] { (a) < b, … , a > (b) }` with 1000 and 3000 elements: 0.35 and 2.6 s against 0.6 and 5.2 s.

  Each run reported exactly one RH3002, identical on both sides. This is the regime of `00-lead.md` decision 4: thousands of redundant pairs in one span. That regime was already judged not a defect of the run, and it costs less here than the reported-pairs case filed there (5000 pairs: 116 s). So this is not a finding. It is added to that follow-up below.
- `AssertAnalyzedWithinBoundAsync`'s summary still says that the bound "only guards against an analysis whose time grows exponentially". The three deeper tests of this round, like the existing 100000-operand right-end twin, rely on the bound to catch quadratic growth at their size, and their own summaries say so. Audit 03 suggested rewording the helper's summary as optional, and this round did not take that up. The gap is in comments only.
- The `GetJoiningOperatorPositions` summary says that "a subtree that holds another holder … is skipped". The code skips the subtree rooted at another holder, and still visits the nodes above it. I found no input where the two readings differ: a lambda's parameters stand in parentheses, and a simple lambda's parameter holds no operator. "The subtree under another holder" would be exact.
- Two lists are each stated twice in `RH3002OperatorSpanUtilities`: the holder kinds (`:47`, `:136`) and the open and close bracket kinds (`PushNodesOfSpan`, `GetEnclosingOpeningBracket`). They agree today. A shared `IsSpanHolder` predicate, plus a bracket-kind predicate, would keep each list in one place.

## Follow-up candidates

- Extends the follow-up of `00-lead.md` decision 4. RH3002's per-pair work scales with the enclosing span, not with the pair. It also applies to pairs that RH3002-004 keeps, which never reach the parse check: `GetJoiningOperatorPositions` scans the whole span of a `<` or `>` once per operand pair. The structural cause is that the span's positions are collected per pair instead of once per span. The timings are in Hints. As in decision 4, this needs thousands of redundant pairs in one statement-level span.
