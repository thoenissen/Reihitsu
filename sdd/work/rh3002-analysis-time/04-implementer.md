Role: implementer
Commit: 1f08f27
Verdict: #2077: blocked (mechanism A, 5 cost tests); the 4 mechanism-B tests and the 2 linear controls pass. #2092: tests pass. #2093: tests pass (no code change, decision 7)

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The handovers' prescribed directions were not used as a target. Decisions 4, 6, 7, and 9 were applied as recorded. Decision 5 was overtaken by two of the run's own tests (see *Disputed tests or scope*).

## thoenissen/Reihitsu#2077

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002OperatorSpanUtilities.cs` | Deleted the uncached route `GetJoiningOperatorPositions`, together with `GetSpanHolder` and `GetInnermostOpeningBracket`. `GetPairsBetweenJoiningOperators` is now `GetPairsKeptByJoiningOperators`. It returns the pairs between the operators and also the operand pairs, and it is the one owner of a span's operator positions (decision 4). The operand check reads the positions through the cached `GetOperatorPositionsOfSpan`. It finds the span key from the memoized `GetAncestry` link of the operator's binary expression, not from an ancestor walk per operator | RH3002-004 (unchanged behavior) |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002TypeArgumentListUtilities.cs` | `WouldJoinTypeArgumentListAcrossOperands` takes the position lookup as a delegate from the owner. Its per-call `sharedPositions` cache is gone. Every `GetNextToken()` / `GetPreviousToken()` call goes through `Reihitsu.Core.SyntaxTokenNavigationUtilities` (cause C, see below) | RH3002-004 |
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer.cs` | The operand guard has moved out of `IsUnnecessary` into the seeding of `decisions`. `WouldLeaveCast`, which walked every expression ancestor per pair (cause D), is replaced by `GetPairsThatWouldLeaveCast`. That method checks each outermost pair once and visits only its content, and its result is seeded as kept. Neighbour tokens go through `SyntaxTokenNavigationUtilities` (cause C). Comments updated (FC-031): `ShouldReport`, `IsPrimaryContent`, `IsUnnecessary`, `OnSyntaxTree` | RH3002-001…004, 006 (unchanged behavior) |

The seeding is output-neutral by construction. A guard that returns true makes `IsUnnecessary` false, and that is the value seeded. The pairs the new cast pre-pass yields are exactly those the old walk returned true for: for each qualifying outermost pair, the pair and its directly nested pair when the content is parenthesized, and otherwise every pair reached from the content through expressions and arguments only. Every existing RH3002 test passes unchanged (469 of 474; the 5 failures are the cost tests below).

### Policy owners
- Span operator positions: `rg -n "GetRelationalOperatorsOfSpan|GetOperatorPositionsOfSpan\(" src --type cs`. The only remaining scanner is `GetRelationalOperatorsOfSpan`, behind `GetOperatorPositionsOfSpan`, which is called from `GetPairsKeptByJoiningOperators` (operand check), `StandsBetweenJoiningOperators`, and `HasJoiningOperatorsAbove`. Nothing in `src/Reihitsu.Core` decides spans.
- Neighbour tokens in log time: `rg -ln "SyntaxTokenNavigationUtilities" src` finds the owner `src/Reihitsu.Core/SyntaxTokenNavigationUtilities.cs` and its existing callers in Core and the formatter. It is reused unchanged. `rg -n "\.GetNextToken\(\)|\.GetPreviousToken\(\)" src/Reihitsu.Analyzer/Rules/Clarity/RH3002*.cs` now finds 0 sites.

### Tests run
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3002StatementMustNotUseUnnecessaryParenthesesAnalysisCostTests"`: the 4 B cells pass, `ltkept`, `ltafter`, `widelt`, and `wideltmid`, and so do both linear controls. The 5 A cells fail (below).
- Before the C and D changes, `widelt` still failed at a ratio of 28.4 (CRLF). A scratch benchmark, outside the repository, showed a `widelt` element's closing `)` costing one `GetNextToken` walk over the initializer's child list. After the swap, `widelt` analysis times were 1.4 / 2.8 / 5.1 / 9.7 ms for 100 / 200 / 400 / 800 elements, which is linear.

