Role: auditor
Commit: fa52f0f8ab44ac97d0157a5ce23a141a8cc56b04
Verdict: findings

One issue, thoenissen/Reihitsu#1278. My prompt gave the head, the base, the branch, the build state, and the scope (repair round 1 only). It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

- This audits only repair round 1: head `fa52f0f` against the first audited head `b91b67d`. The base is `origin/main` `2cd52bd`. `git fetch` confirms the base, `git merge-base --is-ancestor` confirms that it is merged, and the checkout is the head with a clean working tree.
- The repair diff matches handovers 13 to 17:
  - `RH3002TypeArgumentListUtilities.cs` and `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs`.
  - The new test class `RH3002StatementMustNotUseUnnecessaryParenthesesTypeArgumentListJoinTests`.
  - `RH3002.md` (RH3002-004, plus the RH3002-002 cross-reference) and the change doc.
  - This run's `sdd/work/`.
- `scripts/lane-check.sh behavior-change` confirms the lane.
- Scope did not grow beyond what the first audit's finding #1 and decisions 9, 10, and 12 route. Evidence from the first audit that the repair did not touch is reused, not re-derived: RH3003, RH3002-001/-011/-012, and the whole-expression and operand slots.
- How I gathered evidence, all outside the repository:
  - `scripts/compile-fixture.sh` on `/tmp/aud18/fx` and `/tmp/aud18/fx2`.
  - Probe tests in a throwaway worktree of the head (`/tmp/aud18/wt`, since removed), run with `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Probe"`.

## Previous findings

| # | Status | Evidence |
|---|---|---|
| 1 | closed | Every member the enumeration listed now holds. P1, P2, P4, P5, P6, P9, and P11 report no pair. P7, P8, and P10 report no pair. P3 reports only `(G < X)`. Each has its own test in the new class, and `FixAllKeepsPairsThatALessThanAndALaterGreaterThanCouldJoin` compiles the Fix All result. Members the enumeration did not name still fail: see #3. |
| 2 | closed | The method is renamed to `IsPrimaryContent`, and its `<returns>` describes it. `rg "SafeChain"` finds nothing in `src`, `tests`, or `sdd/specs`. |

## Findings

| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 3 | high | `RH3002TypeArgumentListUtilities.GetOperatorRange`, which ends the range at the first non-`ExpressionSyntax` parent and widens it only for `ArgumentSyntax` in a `BaseArgumentListSyntax` or tuple, and for `AttributeArgumentSyntax`. It is used by `HasJoiningOperator` → `WouldJoinTypeArgumentListAcrossOperands`. | FC-016, FC-044, FC-008 | #1 | PR-introduced (the receiver member is also on `main`) | The refusal names its containers, so a comma-separated list it does not name splits the range at the comma. Both operand pairs are then reported in one pass, and Fix All removes both into a generic invocation that does not compile. Counterexample: `bool[] e = [a < (b), (c) > (d + 1)];` (fields `int a, b, c, d`). The probe reports `(b)` and `(c)`. A `BatchFixedState` probe fails in "Fix all in document": the written text `[a < b, c > (d + 1)]` re-parses as `InvocationExpression(GenericName a<b, c>)`, and `compile-fixture` gives CS0307/CS0246. This breaks RH3002-004's second paragraph. Its Why says the range ends only at an argument list's parentheses, an element access's brackets, a block's braces, or a statement end, and none of these stands between the operators here. See *Class enumeration for #3* for every member. | This repeats #1's class, so the lead decides it under `findings.md`, *A repeated class*. Refuse by the cause, not by another container: state the range by tokens rather than by node kinds. One option: the `<` and the `>` belong to the same statement, declaration, or attribute, and to the same innermost `(`…`)`, `[`…`]`, or `{`…`}` token pair. That covers every comma-separated list without naming it, and it keeps `K(a < (b)), (c) > …` reported. The spec's "outermost expression that holds it" needs the same restatement: read literally, it would take in `F(K(a < (b)), …)`, which the spec's own reported example excludes. Add tests for the collection-expression, `orderby`, and array-rank members. |

### Class enumeration for #3

