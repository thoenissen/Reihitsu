Role: test implementer
Commit: e83d316492b1966bcc017ea65b11c39782004d16
Verdict: tests written

The tests run against e83d316. At that commit the production code is `main`'s, because the run has changed only specs so far. The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the examples and conditions of `sdd/specs/formatter/horizontal-spacing.md` and from the change doc `sdd/changes/2026-12/token-pair-spacing.md` (Accepted). For layout that no changed requirement decides, such as line breaks, blank lines, and the columns of aligned lines, the expected value is today's output.

**Every failing test fails for the right reason.** The failure logs were parsed and each actual output compared with its expected output. In all 76 failing formatter cases and both RH3202 cases (LF and CRLF), the two differ only in spaces, and only in the gaps the new rules decide. Line breaks, blank lines, and every other token are identical (`/tmp/ti-parse.py` over the logs, checked by hand). A test for unchanged behavior, the boundary side of a rule, passes today.

## thoenissen/Reihitsu#1440

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ArgumentListSpacingTests.SpecExampleArgumentListsAndElementAccessesAreTight` | FMT-SPACE-034 | `AssertRuleResult` | fails |
| `ArgumentListSpacingTests.SpecExampleConstructorInitializerAndBaseTypeArgumentListsAreTight` | FMT-SPACE-034 | `AssertRuleResult` | fails |
| `ArgumentListSpacingTests.TokenInFrontOfAnArgumentListOrAnElementAccessLosesTheGap` (11 rows: `G() (1)`, `h! (1)`, `arr! [0]`, `"abc" [0]`, `$"abc" [0]`, `new[] { 1 } [0]`, `new C () [0]`, `s?.Length.ToString () [0]`, `G<int>  (1)`, tab before `[0]`, nested `Use (Use (1))`) | FMT-SPACE-034; FC-016, FC-027 | `AssertRuleResult` | every row fails |
| `ArgumentListSpacingTests.ElementAccessOfBaseIsTight` | FMT-SPACE-034 | `AssertRuleResult` | fails |
| `ArgumentListSpacingTests.RecordBaseTypeAndArglistArgumentListsAreTight` | FMT-SPACE-034 | `AssertRuleResult` | fails |
| `ArgumentListSpacingTests.ArgumentListsAndElementAccessesInEveryParentAreTight` (field initializer, expression body, lambda, attribute argument, interpolation hole, `yield return`) | FMT-SPACE-034; FC-027 | `AssertRuleResult` | fails |
| `ArgumentListSpacingTests.GapWrittenOnOneLineAndJoinedGapGiveTheSameOutput` | FMT-SPACE-034, FMT-BREAK-039, FMT-BREAK-040; FC-003 | `AssertRuleResult` | fails (the one-line side; the joined side is tight today) |
| `ArgumentListSpacingTests.ParenthesesAndBracketsOfOtherConstructsKeepTheirGap` (`int []`, `new int [3]`, `this [int i]`, `[Obsolete ("x")]`, `void N ()`, `var (a, b)`, `is var (e, h)`, positional pattern, `delegate (int x)`, `foreach (var (c, g)`) | FMT-SPACE-002; FC-003 | `AssertRuleResult` (unchanged) | passes |
| `KeywordParenthesisSpacingTests.SpecExampleEveryKeywordLosesTheSpaceInFrontOfItsParenthesis` | FMT-SPACE-035 | `AssertRuleResult` | fails |
| `KeywordParenthesisSpacingTests.KeywordExpressionsInEveryParentAreTight` (constant, field, attribute, default parameter value, interpolation hole, nested `checked(… unchecked<tab>(…))`, `typeof (Action<>)`) | FMT-SPACE-035; FC-027 | `AssertRuleResult` | fails |
| `KeywordParenthesisSpacingTests.KeywordsWithoutTheirOwnParenthesisAreNotTightened` (`checked {`, `unchecked {`, `default` literal) | FMT-SPACE-035; FC-003 | `AssertRuleResult` | passes |
| `KeywordParenthesisSpacingTests.CommentInTheGapKeepsItsPlace` (`typeof /* c */ (C)`, `default /** d */ (int)`) | FMT-SPACE-035, FMT-SPACE-013, FMT-SPACE-014; FC-019 | `AssertRuleResult` | fails |
| `KeywordParenthesisSpacingTests.DirectiveInTheGapKeepsItsLineBreak` | FMT-SPACE-001; FC-019, FC-020 | `AssertLineBreakIsKept` | passes |
| `AliasQualifierSpacingTests.SpecExampleAliasQualifierIsTight` | FMT-SPACE-036 | `AssertRuleResult` | fails |
| `AliasQualifierSpacingTests.AliasQualifierInEveryPlaceIsTight` (extern alias, using, using static, using alias, attribute name, base type, type argument, parameter type, `nameof`) | FMT-SPACE-036; FC-027 | `AssertRuleResult` | fails |
| `FunctionPointerParameterListSpacingTests.SpecExampleFunctionPointerParameterListIsTight` | FMT-SPACE-005 | `AssertRuleResult` | fails |
| `FunctionPointerParameterListSpacingTests.FunctionPointerParameterListsInEveryPlaceAreTight` (nested `delegate*<int, delegate* <int> >` → `>>`, `unmanaged <`, parameter, local, `typeof`) | FMT-SPACE-005; FC-006, FC-027 | `AssertRuleResult` | fails |
| `ExplicitInterfaceDotSpacingTests.SpecExampleExplicitInterfaceDotIsTight` | FMT-SPACE-006 | `AssertRuleResult` | fails |
| `ExplicitInterfaceDotSpacingTests.ExplicitInterfaceDotOfEveryMemberKindIsTight` (indexer, event, operator, conversion operator of `I<C>`, qualified `N.J. M()`) | FMT-SPACE-006; FC-024 | `AssertRuleResult` | fails |
| `InitializerBraceSpacingTests.*` | see #2179 | | |
| `ModifierTupleTypeSpacingTests.*` | see #2179 | | |

**Existing tests changed** (all asserted the old output; updated, not duplicated):

| Test | Change | Expected now |
|---|---|---|
| `PrefixKeywordSpacingTests.ConstructorInitializersAndIndexerDeclarationsKeepTheirGap` → `ConstructorInitializersAreTightAndIndexerDeclarationsKeepTheirGap` | `: base (1)` → `: base(1)`, `: this (1)` → `: this(1)`; the indexer declaration's `this [int i, int j]` keeps its gap; tags FMT-SPACE-024 and FMT-SPACE-034 | fails |
| `UsingDirectiveNameValueTests.GlobalQualifierWithWhitespaceBelongsToTheSystemGroup` (SHARED-USING-004) | output `using global::System.IO;`; using ordering runs before spacing, so the grouping is still decided on the spaced input | fails |
| `AccessorListSpacingTests.InitializerBracesAreNotAnAccessorList` (FMT-SPACE-022) | `new[] { 1, 2 }`; summary names FMT-SPACE-037 as the owner | fails |

## thoenissen/Reihitsu#2179

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `InitializerBraceSpacingTests.SpecExampleInitializersAndPropertyPatternsAreSpacedOnBothSides` | FMT-SPACE-037 | `AssertRuleResult` | fails |
| `InitializerBraceSpacingTests.TokenBehindTheOpeningBraceGetsOneSpace` (`{-1`, `{!c`, `{(1, 2)`, `{"x"`, nested `{{1}, {2}}`, nested `new[] {1}`, run of spaces, `stackalloc[] {1, 2}`) | FMT-SPACE-037; FC-027 | `AssertRuleResult` | every row fails except *Run of spaces* (`{    1}` already becomes `{ 1 }` through FMT-SPACE-002) |
| `InitializerBraceSpacingTests.PropertyPatternsInEveryPlaceAreSpacedOnBothSides` (nested, with designation, `not … and { }`, case label, switch arm) | FMT-SPACE-037; FC-027 | `AssertRuleResult` | fails |
| `InitializerBraceSpacingTests.InitializersInEveryParentAreSpaced` (field, attribute argument, argument, lambda, interpolation hole with its own braces kept, `return`) | FMT-SPACE-037; FC-027 | `AssertRuleResult` | fails |
| `InitializerBraceSpacingTests.CommentBehindTheOpeningBraceKeepsItsPlace` (`{/* c */1` → `{/* c */ 1`, `{ /** d */1` → `{ /** d */ 1`) | FMT-SPACE-037, FMT-SPACE-013, FMT-SPACE-014; FC-019 | `AssertRuleResult` | fails |
| `InitializerBraceSpacingTests.OpeningBraceWithALineBreakBehindItIsNotSpaced` (multi-line initializer; `#pragma` behind the brace) | FMT-SPACE-037, FMT-SPACE-001; FC-003, FC-019, FC-020 | `AssertRuleResult` | passes |
| `ModifierTupleTypeSpacingTests.SpecExampleModifierInFrontOfATupleTypeGetsOneSpace` | FMT-SPACE-038 | `AssertRuleResult` | fails |
| `ModifierTupleTypeSpacingTests.EveryModifierInFrontOfATupleTypeGetsOneSpace` (indexer, `unsafe(int, int)*`, `extern`, `partial`, `required`, `abstract`, `virtual`, `sealed override`, `override`, run of spaces) | FMT-SPACE-038; FC-016 | `AssertRuleResult` | fails |
| `ModifierTupleTypeSpacingTests.TupleTypeThatDoesNotStandBehindAModifierKeepsItsGap` (`List<(int, int)>`, `public ref(int, int)`, `public ref readonly(int, int)`, `public delegate(int, int) D();`) | FMT-SPACE-038; FC-002, FC-003 | `AssertRuleResult` (unchanged) | passes |
| `ModifierTupleTypeSpacingTests.MemberNewInFrontOfATupleTypeGetsOneSpace` | FMT-SPACE-012 | `AssertRuleResult` | passes (FMT-SPACE-012 decides first, same output) |
| `ModifierTupleTypeSpacingTests.JoinedModifierInFrontOfATupleTypeGetsOneSpace` (`public⏎(int, int) G;`, `static⏎(int, int) F()`, local `static⏎(int, int)[] K()`) | FMT-SPACE-038, FMT-BREAK-041; FC-003 | `AssertRuleResult` | fails |
| `SwitchExpressionKeywordSpacingTests.SpecExampleSwitchBehindAParenthesisOrABracketGetsOneSpace` | FMT-SPACE-039 | `AssertRuleResult` | fails |
| `SwitchExpressionKeywordSpacingTests.SpecExampleSwitchBehindEveryTokenThatEndsTheExpressionGetsOneSpace` (all 13 rows, `r.End.. switch` included) | FMT-SPACE-039 | `AssertRuleResult` | fails |
| `SwitchExpressionKeywordSpacingTests.SwitchBehindTheGoverningExpressionGetsOneSpace` (`(i)`, `(i, i)`, `@"x"`, `i   switch`, `r.End  ..  switch`) | FMT-SPACE-039 | `AssertRuleResult` | every row fails except *Run of spaces behind an identifier* (FMT-SPACE-002 already) |
| `SwitchExpressionKeywordSpacingTests.SwitchBehindAnAnonymousObjectGetsOneSpace` | FMT-SPACE-039 | `AssertRuleResult` | fails |
| `SwitchExpressionKeywordSpacingTests.SwitchExpressionsInEveryParentGetOneSpace` (expression-bodied property, lambda, nested switch arm, argument) | FMT-SPACE-039; FC-027 | `AssertRuleResult` | fails |
| `SwitchExpressionKeywordSpacingTests.CommentInFrontOfSwitchKeepsItsPlace` | FMT-SPACE-039, FMT-SPACE-013, FMT-SPACE-014; FC-019 | `AssertRuleResult` | fails |
| `SwitchExpressionKeywordSpacingTests.DirectiveInFrontOfSwitchKeepsItsLineBreak` | FMT-SPACE-001; FC-019, FC-020 | `AssertLineBreakIsKept` | passes |
| `RangeOperatorSpacingTests.SpecExampleRangeOperatorIsTight` | FMT-SPACE-040 | `AssertRuleResult` | fails |
| `RangeOperatorSpacingTests.RangeOperatorLosesTheWhitespaceOnBothSides` (no operands, `i .. -i`, `^1 .. ^0`, `i++ .. i`, runs, argument, collection element next to spreads, parenthesized) | FMT-SPACE-040; FC-006, FC-027 | `AssertRuleResult` | every row fails except *No operands* (`.. ;` → `..;` through FMT-SPACE-004 already) |
| `RangeOperatorSpacingTests.SpreadAndSlicePatternKeepTheirGap` (`[.., 1]`, `[1, ..var rest]`, `[..arr, .. arr]`) | FMT-SPACE-040; FC-003 | `AssertRuleResult` (unchanged) | passes |
| `RangeOperatorSpacingTests.CommentNextToTheRangeOperatorKeepsItsPlace` (`1 /* c */ .. 2` → `1 /* c */..2`, `1.. /* d */ 2` → `1.. /* d */2`) | FMT-SPACE-040, FMT-SPACE-013; FC-019 | `AssertRuleResult` | fails |

**Existing tests changed:**

| Test | Change | Expected now |
|---|---|---|
| `PrefixKeywordSpacingTests.MemberModifiersInFrontOfATupleTypeKeepTheirGap` → `MemberModifiersInFrontOfATupleTypeGetOneSpace` | now asserts `public (int, int) G;` and `static (int, int) H()`; retagged FMT-SPACE-024 → FMT-SPACE-038 | fails |
| `PrefixKeywordSpacingTests.LocalFunctionModifierInFrontOfATupleTypeKeepsItsGap` → `…GetsOneSpace` | `static (int, int) K()`; retagged to FMT-SPACE-038 | fails |
| `PrefixKeywordSpacingTests.MemberReadonlyInFrontOfATupleTypeKeepsItsGap` → `…GetsOneSpace` | `public readonly (int, int) M()`; retagged to FMT-SPACE-038 | fails |
| `HorizontalSpacingRequirementTests.ModifiersInFrontOfTypesAndRefExpressionsGetOneSpaceBehind` (FMT-SPACE-024, second example) | `static (int, int) K()`; summary updated | fails |
| `HorizontalSpacingRequirementTests.OneLineAccessorListsGetOneSpaceInside` (FMT-SPACE-022 example) | `new[] { 1, 2 }` | fails |
| `QueryKeywordSpacingTests.SpecExampleGapsBetweenClausesGetTheSpaceAndTheFirstFromKeepsItsGap` (FMT-SPACE-030, third example) | `new[] { from x in xs select x }`; summary updated | fails |

## thoenissen/Reihitsu#2153

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `WhenSpacingTests.SpecExampleEveryWhenGetsOneSpaceBehindIt` | FMT-SPACE-041 | `AssertRuleResult` | fails |
| `WhenSpacingTests.TokenBehindWhenGetsOneSpace` (`when"a"`, `when~i`, `when   b`, `catch when(b)` without a declaration, `when++i` in a switch arm) | FMT-SPACE-041; FC-016 | `AssertRuleResult` | fails |
| `WhenSpacingTests.InvokedIdentifierNamedWhenStaysTight` (`when (1)` → `when(1)`) | FMT-SPACE-041, FMT-SPACE-034; FC-002, FC-003 | `AssertRuleResult` | fails |
| `WhenSpacingTests.CommentBehindWhenKeepsItsPlace` (`when/* a */(i > 0)` → `when/* a */ (i > 0)`; catch `when /** b */(b)` → `when /** b */ (b)`) | FMT-SPACE-041, FMT-SPACE-013, FMT-SPACE-014; FC-019 | `AssertRuleResult` | fails |
| `WhenSpacingTests.LineBreakBehindWhenIsKept` (`when⏎(b)`; `when⏎#if DEBUG⏎#endif⏎(!b)`) | FMT-SPACE-001; FC-003, FC-019, FC-020 | `AssertLineBreakIsKept` | passes |

**Existing tests changed:**

| Test | Change | Expected now |
|---|---|---|
| `WhenSpacingTests.SpaceBehindWhenStaysAsWritten` → `SpaceBehindWhenIsOneSpace` | `when(i > 0)` → `when (i > 0)`, `when(e != null)` → `when (e != null)`; retagged FMT-SPACE-020 → FMT-SPACE-041; class summary updated | fails |
| `HorizontalSpacingRequirementTests.WhenGetsOneSpaceInFrontOfIt` (FMT-SPACE-020 example) | `case int i when (i > 0):`; summary names FMT-SPACE-041 for the gap behind | fails |

## Whole run

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TokenPairSpacingAlignmentTests.ChangeExampleLinesAlignedToAMovedTokenFollowIt` (change doc, *Lines aligned to a token that moves*) | FMT-SPACE-034, FMT-SPACE-041; FC-003 | `AssertRuleResult` | fails |
| `TokenPairSpacingAlignmentTests.ChainLinkAndRawStringAlignedToAMovedTokenFollowIt` (`F (s).Trim()⏎.ToUpper()`; raw string aligned under a moved argument) | FMT-SPACE-034; FC-003, FC-022 | `AssertRuleResult` | fails |
| `TokenPairSpacingAlignmentTests.FormatNodeOnADetachedMethodWritesTheSpacing` | FMT-SPACE-034, FMT-SPACE-035, FMT-SPACE-037, FMT-SPACE-039, FMT-SPACE-040, FMT-SPACE-041; FC-028 | `ReihitsuFormatter.FormatNode`, LF and CRLF | fails |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixWritesTheSpacingOfTokenPairsInTheConvertedMethod` (change doc, *Code fixes*; `FormatNodeInDocumentAsync` path) | FMT-SPACE-034, FMT-SPACE-037, FMT-SPACE-039, FMT-SPACE-040; FC-028, FC-032 | `Verify` (one pass and re-analysis), LF and CRLF rows | fails |

`AssertRuleResult` runs each formatter case under LF and CRLF, checks a second pass, and checks that no phase run alone changes the output (FC-010, FC-017). So every formatter test above covers idempotency and the CRLF variant.

### Scenarios (bug fix)

_N/A_ (behavior change).

### Not covered, and why

- **A comment or directive in a gap the precheck refuses.** These gaps are refused by the precheck, not decided by the new rules, and existing tests pin the refusal of the same gap check:
  - FMT-SPACE-034 — FMT-UNSUP-014: `UnsupportedAttachedPartCommentTests`, e.g. `Foo /* c */ (1)`, `arr /* c */ [0]`, `this /* c */ [0]`.
  - FMT-SPACE-036 and the explicit-interface dot of FMT-SPACE-006 — FMT-UNSUP-017, *A name's separator*: `UnsupportedUnownedGapCommentTests` (`global:: /* c */`, `System.IDisposable. /* c */ Dispose()`) and `UnsupportedDeclarationHeadCommentTests` (`IDisposable. /* c */ Dispose()`).
  - FMT-SPACE-038 — FMT-UNSUP-017, *A modifier*: `UnsupportedDeclarationHeadCommentTests`.
  - A function pointer's `<` inside a field's or a local's type — FMT-UNSUP-023 and FMT-UNSUP-004.

  A comment inside `typeof(delegate* /* c */ <int>)`, which is supported, is not tested. FMT-SPACE-005's existing no-space path decides it, the same path as `List /* c */ <int>`.
- **A directive in the range gap.** A directive forces a line break in front of or behind `..`. `ListElementInteriorJoinTests` (`values[start++⏎..end]`) pins that such a line break is kept, and FMT-SPACE-001 then leaves the gap alone.
- **The joined sides of FMT-SPACE-036 and of the explicit-interface dot.** The FMT-BREAK-052 join already writes them tight: `NameSeparatorJoinTests` pins that. The one-line side is new and is tested above.
- **Fix All across several diagnostics.** No code fix changes. RH3202's existing `GetFixAllScenario` pins the Fix All mechanics, and the new test pins the formatter output the fix writes. Convergence is checked by `Verify`'s iterative application.
- **FC-013 (analyzer–formatter parity).** No analyzer changes in this run. The skeptic checked that RH6001–RH6024 report nothing in the new outputs (02-skeptic.md). Analyzers that would report the new pairs are follow-up F5.
- **Unchanged neighbours already pinned:**
  - `with(…)` collection element: `WithElementSpacingTests`.
  - `new()`: `HorizontalSpacingRequirementTests.KeywordExceptionsGetNoSpace`, `ConstraintClauseColonSpacingTests`.
  - `public@T` and `when@b`: `VerbatimIdentifierKeywordSpacingTests`.
  - `operator checked (int, int)`: `CheckedOperatorSpacingTests`.
  - `ref(int, int)` fields and locals: `PrefixKeywordSpacingTests.RefTypesOfDeclarationsKeepTheirGap`.
  - The gap in front of `when`: the existing `WhenSpacingTests`.
- **Catalog classes that cannot reach the change:**
  - FC-004, FC-005, FC-020 to FC-021 beyond the cells above: the rules only set whitespace between two tokens on one line, and never join or move trivia.
  - FC-007 to FC-009, FC-018, FC-030: no code fix is written or changed.
  - FC-011: no loop.
  - FC-012: no phase inserts the spaces another removes. The joined gaps are written minimal by the line-break phase and spaced by these rules, which is the existing ownership split.
  - FC-023: no identifier handling.
  - FC-025: covered only through RH3202.
  - FC-029: no key/value layout.
  - FC-036, FC-045: no rename or type reading.
  - FC-038 to FC-043: no shape is declared unsupported.
  - FC-044: the rules read syntax only.
  - FC-046: the rules decide one token pair at a time.
  - *Picking the last element*: not applicable.
- **Self-hosting impact, checked rather than tested.** An `rg` over `src/`, `scripts/`, and `documentation/rules/` found none of the changed pairs in code: no spaced argument list, element access, `typeof (`, `::` gap, `when(`, glued `switch`, spaced range, modifier glued to a tuple type, or one-sided initializer brace. The only hits are inside string literals. So `FormatterSelfHostingTests` should not flip, but the validator's full run decides.

### Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~Regression.Spacing.ArgumentListSpacingTests|FullyQualifiedName~KeywordParenthesisSpacingTests|FullyQualifiedName~AliasQualifierSpacingTests|FullyQualifiedName~InitializerBraceSpacingTests|FullyQualifiedName~ModifierTupleTypeSpacingTests|FullyQualifiedName~SwitchExpressionKeywordSpacingTests|FullyQualifiedName~RangeOperatorSpacingTests|FullyQualifiedName~FunctionPointerParameterListSpacingTests|FullyQualifiedName~ExplicitInterfaceDotSpacingTests|FullyQualifiedName~TokenPairSpacingAlignmentTests|FullyQualifiedName~WhenSpacingTests|FullyQualifiedName~PrefixKeywordSpacingTests|FullyQualifiedName~HorizontalSpacingRequirementTests|FullyQualifiedName~AccessorListSpacingTests|FullyQualifiedName~QueryKeywordSpacingTests|FullyQualifiedName~UsingDirectiveNameValueTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/spacing-pairs/timing.log scripts/test.sh --project architecture
```

Results on e83d316 with these tests:

- **Formatter filter:** 260 cases, 76 failed and 184 passed. Every failure is a spacing-only difference at a new pair.
- **RH3202 new test:** 2 of 2 failed (LF and CRLF), for the same reason.
- **Architecture:** 311 of 311 passed. `RequirementCoverageTests` now finds a covering test for FMT-SPACE-034 to FMT-SPACE-041.

### Follow-up candidates

_None new._ The boundary tests `ArgumentListSpacingTests.ParenthesesAndBracketsOfOtherConstructsKeepTheirGap` and `ModifierTupleTypeSpacingTests.TupleTypeThatDoesNotStandBehindAModifierKeepsItsGap` pin today's output for the shapes of F1 (`int []`, `new int [3]`, `this [int i]`, `[Obsolete ("x")]`, `void N ()`, `delegate (int x)`), F2 (`public delegate(int, int) D();`), and F3 (positional pattern). A later change that decides those shapes updates these tests.