### Blocked: mechanism A (the parse check)
Failing tests, ratio per analysis under LF on the final tree: `ReportedPairsInManyStatementsOfOneBlockAreAnalyzedInLinearTime` (37.8), `…ManyMembersOfOneTypeAreAnalyzedInLinearTime` (50.9), `…ManyTypesOfOneCompilationUnitAreAnalyzedInLinearTime` (45.4), `…ManyArgumentsOfOneListAreAnalyzedInLinearTime` (88.5), and `ReportedOperandPairsAlongOneAdditionChainAreAnalyzedInLinearTime` (92.6).

Measured cause (scratch benchmark over `stmts`, one change per pair): Roslyn's incremental re-parse `tree.WithChangedText(...).GetRoot()` costs time proportional to the width of the lists on the path to the change. It took 349 / 451 / 1373 ms for 400 / 800 / 1600 re-parses of a block of the same size. `root.ReplaceNode` grows the same way, at about a fifth of that cost (48 / 115 / 268 ms). So every exact parse check of one pair on the whole tree costs O(list width), and the analysis is quadratic. The `pluspairs` cell shows that no per-pair check can be linear. All N reported pairs sit in one statement, so even a re-parse of just the enclosing statement costs O(N) per pair.

Options, none built:
1. **Check the Fix All rewrite once.** Re-parse the tree with every guard-reported pair removed, and fall back to the per-pair check only where the result differs. This changes the question from "this pair's removal parses as written" to "all removals together parse as written". A pair whose removal alone is misread, but whose removal together with the others is not, would then be reported. That puts a reported diagnostic in question → output question / spec change of the parse-check sentence of RH3002-004.
2. **Parse only a slice** (the statement or the member) with `SyntaxFactory.Parse*`. The slice loses the parser's context (async method or lambda for `await`, query, top-level statements, `field` keyword context). Making it safe means predicting the parser's context, a prediction of another component, which `sdd/policy.md`, *Code-fix coverage*, refuses. It would also leave `pluspairs` quadratic.
3. **Bound the parse check by size.** This is the skeptic's option. Beyond the bound the guards' decision stands, which changes diagnostics → output question.
4. **Accept A as a rare quadratic class.** That means retargeting or removing the five A tests, a test change that is the lead's to route.

The change needed for option 1 or 3 is small (well under 100 lines, no new type). What blocks them is the visible output, not the size.

### Disputed tests or scope
- **Causes C and D are taken in, contrary to decision 5 (follow-ups).** The run's own tests require them. `KeptLessThanOperandPairsInManyInitializerElementsAreAnalyzedInLinearTime` (`widelt`, a B cell of #2077) still failed at 28.4 after the B fix. Each pair `(a + 1)` ends an initializer element, and Roslyn's `GetNextToken` walks the initializer's children from the start (C, now traced). `KeptPairsInNestedInitializersAreAnalyzedInLinearTime` (#2092) still failed at 22.8, because `WouldLeaveCast` climbs through every nested `InitializerExpressionSyntax`, which is an `ExpressionSyntax` (D). Both fixes are small. C swaps 14 call sites to the existing Core owner, with no new code. D replaces a walk with a pre-pass of about the same size, a few lines more with its comment. The lead may treat them as adjacent fixes or ask to revert. Reverting makes those two tests fail again.
- **Structural move (decision 4):** the operand guard and the cast guard are no longer links of the `IsUnnecessary` chain. They are decided for the whole tree before it, in the same way as the between-operators pairs already were. `WouldJoinTypeArgumentListAcrossOperands` gained a delegate parameter, an internal signature change with one caller.
- The C swap also covers the neighbour lookups of `CreateReplacement`, which the code fix calls. The values are the same by the owner's contract, and the RH3002 code-fix tests pass.

