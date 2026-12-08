Role: test implementer
Commit: 9c975c8
Verdict: tests written

Behavior-change lane. Every expected value is taken from FMT-BREAK-062's examples and sentences, FMT-STRUCT-029's changed second example, and the change doc's code-fix *after* blocks. Where a cell's output does not change, the expected value is today's output, which the spec and 03-skeptic.md say stays. My prompt carried no intended fix or hoped-for verdict.

All formatter tests use `AssertRuleResult`. That helper checks LF and CRLF, a second pass, and the phase-level stability check. The code-fix tests use `VerifyCodeFixWithEndOfLine` with `DataRow("\n")` and `DataRow("\r\n")`. That helper checks the diagnostic, the iterative fix, and that a single application gives exactly the expected text.

## Tests

New file `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/ParameterAttributeJoinInsideListTests.cs` (`ParameterAttributeJoinInsideListTests`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| SpecExampleParameterListsReturnToOneLine | FMT-BREAK-062 | AssertRuleResult | fail (list wrapped) |
| SpecExampleLambdaAndTheListsAroundItReturnToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| SpecExampleLineBreakBetweenTwoAttributeListsLeavesListOnOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| SpecExampleLineBreakThatRemainsKeepsOneParameterPerLine | FMT-BREAK-062 | AssertRuleResult | pass |
| ReportedInputReturnsToOneLine (FC-034, the issue's own inputs) | FMT-BREAK-062 | AssertRuleResult | fail |
| OperatorParameterListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| AbstractMethodParameterListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| InterfaceMethodParameterListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| PartialMethodParameterListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| ClassPrimaryConstructorParameterListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| StructPrimaryConstructorParameterListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| RecordStructPrimaryConstructorParameterListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| ParamsParameterBehindAttributeListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| ExtensionMethodReceiverBehindAttributeListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| ParameterWithDefaultValueBehindAttributeListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| TwoAttributedParametersReturnToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| LastParameterBehindAttributeListReturnsToOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| PrimaryConstructorBaseArgumentListAroundTheLambdaStaysOnOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| ConstructorInitializerArgumentListAroundTheLambdaStaysOnOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| ObjectCreationArgumentListsAroundTheLambdaStayOnOneLine (`new D(...)`, `new(...)`) | FMT-BREAK-062 | AssertRuleResult | fail |
| AttributeJoinBesideMemberAccessJoinsLeavesListOnOneLine | FMT-BREAK-061, FMT-BREAK-062 | AssertRuleResult | fail |
| AttributeJoinBesideTypeAndNameJoinLeavesListOnOneLine | FMT-BREAK-062 | AssertRuleResult | fail |
| LambdaWithItsOwnAttributeListKeepsTheArgumentListWrapped (`M([X] ([A]⏎int a, int b) => a, y)` → `M([X]⏎  ([A] int a, int b) => a,⏎  y);`) | FMT-BREAK-062 | AssertRuleResult | fail (the lambda's list is wrapped today) |
| LambdaWithABlockBodyKeepsTheArgumentListWrapped (FC-003, the element still spans lines) | FMT-BREAK-062 | AssertRuleResult | pass |
| BlockCommentBehindTheAttributeListKeepsOneParameterPerLine (`[A] /* c */⏎int a`) | FMT-BREAK-062 | AssertRuleResult | pass |
| BlockCommentOnItsOwnLineInTheGapKeepsOneParameterPerLine | FMT-BREAK-062 | AssertRuleResult | pass |
| DelimitedDocumentationCommentInTheGapKeepsOneParameterPerLine (`[A] /** c */⏎int a`) | FMT-BREAK-062 | AssertRuleResult | pass |
| DelimitedDocumentationCommentOnItsOwnLineInTheGapKeepsOneParameterPerLine | FMT-BREAK-062 | AssertRuleResult | pass |
| DisabledTextInTheGapKeepsOneParameterPerLine (`#if false`, `[B]`, `#endif`) | FMT-BREAK-062 | AssertRuleResult | pass |
| PragmaDirectiveInTheGapKeepsOneParameterPerLine | FMT-BREAK-062 | AssertRuleResult | pass |
| DirectiveBetweenTwoAttributeListsKeepsOneParameterPerLine (`#if true`, `[B]`, `#endif`, not merged) | FMT-BREAK-062 | AssertRuleResult | pass |
| LineBreaksRemovedInsideAttributeArgumentListLeaveListOnOneLine (`[A(⏎1)]`, `[A(1⏎)]`) | FMT-BREAK-062 | AssertRuleResult | pass |
| LineBreakKeptBehindTheOpeningBracketKeepsOneParameterPerLine (`[⏎A]`, `[param:⏎A]`) | FMT-BREAK-062 | AssertRuleResult | pass |
| LineBreakKeptInFrontOfTheClosingBracketKeepsOneParameterPerLine (`[A⏎]`, `[A(1)⏎]`) | FMT-BREAK-062 | AssertRuleResult | pass |

Existing tests whose expected values change. These are the five tests the change doc lists. Each was renamed to state the new outcome, and each gained `[Requirement("FMT-BREAK-062")]`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsLeavesTheParameterListOnOneLine (was `...StillWrapsTheParameterList`; `R` dropped to mirror the spec's changed second example) | FMT-STRUCT-029, FMT-BREAK-062 | AssertRuleResult | fail |
| AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsLeavesARecordParameterListOnOneLine (was `...WrapsARecordParameterList`) | FMT-STRUCT-029, FMT-BREAK-062 | AssertRuleResult | fail |
| AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsLeavesALocalFunctionParameterListOnOneLine (was `...WrapsALocalFunctionParameterList`) | FMT-STRUCT-029, FMT-BREAK-062 | AssertRuleResult | fail |
| AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsLeavesALambdaParameterListOnOneLine (was `...WrapsALambdaParameterList`) | FMT-STRUCT-029, FMT-BREAK-062 | AssertRuleResult | fail |
| ListElementAttributeLayoutSinglePassTests.ParameterListWithSplitAttributeListsReturnsToOneLine (was `ParameterListSplitBySplitAttributeListsStaysSplit`, untagged before) | FMT-BREAK-062 | AssertRuleResult | fail |

Code fixes (the change doc's *Code fixes that format a node holding such a list*; FC-028, FC-032):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests.VerifyFixLeavesTheListOnOneLineWhenTheFirstArgumentIsALambdaWithAJoinedParameterAttribute (LF, CRLF) | FMT-BREAK-062 | VerifyCodeFixWithEndOfLine | fail (fix gives `M(([A] int a) => a,⏎  y);`) |
| RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.VerifyFixLeavesTheParameterListOnOneLineWhenItsLineBreakStoodBehindAnAttributeList (LF, CRLF) | FMT-BREAK-062 | VerifyCodeFixWithEndOfLine | fail (fix gives the wrapped list) |
| RH5111AssignmentsMustHaveProperLineBreaksAnalyzerTests.VerifyFixLeavesALambdaParameterListOnOneLineWhenItsLineBreakStoodBehindAnAttributeList (LF, CRLF) | FMT-BREAK-062 | VerifyCodeFixWithEndOfLine | fail (fix gives the wrapped lambda list) |

The diagnostic locations of all three match today. Each fails only at the iterative code-fix comparison, on the change doc's *before*.

Cost (FC-046):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| LongExpressionCostTests.ArgumentListsNestedAroundAnAttributedLambdaCostAboutAsMuchAsAroundAJoinedParameter | FC-046 | new `AssertCostComparableToControl` (LF, CRLF) | fail |

The cost test uses 200 argument lists nested in lambda bodies around `N(([A]⏎int a, int b) => a, 1)`. The control is the same document with `N((int⏎a, int b) => a, 1)`, whose type-and-name join already leaves the lists on one line. The test asserts that the attributed document allocates, and takes, at most 4 times what the control does. Today: 95.2 MB against 17.5 MB (5.4), and 250 ms against 25 ms (9.9), because every nested list is wrapped.

Why a control and not the class's growth-ratio helper: I tried `AssertCostGrowsLinearly` first, at depths 25 and 200. The control input itself has a memory ratio of 18.6, above that helper's bound of 16, and the attributed input today has 38 for memory and 49 for time. So nesting depth already grows faster than linearly for this shape on `main`. A growth bound would fail whatever the change does. The comparison holds the new judgment to the cost of an existing in-element join on the same input. The class summary was extended by one sentence to describe this kind of test.

## Not covered, and why

- **Indexer parameter list and type parameter list** (FMT-BREAK-058, FMT-BREAK-014): pinned by `AttributeListStructuralFinalOutputTests.LineBreakBetweenMergedListsOfBracketedListsIsJoined` and `IndexerParameterListJoinTests`. Both are unchanged.
- **Index list holding a one-parameter lambda**: pinned by the `ListElementAttributeLayoutSinglePassTests` indexer-lambda tests. The two-parameter case is in `SpecExampleLambdaAndTheListsAroundItReturnToOneLine`.
- **Line break between parameters**: spec example 4 `R`, plus `RecordParametersWithSplitAttributeListsStayOnePerLine` and `ParameterAttributeTargetLayoutTests.PropertyTargetedAttributesOnBrokenPositionalRecordParametersAreJoined`.
- **`//` end-of-line comment and `/* */` leading the type**: spec example 4 `S` and `T`.
- **Blank line behind `[A]`**: spec example 1 `U`.
- **Already one line today, unchanged, and not lists FMT-BREAK-012 lays out**: the lambda as a conditional branch, a tuple element, a `return` operand, a nested lambda body, and an array-initializer element (03-skeptic.md, `K2Lambda.cs`). Each holds a one-parameter lambda whose list has nothing to wrap, and no list around it is judged by the changed decision. A collection expression, an object initializer, and a switch arm keep their own requirements (FMT-BREAK-022 and others), and no change touches them.
- **Attribute argument list holding the shape**: no compiling input reaches it (CS0119/CS1729; an anonymous method's parameter attribute is CS7014; 03-skeptic.md).
- **Detached `FormatNode`** (FC-028): no caller passes a parameter list detached. The document-scoped entry point is covered by the three code-fix tests. 03-skeptic.md lists the node-level entry points as not involved.
- **Fix All** (FC-008): not involved (03-skeptic.md). Each of the three providers' existing `GetFixAllScenario` stays as it is.
- **FC-013**: RH5102, RH5109, and RH5307 report neither layout (03-skeptic.md, `apply-fix.sh`). No analyzer result changes, so no parity test was written.
- **RH5523, RH5524, RH5105–RH5107 fixes**: their output is unchanged, and none reaches `LineBreakListRewriter` (03-skeptic.md).
- **FC-006, FC-022–FC-026, FC-029, FC-036, FC-018, FC-045**: no token is rewritten or removed, and no rename or type read is involved.
- **FC-038–FC-043**: no shape is declared unsupported.
- **FC-031, FC-015, FC-044**: these concern the implementation's comments and design. There is nothing to test before it exists.
- **FC-032**: the RH5101, RH5110, and RH5111 results must be re-run after the formatter change. That is the validator's full run; the three new tests are on that path.
- **Directive pairs between lists beyond `#if true`, and `#region`**: a `#region` inside a member is FMT-UNSUP-023. The `#if false` (disabled text), `#if true`, and `#pragma` cells are covered, and every directive gap is decided by one rule (FMT-BREAK-001).

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ParameterAttributeJoinInsideListTests|FullyQualifiedName~AttributeListStructuralFinalOutputTests|FullyQualifiedName~ListElementAttributeLayoutSinglePassTests|FullyQualifiedName~LongExpressionCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~VerifyFixLeavesTheListOnOneLineWhenTheFirstArgumentIsALambdaWithAJoinedParameterAttribute|FullyQualifiedName~VerifyFixLeavesTheParameterListOnOneLineWhenItsLineBreakStoodBehindAnAttributeList|FullyQualifiedName~VerifyFixLeavesALambdaParameterListOnOneLineWhenItsLineBreakStoodBehindAnAttributeList"
scripts/test.sh --project architecture
```

On 9c975c8 (production code unchanged):

- formatter filter: 28 failed and 77 passed. The 28 are the "fail" rows above, and each fails only on the line break between list elements.
- analyzer filter: 6 failed (3 tests × 2 line endings).
- architecture: 282 passed; `EveryRequirementOfAnEnforcedSpecIsCovered` now finds FMT-BREAK-062 covered.

## Follow-up candidates

- **Formatting cost grows faster than linearly with nesting depth when argument lists are nested in lambda bodies.** This is already true on `main` with no attribute involved: `M(x0 => M(x1 => … N((int⏎a, int b) => a, 1) …, 1), 1)` allocates 0.9 MB at depth 25 and 17.5 MB at depth 200, a ratio of 18.6 against the linear-growth bound of 16 in `LongExpressionCostTests`. The attributed shape, which `main` lays out wrapped, measured 38 for memory and 49 for time. An input whose lists stay wrapped after this change, for example one with a `// c` comment in the gap, is likely to keep that growth; I did not measure it. Out of scope for this run (FC-046, pre-existing).
