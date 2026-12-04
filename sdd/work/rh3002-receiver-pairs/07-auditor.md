Role: auditor
Commit: 5211b9765088213e486eb96c3b8767709accd7b9
Verdict: findings

Prompt check: the prompt named the issue, slug, lane, handovers, the `origin/main` SHA, and the task. It carried no intended fix, suspected cause, or hoped-for verdict.

## Scope

Full audit. Head `5211b97` (checkout clean, on `claude/happy-ride-yxw4x8`). `origin/main` is `5b674b5`, the SHA in the prompt, and it is an ancestor of head (`git merge-base --is-ancestor`). The diff against `5b674b5` matches the handovers: 2 production files, 3 test files, the spec, the change doc, and `sdd/work/`. `scripts/lane-check.sh behavior-change` confirmed the lane. The issue is thoenissen/Reihitsu#2075 (`agent-filed`), read through the REST API.

Evidence was gathered outside the repository, under `/tmp/aud/`:
- `h/diag.cs` and `h/time.cs` run the analyzer built from head. `diag.cs` is the spec author's pass-by-pass Fix All harness, copied unchanged. `time.cs` times one analyzer run, three times per file.
- `hb/` holds the same two harnesses against a `git archive` of `5b674b5` under `/tmp/aud/base`.
- `mut/` is a `git archive` of head with one mutation (finding #2).
- Fixtures are in `fx/`, `fx2/`, and `perf/`.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | medium | `src/Reihitsu.Analyzer/Rules/Clarity/RH3002OperatorSpanUtilities.cs`, `StandsBetweenJoiningOperators` / `HasJoiningOperatorsAround`, called from `IsUnnecessary` | — (check 7, a performance trap on a hot path) | – | PR-introduced | **Quadratic analyzer time in the size of one span.** The new guard runs for every parenthesized expression that reaches the guard chain, whether it is reported or not. For each pair it re-enumerates the whole span of every enclosing bracket level and holder up to the root. The existing operand check does this only for operand pairs of a `<` or `>`, so the implementer's cost note ("the same order as the existing operand check") does not hold. Measured by `time.cs`, base vs head, 3 runs each: a field `static readonly int[] Table = { (0 << 3) \| 4, … }` with 2000 elements takes about 0.1 s at base and about 3.4 s at head; with 500 elements, 0.07 s and 0.21 s (×4 elements gives ×16 time). 5000 elements of `(a)` in an array initializer take about 1.0 s at base and about 10 s at head; 1000 elements take 0.07 s and 0.4 s. None of these pairs is reported, so the time comes from the guard alone. A lookup table with parenthesized subexpressions is ordinary code. | Scan each span once per tree evaluation. For example, cache each span's `<` positions and joining-`>` positions, keyed by the span (bracket owner and opener, or holder), in state shared across the pairs of one `OnSyntaxTree` run, as `decisions` already is. Then the total cost is linear in the tree. A tree-wide "no `<` at all" early exit alone does not bound the case where the tree has a `<`. The owner re-derives the fix. |
| 2 | medium | `tests/Reihitsu.Analyzer.Test/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesBetweenOperatorsTests.cs` (missing cells); production branch `IsSpanHolder(node)` in `StandsBetweenJoiningOperators` | FC-027, FC-017 (matrix *Parents of the handled node*) | – | same requirement | **The between condition at a holder-level span has no test.** The spec defines the span by the holder (a statement, a member or accessor declaration) when no bracket pair stands around the operators. The change fixes that member: in `var x = u < ((a), (b)) > (w ?? u);`, `return u < ((a), (b)) > (w ?? u);`, and `T M3(T u, T w) => u < ((a), (b)) > (w ?? u);`, with `T` declaring `<`/`>` for `(int, int)` and `T` (fixture `/tmp/aud/fx2/s05_holder_hazard.cs`), base reports `(a)` and `(b)` on all three lines. Fix All then writes `u < (a, b) > (w ?? u)`, a generic invocation: CS0246, CS0307. Head reports nothing. But every new test places the operators in an argument list, so no test reaches this branch. I mutated the level condition `(opener != default \|\| IsSpanHolder(node) \|\| node.Parent == null)` to `(opener != default)` in `/tmp/aud/mut`. `scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Clarity.RH3002"` then passed 446 of 446. The span definition is shared with the operand check, but the spec examples at statement level (`var x = (u) < (v) > (w ?? u);`) are operand pairs. They are kept by `WouldJoinTypeArgumentListAcrossOperands`, not by this branch. | Add no-diagnostic tests for a pair between the operators of a holder-level span: an equals-value clause, a `return` statement, and an expression body, each with the pair inside a nested bracket (the tuple form above). One positive test that fails under the mutation is enough to pin the branch. Several parents cover the matrix. |
| 3 | low | `RH3002OperatorSpanUtilities.StandsBetweenJoiningOperators`, the `node.Parent == null` disjunct | — (dead branch) | – | PR-introduced | **Dead branch.** For every caller the root is a `CompilationUnitSyntax`. Its own span holds only usings and extern aliases (no binary expressions), attribute lists (their content is inside `[`…`]`, so it is not pushed), and members and global statements (holders, which are skipped). So `HasJoiningOperatorsAround(root, default, …)` can never return true. A pair in a directive condition returns before the walk. | Delete the disjunct, or keep it only if the owner wants parity with `GetSpanHolder`'s "or the root" and says so in the comment. |
| 4 | low | `RH3002OperatorSpanUtilities` class summary ("Span of a `<` or `>` operator for `RH3002TypeArgumentListUtilities`: …") | FC-031 | – | PR-introduced | **Stale class summary.** The class now also answers the analyzer's own guard directly (`IsUnnecessary` calls `StandsBetweenJoiningOperators`). The summary still names only `RH3002TypeArgumentListUtilities` as its client and only the operator's own span. | Widen the summary to the decision the class now owns: the span of a `<` or `>`, and whether a pair stands between a `<` and a later joining `>` of one span. |

#4 is confined to a comment and cannot reach compiled behavior. #3 changes compiled code, and #1 and #2 block, so the verdict is `findings`.

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A pair's `(` stands between a `<` and a later joining `>` of one span (`StandsBetweenJoiningOperators`) | For every non-parenthesized ancestor that owns a bracket open at the `(`, or is a holder, or is the root: that span's `<`/`>` binary expressions (`GetRelationalOperatorsOfSpan`). A `<` counts when `enclosingOpener < pos(<) < pos(()`. A `>` counts when `pos(>) > pos(()` and `IsFollowedByJoiningToken` holds. | `WouldJoinTypeArgumentListAcrossOperands` → `GetJoiningOperatorPositions` (the operator's innermost span, through `GetSpanHolder` and `GetInnermostOpeningBracket`) | The same span enumerator, the same follower set, and the same bracket and holder predicates (`GetEnclosingOpeningBracket`, `IsSpanHolder`). The `<` and the `>` always come from one span enumeration. The `<` must precede the `(`, and the `>` must follow it. | holds; the holder branch is untested (#2) and the root branch is dead (#3) |
| Shield: an inner pair is not kept by "between" towards a `<` in front of the innermost enclosing pair's `(` | `Parent.FirstAncestorOrSelf<ParenthesizedExpressionSyntax>(ascendOutOfTrivia: false)`. It crosses holders, and one position is applied at every level. | The enclosing pair's own `StandsBetweenJoiningOperators` | Traced. If `pos(<) < enclosing(` and `pos(>) > (`, then the outermost enclosing pair whose `(` follows the `<` has its own enclosing `(` before the `<`. So that pair is kept by the same check, and the shield never removes the last pair between the operators. A `<` inside the enclosing pair, at the same or a deeper level, counts, as the spec requires ("every other `<` and `>`"). Checked with `s02_shield_levels.cs`: `H(a < b, K(((s).Length)), c > (d + 1))` reports `(s)` and keeps `((s).Length)`. `M2((G < A), (X + (s).Length > (7)))` reports `(G < A)`, `(s)`, and `(7)`, then `(X + s.Length > 7)` in pass 2, and every pass compiles. | holds |
| A pair in a directive condition is not between the operators | `IsPartOfStructuredTrivia()`; the ancestor walk does not leave trivia | RH3002-011 (operand of `&&` in a directive, reported) | The pair is reported, and no fix is offered (`PairInDirectiveConditionBetweenLessThanAndGreaterThanIsReportedWithoutCodeFix`) | holds |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Span holder kinds (statement, member or accessor declaration, attribute) | `RH3002OperatorSpanUtilities.IsSpanHolder` (now the only copy; it replaces two inline copies). Other hits: `FluentChainCodeFixHelper.cs:80` and `ContinuationLineContributor.cs:95`, which decide unrelated things. `RH3106…Analyzer.cs:198` is a function lookup. | single owner |
| Tokens behind `>` that join (`(`, `[`, `&`, `^`) | `RH3002OperatorSpanUtilities.IsFollowedByJoiningToken`. Consumers: `RH3002TypeArgumentListUtilities.cs:249` and `:710`, and the new check. | single owner |
| Span operator enumeration | `RH3002OperatorSpanUtilities.GetRelationalOperatorsOfSpan`, shared by `GetJoiningOperatorPositions` and `HasJoiningOperatorsAround` | single owner |
| Pairs kept by RH3002-004's second paragraph vs the first paragraph's argument logic | `WouldJoinTypeArgumentListAcrossArguments` (pre-existing) and `StandsBetweenJoiningOperators` overlap for arguments between the operators. Both are refusals, so they cannot disagree into broken code. | already recorded as a follow-up candidate in `00-lead.md`; not a finding of the run |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The 14 no-diagnostic tests in `…BetweenOperatorsTests`. They cover: receivers (one line, several lines, a comment, a directive with disabled text); tuple elements; `K((a))`; a block lambda; an interpolation; an element access; a collection expression; followers `^`, `[`, `&`; and the nested cells 02, 03, 08. | No RH3002 diagnostic, and the input compiles | Any RH3002 diagnostic, or a compiler error in the test state | `Verify(source)` | adequate |
| `…FollowedByIdentifierAreReportedAndFixed`, `…OfDifferentSpansIsReportedAndFixed`, `…InFrontOfLessThan…`, `…BehindGreaterThan…`, `…InsideAPair…`, `PairDirectlyInsideAPair…`, `TupleElementsInsideAPair…` | The exact diagnostics and the exact fixed text, which compiles, with no diagnostics left | Another location or count, another fixed text, or a compile error in the fixed state | `Verify(source, fixed, diagnostics)` (incremental and Fix All) | adequate; the other side of the boundary is pinned for each no-diagnostic family (FC-003) |
| `ReceiverBeginningLeftOperandOfGreaterThanInsideAPairStaysUntilTheLiteralIsFixed` | Pass 1 reports `(G < A)` and `(7)`. The fix converges to `M(G < A, s.Length > 7)` in 4 incremental and 2 Fix All iterations. | Another first-pass set, or another iteration count or end text | `Verify` with iteration config | adequate |
| `PairInDirectiveCondition…WithoutCodeFix` | Reported, and no action is offered | An action is offered, or the diagnostic is missing | `VerifyNoCodeFixIsOffered` | adequate |
| `GetFixAllScenario` | Fix All fixes two receivers outside the operators and leaves the issue's line unchanged | The issue's line is changed, or the count differs | `BatchCodeFixTestsBase` | adequate; it covers the issue's "Fix All never writes a generic-looking invocation" goal |
| Changed `AmbiguousShapeTests`: named, `(C)`, literal, `((_t).B)`, and the two new `…BinaryRightOperandStay` tests | Pass-1 sets, iteration counts, and unchanged end texts as the change doc lists | Another pass-1 set or end text | `Verify` with iteration config | adequate |
| Changed `TypeArgumentListJoinTests`: the three `…NotStarting…IsNotReported` tests and `OperandNotStartingTheLeftOperandOfLessThanIsReportedAndFixed` | Not reported between the operators, and reported in front of the `<` | A diagnostic between the operators, or none in front of them | `Verify` | adequate |
| (missing) a between pair at a holder-level span | — | Mutation survives: 446 of 446 pass without the holder branch | — | **missing** (#2) |

## Failure classes dismissed
- FC-002: "between", "same span", and "inside another pair between the same operators" are each an explicit condition: positions against `enclosingOpener`, one span enumeration per level, and `IsPartOfStructuredTrivia`.
- FC-003: both sides of each boundary are tested. Pairs in front of the `<` and behind the `>` are reported. The follower is an identifier vs `(`, `[`, `&`, `^`. The operators of different spans are reported vs one span not reported.
- FC-004, FC-005, FC-019, FC-021 (trivia in the gap): the code fix is unchanged. The new guard reads token positions only. Comment and directive fixtures exist (`…WithACommentInFront…`, `…WithADirectiveBetween…`).
- FC-020: covered by the directive tests. A `<` or `>` in a directive is never part of a span, because the enumeration does not descend into trivia.
- FC-006, FC-022–FC-025, FC-036: no rewrite is added and nothing is renamed.
- FC-007, FC-009, FC-030: the code fix and its registration are unchanged.
- FC-008: the change only adds a `return false` path to the guard chain, so no pair is newly reported by that path, and the shield never leaves the operators without a kept pair between them (Guard scope, row 2). Kept pairs also stay in other pairs' `GetTokensWithoutParentheses(…, decisions)`, so another pair could in principle flip to reported. The parse check (`ParsesAsWrittenWithoutParentheses` with the reported set) still verifies such a report, so no unsafe Fix All follows. I found no input that shows a flip (Hints).
- FC-010–FC-014, FC-028, FC-038–FC-043: no formatter phase, no CLI path, and no unsupported shape. RH3002 removes these pairs only through its own code fix (skeptic, *Surfaces*).
- FC-015: single owners (Policy ownership).
- FC-016: sibling positions (receiver, whole argument, tuple element, nested argument list, lambda, interpolation, element access, collection expression, named argument, non-leading operand) are all covered by the positional cause. Holder-level spans are fixed too (#2 is only the missing test).
- FC-026: nothing is picked by position.
- FC-027: the multi-line form, nesting, and other enclosing scopes are traced. Lambda expression bodies, switch-expression arms, and conditional branches between the operators are kept (`/tmp/aud/fx/s03_switch_lambda.cs`: nothing reported, as reading A requires). The holder-level gap is #2.
- FC-029: not a paired key/value layout.
- FC-031: method summaries and inline comments match the code; only the class summary is stale (#4).
- FC-032, FC-035: expected values were derived from base behavior and from the change doc, then checked against head with the harness. No formatter is involved.
- FC-033, FC-034: the issue's own shape (the `int` form) is the first test. The `bool` form does not compile (CS0019), as the skeptic showed.
- FC-037: not a text-only change.
- FC-044: the guard reads token positions the syntax tree already gives. It models no compiler result.
- Matrices *Both sides of a removed token*, *Trivia in a gap*, *Documentation-comment ownership*, *Tokens that touch*, *Picking the last element*, and *Tab width* do not apply: the change removes, builds, or picks nothing.

## Architecture findings
_None._ #1 is a local algorithmic cost, and #2 a missing test. No two components own the same decision. The overlap of the two paragraphs of RH3002-004 is already a follow-up candidate.

## Hints
- Kept pairs remain in other pairs' `GetTokensWithoutParentheses(…, decisions)`. So the declaration, member-initializer, and generic-detachment guards could, in principle, report a pair they kept on `main`. Any such report still passes the parse check against the reported set, so it is safe, and I found no compiling input that shows it. No test asserts such a value.
- Check 10 (visible output): every changed or added expected value is covered. The no-diagnostic tests are covered by maintainer answer 1A. The `(C)` / named / `(B > (A + 1))` / non-leading operand changes are covered by answer 2A, listed in the change doc's *Decisions*. The reported-and-fixed values (`(z)` in front of the `<` or behind the `>`, the different spans, the inner pairs of a kept pair, `F(1 + (b) < a, …)`, cell 13, the directive) equal `main` under the unchanged RH3002-001, -002, -004 (operand clauses), and -011. The rule page is unchanged.
- At a holder-level span (`/tmp/aud/fx/s01_holder_tuple.cs`, with `> (w)` instead of `> (w ?? u)`), `(a)` and `(b)` move from pass 1 to pass 2 with the same end text. This is covered by answer 1A, and no test asserts it.

## Follow-up candidates
- **Pre-existing quadratic cost of RH3002's parse check.** `ParsesAsWrittenWithoutParentheses` rewrites the whole root (`root.ReplaceNodes`) and re-parses it for every pair the guards would report, so a file with many reportable pairs costs O(n²). Measured at base `5b674b5`, unchanged by this run:
  - 2000 one-line methods, each with `return (a) + 1;`: about 3.4 s.
  - 3000 such methods: about 9 s.
  - One block of 3000 statements `y = (a) + 1;`: about 27 s.
  - One argument list of 2000 `(a)` arguments: about 20 s.

  Structural cause: none. It is a local algorithm, since the parse check re-parses the tree, not the statement around the pair.
