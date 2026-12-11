Role: test implementer
Commit: b5ebdf2
Verdict: #2149: reproduced; #2146: tests written

The prompt named the inputs and the decision rows to cover. It carried no intended fix, suspected cause, or hoped-for verdict.

Every test is in `Reihitsu.Formatter.Test` on `FormatterTestsBase.AssertRuleResult`, which checks the first pass, a second pass, and the per-phase stability check under LF and CRLF. Expected values come from the spec examples of FMT-BREAK-014 and FMT-BREAK-063, from the inline cases in FMT-BREAK-014, and from the decided outputs in `00-lead.md` rows 6, 9, and 10. Where no example writes a cell out, the expected value is the shape the requirement gives, with columns taken from the matching spec example. For the cells whose output does not change (comment, directive, and boundary cells), the expected value is today's output, and the test passes on b5ebdf2. "Fails now" means the test fails on b5ebdf2 (no production change) on the issue's own expected-versus-actual difference: either the list is still wrapped (`,⏎<next element>`) where the requirement joins it, or the collection expression is not yet one element per line on the first pass. I checked each failure message.

## thoenissen/Reihitsu#2149

### Tests

File `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/TypeParameterAttributeArgumentChainJoinTests.cs` (D1, `00-lead.md` row 6):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleChainJoinInsideATypeParameterAttributeArgumentLeavesTheListJoined` (FMT-BREAK-014's last example, verbatim: class, method, `//` comment side) | FMT-BREAK-014, FMT-PIPE-004; FC-010 | `AssertRuleResult` | fails (reproduction: `class C<[A(int.MaxValue)] T,⏎        U>` on the first pass) |
| `ChainJoinInsideTheAttributeArgumentOfALaterTypeParameterLeavesTheListJoined` (`class C<T,⏎[A(int⏎.MaxValue)] U>`) | FMT-BREAK-014; FC-016 | `AssertRuleResult` | fails |
| `ChainJoinInsideAnAttributeListEndingItsLineLeavesTheListJoined` (`M<[A(int⏎.MaxValue)]⏎V,⏎W>`) | FMT-BREAK-014; FC-027 | `AssertRuleResult` | fails |
| `ChainJoinInsideATypeParameterAttributeArgumentLeavesEveryOwnersListJoined` (delegate, struct, interface, record, record struct, local function) | FMT-BREAK-014; FC-016 | `AssertRuleResult` | fails |
| `ChainJoinInsideATypeParameterAttributeArgumentWithoutALineBreakBetweenElementsEndsOnOneLine` (`class C<[A(int⏎.MaxValue)] T, U>`) | FMT-BREAK-014; FC-003 (boundary) | `AssertRuleResult` | passes |
| `PragmaDirectiveInFrontOfALinkInsideATypeParameterAttributeArgumentKeepsTheListWrapped` | FMT-BREAK-001, FMT-BREAK-014; FC-019, FC-020 | `AssertRuleResult` | passes |
| `BlockCommentInFrontOfALinkInsideATypeParameterAttributeArgumentKeepsTheListWrapped` (`/* */` ending the line) | FMT-BREAK-001, FMT-BREAK-014; FC-019, FC-021 | `AssertRuleResult` | passes |

