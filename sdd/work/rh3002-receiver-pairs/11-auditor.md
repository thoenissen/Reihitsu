Role: auditor
Commit: 88cdfacd45fcf6e8b64e8c11f47b301ec8d3a5de
Verdict: findings

Prompt check: the prompt named the issue, slug, lane, repair round 2, the audited SHA, the `origin/main` SHA, and the task (audit the repair against #5 and #6, the specs, behavior equivalence, and performance along nesting depth and long lists). It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Repair delta against `77445ba` (the second audit, `09-auditor.md`). Head `88cdfac`, checkout clean on `claude/happy-ride-yxw4x8`. `origin/main` is `5b674b5`, as the prompt says, and it is an ancestor of head. The delta matches the handovers: `RH3002OperatorSpanUtilities.cs` and `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` (implementer `ff4eca2`), with no test, spec, change-doc, or rule-page change, so scope did not grow. The cleaner (`88cdfac`) formatted nothing. No spec-checker handover for this round exists yet; this audit does not depend on one. `scripts/lane-check.sh behavior-change` confirmed the lane.

Evidence is under `/tmp/aud11/`, outside the repository:
- `head/` is a `git archive` of `88cdfac`. `h/dump.cs` and `h/t2.cs` are the second audit's harnesses pointed at it. `/tmp/aud9/h` (audited head `77445ba`) and `/tmp/aud9/hb` (base `5b674b5`) are reused unchanged.
- The differential corpus `all.txt` has 2346 files: the second audit's 2040 files, the implementer's three malformed files, 3 hand-written fixtures (`fx/f1.cs`–`f3.cs`: a comment or a line break in front of the pair's `(`, missing and unclosed brackets, holders of every kind, directive conditions), and 300 generated files (`gen/`, made by `gen.py`). The generated files nest `<`, `>`, tuples, calls, element access, collection expressions, lambdas, `?:`, and `??`, and most end in a malformed token tail.
- `perf/` holds the new nesting fixtures. `mut/` holds a mutant and its run. `probe/` holds a reachability probe over 2000 token-soup files (`soup/`).

## Previous findings
| # | Status | Evidence |
|---|---|---|
| 1 | closed | Closed in `09-auditor.md`. The width members still match base (second run, head vs base): `between5000` 87 vs 28545 ms, `tuplebetween5000` 13 vs 175222 ms, `manylt5000` 106 vs 17491 ms, `t2000` 229 vs 137 ms, `i1000` 144 vs 114 ms. |
| 2 | closed | Closed in `09-auditor.md`. The repair touches no test. |
| 3 | closed | Closed in `09-auditor.md`. |
| 4 | closed | Closed in `09-auditor.md`. |
| 5 | closed | Every member #5 listed is now linear (head vs base): `castchain5000` 48 vs 20 ms, `castchain10000` 59 vs 45 ms, `sumchain5000` 126 vs 99 ms, `sumchain10000` 378 vs 305 ms, `cond5000` 11 vs 3 ms. `fluent` takes 121, 124, and 182 ms at 5000, 10000, and 20000 calls at head, and 39, 71, and 29 ms at base. The audited head took 1802 ms at 5000. The summary of `GetPairsBetweenJoiningOperators` no longer claims linear cost, and says what the cost grows with. That growth is #7. |
| 6 | closed | `IsOpeningBracket` and `IsClosingBracket` are the only statement of the bracket-kind set in RH3002. `PushNodesOfSpan`, `GetEnclosingOpeningBracket`, and `GetOwnBrackets` use them, and `rg` finds no other inline copy under `src/Reihitsu.Analyzer*`. |

Hints of `09-auditor.md`: the seeding precondition is now documented on `ShouldReport`'s `decisions` parameter, which `OnSyntaxTree` (line 795) still alone creates. The long `OnSyntaxTree` summary line is wrapped.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 7 | medium | `RH3002OperatorSpanUtilities.StandsBetweenJoiningOperators`, the `for (var link = GetAncestry(node, …); link.SpanOwner != null; …)` walk. It is called for every pair of the tree from `GetPairsBetweenJoiningOperators` in `OnSyntaxTree`. | — (check 7, a performance trap on a hot path) | #5 | PR-introduced | **Analyzer time is still quadratic in the nesting depth of brackets and span holders above the pairs.** Each pair whose span check fails, which is almost every pair, follows every link up to the root. A link is the nearest ancestor that owns a bracket open around the node or is a holder. The links are cached, but the walk is not shortened. #5's axis was the non-bracket, non-holder ancestors, and the repair bounded the walk by exactly the axis that remains here. Members measured (second run, head vs audited head `77445ba` vs base; 0 diagnostics each, so the parse check is not involved): an `else if ((a + b) * c > i) { }` chain takes 19 / – / 6 ms at 250 arms, 47 / – / 11 at 500, 200 / 233 / 24 at 1000, and 778 / 2634 / 59 at 4000. Nested `if ((a + b) * c > i)` statements without braces take 49 / 83 / 9 at 1000 and 724 / 1601 / 37 at 4000. Nested calls `F((a + b) * c, F(…))` take 45 / 143 / 8 at 1000 and 197 / 715 / 18 at 2000. Nested lambda blocks `G((a + b) * c, () => { … })` take 39 / 114 / 7 at 500 and 151 / 355 / 13 at 1000. Doubling the depth gives about four times the time at head. The repair cut these members by about 3×, but they stay quadratic where base is linear. At realistic depths (a 250-arm `else if` chain) the extra cost is about 10 ms. The members that hold are any depth of plain expression (#5's members, closed above) and any width (#1's members). | One option is exact and narrow. `HasJoiningOperatorsAround` is `false` for every position when a span holds no joining `>` (`LatestJoiningGreaterThan == -1`) or no `<`. So a link can skip such spans when the links are built. That leaves the walk only the ancestor spans that hold both operators, and none of the measured members has any. Each span is still scanned once. The member that would remain needs a `<` and a joining `>` around every nesting level, which is contrived. Otherwise, the lead accepts the bound and files a follow-up. This is the third member of the same class (#1, #5, #7), so the lead decides it under *Architecture findings*. The owner re-derives the fix. |
| 8 | low | `RH3002OperatorSpanUtilities.GetAncestry`, summary sentence "those behind the node start after it" | FC-031 | – | PR-introduced | The parent's tokens behind the node start at or after the end of the node's full span. For a node one character wide, that end is exactly the position read (full-span start + 1), so those tokens start *at* it, not after it. The method is still correct, because `GetEnclosingOpeningBracket` stops at the first token that starts at or after the position, and the link of a one-character node is never used for a pair inside it. Only the stated reason is inexact. Text-only. | "start at or after it". |

#7 is compiled behavior (cost), so the verdict is `findings`, not `pass, text cleanup`. #8 alone would be text cleanup: it is confined to a documentation comment.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Opener of a link: `GetAncestryFromParent` reads the parent's own brackets at `child.FullSpan.Start + 1` | The parent's own brackets that start before `child.FullSpan.Start + 1` | The audited head read the same parent at the pair's position `p` (`GetEnclosingOpeningBracket(GetOwnBrackets(node), position)` for every ancestor) | Equivalent whenever `child.FullSpan.Start < p`. Tokens in front of the child have `SpanStart <= FullSpan.End <= child.FullSpan.Start`, which is below both readings. Tokens behind it have `SpanStart >= child.FullSpan.End`, which is at least both readings, because the child holds the real `(` at `p`. The walk uses links only from the first node whose full span starts in front of `p`. Every node above it starts at or in front of that node's start. So every link on a pair's path is read under this condition, and a cached link is a function of the node alone, whichever pair built it. | holds |
| Direct steps while `node.FullSpan.Start == p` | The parent at `p`, as before | The audited head's per-ancestor reading | Identical code path. The union of direct steps and links visits every ancestor exactly once, innermost first, and returns at the same first hit. Each node's full span starts at the `(` of at most one pair, so the steps are linear. Mutation `while (false && …)`: the RH3002 and AD0001 output of all 2347 files (corpus plus `mut/z1.cs`) is identical to head's. See *Hints*. | holds |
| `EnclosingOpener` and `IsInStructuredTrivia` in the link tuple | Nearest strict `ParenthesizedExpressionSyntax` ancestor, and the structured-trivia root reached through `Parent` | The audited head: `Parent?.FirstAncestorOrSelf<ParenthesizedExpressionSyntax>(ascendOutOfTrivia: false)` and `IsPartOfStructuredTrivia()` | Equivalent. `Parent` does not ascend out of trivia, and a structured-trivia root has no `Parent` and `IsStructuredTrivia == true`, so the flag propagates down. A parenthesized parent sets the opener and passes its own link through, which matches the old `continue`. | holds |
| Whole between decision | — | Audited head `77445ba` | Differential run of 2346 files: RH3002 and AD0001 output byte-identical (`/tmp/aud11/head.out` vs `prev.out`), 0 AD0001, and 949 files with diagnostics. The implementer's run of 2043 files agrees. | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Bracket kinds `( [ {` / `) ] }` for spans | `RH3002OperatorSpanUtilities.IsOpeningBracket` and `IsClosingBracket`. Their users are lines 357, 361, 444, 448, and 469. `src/Reihitsu.Core/SyntaxTriviaUtilities.cs:114` is a spacing decision and unrelated. | single owner (#6 closed) |
| Between check, links | `StandsBetweenJoiningOperators`, `GetAncestry`, and `GetAncestryFromParent`, all private, reached only through `GetPairsBetweenJoiningOperators` from `OnSyntaxTree` | single owner |
| Holder kinds, joining follower, span enumerator | Unchanged: `IsSpanHolder`, `IsFollowedByJoiningToken`, `GetRelationalOperatorsOfSpan` | single owner |

## Assertion adequacy
_N/A — the repair adds and changes no test._ The behavior is unchanged, and the differential run above is the evidence.

## Failure classes dismissed
The repair changes no decision (Guard scope, differential run), so the dismissals of `07-auditor.md` and `09-auditor.md` for behavior still hold: FC-003–FC-014, FC-016, FC-018–FC-030, and FC-032–FC-044, together with the matrices. Re-checked for what the repair moved:
- FC-001, FC-002: the inspected spans are equal for every pair (Guard scope).
- FC-015: #6 closed.
- FC-016: the sibling walks `GetSpanHolder` and `GetInnermostOpeningBracket` (operator path, called from `RH3002TypeArgumentListUtilities:216`) exist on `main` and are unchanged by the repair.
- FC-017: no test was added.
- FC-031: the summaries of `GetPairsBetweenJoiningOperators`, `StandsBetweenJoiningOperators`, `GetAncestry`, `GetAncestryFromParent`, `IsOpeningBracket`, `IsClosingBracket`, `ShouldReport`'s `decisions`, and `OnSyntaxTree`, and the while-loop comment, all describe the new code. The exception is the one sentence in #8.

## Architecture findings
#7 repeats the class of #5 and #1: the cost of the between check's ancestor walk grows faster than the tree, in one component (`StandsBetweenJoiningOperators`). Each round has closed one axis (span width, then plain expression depth), and the next audit found the remaining one (bracket and holder depth). None of the structural causes in `findings.md` applies: no decision has two owners, and nothing is predicted or stated twice. It is an architecture signal only by repetition. Refusing the class does not fit a cost defect. The choices are the exact skip in #7's suggested change, or accepting the bound and filing a follow-up. A real top-down structure (one pass that keeps the open spans and answers each pair in logarithmic time) would be a structural change of likely more than 100 lines, which is escalation 9.

## Hints
- The direct-step loop in `StandsBetweenJoiningOperators` is not observed by any input found. With the loop disabled (`mut/m1`), all 2347 files give output identical to head's, the RH3002 test sources included. The condition it guards does occur in malformed code: `probe/probe.cs` found 52 pairs with a zero-width own bracket of an ancestor at the pair's `(` in 5549 files, for example the missing `{` of an array initializer in front of `(a)`. In none of them did it change a diagnostic. A zero-width opener at `p` opens a span that holds no `<` in front of `p`. Its only possible effect is to hide an earlier opener of the same parent that is still open, and no such parent was constructed. The loop keeps the equivalence exact by construction, so this is not a finding.
- Base (`5b674b5`) crashed with a stack overflow on 1000 nested lambda blocks (`perf/nestlambda1000.cs`) in the full-diagnostics harness, and head did not. Not traced. The input is rare.

## Follow-up candidates
- Unchanged from `00-lead.md`: the quadratic parse check of RH3002 (`ParsesAsWrittenWithoutParentheses`), with structural cause none.
- If the lead accepts #7's bound instead of the skip: the between check of RH3002 is quadratic in bracket and holder nesting depth, for example `else if` chains of thousands of arms. Its structural cause is none.
