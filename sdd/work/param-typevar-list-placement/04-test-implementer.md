Role: test implementer
Commit: 732e31d
Verdict: #1557: tests written; #1131: nothing to test (spec references only)

The prompt carried no intended fix, suspected cause, or hoped-for verdict. The maintainer statements quoted as background agree with answers 1A–4A in `00-lead.md`; expected values come from the spec examples, the requirements, and change doc `sdd/changes/2026-12/param-typevar-lists-on-declarations.md`, never from patched code. Where a cell is not a spec example, the expected value was derived from the requirement and cross-checked against today's formatter on the same input with `return:` in place of each non-parameter `param:`/`typevar:` list (the spec author's and skeptic's proxy), in a throwaway test class that was deleted before the commit. The proxy agreed with every expectation, except for one column that differs only because `return:` is one character longer than `param:`.

## thoenissen/Reihitsu#1557

### Tests

"Fails now" means the test fails on the unchanged code, and fails on the change's own difference: the old placement, merge, or no-split, or an old diagnostic. "Passes now" means it is a stable cell that must keep passing. Formatter tests use `AssertRuleResult` (LF and CRLF, second pass, per-phase stability) unless noted.

New file content, `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ParamAndTypevarListOnOtherOwnerPlacementTests.cs`. The first pass's tests of the old output were rewritten or replaced. The class name is kept.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecificationExampleParamAndTypevarListsOnDeclarationsStartTheirOwnLine | FMT-BREAK-027 | AssertRuleResult | fails |
| SpecificationExampleTheSpecifierDoesNotChangeTheShapeOfAnAccessorsLists | FMT-BREAK-032 | AssertRuleResult | fails |
| SpecificationExampleParamAndTypevarListsOnAMethodAreSplit | FMT-STRUCT-028 | AssertRuleResult | fails |
| SpecificationExampleParamAndTypevarListsOnAMethodAreNotMerged | FMT-STRUCT-029 | AssertRuleResult | fails |
| ParamAndTypevarListsOnTypesStartTheirOwnLineAndAreSplit (struct, interface + method, record, record struct, enum, primary-ctor class, delegate; record-struct/primary-ctor/delegate/extension-block parameters stay inline and merged) | FMT-BREAK-027, FMT-STRUCT-028, FMT-STRUCT-029; FC-016/FC-027, FC-003 | AssertRuleResult | fails |
| ParamListsOnMembersStartTheirOwnLineAndAreSplit (ctor, field, conversion op, operator, event field, tuple method, indexer, property) | FMT-BREAK-027, FMT-STRUCT-028, FMT-STRUCT-029; FC-016 | AssertRuleResult | fails |
| ParamListsOfAnEventAndOfAccessorsOverSeveralLinesStartTheirOwnLineAndAreSplit (event + add/remove, get/init expression bodies, indexer setter block body) | FMT-BREAK-027, FMT-BREAK-032; FC-016 | AssertRuleResult | fails |
| ParamAndTypevarListsOfLocalFunctionsStartTheirOwnLine (top-level, static, inside a lambda's block) | FMT-BREAK-027, FMT-STRUCT-029; FC-027 | AssertRuleResult | fails |
| LineBreakBetweenTwoAttributesOfASettersParamListLaysTheListOutAndSplitsIt (skeptic cell 3, P1) | FMT-BREAK-024, FMT-BREAK-032 | AssertRuleResult | fails |
| ParamListsOfAccessorsOnTheDeclarationsLineStayOnThatLine (P2–P5) | FMT-BREAK-024, FMT-BREAK-032; FC-003 other side | AssertRuleResult | passes |
| BlankLineBehindASettersParamListStays | FMT-BREAK-027 | AssertRuleResult (unchanged input) | fails |
| ParamListSpanningSeveralLinesThroughAnArgumentStartsItsOwnLine | FMT-BREAK-027 | AssertRuleResult | fails |
| BlockCommentBehindAParamListOnItsLineStaysAndTheTokenBehindStartsItsOwnLine (c1, c7, c9, c10) | FMT-BREAK-027; FC-019, FC-021 | AssertRuleResult | fails |
| CommentBehindAParamListKeepsTheLineBreak (`//` and `/* */` at end of line) | FMT-BREAK-001; FC-019, FC-021 | AssertRuleResult (unchanged input) | passes |
| BlockCommentInFrontOfTheMethodKeepsTheLineBreakBehindAParamList | FMT-BREAK-001; FC-021 | AssertRuleResult (unchanged input) | passes |
| BlockCommentsOnTheirOwnLineBehindAParamListKeepTheLineBreak | FMT-BREAK-001, FMT-BLANK-011 | AssertRuleResult | passes |
| DirectivesBehindAParamListKeepTheLineBreak (`#if false`, `#pragma`, `#if DEBUG` between two lists) | FMT-BREAK-001; FC-005, FC-020 | AssertRuleResult (unchanged input) | passes |
| DocumentationCommentInFrontOfTwoParamListsStaysInFrontOfTheFirst (Parse, None) | FMT-BREAK-027, FMT-STRUCT-029; FC-040 | AssertRuleResult | fails |
| DocumentationCommentBehindAParamListKeepsTheLineBreak (Parse, None) | FMT-BREAK-001, FMT-BLANK-011; FC-040 | AssertRuleResult | passes |
| DocumentationCommentBetweenTwoListsKeepsItsLineBreak (Parse, None; other target then `param:`, and between two `param:` lists) | FMT-BREAK-001, FMT-BREAK-027; FC-040 | AssertRuleResult | fails |
| BlockDocumentationCommentBehindAParamListOnItsLineMovesInFrontOfTheMethod (Parse) | FMT-BREAK-027; FC-040 | AssertRuleResult | passes |
| BlockDocumentationCommentNotParsedAsDocumentationStaysBehindAParamList (None) | FMT-BREAK-027; FC-040 | AssertRuleResult | fails |

Existing formatter tests changed because they asserted output that the change replaces:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `AttributedAccessorListInsideJoinTests`: LineBreakBehindAParamListOfTheSetterLaysTheListOut (FMT-BREAK-024 `U`), LineBreakBehindAParamListNextToAnotherAttributedAccessorLaysTheListOut, …InFrontOfAnInitializer, …OfAnIndexerSetter…, …OfAnInitAccessor…, LineBreakBehindATypevarListOfTheSetterLaysTheListOut, LineBreakBehindAParamListOfTheGetterLaysTheListOut. The expected list now stands on its own line; the class summary was rewritten | FMT-BREAK-024, FMT-BREAK-027 (unchanged tags) | AssertRuleResult | fails |
| `AttributedAccessorListInsideJoinTests`: LineBreakBetweenTwoParamListsOfTheSetterLaysTheListOut (FMT-BREAK-024 `V`) and LineBreakBehindTwoParamListsOfTheSetterLaysTheListOut. Renamed from `…TheSetterMerges…`; the lists are not merged | FMT-BREAK-024, FMT-BREAK-027, FMT-BREAK-032 | AssertRuleResult | fails |
| `AttributeListStructuralFinalOutputTests.ParamListsOfASetterInAnAccessorListOverSeveralLinesAreNotMerged` (renamed from `…AreMerged`) | FMT-BREAK-032 | AssertRuleResult | fails |
| `AttributeListStructuralFinalOutputTests.ParamAndTypevarListsOfEveryAccessorInAnAccessorListOverSeveralLinesAreSplitAndNotMerged` (renamed) | FMT-BREAK-032, FMT-BREAK-027 | AssertRuleResult | fails |
| `AttributeListStructuralFinalOutputTests.ParamAndTypevarListsOnOtherOwnersAreSplitAndNotMerged` (renamed from `…KeepTheirOutput`) | FMT-BREAK-027, FMT-STRUCT-028, FMT-STRUCT-029 | AssertRuleResult | fails |
| `AttributeListStructuralFinalOutputTests.FormatNodeInDocumentAsyncSplitsAndPlacesParamAndTypevarListsOfAMethod` (new) | FMT-BREAK-027, FMT-STRUCT-028, FMT-STRUCT-029; FC-028 | FormatNodeInDocumentAsync, LF/CRLF | fails |
| `AttributeListStructuralFinalOutputTests.FormatNodeSplitsAndPlacesParamAndTypevarListsOfAMethod` (new) | FMT-BREAK-027, FMT-STRUCT-028, FMT-STRUCT-029; FC-028 | FormatNode, LF/CRLF | fails |
| `AttributeListStructuralTransformTests.ParamAndTypevarListsOfAnotherOwnerAreSplitAndNotMerged` (renamed; 8 rows asserted on the structural phase's output) | FMT-STRUCT-028 (added), FMT-STRUCT-029 | ObservedPipeline phase output | fails (8 rows) |
| `AccessorAttributeMergeCommaTests.ParamListsOfASetterOverSeveralLinesAreNotMerged`. This replaces `CreatedCommaOfParamListsOverSeveralLinesCarriesNoTrivia`: the phase output holds `[param: A]`, `[param: B]` | FMT-BREAK-032 | line-break phase output | fails |
| `AccessorAttributeMergeCommaTests`: CommaTheFirstListHeldWithASpaceCarriesNoTrivia, CreatedCommaOfTypevarListsCarriesNoTrivia, CommasBetweenAttributesWithAnArgumentListCarryNoTrivia. Their inputs moved to an accessor list on the declaration's line, where the merge still happens, so they keep pinning the merge comma | FMT-BREAK-032 (and FMT-BREAK-031 as before) | line-break phase output | passes |
| `NoElasticPhaseOutputTests`: `RequirementExample` reduced to the FMT-PIPE-034 example (`P` only) | FMT-PIPE-034 | two tests | passes |
| `NoElasticPhaseOutputTests`: IndexerWhoseFirstParamListHoldsACommaCarriesNoElasticTrivia, ThreeParamListsWithAnArgumentListCarryNoElasticTrivia, EventRemoveAccessorParamListsCarryNoElasticTrivia, FormatNodeInDocumentAsyncAddsNoElasticTriviaToAnAccessorListOverSeveralLines (renamed from `…ToAMergedAccessorListOverSeveralLines`). The expected values are now split | FMT-PIPE-034 | AssertRuleResult / FormatNodeInDocumentAsync | fails |

Analyzer tests, under `tests/Reihitsu.Analyzer.Test/`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5523/RH5524/RH5529 `…AnalyzerTests.VerifyNoDiagnosticForTheListsOfANodeThatIsNeitherAParameterNorATypeParameter` (the spec's new negative example) | RH5523-001 / RH5524-001 / RH5529-001 | Verify | fails (2 diagnostics each) |
| RH5523/RH5524/RH5529 `…AnalyzerTests.VerifySharedExampleReportsOnlyTheListsOfAParameterAndATypeParameter`: the SHARED-ATTR-028 example with only the rule's own markup | SHARED-ATTR-028 | Verify | fails |
| RH5523/RH5524/RH5529 `…AnalyzerTests.VerifyNoDiagnosticForParamAndTypevarListsOnEveryOtherOwner`: type, interface, delegate, enum members, ctor, field, method, local function, event + add/remove, indexer + setter, single-line and multi-line setters; both placements, several attributes, same specifier twice | SHARED-ATTR-028; FC-016 | Verify | fails |
| RH5523/RH5524/RH5529 `…AnalyzerTests.VerifyCrossedSpecifierOnAParameterOrATypeParameterKeepsItsDiagnostic`: the change doc's decision *A crossed specifier …* | SHARED-ATTR-028; FC-003 | Verify | passes |
| `RH5524…AnalyzerTests.VerifyNoDiagnosticForSplitParameterSpecifierListsOnSingleLinePropertyAccessor` (flipped from `VerifyDiagnosticFor…`; no fix any more) | SHARED-ATTR-028 | Verify | fails |
| RH5513, RH5514, RH5505, RH5506, RH5530, RH5531 `…AnalyzerTests.VerifyNoDiagnosticForParamAndTypevarListsOnEveryOtherOwner`: the same fixture, one owner rule per owner group (decision 10) | SHARED-ATTR-028 | Verify | passes |
| `Formatter/Formatting/RH5523…FormatterTests.VerifyFormatterPlacesParamListsOfAMethodAndASetterOnTheirOwnLinesAndTheRuleIsClean` (replaces the first pass's `…JoinsParamLists…`) | FMT-BREAK-027, SHARED-ATTR-028; FC-013 | VerifyFormatter(source, fixed) | fails |
| `RH5523…FormatterTests` and `RH5513…FormatterTests`: `VerifyFormatterKeepsAParamListOnItsOwnLineInFrontOfAListOfAnotherTargetAndTheRuleIsClean` (replaces the first pass's `[param: A] [B]⏎void U()` shape) | FMT-BREAK-027, SHARED-ATTR-028; FC-013 | VerifyFormatter(source) | fails |
| `RH5524…FormatterTests.VerifyFormatterSplitsParamListsOfAMethodAndASetterAndTheRuleIsClean` | FMT-STRUCT-028, FMT-BREAK-032, SHARED-ATTR-028; FC-013 | VerifyFormatter | fails |
| `RH5529…FormatterTests.VerifyFormatterPlacesTypevarListsOfAClassOnTheirOwnLinesAndTheRuleIsClean` | FMT-BREAK-027, FMT-STRUCT-029, SHARED-ATTR-028; FC-013 | VerifyFormatter | fails |
| `RH5412…AnalyzerTests.VerifyTypevarListsOfAnEmptyClassStayOnTheirOwnLinesAfterTheFix` (LF, CRLF) | FMT-BREAK-027, FMT-STRUCT-029; FC-030, FC-032 | VerifyCodeFixWithEndOfLine | fails |
| `RH5413…AnalyzerTests.VerifyParamListsOfAnEmptyStructStayOnTheirOwnLinesAfterTheFix` (LF, CRLF) | FMT-BREAK-027, FMT-STRUCT-029; FC-030, FC-032 | VerifyCodeFixWithEndOfLine | fails |
| `RH5417…AnalyzerTests.VerifyParamListOfASetterStaysOnItsOwnLineAfterTheFix` (LF, CRLF) | FMT-BREAK-027; FC-030, FC-032 | VerifyCodeFixWithEndOfLine | fails |
| `RH5417…AnalyzerTests.VerifyParamListOfAMethodStaysWhereItStandsAfterTheFix` (own line, and `[param: A, B] [param: A]` on the method's line, which stays as written; LF, CRLF) | FMT-BREAK-027; FC-030, FC-032, FC-003 | VerifyCodeFixWithEndOfLine | fails (own-line case only) |
| `RH5408…AnalyzerTests.VerifyParamListOfAnAutoPropertyStaysOnItsOwnLineAfterTheFix` (LF, CRLF) | FMT-BREAK-027; FC-030, FC-032 | VerifyCodeFixWithEndOfLine | fails |
| `RH5401…AnalyzerTests.VerifyParamListOfAnExpressionBodiedPropertyStaysOnItsOwnLineAfterTheFix` (LF, CRLF) | FMT-BREAK-027; FC-030, FC-032 | VerifyCodeFixWithEndOfLine | fails |
| `RH5419…AnalyzerTests.VerifyParamListOfAnExpressionBodiedIndexerStaysOnItsOwnLineAfterTheFix` (LF, CRLF) | FMT-BREAK-027; FC-030, FC-032 | VerifyCodeFixWithEndOfLine | fails |
| `RH5404…AnalyzerTests.VerifyParamListOfAClassStaysWhereItStandsAfterTheFix` (own line, and the same-line `[param: A, B] [param: A] class E`, which stays as written; LF, CRLF) | FMT-BREAK-027; FC-030, FC-032, FC-003 | VerifyCodeFixWithEndOfLine | fails (own-line case only) |
| `RH7101…AnalyzerTests.VerifyParamListsOfCombinedFieldsStayOnTheirOwnLinesAfterTheFix` (LF, CRLF) | FMT-BREAK-027, FMT-STRUCT-029; FC-030, FC-032 | VerifyCodeFixWithEndOfLine | fails |

Each code-fix test runs the full verifier loop: fix, re-analysis, and convergence (FC-007). Every "fails" diff shows exactly the change doc's section-5 "before" against its "after".

Existing tests left unchanged after checking the owner. Each list sits on a parameter, a type parameter, or a lambda, or on an accessor list that stays on the declaration's line:
- `ParameterAttributeJoinInsideListTests`, `ParameterAttributeTargetLayoutTests`, `TypeParameterSplitAttributeListSinglePassTests`, `LambdaOwnAttributeListLayoutTests`, `LambdaOwnAttributeListSources`, `AttributeListBracketJoinTests`, `AttributeTargetColonSpacingTests`, `HorizontalSpacingRequirementTests`, `ListElementInteriorJoinTests`, `ParameterContinuationLineAlignmentTests`, `DocumentationCommentCollapseGuardTests`, `JoinSeparatorPhaseTests`;
- the RH5529 analyzer tests;
- the RH5524 tests at the parameter lines 1065/1103;
- `RH2001…AttributeListTests` (single-line `{ get; [param: DisallowNull] set; }`);
- `RH5111…AnalyzerTests` line 2499 (single-line setter, merge unchanged);
- `AttributeTargetUtilitiesTests` line 457, which tests `IsAttributeListOnInlineAutoPropertyAccessor` and not the target. Its crossed-specifier `TryResolveLayoutTarget` tests stay, as decision 12 keeps that behavior.

Not every requirement of the run is example-only. FMT-BREAK-068 (pointer only), SHARED-ATTR-015 (pointer only), and FMT-BREAK-024's example sentence are covered by the rows above. The FMT-BREAK-024 `U` and `V` examples are covered by the `AttributedAccessorListInsideJoinTests` rows, and FMT-PIPE-034's reduced example by `NoElasticPhaseOutputTests`.

### Scenarios (bug fix)

_N/A_ (behavior change).

### Not covered, and why

- **Placement of a list with a comment between its brackets** (`[param: A, /* c4 */ B] void M4()`): FMT-BREAK-027 leaves it unspecified, and FMT-STRUCT-028's no-split for it is unchanged. No test.
- **Owners no caller reaches:**
  - a namespace (CS1671);
  - a compilation-unit `[param: …]` list (CS0116);
  - a local declaration (CS7014; `GetAttributeLists` does not reach statements).

  Per the skeptic. No test (*Supported inputs*).
- **Nested-type owner** (a `param:` list on a class nested in a class): it uses the same `MemberDeclarationSyntax` dispatch as the top-level types and members covered above. Not a separate test. This is a judgement, not an `rg` proof.
- **Code fixes that leave the lists as written in both placements** (RH3202, RH3203, RH3207, RH3208, RH5105, RH5108, RH5109, RH5110, RH5113): the change doc records that their output does not change, and the skeptic and the spec author checked it with `apply-fix.sh` in both placements. No visible output of theirs changes, so no new test. The auditor may challenge this.
- **Fix All:** not involved. RH5523/RH5524/RH5529 no longer reach these lists, and their fixes for parameter owners are unchanged. The fix tests above run the verifier's full loop.
- **FC-046 (cost):** the change removes a special case and adds no walk, so no size test.
- **FC-031 (stale XML summaries):** production code; the implementer's and the auditor's concern. The skeptic listed the summaries.
- **A `/** */` comment on its own line behind a list in documentation mode None:** only the Parse mode is tested (`BlockCommentsOnTheirOwnLineBehindAParamListKeepTheLineBreak`). The same-line `/** */` case is tested in both modes.
- **The `[typevar: A]⏎int b` join** (a crossed specifier on a parameter): pre-existing, and decision 12 keeps it. Only its diagnostics are pinned.
- **The formatter's layout of crossed-specifier inputs:** unchanged under every option, per the skeptic.
- **Failure classes that cannot reach the change:**
  - FC-006, FC-022, FC-023, FC-024, FC-025 beyond the expression-bodied members covered, FC-026, FC-029, FC-036, FC-045: no literal, identifier, rename, or type reading is involved;
  - FC-018: no naming fix;
  - FC-038 to FC-043: nothing is declared unsupported;
  - FC-008, FC-009: no Fix All or action-offering change;
  - FC-037: not a comment-only change;
  - FC-044: the decision is syntactic, by owner node kind.

### Commands

```shell
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/param-typevar-list-placement/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~ParamAndTypevarListOnOtherOwnerPlacementTests|FullyQualifiedName~AttributedAccessorListInsideJoinTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests|FullyQualifiedName~AccessorAttributeMergeCommaTests|FullyQualifiedName~NoElasticPhaseOutputTests|FullyQualifiedName~AttributeListStructuralTransformTests"
SQUAD_ROLE=<role> REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/param-typevar-list-placement/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5523|FullyQualifiedName~RH5524|FullyQualifiedName~RH5529|FullyQualifiedName~RH5513|FullyQualifiedName~RH5514|FullyQualifiedName~RH5505|FullyQualifiedName~RH5506|FullyQualifiedName~RH5530|FullyQualifiedName~RH5531|FullyQualifiedName~AfterTheFix"
```

### Follow-up candidates

_None_ beyond those already in `00-lead.md`.

## thoenissen/Reihitsu#1131

Nothing to test: the issue changes only `Uses` references. The architecture run below checks them (`Uses`, ledger, and requirement-coverage checks).

## Whole run

- Debug build: succeeded, 0 warnings.
- Full runs on the unchanged production code, with the tests of 732e31d except the two block-documentation-comment tests, which were added and split by mode afterwards:
  - formatter: 10364 passed, 43 failed. Every failure is a test listed above as "fails"; no other test failed.
  - analyzer: 16833 passed, 33 failed, all of them listed above.
  - core: 1007 passed.
  - architecture: 302 passed. `RequirementCoverageTests` now finds SHARED-ATTR-028 covered.
- After the mode split: `ParamAndTypevarListOnOtherOwnerPlacementTests` shows 8 passed and 17 failed, as the table states.
- Every test file was formatted with `scripts/format.sh --force` (only final newlines changed).
