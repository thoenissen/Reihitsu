Role: test implementer
Commit: 2a04a40
Verdict: #1557: tests written; #1131: no tests (spec text only)

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Lane: tests (existing behavior), so every test below must pass on the unchanged code, and every one does.

## thoenissen/Reihitsu#1557

### Tests

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ParamAndTypevarListOnOtherOwnerPlacementTests.cs` (all through `FormatterTestsBase.AssertRuleResult`: exact output, LF and CRLF, second pass, per-phase stability):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleParamAndTypevarListsStayOnTheLineOfTheTokenBehindThem` | FMT-BREAK-027 (Example: `G`, `D`, `X`, `M`, `L`, `~C`, `N`, `O`, `P`, `S`, `U`, `Q`, `R`, `T`; the issue's own input is `R`) | `AssertRuleResult` | pass |
| `SpecificationExampleLineBreakBetweenTwoAttributesOfAParamOrTypevarListIsKept` | FMT-BREAK-027, FMT-BREAK-068 (Example 2: `G`, `M`, `N`, `P`) | `AssertRuleResult` | pass |
| `ParamListAboveARecordAStructAnInterfaceAndAnInterfaceMethodStaysOnTheOwnersLine` | FMT-BREAK-027; FC-027 (owner axis, skeptic) | `AssertRuleResult` | pass |
| `ParamListAboveOtherMembersStaysOnTheMembersLine` (constructor, field, conversion operator, operator, event field, tuple and `ref` return, indexer, expression property) | FMT-BREAK-027; FC-027 | `AssertRuleResult` | pass |
| `ParamListAboveAnEventAndItsAccessorsWithBlockBodiesStaysOnTheirLines` | FMT-BREAK-027; FC-027 | `AssertRuleResult` | pass |
| `ParamListAboveAStaticLocalFunctionStaysOnItsLine` | FMT-BREAK-027; FC-027 (statement parent) | `AssertRuleResult` | pass |
| `ParamListAboveATopLevelLocalFunctionStaysOnItsLine` | FMT-BREAK-027; FC-027 (top-level statement parent) | `AssertRuleResult` | pass |
| `ParamListAboveATypevarListOnItsOwnLineJoinsBothOntoTheMethodsLine` | FMT-BREAK-027 (token behind: another such list, with a line break) | `AssertRuleResult` | pass |
| `TypevarListAboveAGenericMethodStaysOnItsLine` | FMT-BREAK-027 | `AssertRuleResult` | pass |
| `ParamListOfASetterAboveAReturnListTakesThatListOntoItsLine` | FMT-BREAK-027 (token behind: a list of another target, accessor owner; both sides of the per-gap condition in one accessor) | `AssertRuleResult` | pass |
| `BlankLineBehindAParamListIsRemovedWithTheLineBreak` | FMT-BREAK-027; FC-003 | `AssertRuleResult` | pass |
| `BlockCommentBehindAParamListOnItsLineKeepsTheLineBreak` | FMT-BREAK-001; FC-019, FC-021 | `AssertRuleResult` (unchanged) | pass |
| `BlockCommentInFrontOfTheMethodKeepsTheLineBreakBehindAParamList` | FMT-BREAK-001; FC-021 | `AssertRuleResult` (unchanged) | pass |
| `BlockCommentsOnTheirOwnLineBehindAParamListKeepTheLineBreak` (`/* */`, `/** */`) | FMT-BREAK-001, FMT-BLANK-011; FC-019 | `AssertRuleResult` | pass |
| `DirectivesBehindAParamListKeepTheLineBreak` (`#if false` with disabled text, `#pragma`) | FMT-BREAK-001; FC-005, FC-020 | `AssertRuleResult` (unchanged) | pass |
| `DocumentationCommentBehindAParamListKeepsTheLineBreak` (DataRow Parse, None) | FMT-BREAK-001, FMT-BLANK-011; FC-040 (doc ownership: between the lists and the first modifier) | `AssertRuleResult` with parse options | pass |
| `DocumentationCommentBetweenAListOfAnotherTargetAndAParamListKeepsItsLineBreak` (DataRow Parse, None) | FMT-BREAK-001, FMT-BREAK-027; FC-040 (doc ownership: between two attribute lists) | `AssertRuleResult` with parse options | pass |
| `ParamListSpanningSeveralLinesThroughAnArgumentStaysOnTheMethodsLine` | FMT-BREAK-027; FC-027 (multi-line form, judged at `]`) | `AssertRuleResult` | pass |

Analyzer parity (FC-013), `FormatterTestsBase<TAnalyzer>.VerifyFormatter`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5523ParameterAttributesMustFollowPlacementRulesFormatterTests.VerifyFormatterJoinsParamListsOfAMethodAndASetterOntoTheirOwnersLines` | FMT-BREAK-027; FC-013 | `VerifyFormatter(source, fixed, 2 × RH5523)` | pass |
| `RH5523ParameterAttributesMustFollowPlacementRulesFormatterTests.VerifyFormatterKeepsAParamListInFrontOfAListOfAnotherTargetAndTheRuleIsClean` | FMT-BREAK-027; FC-013 | `VerifyFormatter(source)` | pass |
| `RH5513MethodAttributesMustFollowPlacementRulesFormatterTests.VerifyFormatterKeepsAParamListInFrontOfAListOfAnotherTargetAndTheRuleIsClean` | FMT-BREAK-027; FC-013 | `VerifyFormatter(source)` | pass |

Existing tests changed (lead decision 6, which left this to me):

| Test | Change | Requirement / failure class |
|---|---|---|
| `AttributedAccessorListInsideJoinTests`: `LineBreakBehindAParamListOfTheSetterLaysTheListOut`, `LineBreakBetweenTwoParamListsTheSetterMergesLaysTheListOut`, `LineBreakBehindTwoParamListsTheSetterMergesLaysTheListOut`, `LineBreakBehindAParamListNextToAnotherAttributedAccessorLaysTheListOut`, `LineBreakBehindAParamListLaysTheListOutInFrontOfAnInitializer`, `LineBreakBehindAParamListOfAnIndexerSetterLaysTheListOut`, `LineBreakBehindAParamListOfAnInitAccessorLaysTheListOut`, `LineBreakBehindATypevarListOfTheSetterLaysTheListOut`, `LineBreakBehindAParamListOfTheGetterLaysTheListOut` | Added `[Requirement("FMT-BREAK-027")]` next to FMT-BREAK-024 (they assert `[param: A] set;` and the like on the accessor's line); class summary names FMT-BREAK-027 for that placement. Assertions unchanged. | FMT-BREAK-024, FMT-BREAK-027 |
| `AttributeListStructuralFinalOutputTests.ParamAndTypevarListsOnOtherOwnersKeepTheirOutput` | Summary no longer says the placement is unspecified (FC-031); now states the FMT-BREAK-027 placement. Tagged `[Requirement("FMT-BREAK-027")]` (it had no tag). Assertion unchanged. | FMT-BREAK-027; FC-031 |

`ParamListOfTheSetterOnTheLineKeepsTheListOnItsLine` (one-line accessor list) keeps only FMT-BREAK-024: it touches FMT-BREAK-027's one-line-accessor sentence only in passing, and the run changes nothing there.

`rg` for each output the spec diff names over `tests/` (`\[(param|typevar):[^\]]*\]\s*$`, `FMT-BREAK-027`, "not specified"): no existing test asserts an output that differs from the amended spec. The other hits are parameter or lambda owners, which the run does not change.

### Not covered, and why

- **Inline cases of FMT-BREAK-027** (`[param: A]⏎void M()`, `[param: A]⏎~C()`, `[param: A]⏎set;`, `[param: A]⏎[B]⏎void U()`, `[B] [param: A] void O()`, `[param: A,⏎B]⏎set => …`): each one is a cell of the two specification-example tests (`L`/`M`, `~C`, `R`, `U`, `O`, Example 2 `P`), so no separate test.
- **FMT-BREAK-024 `U`/`V` cases**: already pinned by `AttributedAccessorListInsideJoinTests.LineBreakBehindAParamListOfTheSetterLaysTheListOut` and `LineBreakBetweenTwoParamListsTheSetterMergesLaysTheListOut`.
- **End-of-line `//` comment behind the list**: pinned by example cell `P`.
- **Accessor kinds** (get, init, indexer set, `typevar:` on set, in front of an initializer): pinned by the existing `AttributedAccessorListInsideJoinTests` tests that I tagged.
- **Merge of `param:` lists on other owners on one line**: pinned by `ParamAndTypevarListsOnOtherOwnersKeepTheirOutput` and FMT-BREAK-032's tests. Its shape is FMT-STRUCT-029's, which the run does not change.
- **A comment or directive between the list's brackets**: FMT-BREAK-027 leaves it unspecified, so no test.
- **Code fix / Fix All, Renamer, convergence**: no code fix is part of the run. RH5523's fix agreeing with the formatter was checked by the skeptic (`scripts/apply-fix.sh`). The RH5523 spec does not cover non-parameter owners (lead's register).
- **Unsupported-shape matrices (FC-038 to FC-043)**: no shape is declared.
- **Position-picking, cost, ordering, type-conversion matrices**: the change picks no element by position and adds no analyzer path, ordering, or conversion.
- **Documentation mode Diagnose**: Parse and None cover structured versus unstructured trivia. Diagnose parses like Parse.
- **Doc comment in front of the first attribute list, or between two modifiers**: no gap behind a `param:` list is involved.
- **FC-010**: covered for every new formatter test because `AssertRuleResult` runs CRLF.
- **FC-017**: covered because every formatter test asserts exact output and a second pass.