### Follow-up candidates
- Decision 9 (`RewriteParseUtilities.ParsesAsWritten` claims "the cost does not grow with the size of the document"): not corrected, because the parse check was not changed. The measurements above contradict the claim. It belongs with whatever the lead decides for A.
- The skeptic's field-initializer `table` / `tablerev` shapes (C) are now covered by the same swap. There is no test for them. If the lead keeps C in the run, the test implementer may add a cell.

## thoenissen/Reihitsu#2092

### Changes
| File | What changed | Requirement |
|---|---|---|
| `src/Reihitsu.Analyzer/Rules/Clarity/RH3002OperatorSpanUtilities.cs` | `StandsBetweenJoiningOperators` checks only the first link's span per pair. The spans above it are answered by the new `HasJoiningOperatorsAbove`, which is memoized per link and enclosing opening parenthesis in `spansAbove`. A span above a link holds no operator inside the link's bracket pair or holder, because its scan skips both. So the answer is the same for every position inside the link, and it is false when the enclosing `(` lies inside the link. Each link is passed once, which makes the walk linear in the nesting depth, `nestops` included (decision 6) | RH3002-004 (unchanged set of pairs) |

### Tests run
All 8 #2092 cost tests pass in the same filtered run, `nestops` and the nested initializers included (the latter after D, see #2077). The `…BetweenOperatorsTests` and `…TypeArgumentListSpanTests`, which pin the set of pairs, pass.

### Disputed tests or scope
D, as stated under #2077.

### Follow-up candidates
_None._

## thoenissen/Reihitsu#2093

No production change (decision 7). Restricting the closing and continuing routes of `WouldJoinTypeArgumentListAcrossArguments` to the declaration follower adds conditions: `precedingDeclarationEnd != null` in `ClosesPrecedingTypeArgumentList`, and a `declarationEnd != null` check on the continuing branch. The joining branch of `CanCloseTypeArgumentList` is still needed by the opening pair's forward scan, so no line can be deleted. The "Done when" item about deleting the duplicated cases therefore drops, and RH3002-004 states the rule once in the spec (41f4c77, 61d2990). The six new `DeclarationReadingTests` and the three tagged tests pass.

Adjacent cleanup candidate, not done: `ClosesPrecedingTypeArgumentList` repeats the backward scan of `IsPrecededByOpeningArgument` line for line. `IsPrecededByOpeningArgument(arguments, index, out var d) && CanCloseTypeArgumentList(arguments[index], d)` would replace it and delete about 20 lines. It is not the duplicated decision the issue names, and it is output-neutral.

## Whole run

### Production diff size
`git diff --shortstat origin/main...HEAD -- src`: 3 files changed, 155 insertions(+), 179 deletions(-). No new type and no new public member. The new private or local members are `HasJoiningOperatorsAbove`, `GetPairsThatWouldLeaveCast`, and the local function `GetJoiningOperatorPositions`.

### Deleted special cases
_N/A._

### Tests run
- `scripts/format.sh` over the three changed files: 1 file reformatted (`RH3002OperatorSpanUtilities.cs`), included in 1f08f27.
- `scripts/build.sh --configuration Debug`: 0 warnings, 0 errors.
- `scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH3002"`: Failed 5, Passed 469, Total 474. The failures are the five A cells.
- `scripts/test.sh --configuration Debug --project analyzer`: Failed 5, Passed 14381, Total 14386. The failures are the same five.
- `scripts/test.sh --configuration Debug --project architecture`: Passed 282 of 282.
- Core was not changed, so the `RewriteParseUtilities` callers are unaffected. `SyntaxTokenNavigationUtilities` was only called, not changed.

### Architecture findings
_None new._ Decision 4's finding is resolved: one cached owner of span positions, shared by the operand check and the between-operators check.
