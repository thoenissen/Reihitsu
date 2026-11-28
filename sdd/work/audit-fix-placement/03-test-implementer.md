Role: test implementer
Commit: ac2d9e5 (tests run on this head, production code unchanged)
Verdict: reproduced

My prompt named no intended fix, suspected cause, or hoped-for verdict.

Every bug the skeptic found reproduces on this head. Each withheld-fix test fails because the fix registers an action (`Assert.IsEmpty(actions)`). Each Fix All test fails because the split member or region is fixed too. Each formatter test fails because the `if`/`else` body is braced. Every counter-case ("fix kept", "braced") passes today. Its expected value comes from the spec example, or from the spec sentence that keeps the fix, run green on this head.

## Tests

All analyzer tests live in `tests/Reihitsu.Analyzer.Test/Formatting/` except RH7203 (`tests/Reihitsu.Analyzer.Test/Ordering/`). The formatter tests are in `tests/Reihitsu.Formatter.Test/Regression/Structural/DirectivePreservationTests.cs`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH3202 `NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBrace` (LF, CRLF) | SHARED-BODY-005 | `VerifyNoCodeFixIsOffered` | fail |
| RH3202 `NoFixIsOfferedForAPragmaWarningPairSplitByTheOpeningBrace` (LF, CRLF) | SHARED-BODY-005 | `VerifyNoCodeFixIsOffered` | fail |
| RH3202 `NoFixIsOfferedForANullablePairSplitByTheClosingBrace` | SHARED-BODY-005 | `VerifyNoCodeFixIsOffered` | fail |
| RH3202 `NoFixIsOfferedForALineDirectivePairSplitByTheClosingBrace` (`#line 200` / `#line default`) | SHARED-BODY-005 | `VerifyNoCodeFixIsOffered` | fail |
| RH3202 `NoFixIsOfferedForALineSpanDirectiveSplitByTheClosingBrace` (`#line (1, 1) - (1, 10) "Other.cs"`) | SHARED-BODY-005 | `VerifyNoCodeFixIsOffered` | fail |
| RH3202 `NoFixIsOfferedForAPragmaWarningInsideTheBodyWhileAnUnrelatedPragmaWarningStandsOutsideIt` | SHARED-BODY-005 | `VerifyNoCodeFixIsOffered` | fail |
| RH3202 `FixAllConvertsTheMethodBesideAMethodWithASplitPragmaWarningPair` | SHARED-BODY-005 | `Verify` (remaining diagnostic in markup) | fail |
| RH3202 `FixIsOfferedForALonePragmaWarningInsideTheExpressionBody` (LF, CRLF) | SHARED-BODY-005 | `Verify` | pass |
| RH3202 `FixIsOfferedForAPragmaWarningPairWhollyOutsideTheExpressionBody` (LF, CRLF) | SHARED-BODY-005 | `Verify` | pass |
| RH3202 `FixIsOfferedForAPragmaWarningInsideTheBodyWhileOnlyADirectiveOfAnotherKindStandsOutsideIt` | SHARED-BODY-005 | `Verify` | pass |
| RH3203, RH3205, RH3206, RH3207, RH3208 `NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBrace` (one per rule) | SHARED-BODY-005 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBrace` (LF, CRLF) | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `NoFixIsOfferedForAPragmaWarningPairSplitByTheOpeningBrace` | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `NoFixIsOfferedForANullablePairSplitByTheClosingBrace` | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `NoFixIsOfferedForALineDirectivePairSplitByTheClosingBrace` | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `NoFixIsOfferedForAConditionalGroupThatEndsBehindTheBody` (LF, CRLF) | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `NoFixIsOfferedForAConditionalGroupThatStartsInFrontOfTheBody` (`#if` above the `if`, `#else`/`#endif` inside the body) | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `NoFixIsOfferedForARegionWhoseEndRegionStandsBehindTheBody` | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `NoFixIsOfferedForAnEndRegionWhoseRegionStandsInFrontOfTheBody` | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `NoFixIsOfferedForAPragmaWarningPairInsideTheBodyWhileAnUnrelatedPragmaWarningStandsOutsideIt` | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `NoFixIsOfferedForAPragmaWarningPairSplitInsideANestedIf` (both bodies reported, neither fixed) | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5406 `FixAllBracesTheBodyBesideABodyWithASplitPragmaWarningPair` | SHARED-BRACE-003 | `Verify` (remaining diagnostic in markup) | fail |
| RH5406 `FixIsOfferedForAPragmaWarningPairWhollyInsideTheBody` | SHARED-BRACE-003 | `Verify` | pass |
| RH5406 `FixIsOfferedForAPragmaWarningInsideTheBodyWhileOnlyADirectiveOfAnotherKindStandsOutsideIt` | SHARED-BRACE-003 | `Verify` | pass |
| RH5406 `FixIsOfferedForAConditionalGroupWhollyInsideTheBody` (LF, CRLF) | SHARED-BRACE-003 | `Verify` | pass |
| RH5406 `FixIsOfferedForARegionPairWhollyInsideTheBody` | SHARED-BRACE-003 | `Verify` | pass |
| RH5407 `NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBraceOfAnElseBody` (LF, CRLF) | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5407 `NoFixIsOfferedForAPragmaWarningPairSplitByTheClosingBraceOfAnIfBody` (restore in front of `else`) | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH5407 `NoFixIsOfferedForAConditionalGroupThatEndsBehindAnElseBody` (LF, CRLF) | SHARED-BRACE-003 | `VerifyNoCodeFixIsOffered` | fail |
| RH7310 `NoFixIsOfferedForACommentAboveTheRegionWhenCodeFollowsTheEndRegionDirectly` (LF, CRLF) | RH7310-005 | `VerifyNoCodeFixIsOffered` | fail |
| RH7310 `NoFixIsOfferedForADelimitedCommentAboveTheRegionWhenCodeFollowsTheEndRegionDirectly` | RH7310-005 | `VerifyNoCodeFixIsOffered` | fail |
| RH7310 `NoFixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceFollowsTheEndRegionDirectly` | RH7310-005 | `VerifyNoCodeFixIsOffered` | fail |
| RH7310 `FixAllRemovesTheRegionBesideARegionWithACommentDirectlyAboveIt` | RH7310-005 | `Verify` (remaining diagnostic in markup) | fail |
| RH7310 `FixIsOfferedForACommentAboveTheRegionWhenABlankLineFollowsTheEndRegion` (LF, CRLF) | RH7310-005 | `Verify` | pass |
| RH7310 `FixIsOfferedForACommentBehindCodeOnTheLineAboveTheRegion` | RH7310-005 | `Verify` | pass |
| RH7310 `FixIsOfferedForACommentSeparatedFromTheRegionByABlankLine` | RH7310-005 | `Verify` | pass |
| RH7203 `CommentDirectlyAboveTheFirstDirectiveStaysAtTheTopAsTheHeaderOfTheBlock` (LF, CRLF) | SHARED-FIX-003 | `VerifyCodeFixWithEndOfLine` | pass |
| Formatter `ControlFlowBraceInsertionLeavesABodyWhoseConditionalGroupEndsBehindIt` | FMT-STRUCT-003 | `AssertRuleResult(input)` (LF, CRLF, phase stability) | fail |
| Formatter `ControlFlowBraceInsertionLeavesABodyWhoseConditionalGroupEndsBehindItWhereTheSymbolIsDefined` (`X` defined) | FMT-STRUCT-003 | `AssertRuleResult(input, parseOptions)` | fail |
| Formatter `ControlFlowBraceInsertionLeavesAnElseBodyWhoseConditionalGroupEndsBehindIt` | FMT-STRUCT-003 | `AssertRuleResult(input)` | fail |
| Formatter `ControlFlowBraceInsertionLeavesABodyWhoseConditionalGroupStartsInFrontOfIt` | FMT-STRUCT-003 | `AssertRuleResult(input)` | fail |
| Formatter `ControlFlowBraceInsertionBracesABodyThatHoldsAConditionalGroupWhollyInsideIt` | FMT-STRUCT-003 | `AssertRuleResult(input, expected)` (LF, CRLF, second pass) | pass |