File `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/IndexListLambdaAttributeLineBreakTests.cs` (answer 1A; D2 cells):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleLambdaAttributeLineBreakLeavesTheIndexListJoined` (FMT-BREAK-014's example "a lambda whose attribute list the phase puts on its own line …", verbatim) | FMT-BREAK-014 | `AssertRuleResult` | fails (reproduction: `(int x) => N(x),⏎1]`) |
| `ParameterAttributeJoinInsideAnAttributedLambdaLeavesTheIndexListJoined` (`m[[A] (int x, [A]⏎int y) => x,⏎1]`, inline case) | FMT-BREAK-014 | `AssertRuleResult` | fails |
| `ChainJoinInsideAnAttributedLambdaLeavesConditionalAndImplicitIndexListsJoined` (`x⏎.GetHashCode()` under `m?[…]` and `new C { […] = 2 }`) | FMT-BREAK-014; FC-016 (parents) | `AssertRuleResult` | fails |
| `AttributedLambdaSplittingANestedCallLeavesConditionalAndImplicitIndexListsJoined` (`N(⏎[A] …, 1)` under both parents) | FMT-BREAK-014; FC-016, FC-027 | `AssertRuleResult` | fails |
| `NestedIndexListWithAJoinInsideAnAttributedLambdaLeavesTheOuterIndexListJoined` (`m[m[[A] (int x) => N(⏎x), 1],⏎2]` → `m[m[[A]⏎(int x) => N(x), 1], 2]`) | FMT-BREAK-014; FC-027 | `AssertRuleResult` | fails |
| `NestedIndexListWithAnAttributedLambdaOnOneLineLeavesTheOuterIndexListJoined` (same without the removed line break) | FMT-BREAK-014; FC-003 (boundary) | `AssertRuleResult` | passes |
| `ClosingParenthesisJoinInsideAnAttributedLambdaLeavesTheIndexListJoined` (`N(x⏎)`, which an earlier rewriter removes) | FMT-BREAK-014; FC-003 | `AssertRuleResult` | passes |
| `EndOfLineCommentInsideAnAttributedLambdaKeepsTheIndexListWrapped` | FMT-BREAK-001, FMT-BREAK-014; FC-019, FC-021 | `AssertRuleResult` | passes |
| `PragmaDirectiveInsideAnAttributedLambdaKeepsTheIndexListWrapped` | FMT-BREAK-001, FMT-BREAK-014; FC-019, FC-020 | `AssertRuleResult` | passes |

File `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/CollectionExpressionAttributedLambdaTests.cs` (`00-lead.md` rows 9 and 10, tentative adjacent fix):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CollectionExpressionWithAnAttributedLambdaGetsOneElementPerLineInOnePass` (`Func<int, int>[] g = [null, [A] (int x) => x];`) | FMT-BREAK-022, FMT-PIPE-004; FC-010 | `AssertRuleResult` | fails (reproduction: first pass `[null, [A]⏎    (int x) => x]`) |
| `CollectionExpressionArgumentWithAnAttributedLambdaGetsOneElementPerLineInOnePass` (`P([null, [A] (int x) => x], 1);`) | FMT-BREAK-022; FC-010, FC-027 | `AssertRuleResult` | fails |
| `CollectionExpressionWithAnAttributedLambdaInsideAnIndexKeepsTheIndexListWrapped` (row 9, reading (a): `],⏎      1];`) | FMT-BREAK-014, FMT-BREAK-022; FC-010 | `AssertRuleResult` | fails |

How I got the expected outputs for these three: I formatted the input twice with today's formatter, and the second pass was stable on a third pass. The declaration and argument cells expect that second-pass output, which is the shape FMT-BREAK-022 gives (one element per line) at the columns the indentation phase writes. The index cell expects the reading (a) output: `03-spec-author.md` verified it, and I verified it again, as today's stable output for the same collection when the author has already spread it (`/tmp/ti/c`).

Cost cells (*Cost on the analyzer path*), added to `tests/Reihitsu.Formatter.Test/Regression/FullPipeline/LongExpressionCostTests.cs`. Each one compares the cost against a control input that has the same output lines (`AssertCostComparableToControl`, ratio ≤ 4):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TypeParameterListWithSplitAttributeArgumentChainsCostsAboutAsMuchAsWithJoinedChains` (1000 type parameters; control `[A(int.MaxValue)]`) | FC-046 | `AssertCostComparableToControl` | passes |
| `IndexListWithSplitChainElementsCostsAboutAsMuchAsWithJoinedChains` (1000 elements `int⏎.MaxValue`; control `int.MaxValue`) | FC-046 | `AssertCostComparableToControl` | passes |
| `NestedWrappedTypeArgumentListsCostAboutAsMuchAsOnOneLine` (depth 400, wrapped against one line) | FC-046 | `AssertCostComparableToControl` | passes |
| `IndexListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter` (depth 200; control `(int⏎x) => x`, the shape of the existing argument-list test) | FC-046 | `AssertCostComparableToControl` | **fails: time ratio 14.0 (LF), memory ratio 3.3**. See below |

The failing cost cell exists before any change. I probed it with a scratch harness, which I deleted and did not commit. Wrapped index lists nested around `[A] (int x) => x` took 31, 62, 113, and 636 ms at depths 25, 50, 100, and 200. Around `(int x) => x` and around `(int⏎x) => x` they took 17–39 ms at every depth. So the time grows faster than the depth only when the lambda has an attribute list. The same comparison for argument lists passes today (`ArgumentListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter`). The cell lies on the index-list judgment of an attributed lambda, which is the judgment answer 1A changes. It is listed for the lead. If the run does not take it on, it belongs under *Follow-up candidates* with these numbers, and the test leaves the run with it.

### Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| D1 `class C<[A(int⏎.MaxValue)] T,⏎U>` and `void M<…>` (FMT-BREAK-014 example) | LF and CRLF | formatter, whole document (`AssertRuleResult`; `scripts/format.sh` on `/tmp/ti/a`) | reproduced | observed: first pass `class C<[A(int.MaxValue)] T,⏎        U>`, and the second pass joins it. Expected: `class C<[A(int.MaxValue)] T, U>` on the first pass |
| D1 siblings: later element, attribute list ending its line, delegate, struct, interface, record, record struct, local function | LF and CRLF | formatter | reproduced, each | the same difference |
| D1 boundary: no line break between elements; `#pragma` or `/* */` in front of `.MaxValue` | LF and CRLF | formatter | holds | — |
| D2 (answer 1A) `m[[A] (int x) => N(⏎x),⏎1]`, `x⏎.GetHashCode()`, `(int x, [A]⏎int y)`, `m[N(⏎[A] …, 1),⏎2]`; `m?[…]`, `new C { […] = 2 }`; nested `m[m[…N(⏎x), 1],⏎2]` | LF and CRLF | formatter | reproduced, each | observed: the index list stays wrapped, `…,⏎1]` or `1),⏎2]`. Expected: joined, `…, 1]` or `1), 2]` |
| D2 boundary: `N(x⏎)`, nested index without a removed line break, author-wrapped `m[N([A] (int x) => x,⏎1),⏎2]`, end-of-line comment, `#pragma` | LF and CRLF | formatter | holds | — |
| Row 10: collection expression with an attributed lambda as a later element, in a declaration, an argument, and an index | LF and CRLF | formatter | reproduced, each | observed: first pass `[null, [A]⏎    (int x) => x]` (index: `], 1]`), and the second pass spreads it one element per line. Expected: one element per line on the first pass, and the index stays wrapped (`],⏎      1]`) |

