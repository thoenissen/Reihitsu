Role: test implementer
Commit: 64075cb7
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict; there was nothing to ignore.

Every expected value comes from the spec examples (FMT-BLANK-021 to FMT-BLANK-026 and the amended requirements), the change doc's examples, and the requirements' text, never from patched production code. No production code was touched.

## Tests

All new formatter regression tests use `AssertRuleResult` (LF and CRLF, second pass, phase stability). On current code: 56 of the 83 new regression tests fail, and every failure differs from its expected output only in blank lines. The other 27 are pins of what must not change, or of cases FMT-BLANK-011/FMT-BLANK-014 already decide.

New files under `tests/Reihitsu.Formatter.Test/Regression/BlankLines/`: `MemberBlankLineTests`, `FieldGroupBlankLineTests`, `HeaderBlankLineTests`, `SwitchSectionBehindClosingBraceBlankLineTests`, `MemberGapDirectiveBlankLineTests`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `FieldGroupBlankLineTests.FiveFieldGroupsAreEachWrittenTogetherAndSeparated` | FMT-BLANK-022, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `FieldGroupBlankLineTests.BlankLinesBetweenUndocumentedFieldsAreRemovedAndCommentedFieldsAreSeparated` | FMT-BLANK-022, FMT-BLANK-018, FMT-STRUCT-021 | AssertRuleResult | fails (missing/extra blank line) |
| `FieldGroupBlankLineTests.MultiLineFieldAndAttributedFieldAreFieldsLikeAnyOther` | FMT-BLANK-022 | AssertRuleResult | fails (missing/extra blank line) |
| `FieldGroupBlankLineTests.FieldLikeEventIsSeparatedFromTheFieldsAroundIt` | FMT-BLANK-022, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `FieldGroupBlankLineTests.DirectiveInTheGapKeepsTheAuthorsBlankLine` | FMT-BLANK-022 | AssertRuleResult | passes (pin) |
| `FieldGroupBlankLineTests.AccessibilityVolatileRequiredNewAndFixedSizeBufferStartNoGroup` | FMT-BLANK-022 | AssertRuleResult | passes (pin) |
| `FieldGroupBlankLineTests.GroupsAreSeparatedWhateverTheirOrder` | FMT-BLANK-022, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `FieldGroupBlankLineTests.AuthorsBlankLineBetweenGroupsIsKept` | FMT-BLANK-022, FMT-BLANK-021 | AssertRuleResult | passes (pin) |
| `FieldGroupBlankLineTests.FieldLikeEventIsSeparatedFromEventWithAccessors` | FMT-BLANK-022, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `FieldGroupBlankLineTests.RunOfBlankLinesBetweenFieldsOfOneGroupIsRemoved` | FMT-BLANK-022 | AssertRuleResult | fails (missing/extra blank line) |
| `FieldGroupBlankLineTests.NoBlankLineIsInsertedBehindCommentedField` | FMT-BLANK-022 | AssertRuleResult | passes (pin) |
| `FieldGroupBlankLineTests.GluedCommentOfSecondFieldGetsBlankLineAbove` | FMT-BLANK-022, FMT-BLANK-018 | AssertRuleResult | fails (missing/extra blank line) |
| `FieldGroupBlankLineTests.GluedDocumentationCommentOfSecondFieldGetsBlankLineAbove` | FMT-BLANK-022 | AssertRuleResult | passes (pin) |
| `FieldGroupBlankLineTests.DisabledGroupBetweenFieldsOfOneGroupGetsNoBlankLine` | FMT-BLANK-022, FMT-BLANK-026 | AssertRuleResult | passes (pin) |
| `FieldGroupBlankLineTests.RegionBetweenFieldsOfOneGroupKeepsTheRegionRules` | FMT-BLANK-022, FMT-BLANK-013 | AssertRuleResult | passes (pin) |
| `HeaderBlankLineTests.UsingBlocksOfFileAndNamespaceAreFollowedByBlankLine` | FMT-BLANK-023 | AssertRuleResult | fails (missing/extra blank line) |
| `HeaderBlankLineTests.TopLevelStatementBehindUsingBlockIsSeparated` | FMT-BLANK-023 | AssertRuleResult | fails (missing/extra blank line) |
| `HeaderBlankLineTests.FileAttributeListBehindUsingBlockIsSeparated` | FMT-BLANK-023, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `HeaderBlankLineTests.UsingBlockInFrontOfClosingBraceGetsNoBlankLine` | FMT-BLANK-023, FMT-BLANK-007 | AssertRuleResult | passes (pin) |
| `HeaderBlankLineTests.UsingBlockAtEndOfFileGetsNoBlankLine` | FMT-BLANK-023 | AssertRuleResult | passes (pin) |
| `HeaderBlankLineTests.BlankLineBehindUsingBlockGoesAboveComment` | FMT-BLANK-023 | AssertRuleResult | passes (pin) |
| `HeaderBlankLineTests.BlankLineBehindUsingBlockGoesAboveGluedComment` | FMT-BLANK-023, FMT-BLANK-018 | AssertRuleResult | fails (missing/extra blank line) |
| `HeaderBlankLineTests.BlankLineBehindUsingBlockGoesBehindTrailingComment` | FMT-BLANK-023 | AssertRuleResult | fails (missing/extra blank line) |
| `HeaderBlankLineTests.TypeBehindMultiLineCommentOfUsingBlockKeepsItsLine` | FMT-BLANK-023, FMT-BLANK-021 | AssertRuleResult | passes (pin) |
| `HeaderBlankLineTests.ReorderedUsingBlockIsFollowedByBlankLine` | FMT-BLANK-023 | AssertRuleResult | fails (missing/extra blank line) |
| `HeaderBlankLineTests.ExistingBlankLinesBehindUsingBlockCollapseToOne` | FMT-BLANK-023, FMT-BLANK-014 | AssertRuleResult | passes (pin) |
| `HeaderBlankLineTests.HeadOfFileScopedNamespaceAndUsingBlockAreFollowedByBlankLine` | FMT-BLANK-024, FMT-BLANK-023 | AssertRuleResult | fails (missing/extra blank line) |
| `HeaderBlankLineTests.ExternAliasBehindHeadIsSeparated` | FMT-BLANK-024, FMT-BLANK-023 | AssertRuleResult | fails (missing/extra blank line) |
| `HeaderBlankLineTests.MemberBehindHeadIsSeparated` | FMT-BLANK-024 | AssertRuleResult | fails (missing/extra blank line) |
| `HeaderBlankLineTests.BlankLineBehindHeadGoesBehindTrailingComment` | FMT-BLANK-024 | AssertRuleResult | fails (missing/extra blank line) |
| `HeaderBlankLineTests.BlankLineBehindHeadGoesAboveComment` | FMT-BLANK-024 | AssertRuleResult | passes (pin) |
| `HeaderBlankLineTests.ExistingBlankLinesBehindHeadCollapseToOne` | FMT-BLANK-024, FMT-BLANK-014 | AssertRuleResult | passes (pin) |
| `MemberBlankLineTests.MembersOfTypesAndTypesOfNamespaceAreSeparated` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.BlankLineGoesBehindTrailingCommentAndAboveLeadingComments` | FMT-BLANK-021, FMT-BLANK-018 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.MembersOfInterfaceExtensionBlockStaticClassAndRecordStructAreSeparated` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.NamespacesAreSeparatedLikeTypes` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.TypeBehindTopLevelStatementsIsSeparated` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.EveryMemberKindIsSeparatedFromTheNext` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.MembersOfStructAndRecordAreSeparated` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.MembersOfUnionAreSeparated` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.TypesAndDelegateOfFileScopedNamespaceAreSeparated` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.NamespaceBehindTopLevelStatementsIsSeparated` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.TwoTopLevelStatementsGetNoBlankLineFromTheMemberRule` | FMT-BLANK-021 | AssertRuleResult | passes (pin) |
| `MemberBlankLineTests.AccessorsOfAnAccessorListAreNotSeparated` | FMT-BLANK-021 | AssertRuleResult | passes (pin) |
| `MemberBlankLineTests.MembersOnOneLineAreBrokenAndSeparated` | FMT-BLANK-021, FMT-BREAK-007 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.BlankLineGoesAboveDocumentationComments` | FMT-BLANK-021 | AssertRuleResult | passes (pin) |
| `MemberBlankLineTests.BlankLineGoesAboveAttributeList` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.BlankLineGoesBehindTrailingDelimitedComment` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.MemberBehindMultiLineDelimitedCommentKeepsItsLine` | FMT-BLANK-021 | AssertRuleResult | passes (pin) |
| `MemberBlankLineTests.FieldBehindMultiLineDelimitedCommentKeepsItsLine` | FMT-BLANK-021 | AssertRuleResult | passes (pin) |
| `MemberBlankLineTests.DecidedExampleIsSeparatedAtEveryHeaderMemberAndSwitchSectionGap` | FMT-BLANK-021, FMT-BLANK-022, FMT-BLANK-023, FMT-BLANK-024, FMT-BLANK-025 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.ChangeExampleMembersTypesAndCommentsAreSeparated` | FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.ChangeExampleFieldsAreGroupedAndCommentedFieldsAreSeparated` | FMT-BLANK-022, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.ChangeExampleFieldLikeEventsWithTheSameStaticModifierStayTogether` | FMT-BLANK-022, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberBlankLineTests.ChangeExampleTopLevelStatementIsSeparatedFromUsingBlockAndType` | FMT-BLANK-021, FMT-BLANK-023 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.ConditionalGroupsStayWithTheCodeTheyGuard` | FMT-BLANK-026, FMT-BLANK-021, FMT-BLANK-022, FMT-BLANK-023, FMT-BLANK-024 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.DisabledConditionalGroupIsSeparatedOnBothSides` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.DirectiveDirectlyAboveCodeLeavesTheGapAsWritten` | FMT-BLANK-026, FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.ConditionalGroupAboveDirectiveRunKeepsItsPlacement` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.ConditionalGroupsBetweenSwitchSectionsAreSeparated` | FMT-BLANK-026, FMT-BLANK-025 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.BlankLineBehindNamespaceHeadGoesDirectlyBehindTheHead` | FMT-BLANK-026, FMT-BLANK-024, FMT-BLANK-023 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.BlankLineGoesInFrontOfIfAndBehindEndIfAroundDisabledMember` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.DirectiveBehindIfStaysWithTheMemberItGuards` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.AuthorsBlankLineBehindIfDoesNotStandInForTheBlankLineInFrontOfIt` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.ElseBranchStaysWithItsConditionalGroup` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.TwoConditionalGroupsInOneGapAreSeparated` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.DisabledGroupBetweenFieldAndMethodIsSeparatedOnBothSides` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.RegionBetweenMembersKeepsTheRegionRules` | FMT-BLANK-026, FMT-BLANK-013 | AssertRuleResult | passes (pin) |
| `MemberGapDirectiveBlankLineTests.EndIfAboveDirectiveRunBehindUsingBlockGetsTheBlankLine` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.DirectiveBehindCommentStaysWithTheMember` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | passes (pin) |
| `MemberGapDirectiveBlankLineTests.AuthorsBlankLinesAroundDirectiveDirectlyAboveMemberAreKept` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | passes (pin) |
| `MemberGapDirectiveBlankLineTests.DirectiveFollowedByIfGetsBlankLineBehindIt` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | fails (missing/extra blank line) |
| `MemberGapDirectiveBlankLineTests.DirectiveAboveGluedCommentLeavesTheGapAsWritten` | FMT-BLANK-026, FMT-BLANK-021 | AssertRuleResult | passes (pin) |
| `MemberGapDirectiveBlankLineTests.DirectiveDirectlyAboveSwitchSectionLeavesTheGapAsWritten` | FMT-BLANK-026, FMT-BLANK-025 | AssertRuleResult | passes (pin) |
| `MemberGapDirectiveBlankLineTests.DirectiveDirectlyBehindNamespaceHeadLeavesTheGapAsWritten` | FMT-BLANK-026, FMT-BLANK-024 | AssertRuleResult | passes (pin) |
| `MemberGapDirectiveBlankLineTests.NullableDirectiveDirectlyBehindNamespaceHeadLeavesTheGapAsWritten` | FMT-BLANK-026, FMT-BLANK-024 | AssertRuleResult | passes (pin) |
| `MemberGapDirectiveBlankLineTests.ConditionalGroupAtEndOfUsingBlockBeforeTypeStaysWithTheBlock` | FMT-BLANK-026, FMT-BLANK-023 | AssertRuleResult | fails (missing/extra blank line) |
| `SwitchSectionBehindClosingBraceBlankLineTests.SectionsBehindClosingBraceAreSeparated` | FMT-BLANK-025, FMT-BLANK-004 | AssertRuleResult | fails (missing/extra blank line) |
| `SwitchSectionBehindClosingBraceBlankLineTests.SectionsThatEndInReturnGetNoBlankLine` | FMT-BLANK-025 | AssertRuleResult | passes (pin) |
| `SwitchSectionBehindClosingBraceBlankLineTests.SectionsBehindStatementsEndingWithClosingBraceAreSeparated` | FMT-BLANK-025 | AssertRuleResult | fails (missing/extra blank line) |
| `SwitchSectionBehindClosingBraceBlankLineTests.SectionsWithSeveralLabelsAreSeparated` | FMT-BLANK-025 | AssertRuleResult | fails (missing/extra blank line) |
| `SwitchSectionBehindClosingBraceBlankLineTests.BlankLineInFrontOfSectionGoesAroundComments` | FMT-BLANK-025, FMT-BLANK-018 | AssertRuleResult | fails (missing/extra blank line) |
| `SwitchSectionBehindClosingBraceBlankLineTests.BlankLineInFrontOfSectionGoesBehindMultiLineTrailingComment` | FMT-BLANK-025 | AssertRuleResult | fails (missing/extra blank line) |
| `ReihitsuFormatterNodeBlankLineTests.SeparatesMembersInsideTypeTargetButNotTheTargetFromItsNeighbours` | FMT-BLANK-021, FMT-PIPE-010 | FormatNodeInDocumentAsync | fails (missing blank line inside the target) |
| `ReihitsuFormatterNodeBlankLineTests.FormatNodeSeparatesMembersOfTypeTargetAsInItsDocument` | FMT-BLANK-021 (FC-028) | FormatNode vs FormatNodeInDocumentAsync | fails (missing blank line) |
| `ReihitsuFormatterNodeBlankLineTests.WritesNoBlankLineAroundMemberTarget` | FMT-PIPE-010 | FormatNodeInDocumentAsync | passes (pin) |
| `ReihitsuFormatterNodeBlankLineTests.SeparatesSwitchSectionsInsideMethodTarget` | FMT-BLANK-025 | FormatNodeInDocumentAsync | fails (missing blank line) |
| `LongExpressionCostTests.ClassMethodsWithoutBlankLinesGrowLinearly` | FMT-BLANK-021 (performance) | cost helper | passes (guards linear time once the blank line is written) |
| `LongExpressionCostTests.BracedSwitchSectionsWithoutBlankLinesGrowLinearly` | FMT-BLANK-025 (performance) | cost helper | passes (same) |
| `RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.VerifyFixSeparatesSwitchSectionBehindClosingBraceInLambda` (LF, CRLF) | RH5205-003, FMT-BLANK-025 | code-fix verifier | fails (no blank line in front of `default:`); expected = change doc *After* |
| `RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzerTests.VerifyFixSeparatesSwitchSectionBehindClosingBraceInLambdaOfLocalFunction` (LF, CRLF) | SHARED-BODY-003, FMT-BLANK-025 | code-fix verifier | fails (same) |
| `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests.VerifyFixSeparatesSwitchSectionBehindClosingBraceInLambdaOfMethod` (LF, CRLF) | SHARED-BODY-003, FMT-BLANK-025 | code-fix verifier | fails (same) |
| `RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzerTests.VerifyFixSeparatesSwitchSectionBehindClosingBraceInLambdaOfConstructor` (LF, CRLF) | SHARED-BODY-003, FMT-BLANK-025 | code-fix verifier | fails (same) |
| `RH3004UseLambdaSyntaxAnalyzerTests.VerifyFixSeparatesSwitchSectionBehindClosingBraceInExpressionBody` (LF, CRLF) | RH3004-006, FMT-BLANK-025 | code-fix verifier | fails (same) |
| `RH5020CommentsShouldBePrecededByABlankLineFormatterTests.VerifyFormatterSeparatesCommentGluedToFieldOfItsGroup` | FMT-BLANK-022 (S1) | VerifyFormatter | fails (no blank line above the glued comment) |
| `RH8303ElementDocumentationHeaderMustBePrecededByBlankLineFormatterTests.VerifyFormatterSeparatesDocumentedFieldFromFieldOfItsGroup` | FMT-BLANK-022 | VerifyFormatter | passes (pin: FMT-BLANK-011 already writes it; output stays analyzer-clean) |

### Existing tests updated (stale under the decided behavior)

Their expected outputs change only in blank lines; each now fails on current code for that reason (all failures checked to be blank-line-only).

- **Formatter project:** about 230 expectations across 50 files: `Regression/BlankLines/*` (7 files), `Cleanup/*`, `FullPipeline/*`, `Indentation/*`, `LineBreaks/*`, `Spacing/*`, `Structural/*`, `SwitchCaseBraces/*`, `UsingDirectives/*`, `Unit/Pipeline/FormattingPipelineTests`, `Unit/Precheck/UnsupportedAccessorListGapCommentTests`, `Unit/ReihitsuFormatterEntryPointTests`.
  - What changed: blank lines added between members, behind the using block and the namespace head, and in front of switch sections behind a `}`; blank lines removed between undocumented fields of one group (FMT-BLANK-021 to FMT-BLANK-026).
  - Shared templates and constants: `AccessorArrowJoinTests.WrapInClass`, the `Prefix` constant of `AttributeListBracketJoinTests` and `LambdaOwnAttributeListLayoutTests`, `MemberAccessInsideListElementTests`'s `InMethod` template, and `EmptyStatementLineBreakTests`'s braced-section constants.
  - `ReihitsuFormatterEntryPointTests`: the FMT-PIPE-006 marker test and the FMT-PIPE-007 `␍` example now carry the blank line (the spec's pipeline example already does).
- **Changed meaning, renamed or rewritten:**
  - `CommentBelowMultiLineTrailingBlockCommentTests.KeepsCommentDirectlyBelowDirectiveAfterTwoLineTrailingBlockComment` is now `SeparatesConditionalGroupBehindTwoLineTrailingBlockCommentFromBothMembers` (FMT-BLANK-021, FMT-BLANK-026). The conditional group gets a blank line in front of `#if` and behind `#endif`, as FMT-BLANK-026 requires; the old pin asserted the opposite.
  - `OneLineClassBodyMembersFullPipelineTests.KeepsAlreadySeparatedMembersWithBlankLine` now uses `static int a;` and `int b;` (two groups), tagged FMT-BLANK-022. With two fields of one group the blank line is now removed, and the test became identical to its "without blank line" sibling (S4144).
- **Analyzer project, VerifyFormatter expectations:** 39 formatter-test files: RH5025, RH5113, RH5115, RH5116, RH5301, RH5404, RH5501 to RH5531, RH6011, and RH6012. Blank lines between top-level attribute classes, between members, and behind the using block; the RH5025 nested-array field pair loses its author's blank line (one field group).
- **CLI project:**
  - `CliLanguageVersionEndToEndTests`: `TypeNamedUnionFormatted`, `TypeNamedClosedFormatted`, and `TopLevelUnionLocalFormatted` (FMT-BLANK-021, FMT-BLANK-023 with a top-level statement).
  - `CliAccessorListGapEndToEndTests.NeighboursFormatted`: `_r`/`_h` are one field group (FMT-BLANK-022), matching the spec author's edit of the unsupported-syntax example.

### Method used to find stale tests

1. A Roslyn scan of every test string literal, using a model of FMT-BLANK-021 to FMT-BLANK-026 written as a checker, picked out the candidate classes.
2. A temporary, uncommitted hook in the test helper `FormatterPass` applied the same model to the formatter output. With it, the candidate Formatter classes (139) and Analyzer classes (52) were run, and every blank-line-only mismatch was written back into the expected literal. In the final run under the hook, only the expected cases still failed.
3. The hook was then reverted and never committed; no production code was involved.
4. The model has one known defect: it reads the continuation line of a multi-line `/* */` comment as code. Every place it touched such a comment was checked by hand:
   - three RH5110 "behind the last line of a multi-line comment" expectations it wanted to change were left as written, because the gap stays as written;
   - `TypeBehindMultiLineCommentOfUsingBlockKeepsItsLine`, `MemberBehindMultiLineDelimitedCommentKeepsItsLine`, `BlankLineInFrontOfSectionGoesBehindMultiLineTrailingComment`, and the rewritten `CommentBelowMultiLineTrailingBlockComment` test were derived by hand from the spec text.

## Scenarios (bug fix)

Not a bug fix (behavior change); none.

## Not covered, and why

- **Code fixes:**
  - The parts-based fixes (RH5404, RH5417, RH5403) and RH7101 (FMT-PIPE-010, SHARED-FIX-007) must stay unchanged, and their existing tests already pin that. Node-level `AssertSplitsTarget`, `AssertFormatsExactly`, and `AssertNodeInDocumentText` expectations with an unseparated neighbour outside the target were reviewed and left as written.
  - RH5110 keeps main's output (RH5110-003), per spec author 03.
  - RH3004 on a block body keeps the statements as written, so it gets no new test.
  - No existing code-fix test of RH3208, RH3202, RH3203, RH5205, or RH3004 has a fixed output with a section behind a `}` section; the only such shapes are the inputs of the new tests.
- **Performance:** covered only by the two linear-growth cost tests (about 2,000 members and sections), not by an absolute-time bound.
- **Glued `/** */` on the second field of a group:** pinned (FMT-BLANK-011 already writes the blank line), not new behavior.
- **Out of scope:**
  - Playground, Core, Tooling, and Architecture literals that the scan flagged are inputs, unsupported or syntax-error inputs, or values compared with a fresh formatter run (`PlaygroundFormatterTests`), so they do not change.
  - `CliHiddenCodeEndToEndTests.RegionInTopLevelFileSource` is refused as unsupported and stays as written.
- **Self-hosting:** `Reihitsu.SelfHosting.Test` formats `src/` and the test projects and expects no change. Once the formatter writes the new blank lines, the repository's own sources, these test files included, need a reformat with the new formatter. The implementer has to do that; this stage did not run it.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~Reihitsu.Formatter.Test.Regression.BlankLines.MemberBlankLineTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.BlankLines.FieldGroupBlankLineTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.BlankLines.HeaderBlankLineTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.BlankLines.SwitchSectionBehindClosingBraceBlankLineTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.BlankLines.MemberGapDirectiveBlankLineTests|FullyQualifiedName~Reihitsu.Formatter.Test.Unit.ReihitsuFormatterNodeBlankLineTests|FullyQualifiedName~Reihitsu.Formatter.Test.Regression.FullPipeline.LongExpressionCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~SwitchSectionBehindClosingBrace|FullyQualifiedName~VerifyFormatterSeparatesCommentGluedToFieldOfItsGroup|FullyQualifiedName~VerifyFormatterSeparatesDocumentedFieldFromFieldOfItsGroup"
```

Every touched class in one focused run per project: build the filter from `git diff --name-only ad430e72..64075cb7 -- tests/` (56 Formatter classes, 46 Analyzer classes, 2 CLI classes). On current code: Formatter 206 failed / 1315 passed, Analyzer 57 / 440, CLI 4 / 19; every failure is blank-line-only. `scripts/test.sh --project architecture`: 311 passed.

## Follow-up candidates

_None._