Totals: 37 analyzer test cases and 4 formatter test cases fail today, all for the reason stated above. `scripts/test.sh --project architecture` passes now. `EveryRequirementOfAnEnforcedSpecIsCovered` was red for SHARED-BODY-005 and RH7310-005 after the spec commit; the new tags close it.

## Scenarios (bug fix)

| Scenario | Line ending | Surface | Result | Observed vs expected |
|---|---|---|---|---|
| A1, RH3202 pragma pair split by the closing brace | LF, CRLF | code fix (registration) | reproduced | a fix is registered; expected none |
| A1 on RH3203, RH3205, RH3206, RH3207, RH3208 | LF | code fix | reproduced | a fix is registered; expected none |
| A2 / A3, RH3202 opening-brace split, `#nullable` split | LF (A2 also CRLF) | code fix | reproduced | a fix is registered; expected none |
| RH3202 `#line N` and `#line (…) - (…)` split | LF | code fix | reproduced | reported, and a fix is registered. The skeptic's A5 (`#line hidden`) gave no diagnostic; `#line 200` and the span form are reported |
| RH3202 Fix All, a split member next to a plain one | LF | Fix All | reproduced | both members converted; expected only `N` |
| B1–B5, RH5406 (pragma both sides, `#nullable`, `#line`, conditional end/start, region both sides) | LF (B1, B4 also CRLF) | code fix | reproduced | a fix is registered; expected none |
| RH5406 nested `if` inside an unbraced `if` | LF | code fix | reproduced | both diagnostics get a fix; expected none |
| RH5406 Fix All, a split body next to a plain one | LF | Fix All | reproduced | the split body is braced too |
| RH5407 `else` body pragma split, `if` body pragma split before `else`, `else` conditional split | LF (two also CRLF) | code fix | reproduced | a fix is registered; expected none |
| RH7310 comment (`//` and `/* */`) directly above `#region`, code or `}` directly below `#endregion` | LF (`//` also CRLF) | code fix | reproduced | a fix is registered; expected none |
| RH7310 Fix All, one withheld region next to a removable one | LF | Fix All | reproduced | both regions removed |
| Formatter, `if` body with a conditional group ending behind it | LF, CRLF; `X` undefined and defined | whole-document formatting (`FormatterPass.Format`, the CLI's path) | reproduced | braced, with `}` in one branch only; expected unchanged. With `X` defined, `}` lands in front of `#endif` inside the `#else` branch |
| Formatter, `else` body with a group ending behind it; `if` body with a group starting in front of it | LF | whole-document formatting | reproduced | braced; expected unchanged |

The counterpart surface was covered for statement braces: analyzer fix (RH5406/RH5407) and formatter (`ControlFlowBraceTransform`). For expression bodies, the formatter's conversion is allowed by FMT-STRUCT-007 and stays out of scope (02-spec-author.md).

## Not covered, and why

- **SHARED-BRACE-003 lone `#pragma warning disable` inside the body keeps the fix.** This spec example is already pinned by RH5406 `FixIsOfferedForADirectiveBetweenTwoLinesOfABodyBelowItsIf`, with the identical input and output. I added no test and no tag; that test already carries `SHARED-BRACE-003`.
- **SHARED-BODY-005 lone directive in front of `;`.** Already pinned by `VerifyExpressionBodyWithDirectiveAfterExpressionIsFixed` in each of the six RH32xx classes. Each snippet holds one `#pragma warning disable` and no other `#pragma warning`, so under the spec they stay green unchanged. The spec's own lone-disable example (inside the argument list) got its own RH3202 test because its output differs.
- **Existing tests whose output the spec diff changes: none.** I scanned every test file that names an RH3202–RH3208, RH5406, RH5407, or RH7310 provider or their bases. I also ran a scan over all test files for an unbraced `if`/`else` body that spans lines and holds a directive. Every pre-existing hit has no same-kind directive outside the span: the six `…DirectiveAfterExpressionIsFixed` tests, RH5406 `FixIsOfferedForADirectiveBetweenTwoLinesOfABodyBelowItsIf`, and RH5405 `FixIsOfferedForAPragmaDirectiveBehindTheBody`. Alternatively the directive lies outside the span: RH3208 `VerifyBlankLineIsInsertedAfterDirectiveLeadingNextStatement` and `FixInsertsTheBlankLineAboveACommentAndBehindADirective`, whose pragmas stand behind the `;`. In the remaining hits the directive is in front of the arrow (`…DirectiveBeforeExpressionIsNotReported`, not reported). No RH7310 test has a comment directly above a `#region`. The existing formatter test `IfBodyInsideConditionalGroupWithDisabledBranchIsNotBraced` already holds.
- **RH5405.** No caller reaches the class: the body ends on its first line, so no directive can stand inside it (01-skeptic.md, decision 6).
- **RH5407 fix-kept counter-cases.** RH5405, RH5406, and RH5407 share one sealed registration. Proof: `rg "StatementBracesCodeFixProviderBase" src` finds only the three providers, each deriving from it with no override. `RegisterCodeFixesCoreAsync` is `protected sealed override` and `TryCreateChanges` is `private static` in `src/Reihitsu.Analyzer.CodeFixes/Base/StatementBracesCodeFixProviderBase.cs`. So the RH5406 "fixed" sides cover RH5407. The RH5407 withheld sides are tested because the `else` and `if`-before-`else` positions change where the braces go.
- **RH3203, RH3205–RH3208, other directions (opening side, `#nullable`, `#line`).** These rules share `ExpressionBodyToBlockCodeFixProviderBase<TNode>`, and decision 2 puts the guard there. Each rule still gets one A1 test, because the span (constructor with an assignment, operator, local function) differs per node kind. The other directions are tested once on RH3202.
- **SHARED-FIX-003 header clarification beyond the spec example.** The namespace variants are already pinned by the `CodeFixKeepsNamespaceIndentationBelowAHeader*` tests (answer 1B, no change). I did not retag them.
- **FC-044.** The kind-comparison tests (an unrelated `#pragma warning` outside withholds; another kind outside keeps) pin that the guard does not pair warnings.
- **FC-007, FC-030 (one-pass convergence, formatting more than the node).** The "fixed" sides use `Verify`, whose iteration checks re-analysis and convergence. The withheld sides change nothing.
- **FC-019 / comment in the gap.** The new guards are about directives. Comments around the statement-brace fix (skeptic B8) are pinned by the existing SHARED-BRACE-002 comment tests. For RH7310 the comment cases are the subject of RH7310-005 and are tested on both sides.
- **FC-020 `#if false`.** A balanced `#if false … #endif` inside a body is the "group wholly inside" side, which `FixIsOfferedForAConditionalGroupWhollyInsideTheBody` covers by kind. A crossing `#if false` is the same conditional check as `#if !X`.
- **FC-010 / FC-012 (formatter stability).** `AssertRuleResult` runs `PhaseStabilityCheck` and a second pass under LF and CRLF.
- **FC-022–FC-024, FC-036, FC-018, FC-038–FC-043.** No literal, identifier, rename, or unsupported shape is involved (answer 2A: not declared).
- **RH7310 nested regions, and a `///` comment above the region.** RH7310 reports only the innermost empty region, and the check reads the same two lines. For a `///` comment, the documentation attachment is decided by the compiler, not by the removal. Neither is a separate arm of RH7310-005.
- **CLI.** The formatter tests run `FormatterPass.Format`, the whole-document path the CLI uses. I added no CLI end-to-end test.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH3203ExpressionStyle|FullyQualifiedName~RH3205ExpressionStyle|FullyQualifiedName~RH3206ExpressionStyle|FullyQualifiedName~RH3207ExpressionStyle|FullyQualifiedName~RH3208ExpressionStyle|FullyQualifiedName~RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzerTests|FullyQualifiedName~RH5407UseBracesConsistentlyAnalyzerTests|FullyQualifiedName~RH7310EmptyRegions|FullyQualifiedName~RH7203UsingDirectives"
scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectivePreservationTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

- **RH7310-005 also withholds when `}` directly follows the `#endregion`.** This applies to the literal reading of "the line directly below its `#endregion` holds more than whitespace". `NoFixIsOfferedForACommentAboveTheRegionWhenTheClosingBraceFollowsTheEndRegionDirectly` pins that reading: the comment would end up directly above the type's closing brace. If the lead reads the requirement as "code of a member", this test is the one to revisit before the implementer starts.