No new test failed. This is the tests lane (existing behavior), so every new test was expected to pass on the unchanged code. The only red run was a build error: the first version of the Example-1 test exceeded RH2008's 120-line limit. I moved its input and expected output into class constants.

### Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/param-typevar-list-placement/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~ParamAndTypevarListOnOtherOwnerPlacementTests|FullyQualifiedName~AttributedAccessorListInsideJoinTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests.ParamAndTypevarListsOnOtherOwnersKeepTheirOutput"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/param-typevar-list-placement/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5523ParameterAttributesMustFollowPlacementRulesFormatterTests|FullyQualifiedName~RH5513MethodAttributesMustFollowPlacementRulesFormatterTests"
```

Results: formatter 37/37 passed, analyzer 8/8 passed.

### Follow-up candidates

_None new._ My RH5523 parity test asserts that RH5523 reports `[param: A]` above a method and above a setter. That is today's behavior, and the RH5523 spec does not name these owners. This is the spec gap already in the lead's register. If that gap is later resolved the other way, this test is the one to update.

## thoenissen/Reihitsu#1131

No tests. The change is limited to the `Uses` rows and `Why:` text, which the architecture tests enforce. No requirement's behavior is new.

## Whole run

- `scripts/test.sh --project architecture`: 302/302 passed. This includes requirement-tag validity for the new tags FMT-BREAK-001, FMT-BREAK-027, FMT-BREAK-068, and FMT-BLANK-011.
- Every changed test file was formatted with `scripts/format.sh`.
- Fixtures I used to read outputs before writing expectations are outside the repository: `/tmp/ti1`, `/tmp/ti2`. Every expectation matches the spec text where the spec decides it. Where the spec leaves a detail to another requirement, I named that requirement: the blank line in front of a comment on its own line is FMT-BLANK-011, and a comment or directive keeping its line break is FMT-BREAK-001.
- No production code touched.