The axes:
- **Container:** the comma-separated list that holds the `<` and the `>`. Taken from the Roslyn node kinds whose elements are expressions but are not `ArgumentSyntax`/`AttributeArgumentSyntax`, and whose parent is not an `ExpressionSyntax`.
- **Opener:** an operand pair right of `<`, an operand pair left of `<`, or a receiver pair that starts the operand.

The closer in every case is an operand pair left of `>` with `(` behind the `>`.

Failing: both pairs are reported in one pass, and the text with both removed does not compile (CS0307):
- F1, collection expression in a local: `bool[] e = [a < (b), (c) > (d + 1)];`. Fix All was observed.
- F2, collection expression as an argument: `G([a < (b), (c) > (d + 1)]);`
- F3, collection expression after a spread element: `[.. xs, a < (b), (c) > (d + 1)]`
- F4, left operand: `[(a) < b, (c) > (d + 1)]`
- F5, receivers: `[a < (s).Length, (s).Length > (d + 1)]`. `main` reports both too, because receivers are reported there. This is the collection cell of the `(s)` member that decision 12 refused in argument lists.
- F6, query `orderby`: `from x in xs orderby a < (b), (c) > (d + 1) select x`
- F7, array-creation rank specifier, with user-defined `int`-valued `<`/`>` on a class `T`: `new int[u < (v), (w) > (x ?? u)]`

Holding:
- List or array initializer `new List<bool> { a < (b), (c) > (d + 1) }`: not reported, because `InitializerExpressionSyntax` is an expression.
- Lambda body in an argument `L(x => a < (b), (c) > (d + 1))`: not reported.
- Switch-expression arms `0 => a < (b), _ => (c) > (d + 1)`: both are reported, and the removed form compiles, because `=>` ends the scan.
- Variable declarators `bool p = a < (b), q = (c) > (d + 1);`: both are reported, and the removed form compiles, because `=` ends the scan.
- Right shift `FI(a < (b), (c) >> (d + 1))`: both are reported, and the removed form compiles.
- Named attribute arguments, anonymous-object members, and lambda parameter defaults: `=` ends the scan. These were traced, not run.
- Interpolation alignment: no compiling input.

Fixtures: `/tmp/aud18/fx/removed.cs` (lines M1 to M4, M8, and M9 fail; M5 and M7 compile), `/tmp/aud18/fx/orig.cs` (compiles), and `/tmp/aud18/fx2/r.cs` (the `orderby` line fails; the arms and declarators compile).

## Guard scope

| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Opener: the pair is, or starts, an operand of `<` (`WouldJoinTypeArgumentListAcrossOperands`) | The walk goes up through `ExpressionSyntax` parents while the parent's first token is the pair's `(`. It checks every binary `<` met on the way: both operands, as the spec states. | RH3002-004 paragraph 2 ("left or right operand of a `<` … or whose `(` is the first token of such an operand") | Agree. The walk stops at the first parent that the pair does not start: `a < 1 + (b)` and `a < b + (s).Length` stay reported, and tests pin both. | ok |
| Closer: the pair is, or starts, the left operand of `>` | `binaryExpression.Left == node` plus `IsFollowedByJoiningToken` | The same paragraph | Agree. A right operand of `>` is not refused, which keeps the batch-3 answer (`(d)` reported). | ok |
| Token behind `>` (`IsFollowedByJoiningToken`: `(`, `[`, `&`, `^`) | `OperatorToken.GetNextToken()`, which skips trivia, comments, `#pragma`, and disabled text | The old inline expression in `CanCloseTypeArgumentList`: `IsTypeArgumentListFollower(t) && (IsPrefixUnaryExpressionOperatorToken(t) \|\| t is ( or [)` | Agree. The prefix-unary tokens (`+ - ! ~ ++ -- & * ^`) intersected with the follower list give `&` and `^`, plus `(` and `[`, which is the same set. The trivia tests (comment, `#pragma`, line break) cover the gap. | ok |
| Range of the operators (`GetOperatorRange`) | The outermost node reached through `ExpressionSyntax` parents, widened only for `ArgumentSyntax` in an argument list or tuple, and for `AttributeArgumentSyntax` | What the parser can span with one type argument list: any comma-separated list without an unbalanced bracket between `<` and `>` (the spec's Why) | **Disagree.** `ExpressionElementSyntax`, `OrderingSyntax`, and `ArrayRankSpecifierSyntax` end the range at the comma. | finding #3 |
| Argument guard extended to attribute arguments (`WouldJoinTypeArgumentListAcrossArguments`, `IsPositionalArgument`) | `AttributeArgumentSyntax` with neither `NameColon` nor `NameEquals` | The former `ArgumentSyntax` test (`NameColon == null && RefKind == None`) | Agree. Behavior for `ArgumentSyntax` is unchanged. `GetDeclarationEnd` applies the `out` arm to `ArgumentSyntax` only, and an attribute argument never has one. | ok |

## Policy ownership

| Policy | Owners found by rg | Verdict |
|---|---|---|
| Tokens behind `>` that keep a type argument list and begin an operand | `rg "IsFollowedByJoiningToken\|IsTypeArgumentListFollower" src`: `IsFollowedByJoiningToken` is the only owner, used by the operand guard and by `CanCloseTypeArgumentList` (line 751). `IsTypeArgumentListFollower` (the full follower set) stays for `WouldDetachTypeArgumentList`, which is a different decision. | one owner; the earlier private inline copy is gone (FC-015 improved) |
| Which lists a generic reading can span | `GetArguments` (`BaseArgumentListSyntax`, `TupleExpressionSyntax`, `AttributeArgumentListSyntax`) and `GetOperatorRange` (the same three, written again as a pattern switch) | Two statements of the same container list, in one file. Both lack the containers in #3. Folded into #3: restating the range by tokens removes the second list. |

## Assertion adequacy

| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 20 not-reported tests (P1 to P11, receivers, `?.`, `^`, `[`, `&`, comment, `#pragma`, multi-line, and the spec example) | No RH3002 diagnostic | Any diagnostic | `Verify(source)`, exact | adequate for the cells held. The containers in #3 have no test, which is part of #3. |
| `FirstOfTwoParenthesizedAttributeArgumentsJoiningIntoAGenericNameIsReportedAndFixed` (P3) | Only the first argument pair is reported. Fix All and the incremental fix both write `[A(G < X, (B > (Y + 1)))]`. | `(B > (Y + 1))` reported | `Verify` plus Fix All | adequate |
| The other-side tests (`-`, `d`, `>` before `<`, nested list, two statements, `<=`/`>=`, `N<int>(c)`, the non-starting operand and receiver, the inner pair of a kept pair) | The paragraph does not apply across its boundary (FC-003) | A refusal on the other side | `Verify` with the fixed text, and Fix All where several are reported | adequate. Both sides of each condition are pinned. |
| `KeptOperands…IsFixed` (list and chain), `PairsOutsideTheJoinedRangeAreReportedAndFixed` | The kept pairs are reported once the token behind `>` changes, and the batch-3 end text is reached | Wrong iteration counts, or a different end text | `Verify` with explicit incremental and Fix All iteration counts | adequate (FC-017: convergence is asserted over the iterations, not a single pass) |
| `FixAllKeepsPairsThatALessThanAndALaterGreaterThanCouldJoin` | Fix All removes exactly the three unrelated pairs next to eight refused members, and the result compiles | A removed refused pair, or a written tree that does not re-parse | batch verifier, which compares the written tree with the parse and the compilation | adequate |

## Visible output decided (check 10)

- P3's expected `[A(G < X, (B > (Y + 1)))]` is demanded by RH3002-004's first paragraph: attribute arguments are decided as arguments, and the "first pair reported, second stays" sentence is unchanged in substance.
- The not-reported cells are a rare-class refusal (decisions 9 and 12, recorded in the change doc's *Decisions*). The only one that changes `main`'s output is the receiver `(s)`.
- The end texts of the kept-pair tests are covered by the batch-3 answer and decision 7.
- See *Hints* for a remark on how the refusal is classified.

## Failure classes dismissed

- FC-010 to FC-014, FC-028, FC-029, FC-038 to FC-043: no formatter phase, no unsupported shape, and the code fix is unchanged (first audit, still byte-identical in the fix).
- FC-018, FC-036, FC-024, FC-025: no rename, and no member rewrite.
- FC-004, FC-005, FC-019 to FC-021: the guard reads one next token with `GetNextToken`, which skips trivia. The comment, `#pragma`, and line-break tests cover the gap. Disabled text is trivia like `#pragma` and is read the same way. The fix is unchanged.
- FC-006: holds apart from #3. The refusal only removes reports, and the reported cells' fixed texts compile (the verifier compiles them).
- FC-007, FC-008: hold apart from #3. The kept pairs are reported again once the token behind `>` changes, and convergence is pinned by iteration counts.
- FC-009: fix registration is unchanged.
- FC-022, FC-023: token texts are not inspected.
- FC-026: the operator positions are compared by `SpanStart`, and nodes by reference within one tree, so identical tokens cannot be confused.
- FC-027: multi-line operands are tested.
- FC-001, FC-002: the qualifiers "binary", "left/right operand", and "first token" are explicit conditions (see *Guard scope*). The range span is #3.
- FC-003: both sides are pinned (see *Assertion adequacy*).
- FC-015: improved (see *Policy ownership*).
- FC-017: the new tests assert exact diagnostics and iteration counts.
- FC-031: the summaries of `WouldJoinTypeArgumentListAcrossArguments`, `GetArguments`, `CanContinueTypeArgumentList`, `CanCloseTypeArgumentList`, the class summary, and the inline comment in `IsUnnecessary` describe the new code.
- FC-032: the implementer ran the self-hosting RH3002/RH3003 rows on the final code, and later commits are handovers.
- FC-033 to FC-035: the tests were written from the spec before the code (14 before 15). The members are the audit's own shapes.
- FC-037: no text-only claim.
- FC-016, FC-044: these reach the change; see #3.
- No `TODO`, no tracker numbers, and no commented-out code in the changed source or tests (`rg`).

## Architecture findings

**Components:**
- `RH3002TypeArgumentListUtilities.WouldJoinTypeArgumentListAcrossOperands`, with `GetOperatorRange`.
- `WouldJoinTypeArgumentListAcrossArguments`, with `GetArguments`.
- The parser's reading of the text Fix All writes.

**Shared decision:** which `<` and `>` a type argument list can span once every reported pair is gone.

**Input that shows them disagreeing:** `bool[] e = [a < (b), (c) > (d + 1)];`, and the other members listed for #3.

**Structural cause:** the refusal was stated by cause for the operands and the token behind `>`, but its range is still a list of container node kinds. That list is a model of where the parser's type-argument scan stops, and it misses the containers no one enumerated (FC-044). This is #1's class again, failing between the same components, so `findings.md`, *A repeated class*, applies. The lead decides it as an architecture finding, not as another repair round.

## Hints

- **Over-refusal inside one condition.** The range also takes in operators separated by `&&`, `||`, `?:`, or `=`, which the parser's scan cannot cross. For example, `if (a < (b) && (c) > (d + 1))` keeps both pairs for good, although removing both compiles (`/tmp/aud18/fx/removed.cs` M5). This is a rare shape, so it is not a finding. A token-based restatement for #3 can keep it, or narrow it if that stays a cheap check.
- **How the refusal is classified (check 10).** `squad/maintainer.md` says that withholding a fix, or leaving a construct as written, for a rare class puts nothing in question. This refusal does something else: it leaves a diagnostic unreported, in operand positions where the maintainer's answers 2A and B2-1A say "reported". I count it as decided, because decisions 9 and 12 take it under `findings.md`, *Refuse the class first*, and RH3002's own scope sentence (parentheses that change neither meaning nor parsing) supports it once Fix All is the unit. If the lead reads it more strictly, it is an output question, not a defect.
- **Cost.** `HasJoiningOperator` enumerates the whole range per candidate pair, and calls `GetOperatorRange` per opposite operator. It runs only for pairs that are, or start, operands of `<`/`>`, so it is not a finding.

## Follow-up candidates

_None new._ The middle-receiver safety-rail candidate in `00-lead.md` stands.
