Role: auditor
Commit: d50e2c6b49debd5b34d5331726d04f5581a0af32
Verdict: findings

My prompt carried no intended fix, suspected cause, or hoped-for verdict, and none was used.

## Scope

- Head: d50e2c6b49debd5b34d5331726d04f5581a0af32. The checkout matches it, and the working tree was clean.
- Base: `origin/main` 268afcfff042a68f619c226a8e05464e40d7a881. `git fetch` confirms this SHA, and it is an ancestor of the head.
- This is a full audit of issue #2076, the first audit of the run.
- The diff matches the handovers:
  - production: one file, `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` (the two position switches, plus `IsSimpleNameContent`);
  - four RH3002 test files;
  - the spec, the ledger, and the change doc;
  - the work files.
- `scripts/lane-check.sh behavior-change`: confirmed.

Probes ran outside the repository, under `/tmp/aud2076`:
- `compile` means `scripts/compile-fixture.sh`;
- `diag` means `scripts/apply-fix.sh --diagnostics-only RH3002`, run on the head build.

Every `diag` run covered both LF and CRLF, and the two line endings gave the same result.

## Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.ParsesAsWrittenWithoutParentheses`, the `catch (InsufficientExecutionStackException)` that returns `true`. Decision 11 makes it the only owner of RH3002-013 and RH3002-014 | FC-001, FC-044 | – | new mechanism | RH3002-013 and RH3002-014 have no guard, so only the re-parse keeps those pairs. When the re-parse is refused for stack depth, it falls back to "report", and pairs that both requirements say MUST NOT be reported are reported. **Counterexample** (fixtures `f4/Deep.cs`, `f6/Deep2.cs`): `var s = F([(with(5))]) + G([(..a)]) + H(from p in xs select (f = y => from b in ys select b) into g select g) + K([(with(5)).ToString()]) + a + a + … (20 000 terms);`, using `static int with(int x)` and `F(List<int>)`. `diag` reports `(with(5))` (element), `(..a)` (element), `(f = y => from b in ys select b)` (in front of `into`) and `(with(5))` (receiver at the element start). The same pairs in a method with a short `… + a` are not reported. **Members that fail:** the RH3002-013 `..` element, the `with (` element and the `with (` receiver at the element start (the receiver one was already exposed on `main`, through the class-2 gap), and the RH3002-014 lambda-body follow. The other RH3002-014 follows have the same cause by trace. **Members that hold:** RH3002-015 (`select (p)` in the same statement stays unreported, because it has a guard of its own) and the RH3002-004 readings that the guards model. If applied, the fix would write `[with(5)]` (an empty list with capacity 5) or move `into` into the lambda, so the code would compile with a different meaning. At this depth, `scripts/apply-fix.sh RH3002` aborted with "Insufficient stack", so I did not see a rewritten file. The wrong diagnostic is confirmed. | The input class is rare, so refuse it: when the re-parse cannot run, keep the pair instead of reporting it. That one line in the `catch` refuses the class by its cause. It also changes the output of the existing deep-chain tests (`ParenthesesAtDeepEndOfBinaryChainAreReported` and its siblings in `…AmbiguousShapeTests`), which expect a report at the deep end today. The lead decides whether that is acceptable or whether the refusal is narrowed. |
| 2 | medium | `WouldStartDeclaration` / `OpensDeclarationPosition` (case `UsingStatementSyntax`) used for the new `using`-resource position of RH3002-001 | FC-001 | – | same requirement | The guard treats "a name, pointer asterisks, then an identifier" as a declaration. In a `using` resource, however, the parser reads `name * identifier` as an expression unless `=` follows the identifier. `using (a * b)` with a user-defined `D operator *(D, D)` (`D : IDisposable`) compiles (`f2/B1.cs`). RH3002-001, together with RH3002-004 ("as a local declaration"), therefore requires reporting the pair, but the code keeps it. **Not reported** (`f3/U1.cs`): `using ((a * b))`, `await using ((a * b))`, `using ((a.b * b))`, `using ((a * b.b))`. The operand `using ((a) * b)` fails for the same cause and is not reported on `main` either (pre-existing, RH3002-002). **Holds:** `using ((a * b = c))`, where the parser does read a declaration; kept by trace. The generic shape `using ((a < b > c))` is over-kept in the same way, but compiles only with user-defined `<` and `>`. | Rare input (a user-defined `*` that yields a disposable), so refuse the class in the spec rather than in code: state in RH3002-004 or RH3002-001 that, in a `using` resource, a content of a name, pointer asterisks and an identifier keeps its pair. The output equals `main`, where this was not reported. |

## Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| RH3002-015 simple name (`IsSimpleNameContent`) | Content of the pair through directly nested pairs (`GetUnparenthesizedExpression`), tested for `IdentifierNameSyntax` | Compiler's degenerate-query test on the `select`/`group` expression syntax (identifier name); spec RH3002-015 "through the pairs inside it, an identifier without type arguments" | Agree. It keeps every simple name, not only the range variable behind a clause, as answer 1B decided. `@x` holds (tested); `this` and a member access are reported (tested). | ok |
| `group` exemption | `groupClause.ByExpression == pair \|\| !simple name` | RH3002-015: the key after `by` is reported around any content | Agree. `by (x)` is reported, and that is tested. | ok |
| `using` resource position | `usingStatement.Expression == pair` | `OpensDeclarationPosition` (same span) → `WouldStartDeclaration` token model; Roslyn's `using` declaration lookahead | Same span, but the token model differs from the parser (#2) | finding #2 |
| RH3002-013 / RH3002-014 (no guard; decision 11) | Whole-root re-parse of the pair together with the reported pairs inside it | Spec MUST NOT at any depth | Fails where the re-parse is refused for stack depth (#1) | finding #1 |
| `?:` condition | `conditionalExpression.Condition == pair` | RH3002-001: a branch is not a whole-expression position | Agree. Branches are not reported (`OnlyTheConditionOfAConditionalExpressionIsReportedAndFixed`). `(c)?[1]:[2]`, `(c) ?[1] : [2]` and `(c)? [1] : [2]` are reported, and the unparenthesized forms compile as conditionals (`f1`, `f2`). | ok |
| Expression in front of `with`, and postfix `!` | `WithExpression.Expression == pair`; every `PostfixUnaryExpressionSyntax` | `IsFollowedByCastOperand` (`!`, `with`), `GetPairsThatWouldLeaveCast` | Agree. `((r)) with`, `((s))!` stay; `((_t)._v) with` takes two passes as the spec states. | ok |
| Anonymous member value | `NameEquals != null` | `WouldStartMemberInitializer` (`NameEquals == null` branch); CS0746 for an unnamed pair | Complementary | ok |
| `goto case` | `IsKind(GotoCaseStatement)` | A `goto` label cannot hold a pair | Agree | ok |
| Array sizes | Any `ArrayRankSpecifierSyntax` parent | A size exists only in an array creation or `stackalloc` in compiling code | Agree | ok |
| Prefix operand kinds | 9 kinds, now every `PrefixUnaryExpression` kind | `KeepsNegatedLiteralALong` (only unary minus) | Agree | ok |

## Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Which parent is a reported position | `IsWholeExpressionPosition`, `IsOperandOrReceiverPosition` in the RH3002 analyzer only. `rg IsWholeExpressionPosition\|IsOperandOrReceiverPosition src` finds no other hit. `rg UsingStatementSyntax\|SelectClauseSyntax\|GroupClauseSyntax\|ExpressionElementSyntax\|SpreadElementSyntax src/Reihitsu.Analyzer* src/Reihitsu.Core` finds RH1002, RH5005, RH4115, `CommentPositionUtilities`, `StatementBlockParentPolicy`, `SyntaxIndentationUtilities` and `BlankLineSpacingPolicy`, and none of them decides parentheses. | one owner |
| Parse safety of a removal | `ParsesAsWrittenWithoutParentheses` → `Reihitsu.Core/RewriteParseUtilities.ParsesAsWritten`. No guard restates RH3002-013 or RH3002-014. | one owner (its stack fallback is #1) |
| Simple-name content | `IsSimpleNameContent`, built on the shared `GetUnparenthesizedExpression` (also used by `KeepsNegatedLiteralALong`, `IsSafeThrowExpressionOperand`, and `RH3002TypeArgumentListUtilities`) | one owner |
| Declaration reading at a `using` resource | `OpensDeclarationPosition` / `WouldStartDeclaration` only. It disagrees with the parser (#2), but there is no second copy. | one owner |
| Removal written by the fix | `CreateReplacement` and `IsFixable`, shared by the analyzer and `RH3002…CodeFixProvider` (single fix and Fix All). The provider makes no position decision. | one owner |

## Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| D: spec examples of RH3002-001, -013, -014 and -015, positive and negative | Exact diagnostics and the exact fixed text | A missing or extra marked span, or a different fixed text | `Verify(source[, fixed])`, a Roslyn verifier with markup and Fix All | adequate |
| D/O `Nested…AllReportedAndFixed` | Nested pairs converge in one Fix All iteration | A second iteration being needed | `NumberOfFixAllIterations = 1` | adequate (FC-007) |
| O and R: two-pass receiver chain (`((_t)._v) with`, `((_t)._s)!`) | Pass 1 reports only the outer pair; pass 2 reports the inner one | The inner pair reported in pass 1, or no convergence | `Verify` with 2 or 4 incremental and 2 Fix All iterations, plus `ApplyCodeFixAsync` / `TryApplyCodeFixAtAsync` for the middle stage | adequate |
| D/O `FixSeparates…`, `MultiLine…` | Keyword joins (`select(x+a)into`, `goto case(2)`, `(a)switch`, `orderby(x)descending`, `on(x)equals(y)`) and a line break inside the pair, under LF and CRLF | Tokens merging, or the line ending changing | `VerifyEachCodeFixWithEndOfLine` | adequate |
| D `CommentInside…` and `ConditionalDirective…` | The fix is withheld for a comment or a directive inside the pair, and the diagnostic stays | A fix being offered | `VerifyNoCodeFixIsOffered` | adequate |
| D/O `GetFixAllScenario` | Three identical pairs fixed together (FC-026) | Stale positions after the first fix | Batch base | adequate |
| K: three cost tests on `into` | Linear growth, and an exact diagnostic count (0, 1, 0) | A quadratic follow, or a wrong keep or report decision | `AssertAnalysisGrowsLinearlyAsync` | adequate for what they claim. Each holds a single pair, so they measure the re-parse of one pair; the list-length cost is the FC-046 follow-up. |
| None | RH3002-013 and RH3002-014 hold where the re-parse is refused for stack depth | — | — | missing (#1); the test belongs to whatever refusal the lead picks |

## Failure classes dismissed
- **FC-002:** RH3002-015's "through the pairs inside it" is an explicit condition (`GetUnparenthesizedExpression`). RH3002-013 and RH3002-014 have no predicate of their own (#1 covers their only owner).
- **FC-003:** both sides are tested for every new position and exception (primary versus other content, `select (x)` versus `select (x + 1)` and `(this)`, `(..a)` versus `(a..b)` and `((..a) + b)`, a query before `into` versus a query closed by `)`, `]` or `}`).
- **FC-004, FC-005, FC-019, FC-020, FC-021:** the shared fix path `CreateReplacement` and `IsFixable` is unchanged and does not consult the parent. The new positions have one cell each for comments outside the pair, a comment inside, a directive inside, and keyword joins under LF and CRLF.
- **FC-006:** the only parse-preserving meaning changes in the new positions are the degenerate `select`/`group` translation, which RH3002-015 guards. `-2147483648` occurs only behind a unary minus (RH3002-012, unchanged). The tuple-name inference is irrelevant: an unnamed anonymous member cannot hold a pair (CS0746). Parse changes (`[..a]`, `[with(5)]`, `into`, `?[`) are caught by the re-parse, except under #1. Language versions: the re-parse uses the tree's own options.
- **FC-007, FC-008:** one Fix All iteration for nested pairs. The two-pass receiver chain is decided by RH3002-004 and decision 5.
- **FC-009:** the fix is offered only when `IsFixable` holds.
- **FC-010, FC-011, FC-012, FC-028, FC-029:** no formatter change.
- **FC-013, FC-014:** RH3002 is not a layout rule, and no formatter phase adds or removes parentheses.
- **FC-015, FC-016, FC-027:** see *Policy ownership*. The parents come from the Roslyn types (skeptic's list, checked against the switch arms). Multi-line forms and nesting are tested, and the sibling positions `case (1):` and `ref (a)` stay unspecified by the spec.
- **FC-017:** see *Assertion adequacy*.
- **FC-018, FC-036:** no rename.
- **FC-022, FC-023:** literals pass through unchanged (`WithTriviaFrom`). A verbatim identifier is tested (`select (@x)`).
- **FC-024, FC-025:** no declaration or member kind is involved.
- **FC-026:** Fix All over identical elements is tested.
- **FC-030:** the fix replaces only the pair.
- **FC-031:** the summaries of both position methods and of `IsSimpleNameContent` describe the new code. `ParsesAsWrittenWithoutParentheses` still describes its stack fallback correctly.
- **FC-032:** a fresh build on head was used for every probe.
- **FC-033, FC-034:** this is a behavior change, not a reproduction.
- **FC-035:** the expected values came from the spec (05 and 07). The production code was read only for scope.
- **FC-037:** not applicable.
- **FC-038 to FC-043:** no unsupported shape is declared.
- **FC-044:** RH3002-015 is drawn by its content, not by modelling the translation. RH3002-013 and RH3002-014 ask the parser (but see #1).
- **FC-045:** no type is read.
- **FC-046:** `IsSimpleNameContent` is linear in nesting depth and is called only for the `select`/`group` pair. The superlinear cost of many reported pairs in one member is pre-existing, already a follow-up (`00-lead.md`, decision 7), and now reachable through `[(a), (a), …]`, `new { … }`, and queries.

Self-hosting: `scripts/test.sh --no-build --project selfhosting --filter "Name~RH3002"` gave 58 passed, 0 failed. The analyzer row runs the head's RH3002 over the repository's own source.

## Architecture findings
_None._ Finding #1 is a fail-open fallback in the one owner of the decision, not two owners. Decision 11 deliberately avoids a second copy.

## Hints
- In fix mode at the 20 000-term depth (`f5/DeepFix.cs`), `scripts/apply-fix.sh RH3002` stopped the whole run with "Insufficient stack…" instead of reporting one failed fixture. I did not establish which component threw: the code fix's `ReplaceNode` or `ReplaceNodes`, or the runner's own compile or format step. Uncertain, not a finding.
- `IsOperandOrReceiverPosition` now lists all nine `PrefixUnaryExpression` kinds. The list is correct; this is an observation only.

## Follow-up candidates
- **Possibly pre-existing on `main`:** at the deep end of a binary chain deeper than the stack, where the analyzer reports pairs (`ParenthesesAtDeepEndOfBinaryChainAreReported`), the RH3002 code-fix surface appears to abort with `InsufficientExecutionStackException`. Structural cause: the fix and the re-parse both rebuild the tree recursively from the root down to the pair. Unconfirmed: needs a run on `main`, separating the fix from the runner (see *Hints*).
- The FC-046 list-length cost is already recorded in `00-lead.md`.
