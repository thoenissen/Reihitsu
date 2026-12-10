Role: auditor
Commit: c13b2c624a4e0aa7c337471b70e9b2fede23f98a
Verdict: #2077: findings; #2092: pass; #2093: pass

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The handovers' decisions were read as the run's record, not as targets.

## thoenissen/Reihitsu#2077

### Scope
Head c13b2c6, base `origin/main` 2e9d7af (merged; `git fetch` confirms the SHA). Full audit. Production diff: `RH3002OperatorSpanUtilities.cs`, `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs`, `RH3002TypeArgumentListUtilities.cs`. It matches 04-/06-implementer: B (one cached owner of span positions), C (the neighbour-token swap to `Reihitsu.Core.SyntaxTokenNavigationUtilities`), and D (the cast pre-pass `GetPairsThatWouldLeaveCast`). A stays a follow-up (decision 12).

### Findings
| # | Severity | Location | Failure class | Repeats | Scope relation | What goes wrong | Suggested change |
|---|---|---|---|---|---|---|---|
| 1 | high | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.GetPairsThatWouldLeaveCast` → `IsFollowedByCastOperand`, case `OpenBracketToken` (line ~216) | FC-046 (matrix *Cost on the analyzer path*, axis expression nesting depth); FC-031 | – | same requirement (decision 3: no cell of the matrix may be quadratic; decision 11 takes D, the cast guard, into the run) | The pre-pass calls `IsFollowedByCastOperand` once for every pair of the tree. For a pair followed by `[`, that call materializes every token of the pair's content (`GetTokensWithoutParentheses(...).ToList()`). Nested pairs followed by `[` therefore cost time quadratic in the nesting depth. Counterexample (kept pairs, 0 diagnostics): `var s = ((((a + 1)[0] + 1)[0] + 1)[0] ...);` with `dynamic a`, built as `e = "(" + e + " + 1)[0]"` N times. `scripts/apply-fix.sh --diagnostics-only RH3002` on head, both endings, startup about 2.9 s: N = 200 / 800 / 1600 / 3200 → 3.4 / 4.0 / 6.1 / 13.9 s total. 1600 → 3200 grows 3.3× net. The control with the same nesting and `.b` instead of `[0]` (`e = "(" + e + " + 1).b"`) stays flat: 3.4 s at 1600 and 3.9 s at 3200, so neither the parser nor another guard causes the growth. The method's summary says "the cost does not grow with the depth of the expression around a pair". That holds for the walk, but not for this call inside it. On `main` the same call ran once per parenthesized ancestor in `WouldLeaveCast`, so this cell was worse before the change (cubic, by reading). The change improves it but does not close it. The members that hold: the same nesting followed by `.`, `(`, `!`, `with`, a single pair followed by `[`, and `pluskept` (head: 3.0 s at 4000 and 4.1 s at 32000, against the skeptic's 10.8 s on `main`). | Make the `[` case read only what it needs: the first remaining token and the last remaining token of the content, with no list. Or decide `IsTypeShaped`, whose scan stops at the first non-type token, before `IsFollowedByCastOperand`. Add a cost cell for this shape. If the lead treats the shape as a rare class instead, record it as a follow-up member of the D class. |
| 2 | medium | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests` | FC-046, FC-017 | – | PR-introduced (test the change requires) | No cost test guards D (the cast guard's walk per pair) with a wide margin. 05-test-implementer relies on `KeptPairsInNestedInitializersAreAnalyzedInLinearTime`. Per 04-implementer, that test failed without D only at ratio 22.8 against the bound 20, a margin of 1.14. On a loaded machine, a revert of D can pass it. FC-046 asks that the regression exceed the bound "by a wide margin". The skeptic's own D cell, `pluskept` (expression depth over kept pairs), has no test. | Add a cell along expression depth over kept pairs, the `pluskept` shape or the finding-1 shape, sized so that the D regression clearly exceeds the bound on `main` and stays far below it on head. Record both ratios, as 05 did for C. |
| 3 | low | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.OnSyntaxTree` summary (line of 166 characters, "…the pairs whose removal could leave a cast, … The pairs are visited innermost first, so that the re-parse of a"); class summary of `RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests`, line 24 (187 characters) | – | – | PR-introduced | Edited summary lines were not re-wrapped. Each holds one very long line among the lines wrapped at about 120 characters. Comment only. | Re-wrap both summaries. |

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Span of an operator for the operand check (`GetJoiningOperatorPositions` local) | The `GetAncestry` link of the operator's binary expression: the nearest non-parenthesized parent with an own bracket open at `FullSpan.Start + 1`, or a span holder | Old `GetSpanHolder` + `GetInnermostOpeningBracket` at the operator's position | Agree. A parent's own tokens lie wholly in front of or behind a child, so a bracket open at the start of the expression is open at its operator. Both skip parenthesized expressions, and both include the holder's own brackets. They differ only in the root fallback for a binary `<`/`>` in structured trivia, which no directive or cref holds. | ok |
| Seeding of operand pairs and cast pairs as kept | Every pair of the tree, trivia included | The old guards in `IsUnnecessary`, which ran after the early exit for cast, lambda, anonymous-method, and switch content | Agree. Both guards are pure functions of syntax and take no decisions. Wherever either was true, the old `IsUnnecessary` returned false, which is the seeded value. Pairs that are not seeded lose only guards that were false for them. | ok |
| Pairs that could leave a cast (`GetPairsThatWouldLeaveCast`) | The `DescendantNodes` of each qualifying outermost pair's content, descending only through `ExpressionSyntax` and `ArgumentSyntax` (the predicate is also applied to the root) | The old upward walk `node is ExpressionSyntax or ArgumentSyntax` from the pair | Agree. The path condition is the same set of nodes in both directions. The directly nested case yields the outermost and the inner pair. Neither crosses into structured trivia. | ok (cost: finding 1) |
| Neighbour tokens (14 sites) | `SyntaxTokenNavigationUtilities.GetNextToken`/`GetPreviousToken` | `SyntaxToken.GetNextToken()`/`GetPreviousToken()` in their default form | The Core owner's contract is that result. It falls back to Roslyn at the edges of a tree or a structured trivia, and for zero-width candidates. | ok |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Operator positions of a span | `GetOperatorPositionsOfSpan` (`RH3002OperatorSpanUtilities.cs:291`), with the scanner `GetRelationalOperatorsOfSpan` only behind it (`:298`). Callers: the operand check through the local at `:53`, `StandsBetweenJoiningOperators` (`:116`, `:128`), and `HasJoiningOperatorsAbove` (`:166`). `GetJoiningOperatorPositions`, `GetSpanHolder`, and `GetInnermostOpeningBracket` are deleted. | one owner (decision 4 resolved) |
| Pairs that could leave a cast | `GetPairsThatWouldLeaveCast` (`…Analyzer.cs:242`), with its one caller at `:797` | one owner |
| Neighbour tokens in time independent of sibling count | `src/Reihitsu.Core/SyntaxTokenNavigationUtilities.cs`, reused unchanged. No raw `GetNextToken()`/`GetPreviousToken()` is left in the `RH3002*.cs` files. | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `KeptOperandPairsAlongOneLessThanChain…`, `…BehindAJoiningGreaterThan…`, `KeptLessThanOperandPairsInManyInitializerElements…`, `KeptPairsStartingTheRightOperand…` (B) | Linear analysis time; 0 RH3002 diagnostics; no AD0001 | Ratio > 20 for 8× size (main: 52.8–55.6) | `AssertAnalysisGrowsLinearlyAsync`: exact count list, parsed before measuring, min of 3–7 samples, processor and wall clock, LF and CRLF | adequate |
| `KeptPairsBeginningManyFieldInitializerElements…`, `KeptPairsEndingManyFieldInitializerElements…` (C) | Same | main 51.2 / 56.3; head 4.1–9.4 | same | adequate; the head margin for `tablerev` is about 2× |
| D (no dedicated test) | The cast guard's cost along expression depth | — | — | weak: finding 2 |

The helper creates a new `CompilationWithAnalyzers` per analysis, and the base sample runs 8 of them. A constant per-analysis overhead therefore lowers the ratio, which makes the test easier to pass. The measured ratios on `main` show that the margin still holds for the cells listed.

### Failure classes dismissed
- FC-004, FC-005, FC-019, FC-020, FC-021: no rewrite, join, or move. Diagnostics and fix output are unchanged. `CreateReplacement` changes only how it finds its neighbour tokens, not which tokens.
- FC-006, FC-022 to FC-029, FC-036, FC-045: no rewrite semantics, rename, or type reading changed.
- FC-007 to FC-009, FC-018, FC-030: the code fix is unchanged. It uses `IsFixable` and `CreateReplacement`.
- FC-010 to FC-014, FC-038 to FC-043: no formatter, precheck, or layout involvement.
- FC-044: no modelled compiler result was added. The seeding reuses the guards' own decisions.
- FC-001, FC-002, FC-003: guard spans checked above. No condition's boundary moved.
- FC-015, FC-016: see *Policy ownership*. Siblings of C are covered by the swap of all 14 sites. The sibling of D is finding 1.
- FC-031: comments checked. `ShouldReport`, `IsUnnecessary`, `OnSyntaxTree`, `GetPairsKeptByJoiningOperators`, and `WouldJoinTypeArgumentListAcrossOperands` describe the new code. The over-claim in `GetPairsThatWouldLeaveCast` is part of finding 1. The stale `RewriteParseUtilities.ParsesAsWritten` claim moved to the A follow-up (decision 13).
- FC-032: the cleaner's Release build and RH3002 run are at bb6b6e3, the last compiled change (a4bcd7e) included.
- FC-033, FC-034, FC-035: the cost tests run LF and CRLF on the analyzer surface and use the skeptic's shapes. The expected counts come from `main`.
- FC-017: see finding 2.

### Architecture findings
_None._ The skeptic's finding (two derivations of a span) is resolved: one cached owner.

### Hints
- `RH3002TypeArgumentListUtilities.IndexOf` scans the argument list linearly for every argument or tuple-element pair that reaches `WouldJoinTypeArgumentListAcrossArguments`, so it is quadratic over a long list of such pairs. Today A masks it, because every such pair that the guards report goes through the parse check. Once A is fixed, it shows on the skeptic's `args` cell. It is pre-existing and not exposed by the run.
- Nested reported receivers cost far more than quadratic: `e = "(" + e + ")[0]"` with `dynamic a` took 8.3 s at depth 200 and 556 s at depth 800, both endings, 400 / 1600 diagnostics. This shape is reported pairs, so it belongs to mechanism A. The parse check of each pair removes every reported pair nested inside it, through `ReplaceNodes` on a deep tree. It is not traced further.

### Follow-up candidates
- Add both hints to the existing A follow-up (`00-lead.md`, *Follow-up candidates*), as cells of the parse check: argument-list pairs (with the `IndexOf` scan to fix alongside), and nested reported receivers `((a)[0])[0]…`. The structural cause is the same: each reported pair rewrites and re-parses work that grows with its surroundings.

## thoenissen/Reihitsu#2092

### Scope
As for #2077. The production part is `StandsBetweenJoiningOperators` + `HasJoiningOperatorsAbove` in `RH3002OperatorSpanUtilities.cs`.

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| Spans above the first link (`HasJoiningOperatorsAbove`, memo `spansAbove` keyed by link and enclosing opener) | The upper links' spans, compared with the pair's position and enclosing opener | The old loop over every link with `HasJoiningOperatorsAround` | Agree. A span above link k skips link k's bracket pair or holder (`PushNodesOfSpan` with the expected opener; holders are skipped). Its operators therefore lie in front of or behind that contiguous region, and the answer is the same for every position inside it. The memo keeps the enclosing opener in its key. The new early stop `enclosingOpener >= region start` is sound: then every upper `<` lies at or in front of the enclosing opener, or behind the position. A true or false found at link j is valid for every passed link k ≤ j, because the spans above k include those above j. Switch-expression and cast nodes, whose own brackets cover only part of the node, were checked: the argument is about the bracket region, not the node. | ok |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Operator positions of a span | As under #2077 | one owner |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| `KeptPairsAlongAnElseIfChain…`, `…InNestedIfStatements…`, `…InNestedArgumentLists…`, `…InNestedLambdaBlockBodies…`, `…InNestedBracketedArgumentLists…`, `…InNestedInitializers…`, `…InNestedTuples…`, `…InNestedArgumentListsWithJoiningOperators…` (`nestops`) | Linear in nesting depth; 0 diagnostics | Ratio > 20 (main: 42.0–68.3) | Ratio helper, four pairs per level to stay above noise | adequate. `…InNestedInitializers…` doubles as the weak D guard (finding 2 of #2077) |

### Failure classes dismissed
As for #2077. FC-046 is covered by the eight cells. The decision that the set of pairs stays unchanged is pinned by `…BetweenOperatorsTests` and `…TypeArgumentListSpanTests`.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2093

### Scope
As for #2077. The production part is the deletion of `ClosesPrecedingTypeArgumentList` (a4bcd7e). The spec part is RH3002-004 (41f4c77, 61d2990).

### Findings
_None._

### Guard scope
| Decision | Inspected span | Counterpart predicate | Agreement | Verdict |
|---|---|---|---|---|
| A closing argument behind an opening argument | `IsPrecededByOpeningArgument(arguments, index, out d) && CanCloseTypeArgumentList(argument, d)` | The deleted `ClosesPrecedingTypeArgumentList` | Agree. It is the same backward loop with the same two tests, and `arguments[index]` is `argument` because `index = IndexOf(arguments, argument)` and the parent is the list. | ok |

### Policy ownership
| Policy | Owners found by rg | Verdict |
|---|---|---|
| Backward scan for an opening argument | `IsPrecededByOpeningArgument` (`RH3002TypeArgumentListUtilities.cs:260`, called at `:162` and `:170`) | one owner |
| Argument join of RH3002-004 | The spec states it once: the first paragraph covers the opening pair and identifier followers, the second covers `(`, `[`, `&`, `^`. The code keeps the redundant branches in `WouldJoinTypeArgumentListAcrossArguments`, because the opening pair's forward scan needs them (decisions 7 and 14). | accepted by decision; no output depends on it |

### Assertion adequacy
| Test | Invariant | Falsifying observation | Helper | Verdict |
|---|---|---|---|---|
| The six new `DeclarationReadingTests` (continuing pair: tuple `u`/`v`, `out`, `is`; bare and parenthesized closer) | RH3002-004: the continuing pair stays when the join would declare, and is reported and fixed when the closer keeps its pair | A diagnostic on `(E)` in `u`, or none in `v` | `Verify` with exact markup and fixed code (batch base) | adequate |
| The three tags added in `AmbiguousShapeTests` | Unchanged | — | unchanged | adequate |

*Visible output is decided:* every added expected value states `main`'s output (green there, per 03-test-implementer). The unchanged first sentences of RH3002-004 demand it: the pair that keeps the parser's reading stays, and the other is reported. No output question is open.

### Failure classes dismissed
FC-015 is resolved by the spec statement and the scan merge. FC-031: the summary of `WouldJoinTypeArgumentListAcrossArguments` names behavior, not the deleted helper. FC-035: the expected values come from `main`. Other classes as for #2077.

### Architecture findings
_None._

### Hints
_None._

### Follow-up candidates
_None._

## Whole run

- State: the checkout is c13b2c6. `origin/main` is 2e9d7af and is an ancestor of the head. `git status` is clean before this handover.
- Lane: `scripts/lane-check.sh bug-fix` → "LANE CHECK: confirmed — claimed bug-fix, diff needs bug-fix". There is no edit outside the run's components (check 9).
- No `TODO`, no commented-out code, and no tracker numbers in the changed source (check 8).
- Measurements: `scripts/apply-fix.sh --diagnostics-only RH3002` over fixtures in `/tmp/audit-rh3002` (outside the repository), timed with wall clock and including tool start-up (empty fixture 2.9 s). No test was re-run. The cleaner's build and the roles' focused results are trusted.