Counterpart surface: no analyzer reports either shape. RH5307 reports nothing on the D2 outputs (`02-skeptic.md`, *Surfaces*), no layout rule judges a wrapped type parameter list, and `rg` finds no analyzer or CLI test that holds `[[A]`, `?[[`, or `<[A(`. Code-fix path: not involved, because the fixes inherit the formatter's output and no fix is the subject of either issue.

### Not covered, and why

- **Existing tests whose output the spec diff changes:** none found. I ran `rg` over `tests/` for a wrapped index list that holds `[A]` (`\[\[A\]\s*\n…,\s*\n\s*\d+\]`, `\[N\(\[A\]…\),\s*\n\s*\d+\]`) and for `<[A(`. The only hits are `IndexListElementJudgedAsThePhaseLeavesItTests.WrittenLineBreakBehindALambdaAttributeListKeepsTheIndexListWrapped` (author-wrapped, unchanged under 1A) and my own tests. The tests the skeptic listed under answer B (`ListElementAttributeLayoutSinglePassTests.Indexer*`, `ImplicitElementAccess…`, `IndexListElementJudgedAsThePhaseLeavesItTests.SpecExample…`, `…LineBreakWrittenBehindALambdaAttributeList…`) keep their outputs under 1A, and all of them pass on b5ebdf2.
- **Pinned cells:** `=>⏎x` in an index is pinned by `IndexListElementJudgedAsThePhaseLeavesItTests.LineBreakWrittenBehindALambdaAttributeListOfAJoinedElementLeavesTheIndexListJoined`. The nested call split by the written line break, with no removed line break, is pinned by `ListElementAttributeLayoutSinglePassTests.IndexerArgumentCallWithAttributedLambdaCollapsesIndexerInOnePass`. `[A]⏎(int x)` written by the author is pinned by `…WrittenLineBreakBehindALambdaAttributeListKeepsTheIndexListWrapped`. The D1 attribute-join and nested-attribute-argument-join cells are pinned by `TypeParameterSplitAttributeListSinglePassTests`, and the angle-list trivia cells (line comment, block comment, directive, disabled text between elements) by `WrappedAngleBracketListTests`.
- **Owner axis of D1:** one test covers the six owners besides class and method, not one test per owner. Static proof: `rg -n "VisitTypeParameterList" src/Reihitsu.Formatter` finds one override in `LineBreakListRewriter`, and it calls `CollapseDelimitedListToSingleLine`. It dispatches on `TypeParameterListSyntax` whatever the owner is. I still wrote the combined test because the skeptic listed those owners as failing cells.
- **Type argument and function-pointer parameter lists:** no member. No attribute and no member-access expression can stand in their elements in compiling code (`02-skeptic.md` G2 and G3).
- **Indexer parameter list:** no lambda can stand there (`02-skeptic.md`, D2 matrix). Its judgment is pinned by the FMT-BREAK-058 tests.
- **FMT-BREAK-063 "inside the construct" condition** (`M⏎(1, 2)` against `M(1,⏎2)`): pinned by `ArgumentListLineStartTests` (FMT-BREAK-039, for example `MultiLineArgumentListJoinsItsOpeningParenthesis` and `RequirementExampleJudgesListAndConditionalAsTheLineTheyBecome`).
- **Trivia cells `/** */` and `#if` with disabled text:** not written for D1 or D2. Inside an index list, any comment or directive keeps the whole list as written through one cheap interior check, which the `//` and `#pragma` cells already reach. For angle lists, `WrappedAngleBracketListTests.DisabledTextInsideTypeArgumentListIsUntouched` pins disabled text. The *trivia in a gap* matrix applies to the removed gap, and the cells kept by `//`, `/* */`, and `#pragma` are covered on both sides of that gap: the list stays wrapped, and the trivia stays where it was written.
- **Linear-growth cost cells:** not written. They fail on the unchanged code, for shapes the run does not reach. Probe (scratch, at sizes 500 against 4000, or depth 50 against 400): a plain wrapped index list `this[0,⏎1,⏎…]` gave ratio 19, a plain wrapped type parameter list 57, an index list of `int.MaxValue` one per line 44, a nested one-line type argument list 22, and nested wrapped argument lists `N(1,⏎N(1,⏎…))` 219. The quadratic cost is already there without any judgment the run changes, so I held the run's predictions to controls of the same output instead (above). See *Follow-up candidates*.
- **FC-028 (node-level root):** not written. `ReihitsuFormatterDetachedRootTests` (FMT-BREAK-014) pins an index list as a detached root. The judgment does not read the entry point.
- **Failure classes that cannot reach the change:** FC-004 and FC-021 beyond the cells above (the change moves no trivia). FC-006, FC-022–FC-026, FC-029, FC-036, and FC-045 (no rewrite of tokens or semantics). FC-007–FC-009, FC-018, FC-030, and FC-043 (no code fix changes). FC-011 and FC-012 (no loop-until-stable or phase order changes). FC-013 and FC-014 (no rule changes, and RH5307 reports nothing on either output). FC-038–FC-042 (no shape is declared unsupported; answer 2A). FC-031 and FC-037 are the auditor's and the cleaner's checks of production text.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~TypeParameterAttributeArgumentChainJoinTests|FullyQualifiedName~IndexListLambdaAttributeLineBreakTests|FullyQualifiedName~CollectionExpressionAttributedLambdaTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~LongExpressionCostTests"
scripts/test.sh --project formatter --filter "FullyQualifiedName~IndexListElementJudgedAsThePhaseLeavesItTests|FullyQualifiedName~ListElementAttributeLayoutSinglePassTests|FullyQualifiedName~WrappedAngleBracketListTests|FullyQualifiedName~TypeParameterSplitAttributeListSinglePassTests"
```

### Follow-up candidates

- **Whole-document formatting cost grows with the square of the length for long wrapped lists the line-break phase joins, and for deep nesting, on `main`, outside this run's judgment.** These are the probe numbers above: a plain wrapped index list, a plain wrapped type parameter list, nested one-line type argument lists, and nested wrapped argument lists (ratio 219 for 8× depth). No existing linear-growth test covers a joined wrapped list or a nesting depth. FC-046, cost on the analyzer path (code fixes format through `ReihitsuFormatter`).
- The index-list cost cell above, if the lead does not keep it in the run.

## thoenissen/Reihitsu#2146

### Tests

File `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/RemovedLineBreakCountsByConstructTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleRemovedLineBreaksLeaveListsConditionalAndInitializerOnOneLine` (FMT-BREAK-063 example 1, verbatim) | FMT-BREAK-063 | `AssertRuleResult` | passes |
| `SpecExampleCollectionExpressionAndListPatternCountTheRemovedLineBreak` (example 2, verbatim) | FMT-BREAK-063 | `AssertRuleResult` | passes |
| `SpecExampleCommentKeepsTheLineBreakWhichCounts` (example 3, verbatim; the kept-by-comment side of "a line break the join removes") | FMT-BREAK-063; FC-003, FC-019 | `AssertRuleResult` | passes |

All three pass on the unchanged code, as they must for a clarification of existing behavior. `RequirementCoverageTests.EveryRequirementOfAnEnforcedSpecIsCovered` now passes: `scripts/test.sh --project architecture` gave 282 passed, 0 failed.

### Scenarios (bug fix)

None. The issue asks for a spec statement, and its code goal belongs to #2149.

### Not covered, and why

The pointer edits in FMT-BREAK-012, 013, 018, 022, 037, 039–041, 046, 047, 053, 056, 058, 059, 061, and 062 left their examples unchanged, and the existing tests of those requirements pin them. The "inside the construct" condition is pinned as stated under #2149.

### Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~RemovedLineBreakCountsByConstructTests"
scripts/test.sh --project architecture
```

### Follow-up candidates

_None._

## Whole run

- New and neighboring tests on b5ebdf2 (`scripts/test.sh --project formatter --configuration Debug`, the filter of the first and third command under #2149 plus `RemovedLineBreakCountsByConstructTests`): 100 total, 88 passed, 12 failed. The 12 failures are the reproductions listed as "fails" above. The build produced no warnings.
- `LongExpressionCostTests`: 17 total, 16 passed, 1 failed (the index-list cost cell).
- `scripts/test.sh --project architecture`: 282 passed.
- Test files formatted with `scripts/format.sh`. No production code touched.
