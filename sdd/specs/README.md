# Spec index

One row per spec file under `sdd/specs/`. Add the row in the PR that adds the spec, and keep the code owners in step with the spec's header. The rules for specs are in [`sdd/README.md`](../README.md).

| Spec | ID prefix | Code owners |
|---|---|---|
| [formatter/pipeline.md](formatter/pipeline.md) | FMT-PIPE | `ReihitsuFormatter`, `FormattingPipeline`, `IFormattingPhase`, `PreparationPhase`, `FormattingContext`, `RootConstructs`, `RootConstructsExtensions`, `TriviaFact`, `FluentChainBoundary`, `ReihitsuFormatterHelpers`, `LanguageVersionResolver`, `LineEndingUtilities`, `BlockWrapTriviaUtilities`, `KeptParts`, `KeptLinesAbove`, `KeptPartSkippingRewriter`, `KeptPartLayout`, `FormattingContextObserverScope` |
| [formatter/tab-replacement.md](formatter/tab-replacement.md) | FMT-TAB | `TabReplacementPhase` |
| [formatter/structural-transforms.md](formatter/structural-transforms.md) | FMT-STRUCT | `StructuralTransformPhase`, `ConfigurableStructuralTransforms`, `ControlFlowBraceTransform`, `ExpressionBodiedMethodTransform`, `ExpressionBodiedConstructorTransform`, `ExpressionBodiedOperatorTransform`, `ExpressionBodiedConversionTransform`, `ExpressionBodiedFinalizerTransform`, `ExpressionBodiedLocalFunctionTransform`, `ExpressionBodiedTransformUtilities`, `ExpressionBodyToBlockConverter`, `AccessorExpressionBodyTransform`, `GetOnlyMemberExpressionBodyTransform`, `DeclarationClosingBraceSemicolonRemovalTransform`, `EmptyTypeDeclarationSemicolonTransform`, `EnumTrailingCommaRemovalTransform`, `InitializerTrailingCommaRemovalTransform`, `TrailingCommaRemovalUtilities`, `FieldDeclarationSplitTransform`, `AttributeListSplitTransform`, `AttributeListMergeTransform`, `AttributeListShapeUtilities` |
| [formatter/region-formatting.md](formatter/region-formatting.md) | FMT-REGION | `RegionFormattingPhase`, `RegionNamingRewriter`, `RegionDirectiveUtilities` |
| [formatter/documentation-comments.md](formatter/documentation-comments.md) | FMT-DOC | `DocumentationCommentFormattingPhase`, `DocCommentElementNormalizer`, `DocumentationCommentUtilities`, `KeptDocumentationComments` |
| [formatter/using-directives.md](formatter/using-directives.md) | FMT-USING | `UsingDirectiveOrderingPhase`, `UsingDirectiveOrderingRewriter`, `UsingGrouping`, `UsingLeadingTriviaBuilder`, `UsingTrailingTriviaBuilder` |
| [formatter/blank-lines.md](formatter/blank-lines.md) | FMT-BLANK | `BlankLinePhase`, `BlankLineTokenCleanupRewriter`, `BlankLineTriviaBoundaryRewriter`, `BlankLineRegionDirectiveRewriter`, `BlankLineMemberSpacingRewriter`, `BlankLineStatementSpacingRewriter`, `BlankLineBreakSpacingRewriter`, `BlankLineCollapser`, `BlankLineEditor`, `GapSeparationPoints`, `BraceBlankLinePolicy` |
| [formatter/line-breaks.md](formatter/line-breaks.md) | FMT-BREAK | `LineBreakPhase`, `BracePlacer`, `TokenGapNormalizer`, `LineBreakDetection`, `LineBreakTriviaUtilities`, `WidthWrapper`, `WidthConstruct`, `WidthConstructSurroundings`, `OverlongLine`, `LinePiece`, `MovedLines`, `WidthWrapMarks` |
| [formatter/line-breaks-statements.md](formatter/line-breaks-statements.md) | FMT-BREAK | `LineBreakBlockRewriter`, `LineBreakContainedBlockRewriter`, `SwitchCaseWhenLineBreakRewriter` |
| [formatter/line-breaks-declarations.md](formatter/line-breaks-declarations.md) | FMT-BREAK | `GenericConstraintLineBreakRewriter`, `DeclarationBraceLineBreakRewriter`, `MemberLineStartRewriter`, `PrimaryConstructorBaseListRewriter` |
| [formatter/line-breaks-attributes-accessors.md](formatter/line-breaks-attributes-accessors.md) | FMT-BREAK | `PropertyLayoutLineBreakRewriter`, `AttributeTargetFormattingRewriter`, `AttributeTargetFormattingShared`, `AccessorListLayout` |
| [formatter/line-breaks-lists-expressions.md](formatter/line-breaks-lists-expressions.md) | FMT-BREAK | `LineBreakInitializerRewriter`, `LineBreakAssignmentRewriter`, `ListElementInteriorJoinRewriter`, `ListElementInteriorUtilities`, `PatternLineStartUtilities`, `PatternChainUtilities`, `LineBreakListRewriter`, `BinaryOperatorLineBreakRewriter`, `ChainLineBreakRewriter`, `TernaryLineBreakRewriter`, `ArrayInitializerBraceLineBreakRewriter`, `QueryClauseLineBreakRewriter` |
| [formatter/line-breaks-joins.md](formatter/line-breaks-joins.md) | FMT-BREAK | `DeclarationSemicolonLineBreakRewriter`, `AttachedPartLineStartRewriter`, `AttachedPartGapUtilities`, `ContinuationJoinRewriter`, `JoinedGap`, `JoinedGapUtilities`, `JoinedConstructScopeUtilities`, `JoinedConstructUtilities`, `JoinedConstructJoinRewriter`, `JoinedConstructLineBreakRewriter`, `JoinedLineStarts` |
| [formatter/switch-case-braces.md](formatter/switch-case-braces.md) | FMT-SWITCH | `SwitchCaseBracePhase`, `SwitchCaseBraceRewriter` |
| [formatter/horizontal-spacing.md](formatter/horizontal-spacing.md) | FMT-SPACE | `HorizontalSpacingPhase`, `HorizontalSpacingRewriter`, `SpacingPolicy`, `ISpacingRule`, `AttributeListCloseBracketSpacingRule`, `LabelColonSpacingRule`, `NoSpaceSpacingRule`, `CommaSpacingRule`, `SingleSpaceSpacingRule`, `OperatorSpacingRule`, `ForLoopSemicolonSpacingRule`, `KeywordSpacingRule`, `AttributeTargetColonSpacingRule`, `ArrowSpacingRule`, `ConditionalOperatorSpacingRule`, `NameColonSpacingRule`, `WhenSpacingRule`, `DeclaredNameSpacingRule`, `AccessorListSpacingRule`, `RelationalPatternSpacingRule`, `PrefixKeywordSpacingRule`, `WithSpacingRule`, `LambdaReturnTypeSpacingRule`, `FunctionPointerCallingConventionSpacingRule`, `ForEachInSpacingRule`, `QueryKeywordSpacingRule`, `VerbatimIdentifierKeywordSpacingRule`, `CheckedOperatorSpacingRule`, `ArgumentListSpacingRule`, `KeywordParenthesisSpacingRule`, `AliasQualifierSpacingRule`, `OpeningBraceSpacingRule`, `ModifierTupleTypeSpacingRule`, `SwitchExpressionKeywordSpacingRule`, `RangeOperatorSpacingRule`, `WhenConditionSpacingRule`, `OpeningBracketSpacingRule`, `SpreadAndSliceSpacingRule`, `TrailingWhitespaceWriter`, `CommentSpaceWriter`, `CommaSpacingUtilities`, `LabelColonSpacingUtilities`, `UnaryOperatorSpacingUtilities` |
| [formatter/indentation.md](formatter/indentation.md) | FMT-INDENT | `IndentationPhase`, `LayoutComputer`, `LayoutModel`, `TokenLayout`, `IndentationRewriter`, `ListElementAligner`, `LineStartOwners`, `SyntaxIndentationUtilities`, `ArgumentAlignmentContributor`, `AngleBracketListAlignmentContributor`, `AnonymousObjectContributor`, `BaseTypeListContributor`, `BinaryExpressionContributor`, `CaseWhenClauseContributor`, `CollectionExpressionContributor`, `CommentIndentationContributor`, `ConditionalExpressionContributor`, `ConstructorInitializerContributor`, `ContinuationLineContributor`, `ForHeaderContributor`, `GenericConstraintContributor`, `LambdaAlignmentContributor`, `ListPatternContributor`, `MethodChainAlignmentContributor`, `ObjectInitializerContributor`, `ParenthesizedPatternContributor`, `PatternAnchor`, `QueryClauseContributor`, `RecursivePatternContributor`, `SwitchExpressionContributor` |
| [formatter/raw-string-alignment.md](formatter/raw-string-alignment.md) | FMT-RAW | `RawStringLineShifts`, `RawStringLiteral`, `RawStringLiteralUtilities` |
| [formatter/cleanup.md](formatter/cleanup.md) | FMT-CLEAN | `CleanupPhase`, `EndOfLineWhitespace` |
| [formatter/line-endings.md](formatter/line-endings.md) | FMT-EOL | `LineEndingNormalizationPhase` |
| [formatter/unsupported-syntax.md](formatter/unsupported-syntax.md) | FMT-UNSUP | `PrecheckPhase`, `FormattingResult<T>`, `UnsupportedSyntax`, `SyntaxNotSupportedException` |
| [shared/attribute-targets.md](shared/attribute-targets.md) | SHARED-ATTR | `AttributeTargetRuleAnalyzerBase`, `TargetAttributePlacementAnalyzerBase`, `TargetAttributePlacementCodeFixProviderBase`, `TargetAttributeListShapeAnalyzerBase`, `TargetAttributeListShapeCodeFixProviderBase`, `AttributeTargetUtilities`, `AttributeListMergeSeparators` |
| [shared/blank-line-after-brace-fixes.md](shared/blank-line-after-brace-fixes.md) | SHARED-AFTERBRACE | — |
| [shared/blank-line-spacing.md](shared/blank-line-spacing.md) | SHARED-BLANK | `BlankLineSpacingPolicy`, `TokenGapAnalysis`, `SyntaxTokenPositionUtilities`, `RegionDirectiveBlankLineUtilities`, `FormattingTextAnalysisUtilities` |
| [shared/casing.md](shared/casing.md) | SHARED-CASING | `CasingAnalyzerBase`, `CasingCodeFixProviderBase<T>`, `CasingRenameSafetyUtilities`, `CasingRenamedCodeUtilities`, `CasingAnonymousMemberUtilities`, `RecordPositionalParameterUtilities`, `ExcludedCodeUtilities`, `NamingAccessibilityClassifier`, `NamespaceCasingHelper`, `CasingUtilities` |
| [shared/code-fixes.md](shared/code-fixes.md) | SHARED-FIX | `ReihitsuCodeFixProviderBase`, `ReportedCommentLineUtilities`, `MisplacedCommentUtilities`, `ConstructPartsCodeFixUtilities`, `CodeFixLineLength` |
| [shared/comment-placement.md](shared/comment-placement.md) | SHARED-COMMENT | `CommentPositionAnalyzerBase`, `CommentRegionAnalyzerBase`, `CommentPositionUtilities`, `CommentLineUtilities`, `DocumentingCommentUtilities`, `FluentChainAnalysisHelper`, `ConstructDelimiterUtilities` |
| [shared/comment-spacing.md](shared/comment-spacing.md) | SHARED-TOUCH | `CommentTouchUtilities`, `TightTokenUtilities` |
| [shared/configured-limits.md](shared/configured-limits.md) | SHARED-LIMIT | `ConfiguredLimitUtilities` |
| [shared/debug-message-text.md](shared/debug-message-text.md) | SHARED-DEBUG | `DebugMessageTextAnalysisUtilities` |
| [shared/diagnostics.md](shared/diagnostics.md) | SHARED-DIAG | `DiagnosticAnalyzerBase`, `PartialMemberUtilities`, `ValueTransparencyUtilities` |
| [shared/element-documentation.md](shared/element-documentation.md) | SHARED-DOC | `SplitElementDocumentationAnalyzerBase`, `DocumentationAnalysisUtilities`, `DirectDocumentationSyntaxChecker`, `XmlDocumentationExpander`, `DocumentationText`, `PartialTypeDocumentation`, `ExtensionDocumentation`, `AnalysisContextExtensions`, `DocumentationCommentCodeFixUtilities` |
| [shared/empty-parentheses.md](shared/empty-parentheses.md) | SHARED-PARENS | `EmptyParenthesesAnalyzerBase<TNode>` |
| [shared/empty-type-declarations.md](shared/empty-type-declarations.md) | SHARED-EMPTY | `EmptyTypeDeclarationShouldUseSemicolonAnalyzerBase`, `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`, `EmptyTypeDeclarationSemicolonAnalysisUtilities` |
| [shared/expression-body-conversion.md](shared/expression-body-conversion.md) | SHARED-BODY | `ExpressionBodyAnalyzerBase<TNode>`, `ExpressionBodyToBlockCodeFixProviderBase<TNode>`, `ExpressionBodyCodeFixUtilities`, `ExpressionBodyRewriteUtilities` |
| [shared/fluent-chain-layout.md](shared/fluent-chain-layout.md) | SHARED-CHAIN | `FluentChain`, `FluentChainLink`, `FluentChainUtilities`, `FluentChainAnalyzerBase`, `FluentChainCodeFixHelper` |
| [shared/generated-files.md](shared/generated-files.md) | SHARED-GEN | `GeneratedFileUtilities` |
| [shared/get-only-expression-bodies.md](shared/get-only-expression-bodies.md) | SHARED-GETONLY | `GetOnlyMemberExpressionBodyRewriteUtilities`, `GetOnlyMemberExpressionBodyAnalyzerBase`, `GetOnlyMemberExpressionBodyCodeFixProviderBase` |
| [shared/header-blank-lines.md](shared/header-blank-lines.md) | SHARED-HEADER | `HeaderElementGapUtilities`, `HeaderElementBlankLineAnalyzerBase`, `HeaderElementBlankLineCodeFixProviderBase` |
| [shared/initializer-layout.md](shared/initializer-layout.md) | SHARED-INIT | `InitializerLayoutAnalysisUtilities` |
| [shared/line-count.md](shared/line-count.md) | SHARED-LINES | `LineCountAnalyzerBase` |
| [shared/line-join-rules.md](shared/line-join-rules.md) | SHARED-JOIN | `SyntaxTreeErrorVerdictCache`, `ParameterListLayoutPolicy` |
| [shared/member-region-grouping.md](shared/member-region-grouping.md) | SHARED-REGGROUP | `MembersShouldBeGroupedByRegionsAnalyzerBase`, `NonOverrideMembersShouldNotBePlacedInOverrideRegionsAnalyzerBase`, `OverrideMemberUtilities`, `InterfaceImplementationUtilities`, `PrescribedRegionNameUtilities` |
| [shared/modifier-ordering.md](shared/modifier-ordering.md) | SHARED-MODORDER | `ModifierOrderingUtilities`, `ModifierOrderingCodeFixProviderBase` |
| [shared/nested-types.md](shared/nested-types.md) | SHARED-NESTED | `NestedTypeAnalyzerHelper` |
| [shared/operator-spacing.md](shared/operator-spacing.md) | SHARED-OPSPACE | `OperatorSpacingCodeFixProviderBase` |
| [shared/ordering-accessibility.md](shared/ordering-accessibility.md) | SHARED-ORDACC | `OrderingAccessibilityGroup` |
| [shared/ordering-move-safety.md](shared/ordering-move-safety.md) | SHARED-ORDER | `OrderingMoveSafety`, `OrderingDeclarationUtilities`, `AccessorOrderingUtilities`, `TypeMemberOrderingCodeFixProviderBase` |
| [shared/region-descriptions.md](shared/region-descriptions.md) | SHARED-REGDESC | `RegionDescriptionAnalyzerBase` |
| [shared/region-directive-blank-lines.md](shared/region-directive-blank-lines.md) | SHARED-REGION | `RegionDirectiveBlankLineAnalyzerBase`, `RegionDirectiveBlankLineCodeFixProviderBase` |
| [shared/single-letter-names.md](shared/single-letter-names.md) | SHARED-SINGLE | `SingleLetterIdentifierUtilities` |
| [shared/spacing-next-to-comments.md](shared/spacing-next-to-comments.md) | SHARED-SPACING | `AdjacentTokenSpacingUtilities`, `SameLinePrecedingWhitespaceAnalysis` |
| [shared/statement-blank-lines.md](shared/statement-blank-lines.md) | SHARED-STMT | `StatementShouldBePrecededByABlankLineAnalyzerBase<TStatement>`, `StatementShouldBePrecededByABlankLineCodeFixProviderBase`, `BlankLineCodeFixUtilities` |
| [shared/statement-blocks.md](shared/statement-blocks.md) | SHARED-BLOCK | `StatementBlockParentPolicy` |
| [shared/statement-braces.md](shared/statement-braces.md) | SHARED-BRACE | `StatementBracesCodeFixProviderBase` |
| [shared/struct-equality.md](shared/struct-equality.md) | SHARED-EQUAL | `StructEqualityPerformanceAnalyzerBase`, `EqualityComparerArgumentUtilities` |
| [shared/token-gap-fixes.md](shared/token-gap-fixes.md) | SHARED-GAP | `CommentSafeSpanReplacementCodeFixProviderBase` |
| [shared/trailing-commas.md](shared/trailing-commas.md) | SHARED-TRAIL | `TrailingCommaAnalyzerBase<TNode>`, `TrailingCommaRemovalCodeFixProviderBase`, `TrailingCommaCodeFixHelper` |
| [shared/type-regions.md](shared/type-regions.md) | SHARED-TYPEREGION | `TypesOrganizedWithRegionsAnalyzerBase` |
| [shared/using-directive-ordering.md](shared/using-directive-ordering.md) | SHARED-USING | `UsingDirectiveOrderingUtilities`, `UsingDirectiveOrderingSafety`, `UsingDirectiveOrderingGroup`, `UsingDirectiveCodeFixUtilities` |
| [shared/whitespace-removal-fixes.md](shared/whitespace-removal-fixes.md) | SHARED-WS | `RemoveWhitespaceRunCodeFixProviderBase`, `WhitespaceSpanRemovalCodeFixProviderBase`, `BlankLineSpanRemovalCodeFixProviderBase` |
| [analyzer/RH0001.md](analyzer/RH0001.md) | RH0001 | `RH0001ConfigurationFileMustBeValidAnalyzer`, `ConfigurationManager`, `ConfigurationSpanUtilities`, `ConfigurationLoadResult`, `ConfigurationValidationError`, `CopyrightHeaderTemplateResolver` |
| [analyzer/RH0002.md](analyzer/RH0002.md) | RH0002 | `RH0002DocumentationModeMustNotBeNoneAnalyzer` |
| [analyzer/RH1001.md](analyzer/RH1001.md) | RH1001 | `RH1001TypesUsedAsKeysMustImplementEqualityMembersAnalyzer` |
| [analyzer/RH1002.md](analyzer/RH1002.md) | RH1002 | `RH1002TypesUsedForEqualityComparisonMustImplementEqualityMembersAnalyzer` |
| [analyzer/RH1003.md](analyzer/RH1003.md) | RH1003 | `RH1003UseStringInterpolationInsteadOfStringConcatenationAnalyzer` |
| [analyzer/RH2001.md](analyzer/RH2001.md) | RH2001 | `RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzer`, `RH2001PrivateAutoPropertiesShouldNotBeUsedCodeFixProvider`, `PropertySymbolExtensions` |
| [analyzer/RH2002.md](analyzer/RH2002.md) | RH2002 | `RH2002AsyncVoidShouldNotBeUsedAnalyzer` |
| [analyzer/RH2003.md](analyzer/RH2003.md) | RH2003 | `RH2003NotImplementedExceptionShouldNotBeUsedAnalyzer` |
| [analyzer/RH2004.md](analyzer/RH2004.md) | RH2004 | `RH2004AccessModifierMustBeDeclaredAnalyzer`, `RH2004AccessModifierMustBeDeclaredCodeFixProvider` |
| [analyzer/RH2005.md](analyzer/RH2005.md) | RH2005 | `RH2005FieldsMustBePrivateAnalyzer`, `RH2005FieldsMustBePrivateCodeFixProvider`, `DeclarationModifierUtilities` |
| [analyzer/RH2006.md](analyzer/RH2006.md) | RH2006 | `RH2006DebugAssertMustProvideMessageTextAnalyzer` |
| [analyzer/RH2007.md](analyzer/RH2007.md) | RH2007 | `RH2007DebugFailMustProvideMessageTextAnalyzer` |
| [analyzer/RH2008.md](analyzer/RH2008.md) | RH2008 | `RH2008MethodsShouldNotExceedTheLineLimitAnalyzer`, `MemberBodyUtilities` |
| [analyzer/RH2009.md](analyzer/RH2009.md) | RH2009 | `RH2009MethodsShouldNotExceedTheComplexityLimitAnalyzer`, `CognitiveComplexityWalker`, `CognitiveComplexity`, `CognitiveComplexityIncrement`, `CognitiveComplexityJudgment` |
| [analyzer/RH2010.md](analyzer/RH2010.md) | RH2010 | `RH2010TestMethodsShouldNotExceedTheDataRowLimitAnalyzer` |
| [analyzer/RH2011.md](analyzer/RH2011.md) | RH2011 | `RH2011TestsShouldNotUseTheSystemTemporaryDirectoryAnalyzer` |
| [analyzer/RH2101.md](analyzer/RH2101.md) | RH2101 | `RH2101NestedClassesShouldNotBeUsedAnalyzer` |
| [analyzer/RH2102.md](analyzer/RH2102.md) | RH2102 | `RH2102ClassesShouldNotUseParameterizedPrimaryConstructorsAnalyzer` |
| [analyzer/RH2103.md](analyzer/RH2103.md) | RH2103 | `RH2103StructsShouldNotUseParameterizedPrimaryConstructorsAnalyzer` |
| [analyzer/RH2104.md](analyzer/RH2104.md) | RH2104 | `RH2104NestedStructsShouldNotBeUsedAnalyzer` |
| [analyzer/RH2105.md](analyzer/RH2105.md) | RH2105 | `RH2105NestedInterfacesShouldNotBeUsedAnalyzer` |
| [analyzer/RH2106.md](analyzer/RH2106.md) | RH2106 | `RH2106NestedRecordsShouldNotBeUsedAnalyzer` |
| [analyzer/RH2107.md](analyzer/RH2107.md) | RH2107 | `RH2107NestedEnumsShouldNotBeUsedAnalyzer` |
| [analyzer/RH2108.md](analyzer/RH2108.md) | RH2108 | `RH2108NestedDelegatesShouldNotBeUsedAnalyzer` |
| [analyzer/RH2109.md](analyzer/RH2109.md) | RH2109 | `RH2109RazorCodeBlocksShouldNotBeUsedAnalyzer` |
| [analyzer/RH2110.md](analyzer/RH2110.md) | RH2110 | `RH2110NestedUnionsShouldNotBeUsedAnalyzer` |
| [analyzer/RH2111.md](analyzer/RH2111.md) | RH2111 | `RH2111TypesShouldNotExceedTheLineLimitAnalyzer` |
| [analyzer/RH2112.md](analyzer/RH2112.md) | RH2112 | `RH2112TypesWithExtensionBlocksShouldOnlyExposeExtensionsAnalyzer` |
| [analyzer/RH3001.md](analyzer/RH3001.md) | RH3001 | `RH3001NotOperatorShouldNotBeUsedAnalyzer`, `RH3001NotOperatorShouldNotBeUsedCodeFixProvider` |
| [analyzer/RH3002.md](analyzer/RH3002.md) | RH3002 | `RH3002StatementMustNotUseUnnecessaryParenthesesAnalyzer`, `RH3002StatementMustNotUseUnnecessaryParenthesesCodeFixProvider` |
| [analyzer/RH3003.md](analyzer/RH3003.md) | RH3003 | `RH3003UseStringEmptyForEmptyStringsAnalyzer`, `RH3003UseStringEmptyForEmptyStringsCodeFixProvider` |
| [analyzer/RH3004.md](analyzer/RH3004.md) | RH3004 | `RH3004UseLambdaSyntaxAnalyzer`, `RH3004UseLambdaSyntaxCodeFixProvider` |
| [analyzer/RH3005.md](analyzer/RH3005.md) | RH3005 | `RH3005UseReadableConditionsAnalyzer`, `RH3005UseReadableConditionsCodeFixProvider` |
| [analyzer/RH3006.md](analyzer/RH3006.md) | RH3006 | `RH3006ConditionalExpressionsMustDeclarePrecedenceAnalyzer`, `RH3006ConditionalExpressionsMustDeclarePrecedenceCodeFixProvider` |
| [analyzer/RH3007.md](analyzer/RH3007.md) | RH3007 | `RH3007DoNotUseQuerySyntaxAnalyzer` |
| [analyzer/RH3101.md](analyzer/RH3101.md) | RH3101 | `RH3101DoNotPrefixCallsWithBaseUnlessLocalImplementationExistsAnalyzer`, `RH3101DoNotPrefixCallsWithBaseUnlessLocalImplementationExistsCodeFixProvider` |
| [analyzer/RH3102.md](analyzer/RH3102.md) | RH3102 | `RH3102CodeMustNotContainEmptyStatementsAnalyzer`, `RH3102CodeMustNotContainEmptyStatementsCodeFixProvider` |
| [analyzer/RH3103.md](analyzer/RH3103.md) | RH3103 | `RH3103UseShorthandForNullableTypesAnalyzer`, `RH3103UseShorthandForNullableTypesCodeFixProvider` |
| [analyzer/RH3104.md](analyzer/RH3104.md) | RH3104 | `RH3104DoNotUseDefaultValueTypeConstructorAnalyzer`, `RH3104DoNotUseDefaultValueTypeConstructorCodeFixProvider` |
| [analyzer/RH3105.md](analyzer/RH3105.md) | RH3105 | `RH3105DoNotPrefixLocalMembersWithThisAnalyzer`, `RH3105DoNotPrefixLocalMembersWithThisCodeFixProvider` |
| [analyzer/RH3106.md](analyzer/RH3106.md) | RH3106 | `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedAnalyzer`, `RH3106UnnecessaryDelegateParenthesesShouldBeRemovedCodeFixProvider` |
| [analyzer/RH3107.md](analyzer/RH3107.md) | RH3107 | `RH3107UnnecessaryAttributeConstructorParenthesesShouldBeRemovedAnalyzer`, `RH3107UnnecessaryAttributeConstructorParenthesesShouldBeRemovedCodeFixProvider` |
| [analyzer/RH3108.md](analyzer/RH3108.md) | RH3108 | `RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer`, `RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceCodeFixProvider` |
| [analyzer/RH3201.md](analyzer/RH3201.md) | RH3201 | `RH3201CommentsMustContainTextAnalyzer`, `RH3201CommentsMustContainTextCodeFixProvider`, `CommentBlockLines` |
| [analyzer/RH3202.md](analyzer/RH3202.md) | RH3202 | `RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzer`, `RH3202ExpressionStyleMethodsShouldNotBeUsedCodeFixProvider` |
| [analyzer/RH3203.md](analyzer/RH3203.md) | RH3203 | `RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzer`, `RH3203ExpressionStyleConstructorsShouldNotBeUsedCodeFixProvider` |
| [analyzer/RH3204.md](analyzer/RH3204.md) | RH3204 | `RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarAnalyzer`, `RH3204InterpolatedStringsWithoutInterpolationShouldNotUseDollarCodeFixProvider` |
| [analyzer/RH3205.md](analyzer/RH3205.md) | RH3205 | `RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzer`, `RH3205ExpressionStyleOperatorsShouldNotBeUsedCodeFixProvider` |
| [analyzer/RH3206.md](analyzer/RH3206.md) | RH3206 | `RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedAnalyzer`, `RH3206ExpressionStyleConversionOperatorsShouldNotBeUsedCodeFixProvider` |
| [analyzer/RH3207.md](analyzer/RH3207.md) | RH3207 | `RH3207ExpressionStyleFinalizersShouldNotBeUsedAnalyzer`, `RH3207ExpressionStyleFinalizersShouldNotBeUsedCodeFixProvider` |
| [analyzer/RH3208.md](analyzer/RH3208.md) | RH3208 | `RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedAnalyzer`, `RH3208ExpressionStyleLocalFunctionsShouldNotBeUsedCodeFixProvider` |
| [analyzer/RH3209.md](analyzer/RH3209.md) | RH3209 | `RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzer`, `RH3209GetOnlyPropertiesShouldUseAnExpressionBodyCodeFixProvider` |
| [analyzer/RH3210.md](analyzer/RH3210.md) | RH3210 | `RH3210GetOnlyIndexersShouldUseAnExpressionBodyAnalyzer`, `RH3210GetOnlyIndexersShouldUseAnExpressionBodyCodeFixProvider` |
| [analyzer/RH4001.md](analyzer/RH4001.md) | RH4001 | `RH4001TypeNameShouldMatchFileNameAnalyzer`, `RH4001TypeNameShouldMatchFileNameCodeFixProvider`, `RH4001TypeNameShouldMatchFileNameHelper` |
| [analyzer/RH4002.md](analyzer/RH4002.md) | RH4002 | `RH4002ClassNameCasingAnalyzer`, `RH4002ClassNameCasingCodeFixProvider` |
| [analyzer/RH4003.md](analyzer/RH4003.md) | RH4003 | `RH4003StructNameCasingAnalyzer`, `RH4003StructNameCasingCodeFixProvider` |
| [analyzer/RH4004.md](analyzer/RH4004.md) | RH4004 | `RH4004EnumNameCasingAnalyzer`, `RH4004EnumNameCasingCodeFixProvider` |
| [analyzer/RH4005.md](analyzer/RH4005.md) | RH4005 | `RH4005InterfaceNameCasingAnalyzer`, `RH4005InterfaceNameCasingCodeFixProvider` |
| [analyzer/RH4006.md](analyzer/RH4006.md) | RH4006 | `RH4006DelegateNameCasingAnalyzer`, `RH4006DelegateNameCasingCodeFixProvider` |
| [analyzer/RH4007.md](analyzer/RH4007.md) | RH4007 | `RH4007FileScopedNamespaceCasingAnalyzer` |
| [analyzer/RH4008.md](analyzer/RH4008.md) | RH4008 | `RH4008NamespaceCasingAnalyzer` |
| [analyzer/RH4009.md](analyzer/RH4009.md) | RH4009 | `RH4009NamespaceNotAllowedAnalyzer` |
| [analyzer/RH4010.md](analyzer/RH4010.md) | RH4010 | `RH4010RecordNameCasingAnalyzer`, `RH4010RecordNameCasingCodeFixProvider` |
| [analyzer/RH4011.md](analyzer/RH4011.md) | RH4011 | `RH4011RecordStructNameCasingAnalyzer`, `RH4011RecordStructNameCasingCodeFixProvider` |
| [analyzer/RH4012.md](analyzer/RH4012.md) | RH4012 | `RH4012UnionNameCasingAnalyzer`, `RH4012UnionNameCasingCodeFixProvider` |
| [analyzer/RH4101.md](analyzer/RH4101.md) | RH4101 | `RH4101EnumMemberCasingAnalyzer`, `RH4101EnumMemberCasingCodeFixProvider` |
| [analyzer/RH4102.md](analyzer/RH4102.md) | RH4102 | `RH4102EventNameCasingAnalyzer`, `RH4102EventNameCasingCodeFixProvider` |
| [analyzer/RH4103.md](analyzer/RH4103.md) | RH4103 | `RH4103MethodNameCasingAnalyzer`, `RH4103MethodNameCasingCodeFixProvider` |
| [analyzer/RH4104.md](analyzer/RH4104.md) | RH4104 | `RH4104LocalFunctionNameCasingAnalyzer`, `RH4104LocalFunctionNameCasingCodeFixProvider` |
| [analyzer/RH4105.md](analyzer/RH4105.md) | RH4105 | `RH4105MethodParameterCasingAnalyzer`, `RH4105MethodParameterCasingCodeFixProvider` |
| [analyzer/RH4106.md](analyzer/RH4106.md) | RH4106 | `RH4106PrivateFieldCasingAnalyzer`, `RH4106PrivateFieldCasingCodeFixProvider` |
| [analyzer/RH4107.md](analyzer/RH4107.md) | RH4107 | `RH4107ProtectedFieldCasingAnalyzer`, `RH4107ProtectedFieldCasingCodeFixProvider` |
| [analyzer/RH4108.md](analyzer/RH4108.md) | RH4108 | `RH4108InternalFieldCasingAnalyzer`, `RH4108InternalFieldCasingCodeFixProvider` |
| [analyzer/RH4109.md](analyzer/RH4109.md) | RH4109 | `RH4109PublicFieldCasingAnalyzer`, `RH4109PublicFieldCasingCodeFixProvider` |
| [analyzer/RH4110.md](analyzer/RH4110.md) | RH4110 | `RH4110ConstFieldCasingAnalyzer`, `RH4110ConstFieldCasingCodeFixProvider` |
| [analyzer/RH4111.md](analyzer/RH4111.md) | RH4111 | `RH4111PrivatePropertyCasingAnalyzer`, `RH4111PrivatePropertyCasingCodeFixProvider` |
| [analyzer/RH4112.md](analyzer/RH4112.md) | RH4112 | `RH4112ProtectedPropertyCasingAnalyzer`, `RH4112ProtectedPropertyCasingCodeFixProvider` |
| [analyzer/RH4113.md](analyzer/RH4113.md) | RH4113 | `RH4113InternalPropertyCasingAnalyzer`, `RH4113InternalPropertyCasingCodeFixProvider` |
| [analyzer/RH4114.md](analyzer/RH4114.md) | RH4114 | `RH4114PublicPropertyCasingAnalyzer`, `RH4114PublicPropertyCasingCodeFixProvider` |
| [analyzer/RH4115.md](analyzer/RH4115.md) | RH4115 | `RH4115LocalVariableCasingAnalyzer`, `RH4115LocalVariableCasingCodeFixProvider` |
| [analyzer/RH4116.md](analyzer/RH4116.md) | RH4116 | `RH4116TupleElementCasingAnalyzer` |
| [analyzer/RH4117.md](analyzer/RH4117.md) | RH4117 | `RH4117DeconstructionVariableCasingAnalyzer`, `RH4117DeconstructionVariableCasingCodeFixProvider` |
| [analyzer/RH4118.md](analyzer/RH4118.md) | RH4118 | `RH4118TupleArgumentNameCasingAnalyzer` |
| [analyzer/RH4120.md](analyzer/RH4120.md) | RH4120 | `RH4120RecordPrimaryConstructorParameterCasingAnalyzer`, `RH4120RecordPrimaryConstructorParameterCasingCodeFixProvider` |
| [analyzer/RH4121.md](analyzer/RH4121.md) | RH4121 | `RH4121TypeParameterNameCasingAnalyzer`, `RH4121TypeParameterNameCasingCodeFixProvider` |
| [analyzer/RH4122.md](analyzer/RH4122.md) | RH4122 | `RH4122SingleLetterParameterNamesAnalyzer` |
| [analyzer/RH4123.md](analyzer/RH4123.md) | RH4123 | `RH4123SingleLetterLocalFunctionParameterNamesAnalyzer` |
| [analyzer/RH4124.md](analyzer/RH4124.md) | RH4124 | `RH4124SingleLetterLambdaAndAnonymousMethodParameterNamesAnalyzer` |
| [analyzer/RH4125.md](analyzer/RH4125.md) | RH4125 | `RH4125SingleLetterLocalVariableNamesAnalyzer` |
| [analyzer/RH4126.md](analyzer/RH4126.md) | RH4126 | `RH4126SingleLetterForeachIterationVariableNamesAnalyzer` |
| [analyzer/RH4127.md](analyzer/RH4127.md) | RH4127 | `RH4127SingleLetterCatchExceptionVariableNamesAnalyzer` |
| [analyzer/RH4128.md](analyzer/RH4128.md) | RH4128 | `RH4128LocalConstantCasingAnalyzer`, `RH4128LocalConstantCasingCodeFixProvider` |
| [analyzer/RH5001.md](analyzer/RH5001.md) | RH5001 | `RH5001TryStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5001TryStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5002.md](analyzer/RH5002.md) | RH5002 | `RH5002IfStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5002IfStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5003.md](analyzer/RH5003.md) | RH5003 | `RH5003WhileStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5003WhileStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5004.md](analyzer/RH5004.md) | RH5004 | `RH5004DoStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5004DoStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5005.md](analyzer/RH5005.md) | RH5005 | `RH5005UsingStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5005UsingStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5006.md](analyzer/RH5006.md) | RH5006 | `RH5006ForeachStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5006ForeachStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5007.md](analyzer/RH5007.md) | RH5007 | `RH5007ForStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5007ForStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5008.md](analyzer/RH5008.md) | RH5008 | `RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5008ReturnStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5009.md](analyzer/RH5009.md) | RH5009 | `RH5009GotoStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5009GotoStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5010.md](analyzer/RH5010.md) | RH5010 | `RH5010BreakStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5010BreakStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5011.md](analyzer/RH5011.md) | RH5011 | `RH5011BreakStatementsShouldBeFollowedByABlankLineAnalyzer`, `RH5011BreakStatementsShouldBeFollowedByABlankLineCodeFixProvider`, `StatementShouldBeFollowedByABlankLineAnalyzerBase<TStatement>` |
| [analyzer/RH5012.md](analyzer/RH5012.md) | RH5012 | `RH5012ContinueStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5012ContinueStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5013.md](analyzer/RH5013.md) | RH5013 | `RH5013ThrowStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5013ThrowStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5014.md](analyzer/RH5014.md) | RH5014 | `RH5014SwitchStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5014SwitchStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5015.md](analyzer/RH5015.md) | RH5015 | `RH5015CheckedStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5015CheckedStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5016.md](analyzer/RH5016.md) | RH5016 | `RH5016UncheckedStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5016UncheckedStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5017.md](analyzer/RH5017.md) | RH5017 | `RH5017FixedStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5017FixedStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5018.md](analyzer/RH5018.md) | RH5018 | `RH5018LockStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5018LockStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5019.md](analyzer/RH5019.md) | RH5019 | `RH5019YieldStatementsShouldBePrecededByABlankLineAnalyzer`, `RH5019YieldStatementsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5020.md](analyzer/RH5020.md) | RH5020 | `RH5020CommentsShouldBePrecededByABlankLineAnalyzer`, `RH5020CommentsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5021.md](analyzer/RH5021.md) | RH5021 | `RH5021LocalDeclarationsShouldBeFollowedByABlankLineAnalyzer`, `RH5021LocalDeclarationsShouldBeFollowedByABlankLineCodeFixProvider` |
| [analyzer/RH5022.md](analyzer/RH5022.md) | RH5022 | `RH5022OpeningBraceMustNotBeFollowedByBlankLineAnalyzer`, `RH5022OpeningBraceMustNotBeFollowedByBlankLineCodeFixProvider` |
| [analyzer/RH5023.md](analyzer/RH5023.md) | RH5023 | `RH5023CodeMustNotContainMultipleBlankLinesInARowAnalyzer`, `RH5023CodeMustNotContainMultipleBlankLinesInARowCodeFixProvider` |
| [analyzer/RH5024.md](analyzer/RH5024.md) | RH5024 | `RH5024ClosingBraceMustNotBePrecededByBlankLineAnalyzer`, `RH5024ClosingBraceMustNotBePrecededByBlankLineCodeFixProvider` |
| [analyzer/RH5025.md](analyzer/RH5025.md) | RH5025 | `RH5025OpeningBraceMustNotBePrecededByBlankLineAnalyzer`, `RH5025OpeningBraceMustNotBePrecededByBlankLineCodeFixProvider` |
| [analyzer/RH5026.md](analyzer/RH5026.md) | RH5026 | `RH5026ChainedStatementBlocksMustNotBePrecededByBlankLineAnalyzer`, `RH5026ChainedStatementBlocksMustNotBePrecededByBlankLineCodeFixProvider` |
| [analyzer/RH5027.md](analyzer/RH5027.md) | RH5027 | `RH5027WhileDoFooterMustNotBePrecededByBlankLineAnalyzer`, `RH5027WhileDoFooterMustNotBePrecededByBlankLineCodeFixProvider` |
| [analyzer/RH5028.md](analyzer/RH5028.md) | RH5028 | `RH5028CodeMustNotContainBlankLinesAtStartOfFileAnalyzer`, `RH5028CodeMustNotContainBlankLinesAtStartOfFileCodeFixProvider` |
| [analyzer/RH5029.md](analyzer/RH5029.md) | RH5029 | `RH5029LocalDeclarationsShouldBePrecededByABlankLineAnalyzer`, `RH5029LocalDeclarationsShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5030.md](analyzer/RH5030.md) | RH5030 | `RH5030BlankLineAfterClosingBraceAnalyzer`, `RH5030BlankLineAfterClosingBraceCodeFixProvider` |
| [analyzer/RH5031.md](analyzer/RH5031.md) | RH5031 | `RH5031RegionDirectivesShouldBePrecededByABlankLineAnalyzer`, `RH5031RegionDirectivesShouldBePrecededByABlankLineCodeFixProvider` |
| [analyzer/RH5032.md](analyzer/RH5032.md) | RH5032 | `RH5032RegionDirectivesShouldBeFollowedByABlankLineAnalyzer`, `RH5032RegionDirectivesShouldBeFollowedByABlankLineCodeFixProvider` |
| [analyzer/RH5033.md](analyzer/RH5033.md) | RH5033 | `RH5033CommentsMustNotBePlacedBetweenAttributesAndDeclarationAnalyzer` |
| [analyzer/RH5034.md](analyzer/RH5034.md) | RH5034 | `RH5034CommentsMustNotBePlacedBetweenDocumentationAndDeclarationAnalyzer` |
| [analyzer/RH5035.md](analyzer/RH5035.md) | RH5035 | `RH5035CommentsMustNotBePlacedInsideParameterListAnalyzer` |
| [analyzer/RH5036.md](analyzer/RH5036.md) | RH5036 | `RH5036CommentsMustNotBePlacedBetweenStatementHeaderAndBodyAnalyzer` |
| [analyzer/RH5037.md](analyzer/RH5037.md) | RH5037 | `RH5037CommentsMustNotBePlacedBeforeContinuationClauseAnalyzer` |
| [analyzer/RH5038.md](analyzer/RH5038.md) | RH5038 | `RH5038CommentsMustNotBePlacedInsideArgumentListAnalyzer` |
| [analyzer/RH5039.md](analyzer/RH5039.md) | RH5039 | `RH5039CommentsMustNotBePlacedInsideStatementHeaderAnalyzer` |
| [analyzer/RH5040.md](analyzer/RH5040.md) | RH5040 | `RH5040CommentsMustNotBePlacedAroundExpressionBodyArrowAnalyzer` |
| [analyzer/RH5041.md](analyzer/RH5041.md) | RH5041 | `RH5041CommentsMustNotBePlacedInsideDeclaratorListAnalyzer` |
| [analyzer/RH5042.md](analyzer/RH5042.md) | RH5042 | `RH5042CommentsMustNotBePlacedAroundAssignmentOperatorAnalyzer` |
| [analyzer/RH5043.md](analyzer/RH5043.md) | RH5043 | `RH5043CommentsMustNotBePlacedInsideBaseListAnalyzer` |
| [analyzer/RH5044.md](analyzer/RH5044.md) | RH5044 | `RH5044CommentsMustNotBePlacedInsideAttributeListAnalyzer` |
| [analyzer/RH5045.md](analyzer/RH5045.md) | RH5045 | `RH5045CommentsMustNotBePlacedInsideConditionalExpressionAnalyzer` |
| [analyzer/RH5046.md](analyzer/RH5046.md) | RH5046 | `RH5046CommentsMustNotBePlacedInsideTypeParameterTypeArgumentOrTupleListAnalyzer` |
| [analyzer/RH5047.md](analyzer/RH5047.md) | RH5047 | `RH5047CommentsMustNotBePlacedInsideAutoPropertyAccessorListAnalyzer` |
| [analyzer/RH5048.md](analyzer/RH5048.md) | RH5048 | `RH5048CommentsMustNotBePlacedBeforeFirstCallOfWrappedChainAnalyzer` |
| [analyzer/RH5049.md](analyzer/RH5049.md) | RH5049 | `RH5049CommentsMustNotBePlacedAfterBinaryOperatorAnalyzer` |
| [analyzer/RH5050.md](analyzer/RH5050.md) | RH5050 | `RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineAnalyzer`, `RH5050ExternAliasDirectivesShouldBeFollowedByABlankLineCodeFixProvider` |
| [analyzer/RH5051.md](analyzer/RH5051.md) | RH5051 | `RH5051UsingDirectivesShouldBeFollowedByABlankLineAnalyzer`, `RH5051UsingDirectivesShouldBeFollowedByABlankLineCodeFixProvider` |
| [analyzer/RH5052.md](analyzer/RH5052.md) | RH5052 | `RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineAnalyzer`, `RH5052AssemblyAndModuleAttributesShouldBeFollowedByABlankLineCodeFixProvider` |
| [analyzer/RH5053.md](analyzer/RH5053.md) | RH5053 | `RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineAnalyzer`, `RH5053FileScopedNamespaceDeclarationsShouldBeFollowedByABlankLineCodeFixProvider` |
| [analyzer/RH5101.md](analyzer/RH5101.md) | RH5101 | `RH5101FirstArgumentShouldBeOnSameLineAnalyzer`, `RH5101FirstArgumentShouldBeOnSameLineCodeFixProvider` |
| [analyzer/RH5102.md](analyzer/RH5102.md) | RH5102 | `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer`, `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider` |
| [analyzer/RH5103.md](analyzer/RH5103.md) | RH5103 | `RH5103CodeMustNotContainMultipleStatementsOnOneLineAnalyzer`, `RH5103CodeMustNotContainMultipleStatementsOnOneLineCodeFixProvider` |
| [analyzer/RH5104.md](analyzer/RH5104.md) | RH5104 | `RH5104CommentsMustBeOnTheirOwnLineAnalyzer`, `RH5104CommentsMustBeOnTheirOwnLineCodeFixProvider` |
| [analyzer/RH5105.md](analyzer/RH5105.md) | RH5105 | `RH5105OpeningParenthesisMustBeOnDeclarationLineAnalyzer`, `RH5105OpeningParenthesisMustBeOnDeclarationLineCodeFixProvider` |
| [analyzer/RH5106.md](analyzer/RH5106.md) | RH5106 | `RH5106ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer`, `RH5106ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider` |
| [analyzer/RH5107.md](analyzer/RH5107.md) | RH5107 | `RH5107CommaMustBeOnSameLineAsPreviousParameterAnalyzer`, `RH5107CommaMustBeOnSameLineAsPreviousParameterCodeFixProvider` |
| [analyzer/RH5108.md](analyzer/RH5108.md) | RH5108 | `RH5108ParameterListMustFollowDeclarationAnalyzer`, `RH5108ParameterListMustFollowDeclarationCodeFixProvider` |
| [analyzer/RH5109.md](analyzer/RH5109.md) | RH5109 | `RH5109ParametersMustBeOnSameLineOrSeparateLinesAnalyzer`, `RH5109ParametersMustBeOnSameLineOrSeparateLinesCodeFixProvider` |
| [analyzer/RH5110.md](analyzer/RH5110.md) | RH5110 | `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzer`, `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineCodeFixProvider` |
| [analyzer/RH5111.md](analyzer/RH5111.md) | RH5111 | `RH5111AssignmentsMustHaveProperLineBreaksAnalyzer`, `RH5111AssignmentsMustHaveProperLineBreaksCodeFixProvider` |
| [analyzer/RH5112.md](analyzer/RH5112.md) | RH5112 | `RH5112WrappedFluentCallsShouldKeepFirstCallOnOriginalLineAnalyzer`, `RH5112WrappedFluentCallsShouldKeepFirstCallOnOriginalLineCodeFixProvider` |
| [analyzer/RH5113.md](analyzer/RH5113.md) | RH5113 | `RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzer`, `RH5113DeclarationSemicolonMustStayOnDeclarationLineCodeFixProvider` |
| [analyzer/RH5114.md](analyzer/RH5114.md) | RH5114 | `RH5114UsingDirectivesMustBePlacedOnSeparateLinesAnalyzer`, `RH5114UsingDirectivesMustBePlacedOnSeparateLinesCodeFixProvider` |
| [analyzer/RH5115.md](analyzer/RH5115.md) | RH5115 | `RH5115IndexAccessMustStayOnExpressionLineAnalyzer`, `RH5115IndexAccessMustStayOnExpressionLineCodeFixProvider` |
| [analyzer/RH5116.md](analyzer/RH5116.md) | RH5116 | `RH5116NullForgivingOperatorMustStayOnExpressionLineAnalyzer`, `RH5116NullForgivingOperatorMustStayOnExpressionLineCodeFixProvider` |
| [analyzer/RH5117.md](analyzer/RH5117.md) | RH5117 | `RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesAnalyzer`, `RH5117SwitchExpressionArmsMustBePlacedOnSeparateLinesCodeFixProvider` |
| [analyzer/RH5118.md](analyzer/RH5118.md) | RH5118 | `RH5118ClosingParenthesisMustBeOnLineOfLastArgumentAnalyzer`, `RH5118ClosingParenthesisMustBeOnLineOfLastArgumentCodeFixProvider` |
| [analyzer/RH5119.md](analyzer/RH5119.md) | RH5119 | `RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesAnalyzer`, `RH5119ExternAliasDirectivesMustBePlacedOnSeparateLinesCodeFixProvider` |
| [analyzer/RH5120.md](analyzer/RH5120.md) | RH5120 | `RH5120EmbeddedStatementsMustStartOnTheirOwnLineAnalyzer`, `RH5120EmbeddedStatementsMustStartOnTheirOwnLineCodeFixProvider`, `ReportedSingleLineCodeUtilities` |
| [analyzer/RH5121.md](analyzer/RH5121.md) | RH5121 | `RH5121ElseMustStartOnItsOwnLineAnalyzer`, `RH5121ElseMustStartOnItsOwnLineCodeFixProvider` |
| [analyzer/RH5122.md](analyzer/RH5122.md) | RH5122 | `RH5122SwitchLabelsMustStartOnTheirOwnLineAnalyzer`, `RH5122SwitchLabelsMustStartOnTheirOwnLineCodeFixProvider` |
| [analyzer/RH5123.md](analyzer/RH5123.md) | RH5123 | `RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineAnalyzer`, `RH5123FirstStatementOfSwitchSectionMustStartOnItsOwnLineCodeFixProvider` |
| [analyzer/RH5124.md](analyzer/RH5124.md) | RH5124 | `RH5124OpeningParenthesisOfArgumentListMustNotStartLineAnalyzer`, `RH5124OpeningParenthesisOfArgumentListMustNotStartLineCodeFixProvider` |
| [analyzer/RH5125.md](analyzer/RH5125.md) | RH5125 | `RH5125CommaMustBeOnSameLineAsPreviousArgumentAnalyzer`, `RH5125CommaMustBeOnSameLineAsPreviousArgumentCodeFixProvider` |
| [analyzer/RH5126.md](analyzer/RH5126.md) | RH5126 | `RH5126FirstAttributeArgumentShouldBeOnSameLineAnalyzer`, `RH5126FirstAttributeArgumentShouldBeOnSameLineCodeFixProvider` |
| [analyzer/RH5127.md](analyzer/RH5127.md) | RH5127 | `RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesAnalyzer`, `RH5127AttributeArgumentsShouldBeOnSingleOrSeparateLinesCodeFixProvider` |
| [analyzer/RH5128.md](analyzer/RH5128.md) | RH5128 | `RH5128FirstConstraintShouldBeOnSameLineAsColonAnalyzer`, `RH5128FirstConstraintShouldBeOnSameLineAsColonCodeFixProvider` |
| [analyzer/RH5129.md](analyzer/RH5129.md) | RH5129 | `RH5129ConstraintsShouldBeOnSingleOrSeparateLinesAnalyzer`, `RH5129ConstraintsShouldBeOnSingleOrSeparateLinesCodeFixProvider`, `ConstraintClauseLayoutCodeFixProviderBase` |
| [analyzer/RH5130.md](analyzer/RH5130.md) | RH5130 | `RH5130CommaMustBeOnSameLineAsPreviousConstraintAnalyzer`, `RH5130CommaMustBeOnSameLineAsPreviousConstraintCodeFixProvider` |
| [analyzer/RH5201.md](analyzer/RH5201.md) | RH5201 | `RH5201MethodChainsShouldBeAlignedAnalyzer`, `RH5201MethodChainsShouldBeAlignedCodeFixProvider` |
| [analyzer/RH5202.md](analyzer/RH5202.md) | RH5202 | `RH5202RawStringLiteralsShouldBeFormattedCorrectlyAnalyzer`, `RH5202RawStringLiteralsShouldBeFormattedCorrectlyCodeFixProvider` |
| [analyzer/RH5203.md](analyzer/RH5203.md) | RH5203 | `RH5203MultiLineArgumentsShouldBeAlignedAnalyzer`, `RH5203MultiLineArgumentsShouldBeAlignedCodeFixProvider` |
| [analyzer/RH5204.md](analyzer/RH5204.md) | RH5204 | `RH5204IndentationMustUseFourSpacesPerScopeLevelAnalyzer`, `RH5204IndentationMustUseFourSpacesPerScopeLevelCodeFixProvider` |
| [analyzer/RH5205.md](analyzer/RH5205.md) | RH5205 | `RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzer`, `RH5205StatementLambdaOpeningBraceShouldBeAlignedCodeFixProvider` |
| [analyzer/RH5206.md](analyzer/RH5206.md) | RH5206 | `RH5206SwitchExpressionBracesShouldBeAnchoredAnalyzer`, `RH5206SwitchExpressionBracesShouldBeAnchoredCodeFixProvider` |
| [analyzer/RH5207.md](analyzer/RH5207.md) | RH5207 | `RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer`, `RH5207AnonymousMethodOpeningBraceShouldBeAlignedCodeFixProvider` |
| [analyzer/RH5301.md](analyzer/RH5301.md) | RH5301 | `RH5301ObjectInitializerShouldBeFormattedCorrectlyAnalyzer`, `RH5301ObjectInitializerShouldBeFormattedCorrectlyCodeFixProvider` |
| [analyzer/RH5302.md](analyzer/RH5302.md) | RH5302 | `RH5302LogicalExpressionsShouldBeFormattedCorrectlyAnalyzer`, `RH5302LogicalExpressionsShouldBeFormattedCorrectlyCodeFixProvider` |
| [analyzer/RH5303.md](analyzer/RH5303.md) | RH5303 | `RH5303CollectionInitializerShouldBeFormattedCorrectlyAnalyzer`, `RH5303CollectionInitializerShouldBeFormattedCorrectlyCodeFixProvider` |
| [analyzer/RH5304.md](analyzer/RH5304.md) | RH5304 | `RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyAnalyzer`, `RH5304NestedCollectionInitializerAssignmentsShouldBeFormattedCorrectlyCodeFixProvider` |
| [analyzer/RH5305.md](analyzer/RH5305.md) | RH5305 | `RH5305CollectionExpressionsShouldBeFormattedCorrectlyAnalyzer`, `RH5305CollectionExpressionsShouldBeFormattedCorrectlyCodeFixProvider` |
| [analyzer/RH5306.md](analyzer/RH5306.md) | RH5306 | `RH5306ListPatternsShouldBeFormattedCorrectlyAnalyzer`, `RH5306ListPatternsShouldBeFormattedCorrectlyCodeFixProvider` |
| [analyzer/RH5307.md](analyzer/RH5307.md) | RH5307 | `RH5307IndexerBracketedArgumentsShouldBeSingleLinedAnalyzer`, `RH5307IndexerBracketedArgumentsShouldBeSingleLinedCodeFixProvider` |
| [analyzer/RH5308.md](analyzer/RH5308.md) | RH5308 | `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyAnalyzer`, `RH5308ConditionalExpressionsShouldBeFormattedCorrectlyCodeFixProvider` |
| [analyzer/RH5309.md](analyzer/RH5309.md) | RH5309 | `RH5309PatternCombinatorsShouldBeFormattedCorrectlyAnalyzer`, `RH5309PatternCombinatorsShouldBeFormattedCorrectlyCodeFixProvider` |
| [analyzer/RH5310.md](analyzer/RH5310.md) | RH5310 | `RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesAnalyzer`, `RH5310ArrayInitializerBracesShouldBeOnTheirOwnLinesCodeFixProvider`, `ArrayInitializerUtilities` |
| [analyzer/RH5401.md](analyzer/RH5401.md) | RH5401 | `RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedAnalyzer`, `RH5401ExpressionStyleGetOnlyPropertiesShouldBeSingleLinedCodeFixProvider` |
| [analyzer/RH5402.md](analyzer/RH5402.md) | RH5402 | `RH5402BracesForMultiLineStatementsMustNotShareLineAnalyzer`, `RH5402BracesForMultiLineStatementsMustNotShareLineCodeFixProvider` |
| [analyzer/RH5403.md](analyzer/RH5403.md) | RH5403 | `RH5403StatementMustNotBeOnSingleLineAnalyzer`, `RH5403StatementMustNotBeOnSingleLineCodeFixProvider` |
| [analyzer/RH5404.md](analyzer/RH5404.md) | RH5404 | `RH5404ElementMustNotBeOnSingleLineAnalyzer`, `RH5404ElementMustNotBeOnSingleLineCodeFixProvider` |
| [analyzer/RH5405.md](analyzer/RH5405.md) | RH5405 | `RH5405BracesMustNotBeOmittedAnalyzer`, `RH5405BracesMustNotBeOmittedCodeFixProvider` |
| [analyzer/RH5406.md](analyzer/RH5406.md) | RH5406 | `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsAnalyzer`, `RH5406BracesMustNotBeOmittedFromMultiLineChildStatementsCodeFixProvider` |
| [analyzer/RH5407.md](analyzer/RH5407.md) | RH5407 | `RH5407UseBracesConsistentlyAnalyzer`, `RH5407UseBracesConsistentlyCodeFixProvider` |
| [analyzer/RH5408.md](analyzer/RH5408.md) | RH5408 | `RH5408SimpleAutoPropertiesShouldBeSingleLinedAnalyzer`, `RH5408SimpleAutoPropertiesShouldBeSingleLinedCodeFixProvider` |
| [analyzer/RH5409.md](analyzer/RH5409.md) | RH5409 | `RH5409FinalEnumMemberMustNotHaveTrailingCommaAnalyzer`, `RH5409FinalEnumMemberMustNotHaveTrailingCommaCodeFixProvider` |
| [analyzer/RH5410.md](analyzer/RH5410.md) | RH5410 | `RH5410FinalArrayInitializerItemsMustNotHaveTrailingCommasAnalyzer`, `RH5410FinalArrayInitializerItemsMustNotHaveTrailingCommasCodeFixProvider` |
| [analyzer/RH5411.md](analyzer/RH5411.md) | RH5411 | `RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasAnalyzer`, `RH5411FinalCollectionInitializerItemsMustNotHaveTrailingCommasCodeFixProvider` |
| [analyzer/RH5412.md](analyzer/RH5412.md) | RH5412 | `RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzer`, `RH5412EmptyClassesShouldUseSemicolonDeclarationsCodeFixProvider` |
| [analyzer/RH5413.md](analyzer/RH5413.md) | RH5413 | `RH5413EmptyStructsShouldUseSemicolonDeclarationsAnalyzer`, `RH5413EmptyStructsShouldUseSemicolonDeclarationsCodeFixProvider` |
| [analyzer/RH5414.md](analyzer/RH5414.md) | RH5414 | `RH5414EmptyInterfacesShouldUseSemicolonDeclarationsAnalyzer`, `RH5414EmptyInterfacesShouldUseSemicolonDeclarationsCodeFixProvider` |
| [analyzer/RH5415.md](analyzer/RH5415.md) | RH5415 | `RH5415EmptyRecordsShouldUseSemicolonDeclarationsAnalyzer`, `RH5415EmptyRecordsShouldUseSemicolonDeclarationsCodeFixProvider` |
| [analyzer/RH5416.md](analyzer/RH5416.md) | RH5416 | `RH5416EmptyRecordStructsShouldUseSemicolonDeclarationsAnalyzer`, `RH5416EmptyRecordStructsShouldUseSemicolonDeclarationsCodeFixProvider` |
| [analyzer/RH5417.md](analyzer/RH5417.md) | RH5417 | `RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzer`, `RH5417FunctionAndAccessorBodyBracesMustNotShareLineCodeFixProvider` |
| [analyzer/RH5418.md](analyzer/RH5418.md) | RH5418 | `RH5418EmptyUnionsShouldUseSemicolonDeclarationsAnalyzer`, `RH5418EmptyUnionsShouldUseSemicolonDeclarationsCodeFixProvider` |
| [analyzer/RH5419.md](analyzer/RH5419.md) | RH5419 | `RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedAnalyzer`, `RH5419ExpressionStyleGetOnlyIndexersShouldBeSingleLinedCodeFixProvider` |
| [analyzer/RH5501.md](analyzer/RH5501.md) | RH5501 | `RH5501AssemblyAttributesMustFollowPlacementRulesAnalyzer`, `RH5501AssemblyAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5502.md](analyzer/RH5502.md) | RH5502 | `RH5502AssemblyAttributeListsMustFollowShapeRulesAnalyzer`, `RH5502AssemblyAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5503.md](analyzer/RH5503.md) | RH5503 | `RH5503ModuleAttributesMustFollowPlacementRulesAnalyzer`, `RH5503ModuleAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5504.md](analyzer/RH5504.md) | RH5504 | `RH5504ModuleAttributeListsMustFollowShapeRulesAnalyzer`, `RH5504ModuleAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5505.md](analyzer/RH5505.md) | RH5505 | `RH5505ClassAttributesMustFollowPlacementRulesAnalyzer`, `RH5505ClassAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5506.md](analyzer/RH5506.md) | RH5506 | `RH5506ClassAttributeListsMustFollowShapeRulesAnalyzer`, `RH5506ClassAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5507.md](analyzer/RH5507.md) | RH5507 | `RH5507StructAttributesMustFollowPlacementRulesAnalyzer`, `RH5507StructAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5508.md](analyzer/RH5508.md) | RH5508 | `RH5508StructAttributeListsMustFollowShapeRulesAnalyzer`, `RH5508StructAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5509.md](analyzer/RH5509.md) | RH5509 | `RH5509EnumAttributesMustFollowPlacementRulesAnalyzer`, `RH5509EnumAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5510.md](analyzer/RH5510.md) | RH5510 | `RH5510EnumAttributeListsMustFollowShapeRulesAnalyzer`, `RH5510EnumAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5511.md](analyzer/RH5511.md) | RH5511 | `RH5511ConstructorAttributesMustFollowPlacementRulesAnalyzer`, `RH5511ConstructorAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5512.md](analyzer/RH5512.md) | RH5512 | `RH5512ConstructorAttributeListsMustFollowShapeRulesAnalyzer`, `RH5512ConstructorAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5513.md](analyzer/RH5513.md) | RH5513 | `RH5513MethodAttributesMustFollowPlacementRulesAnalyzer`, `RH5513MethodAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5514.md](analyzer/RH5514.md) | RH5514 | `RH5514MethodAttributeListsMustFollowShapeRulesAnalyzer`, `RH5514MethodAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5515.md](analyzer/RH5515.md) | RH5515 | `RH5515PropertyAttributesMustFollowPlacementRulesAnalyzer`, `RH5515PropertyAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5516.md](analyzer/RH5516.md) | RH5516 | `RH5516PropertyAttributeListsMustFollowShapeRulesAnalyzer`, `RH5516PropertyAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5517.md](analyzer/RH5517.md) | RH5517 | `RH5517FieldAttributesMustFollowPlacementRulesAnalyzer`, `RH5517FieldAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5518.md](analyzer/RH5518.md) | RH5518 | `RH5518FieldAttributeListsMustFollowShapeRulesAnalyzer`, `RH5518FieldAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5519.md](analyzer/RH5519.md) | RH5519 | `RH5519EventAttributesMustFollowPlacementRulesAnalyzer`, `RH5519EventAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5520.md](analyzer/RH5520.md) | RH5520 | `RH5520EventAttributeListsMustFollowShapeRulesAnalyzer`, `RH5520EventAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5521.md](analyzer/RH5521.md) | RH5521 | `RH5521InterfaceAttributesMustFollowPlacementRulesAnalyzer`, `RH5521InterfaceAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5522.md](analyzer/RH5522.md) | RH5522 | `RH5522InterfaceAttributeListsMustFollowShapeRulesAnalyzer`, `RH5522InterfaceAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5523.md](analyzer/RH5523.md) | RH5523 | `RH5523ParameterAttributesMustFollowPlacementRulesAnalyzer`, `RH5523ParameterAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5524.md](analyzer/RH5524.md) | RH5524 | `RH5524ParameterAttributeListsMustFollowShapeRulesAnalyzer`, `RH5524ParameterAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5525.md](analyzer/RH5525.md) | RH5525 | `RH5525DelegateAttributesMustFollowPlacementRulesAnalyzer`, `RH5525DelegateAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5526.md](analyzer/RH5526.md) | RH5526 | `RH5526DelegateAttributeListsMustFollowShapeRulesAnalyzer`, `RH5526DelegateAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5527.md](analyzer/RH5527.md) | RH5527 | `RH5527ReturnValueAttributesMustFollowPlacementRulesAnalyzer`, `RH5527ReturnValueAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5528.md](analyzer/RH5528.md) | RH5528 | `RH5528ReturnValueAttributeListsMustFollowShapeRulesAnalyzer`, `RH5528ReturnValueAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5529.md](analyzer/RH5529.md) | RH5529 | `RH5529GenericParameterAttributeListsMustFollowShapeRulesAnalyzer`, `RH5529GenericParameterAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5530.md](analyzer/RH5530.md) | RH5530 | `RH5530AccessorAttributesMustFollowPlacementRulesAnalyzer`, `RH5530AccessorAttributesMustFollowPlacementRulesCodeFixProvider` |
| [analyzer/RH5531.md](analyzer/RH5531.md) | RH5531 | `RH5531AccessorAttributeListsMustFollowShapeRulesAnalyzer`, `RH5531AccessorAttributeListsMustFollowShapeRulesCodeFixProvider` |
| [analyzer/RH5601.md](analyzer/RH5601.md) | RH5601 | `RH5601UseTabsCorrectlyAnalyzer`, `RH5601UseTabsCorrectlyCodeFixProvider` |
| [analyzer/RH5602.md](analyzer/RH5602.md) | RH5602 | `RH5602CodeMustNotContainTrailingWhitespaceAnalyzer`, `RH5602CodeMustNotContainTrailingWhitespaceCodeFixProvider` |
| [analyzer/RH5603.md](analyzer/RH5603.md) | RH5603 | `RH5603FileMustNotEndWithANewlineAnalyzer`, `RH5603FileMustNotEndWithANewlineCodeFixProvider` |
| [analyzer/RH5604.md](analyzer/RH5604.md) | RH5604 | `RH5604CodeMustNotContainMixedLineEndingsAnalyzer`, `RH5604CodeMustNotContainMixedLineEndingsCodeFixProvider` |
| [analyzer/RH6001.md](analyzer/RH6001.md) | RH6001 | `RH6001KeywordsMustBeSpacedCorrectlyAnalyzer`, `RH6001KeywordsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6002.md](analyzer/RH6002.md) | RH6002 | `RH6002CommasMustBeSpacedCorrectlyAnalyzer`, `RH6002CommasMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6003.md](analyzer/RH6003.md) | RH6003 | `RH6003SemicolonsMustBeSpacedCorrectlyAnalyzer`, `RH6003SemicolonsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6004.md](analyzer/RH6004.md) | RH6004 | `RH6004PreprocessorKeywordsMustNotBePrecededBySpaceAnalyzer`, `RH6004PreprocessorKeywordsMustNotBePrecededBySpaceCodeFixProvider` |
| [analyzer/RH6005.md](analyzer/RH6005.md) | RH6005 | `RH6005OperatorKeywordMustBeFollowedBySpaceAnalyzer`, `RH6005OperatorKeywordMustBeFollowedBySpaceCodeFixProvider` |
| [analyzer/RH6006.md](analyzer/RH6006.md) | RH6006 | `RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzer`, `RH6006OpeningParenthesisMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6007.md](analyzer/RH6007.md) | RH6007 | `RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzer`, `RH6007OpeningSquareBracketsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6008.md](analyzer/RH6008.md) | RH6008 | `RH6008ClosingSquareBracketsMustBeSpacedCorrectlyAnalyzer`, `RH6008ClosingSquareBracketsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6009.md](analyzer/RH6009.md) | RH6009 | `RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzer`, `RH6009OpeningBracesMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6010.md](analyzer/RH6010.md) | RH6010 | `RH6010ClosingBracesMustBeSpacedCorrectlyAnalyzer`, `RH6010ClosingBracesMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6011.md](analyzer/RH6011.md) | RH6011 | `RH6011OpeningGenericBracketsMustBeSpacedCorrectlyAnalyzer`, `RH6011OpeningGenericBracketsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6012.md](analyzer/RH6012.md) | RH6012 | `RH6012ClosingGenericBracketsMustBeSpacedCorrectlyAnalyzer`, `RH6012ClosingGenericBracketsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6013.md](analyzer/RH6013.md) | RH6013 | `RH6013OpeningAttributeBracketsMustBeSpacedCorrectlyAnalyzer`, `RH6013OpeningAttributeBracketsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6014.md](analyzer/RH6014.md) | RH6014 | `RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyAnalyzer`, `RH6014ClosingAttributeBracketsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6015.md](analyzer/RH6015.md) | RH6015 | `RH6015NullableTypeSymbolsMustNotBePrecededBySpaceAnalyzer`, `RH6015NullableTypeSymbolsMustNotBePrecededBySpaceCodeFixProvider` |
| [analyzer/RH6016.md](analyzer/RH6016.md) | RH6016 | `RH6016MemberAccessSymbolsMustBeSpacedCorrectlyAnalyzer`, `RH6016MemberAccessSymbolsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6017.md](analyzer/RH6017.md) | RH6017 | `RH6017IncrementAndDecrementSymbolsMustBeSpacedCorrectlyAnalyzer`, `RH6017IncrementAndDecrementSymbolsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6018.md](analyzer/RH6018.md) | RH6018 | `RH6018NegativeSignsMustBeSpacedCorrectlyAnalyzer`, `RH6018NegativeSignsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6019.md](analyzer/RH6019.md) | RH6019 | `RH6019PositiveSignsMustBeSpacedCorrectlyAnalyzer`, `RH6019PositiveSignsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6020.md](analyzer/RH6020.md) | RH6020 | `RH6020DereferenceAndAccessOfSymbolsMustBeSpacedCorrectlyAnalyzer`, `RH6020DereferenceAndAccessOfSymbolsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6021.md](analyzer/RH6021.md) | RH6021 | `RH6021ColonsMustBeSpacedCorrectlyAnalyzer`, `RH6021ColonsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6022.md](analyzer/RH6022.md) | RH6022 | `RH6022NoSpaceAfterNewForImplicitlyTypedArraysAnalyzer`, `RH6022NoSpaceAfterNewForImplicitlyTypedArraysCodeFixProvider` |
| [analyzer/RH6023.md](analyzer/RH6023.md) | RH6023 | `RH6023AssignmentOperatorsMustBeSpacedCorrectlyAnalyzer`, `RH6023AssignmentOperatorsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6024.md](analyzer/RH6024.md) | RH6024 | `RH6024BinaryOperatorsMustBeSpacedCorrectlyAnalyzer`, `RH6024BinaryOperatorsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6025.md](analyzer/RH6025.md) | RH6025 | `RH6025CommentsMustNotTouchCodeAnalyzer`, `RH6025CommentsMustNotTouchCodeCodeFixProvider` |
| [analyzer/RH6026.md](analyzer/RH6026.md) | RH6026 | `RH6026KeywordsMustBePrecededBySpaceAnalyzer`, `RH6026KeywordsMustBePrecededBySpaceCodeFixProvider` |
| [analyzer/RH6027.md](analyzer/RH6027.md) | RH6027 | `RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzer`, `RH6027RangeOperatorsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH6028.md](analyzer/RH6028.md) | RH6028 | `RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyAnalyzer`, `RH6028GenericTypeConstraintColonsMustBeSpacedCorrectlyCodeFixProvider` |
| [analyzer/RH7001.md](analyzer/RH7001.md) | RH7001 | `RH7001FileMayOnlyContainASingleNamespaceAnalyzer` |
| [analyzer/RH7002.md](analyzer/RH7002.md) | RH7002 | `RH7002FileMayOnlyContainASingleTopLevelTypeAnalyzer` |
| [analyzer/RH7003.md](analyzer/RH7003.md) | RH7003 | `RH7003FileScopedNamespacesShouldBeUsedAnalyzer` |
| [analyzer/RH7004.md](analyzer/RH7004.md) | RH7004 | `RH7004UsingDeclarationsShouldNotBeUsedAnalyzer`, `RH7004UsingDeclarationsShouldNotBeUsedCodeFixProvider` |
| [analyzer/RH7101.md](analyzer/RH7101.md) | RH7101 | `RH7101DoNotCombineFieldsAnalyzer`, `RH7101DoNotCombineFieldsCodeFixProvider` |
| [analyzer/RH7102.md](analyzer/RH7102.md) | RH7102 | `RH7102ConstantsMustAppearBeforeFieldsAnalyzer`, `RH7102ConstantsMustAppearBeforeFieldsCodeFixProvider` |
| [analyzer/RH7103.md](analyzer/RH7103.md) | RH7103 | `RH7103StaticElementsMustAppearBeforeInstanceElementsAnalyzer`, `RH7103StaticElementsMustAppearBeforeInstanceElementsCodeFixProvider` |
| [analyzer/RH7104.md](analyzer/RH7104.md) | RH7104 | `RH7104PartialElementsMustDeclareAccessModifierAnalyzer`, `RH7104PartialElementsMustDeclareAccessModifierCodeFixProvider` |
| [analyzer/RH7105.md](analyzer/RH7105.md) | RH7105 | `RH7105DeclarationKeywordsMustFollowOrderAnalyzer`, `RH7105DeclarationKeywordsMustFollowOrderCodeFixProvider` |
| [analyzer/RH7106.md](analyzer/RH7106.md) | RH7106 | `RH7106ProtectedMustComeBeforeInternalAnalyzer`, `RH7106ProtectedMustComeBeforeInternalCodeFixProvider` |
| [analyzer/RH7107.md](analyzer/RH7107.md) | RH7107 | `RH7107PropertyAccessorsMustFollowOrderAnalyzer`, `RH7107PropertyAccessorsMustFollowOrderCodeFixProvider` |
| [analyzer/RH7108.md](analyzer/RH7108.md) | RH7108 | `RH7108EventAccessorsMustFollowOrderAnalyzer`, `RH7108EventAccessorsMustFollowOrderCodeFixProvider` |
| [analyzer/RH7109.md](analyzer/RH7109.md) | RH7109 | `RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsAnalyzer`, `RH7109ReadonlyElementsMustAppearBeforeNonReadonlyElementsCodeFixProvider` |
| [analyzer/RH7110.md](analyzer/RH7110.md) | RH7110 | `RH7110MembersMustBeOrderedByAccessibilityAnalyzer` |
| [analyzer/RH7201.md](analyzer/RH7201.md) | RH7201 | `RH7201SystemUsingDirectivesMustBePlacedBeforeOtherUsingDirectivesAnalyzer`, `RH7201SystemUsingDirectivesMustBePlacedBeforeOtherUsingDirectivesCodeFixProvider` |
| [analyzer/RH7202.md](analyzer/RH7202.md) | RH7202 | `RH7202UsingAliasDirectivesMustBePlacedAfterOtherUsingDirectivesAnalyzer`, `RH7202UsingAliasDirectivesMustBePlacedAfterOtherUsingDirectivesCodeFixProvider` |
| [analyzer/RH7203.md](analyzer/RH7203.md) | RH7203 | `RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceAnalyzer`, `RH7203UsingDirectivesMustBeOrderedAlphabeticallyByNamespaceCodeFixProvider` |
| [analyzer/RH7204.md](analyzer/RH7204.md) | RH7204 | `RH7204UsingAliasDirectivesMustBeOrderedAlphabeticallyByAliasNameAnalyzer`, `RH7204UsingAliasDirectivesMustBeOrderedAlphabeticallyByAliasNameCodeFixProvider` |
| [analyzer/RH7205.md](analyzer/RH7205.md) | RH7205 | `RH7205UsingStaticDirectivesMustBePlacedAtCorrectPositionAnalyzer`, `RH7205UsingStaticDirectivesMustBePlacedAtCorrectPositionCodeFixProvider` |
| [analyzer/RH7206.md](analyzer/RH7206.md) | RH7206 | `RH7206UsingStaticDirectivesMustBeOrderedAlphabeticallyAnalyzer`, `RH7206UsingStaticDirectivesMustBeOrderedAlphabeticallyCodeFixProvider` |
| [analyzer/RH7207.md](analyzer/RH7207.md) | RH7207 | `RH7207UsingDirectivesShouldBeOrganizedIntoGroupsAnalyzer`, `RH7207UsingDirectivesShouldBeOrganizedIntoGroupsCodeFixProvider` |
| [analyzer/RH7301.md](analyzer/RH7301.md) | RH7301 | `RH7301RegionsShouldMatchAnalyzer`, `RH7301RegionsShouldMatchCodeFixProvider` |
| [analyzer/RH7302.md](analyzer/RH7302.md) | RH7302 | `RH7302RegionsShouldStartWithAUpperCaseLetterAnalyzer`, `RH7302RegionsShouldStartWithAUpperCaseLetterCodeFixProvider` |
| [analyzer/RH7303.md](analyzer/RH7303.md) | RH7303 | `RH7303DoNotPlaceRegionsWithinElementsAnalyzer`, `RH7303DoNotPlaceRegionsWithinElementsCodeFixProvider` |
| [analyzer/RH7304.md](analyzer/RH7304.md) | RH7304 | `RH7304RegionDirectivesMustUseConsistentIndentationAnalyzer`, `RH7304RegionDirectivesMustUseConsistentIndentationCodeFixProvider` |
| [analyzer/RH7305.md](analyzer/RH7305.md) | RH7305 | `RH7305TypesShouldBeOrganizedWithRegionsAnalyzer` |
| [analyzer/RH7305A.md](analyzer/RH7305A.md) | RH7305A | `RH7305ATypesShouldBeOrganizedWithRegionsForMultipleKindsAnalyzer` |
| [analyzer/RH7306.md](analyzer/RH7306.md) | RH7306 | `RH7306RegionDescriptionsShouldNotEndWithImplementationAnalyzer`, `RH7306RegionDescriptionsShouldNotEndWithImplementationCodeFixProvider` |
| [analyzer/RH7307.md](analyzer/RH7307.md) | RH7307 | `RH7307RegionDescriptionsShouldNotBeMemberOrMembersAnalyzer` |
| [analyzer/RH7308.md](analyzer/RH7308.md) | RH7308 | `RH7308StandardRegionsShouldContainOnlyMatchingMemberKindAnalyzer` |
| [analyzer/RH7309.md](analyzer/RH7309.md) | RH7309 | `RH7309RegionsShouldFollowCategoryOrderAnalyzer`, `RH7309RegionsShouldFollowCategoryOrderCodeFixProvider`, `RegionCategoryUtilities` |
| [analyzer/RH7310.md](analyzer/RH7310.md) | RH7310 | `RH7310EmptyRegionsShouldBeRemovedAnalyzer`, `RH7310EmptyRegionsShouldBeRemovedCodeFixProvider` |
| [analyzer/RH7311.md](analyzer/RH7311.md) | RH7311 | `RH7311RegionDescriptionsMustBeUniqueWithinATypeAnalyzer` |
| [analyzer/RH7401.md](analyzer/RH7401.md) | RH7401 | `RH7401OverrideMethodsShouldBeGroupedByBaseTypeRegionsAnalyzer` |
| [analyzer/RH7402.md](analyzer/RH7402.md) | RH7402 | `RH7402OverridePropertiesShouldBeGroupedByBaseTypeRegionsAnalyzer` |
| [analyzer/RH7403.md](analyzer/RH7403.md) | RH7403 | `RH7403OverrideEventsShouldBeGroupedByBaseTypeRegionsAnalyzer` |
| [analyzer/RH7404.md](analyzer/RH7404.md) | RH7404 | `RH7404OverrideIndexersShouldBeGroupedByBaseTypeRegionsAnalyzer` |
| [analyzer/RH7405.md](analyzer/RH7405.md) | RH7405 | `RH7405NonOverrideMethodsShouldNotBePlacedInOverrideRegionsAnalyzer` |
| [analyzer/RH7406.md](analyzer/RH7406.md) | RH7406 | `RH7406NonOverridePropertiesShouldNotBePlacedInOverrideRegionsAnalyzer` |
| [analyzer/RH7407.md](analyzer/RH7407.md) | RH7407 | `RH7407NonOverrideEventsShouldNotBePlacedInOverrideRegionsAnalyzer` |
| [analyzer/RH7408.md](analyzer/RH7408.md) | RH7408 | `RH7408NonOverrideIndexersShouldNotBePlacedInOverrideRegionsAnalyzer` |
| [analyzer/RH7409.md](analyzer/RH7409.md) | RH7409 | `RH7409InterfaceMethodsShouldBeGroupedByInterfaceRegionsAnalyzer` |
| [analyzer/RH7410.md](analyzer/RH7410.md) | RH7410 | `RH7410InterfacePropertiesShouldBeGroupedByInterfaceRegionsAnalyzer` |
| [analyzer/RH7411.md](analyzer/RH7411.md) | RH7411 | `RH7411InterfaceEventsShouldBeGroupedByInterfaceRegionsAnalyzer` |
| [analyzer/RH7412.md](analyzer/RH7412.md) | RH7412 | `RH7412InterfaceIndexersShouldBeGroupedByInterfaceRegionsAnalyzer` |
| [analyzer/RH7501.md](analyzer/RH7501.md) | RH7501 | `RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksAnalyzer`, `RH7501BreakStatementsShouldNotBeInsideExplicitSwitchCaseBlocksCodeFixProvider` |
| [analyzer/RH8001.md](analyzer/RH8001.md) | RH8001 | `RH8001NonPrivateClassesMustBeDocumentedAnalyzer` |
| [analyzer/RH8002.md](analyzer/RH8002.md) | RH8002 | `RH8002PrivateClassesMustBeDocumentedAnalyzer` |
| [analyzer/RH8003.md](analyzer/RH8003.md) | RH8003 | `RH8003NonPrivateStructsMustBeDocumentedAnalyzer` |
| [analyzer/RH8004.md](analyzer/RH8004.md) | RH8004 | `RH8004PrivateStructsMustBeDocumentedAnalyzer` |
| [analyzer/RH8005.md](analyzer/RH8005.md) | RH8005 | `RH8005NonPrivateInterfacesMustBeDocumentedAnalyzer` |
| [analyzer/RH8006.md](analyzer/RH8006.md) | RH8006 | `RH8006PrivateInterfacesMustBeDocumentedAnalyzer` |
| [analyzer/RH8007.md](analyzer/RH8007.md) | RH8007 | `RH8007NonPrivateRecordsMustBeDocumentedAnalyzer` |
| [analyzer/RH8008.md](analyzer/RH8008.md) | RH8008 | `RH8008PrivateRecordsMustBeDocumentedAnalyzer` |
| [analyzer/RH8009.md](analyzer/RH8009.md) | RH8009 | `RH8009NonPrivateRecordStructsMustBeDocumentedAnalyzer` |
| [analyzer/RH8010.md](analyzer/RH8010.md) | RH8010 | `RH8010PrivateRecordStructsMustBeDocumentedAnalyzer` |
| [analyzer/RH8011.md](analyzer/RH8011.md) | RH8011 | `RH8011NonPrivateEnumsMustBeDocumentedAnalyzer` |
| [analyzer/RH8012.md](analyzer/RH8012.md) | RH8012 | `RH8012PrivateEnumsMustBeDocumentedAnalyzer` |
| [analyzer/RH8013.md](analyzer/RH8013.md) | RH8013 | `RH8013NonPrivateEnumMembersMustBeDocumentedAnalyzer` |
| [analyzer/RH8014.md](analyzer/RH8014.md) | RH8014 | `RH8014PrivateEnumMembersMustBeDocumentedAnalyzer` |
| [analyzer/RH8015.md](analyzer/RH8015.md) | RH8015 | `RH8015NonPrivateDelegatesMustBeDocumentedAnalyzer` |
| [analyzer/RH8016.md](analyzer/RH8016.md) | RH8016 | `RH8016PrivateDelegatesMustBeDocumentedAnalyzer` |
| [analyzer/RH8017.md](analyzer/RH8017.md) | RH8017 | `RH8017NonPrivateConstructorsMustBeDocumentedAnalyzer` |
| [analyzer/RH8018.md](analyzer/RH8018.md) | RH8018 | `RH8018PrivateConstructorsMustBeDocumentedAnalyzer` |
| [analyzer/RH8019.md](analyzer/RH8019.md) | RH8019 | `RH8019DestructorsMustBeDocumentedAnalyzer` |
| [analyzer/RH8020.md](analyzer/RH8020.md) | RH8020 | `RH8020NonPrivateMethodsMustBeDocumentedAnalyzer` |
| [analyzer/RH8021.md](analyzer/RH8021.md) | RH8021 | `RH8021PrivateMethodsMustBeDocumentedAnalyzer` |
| [analyzer/RH8022.md](analyzer/RH8022.md) | RH8022 | `RH8022NonPrivatePropertiesMustBeDocumentedAnalyzer` |
| [analyzer/RH8023.md](analyzer/RH8023.md) | RH8023 | `RH8023PrivatePropertiesMustBeDocumentedAnalyzer` |
| [analyzer/RH8024.md](analyzer/RH8024.md) | RH8024 | `RH8024NonPrivateIndexersMustBeDocumentedAnalyzer` |
| [analyzer/RH8025.md](analyzer/RH8025.md) | RH8025 | `RH8025PrivateIndexersMustBeDocumentedAnalyzer` |
| [analyzer/RH8026.md](analyzer/RH8026.md) | RH8026 | `RH8026NonPrivateFieldsMustBeDocumentedAnalyzer` |
| [analyzer/RH8027.md](analyzer/RH8027.md) | RH8027 | `RH8027PrivateFieldsMustBeDocumentedAnalyzer` |
| [analyzer/RH8028.md](analyzer/RH8028.md) | RH8028 | `RH8028NonPrivateEventsMustBeDocumentedAnalyzer` |
| [analyzer/RH8029.md](analyzer/RH8029.md) | RH8029 | `RH8029PrivateEventsMustBeDocumentedAnalyzer` |
| [analyzer/RH8030.md](analyzer/RH8030.md) | RH8030 | `RH8030ElementDocumentationMustHaveSummaryTextAnalyzer` |
| [analyzer/RH8031.md](analyzer/RH8031.md) | RH8031 | `RH8031ExtensionDeclarationsMustHaveSummaryTextAnalyzer` |
| [analyzer/RH8032.md](analyzer/RH8032.md) | RH8032 | `RH8032ExtensionDeclarationParametersMustBeDocumentedAnalyzer` |
| [analyzer/RH8033.md](analyzer/RH8033.md) | RH8033 | `RH8033ExtensionDeclarationTypeParametersMustBeDocumentedAnalyzer` |
| [analyzer/RH8034.md](analyzer/RH8034.md) | RH8034 | `RH8034OperatorsMustBeDocumentedAnalyzer` |
| [analyzer/RH8035.md](analyzer/RH8035.md) | RH8035 | `RH8035NonPrivateUnionsMustBeDocumentedAnalyzer` |
| [analyzer/RH8036.md](analyzer/RH8036.md) | RH8036 | `RH8036PrivateUnionsMustBeDocumentedAnalyzer` |
| [analyzer/RH8101.md](analyzer/RH8101.md) | RH8101 | `RH8101ElementParametersMustBeDocumentedAnalyzer` |
| [analyzer/RH8102.md](analyzer/RH8102.md) | RH8102 | `RH8102ElementParameterDocumentationMustMatchElementParametersAnalyzer` |
| [analyzer/RH8103.md](analyzer/RH8103.md) | RH8103 | `RH8103ElementParameterDocumentationMustDeclareParameterNameAnalyzer` |
| [analyzer/RH8104.md](analyzer/RH8104.md) | RH8104 | `RH8104ElementParameterDocumentationMustHaveTextAnalyzer` |
| [analyzer/RH8105.md](analyzer/RH8105.md) | RH8105 | `RH8105ElementReturnValueMustBeDocumentedAnalyzer` |
| [analyzer/RH8106.md](analyzer/RH8106.md) | RH8106 | `RH8106ElementReturnValueDocumentationMustHaveTextAnalyzer` |
| [analyzer/RH8107.md](analyzer/RH8107.md) | RH8107 | `RH8107VoidReturnValueMustNotBeDocumentedAnalyzer`, `RH8107VoidReturnValueMustNotBeDocumentedCodeFixProvider` |
| [analyzer/RH8108.md](analyzer/RH8108.md) | RH8108 | `RH8108GenericTypeParametersMustBeDocumentedAnalyzer` |
| [analyzer/RH8109.md](analyzer/RH8109.md) | RH8109 | `RH8109GenericTypeParameterDocumentationMustMatchTypeParametersAnalyzer` |
| [analyzer/RH8110.md](analyzer/RH8110.md) | RH8110 | `RH8110GenericTypeParameterDocumentationMustDeclareParameterNameAnalyzer` |
| [analyzer/RH8111.md](analyzer/RH8111.md) | RH8111 | `RH8111GenericTypeParameterDocumentationMustHaveTextAnalyzer` |
| [analyzer/RH8201.md](analyzer/RH8201.md) | RH8201 | `RH8201InheritdocShouldBeUsedAnalyzer`, `RH8201InheritdocShouldBeUsedCodeFixProvider` |
| [analyzer/RH8202.md](analyzer/RH8202.md) | RH8202 | `RH8202ValueTagMustNotBeUsedAnalyzer`, `RH8202ValueTagMustNotBeUsedCodeFixProvider` |
| [analyzer/RH8203.md](analyzer/RH8203.md) | RH8203 | `RH8203InheritdocMustBeUsedWithInheritingClassAnalyzer`, `ConstructorSignatureUtilities` |
| [analyzer/RH8204.md](analyzer/RH8204.md) | RH8204 | `RH8204DoNotUsePlaceholderElementsAnalyzer`, `RH8204DoNotUsePlaceholderElementsCodeFixProvider` |
| [analyzer/RH8205.md](analyzer/RH8205.md) | RH8205 | `RH8205XmlDocumentationTagsMustBeLowerCaseAnalyzer`, `RH8205XmlDocumentationTagsMustBeLowerCaseCodeFixProvider` |
| [analyzer/RH8301.md](analyzer/RH8301.md) | RH8301 | `RH8301DocumentationLinesMustBeginWithSingleSpaceAnalyzer`, `RH8301DocumentationLinesMustBeginWithSingleSpaceCodeFixProvider` |
| [analyzer/RH8302.md](analyzer/RH8302.md) | RH8302 | `RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineAnalyzer`, `RH8302ElementDocumentationHeadersMustNotBeFollowedByBlankLineCodeFixProvider` |
| [analyzer/RH8303.md](analyzer/RH8303.md) | RH8303 | `RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzer`, `RH8303ElementDocumentationHeaderMustBePrecededByBlankLineCodeFixProvider` |
| [analyzer/RH8304.md](analyzer/RH8304.md) | RH8304 | `RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzer`, `RH8304XmlDocumentationElementsMustBeOnSeparateLinesCodeFixProvider` |
| [analyzer/RH8305.md](analyzer/RH8305.md) | RH8305 | `RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzer`, `RH8305SummaryElementMustSpanAtLeastThreeLinesCodeFixProvider` |
| [analyzer/RH8306.md](analyzer/RH8306.md) | RH8306 | `RH8306PropertySummaryMustUseNounPhraseInsteadOfSentenceAnalyzer` |
| [analyzer/RH8307.md](analyzer/RH8307.md) | RH8307 | `RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzer`, `RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagCodeFixProvider` |
| [analyzer/RH8308.md](analyzer/RH8308.md) | RH8308 | `RH8308NoContentShouldAppearAfterClosingXmlTagsAnalyzer`, `RH8308NoContentShouldAppearAfterClosingXmlTagsCodeFixProvider` |
| [analyzer/RH8309.md](analyzer/RH8309.md) | RH8309 | `RH8309XmlDocumentationElementsMustFollowPrescribedOrderAnalyzer`, `RH8309XmlDocumentationElementsMustFollowPrescribedOrderCodeFixProvider`, `XmlDocumentationElementOrderingUtilities` |
| [analyzer/RH8310.md](analyzer/RH8310.md) | RH8310 | `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagAnalyzer`, `RH8310TextAfterOpeningNestedXmlTagMustBeOnSameLineAsClosingTagCodeFixProvider` |
| [analyzer/RH8401.md](analyzer/RH8401.md) | RH8401 | `RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesAnalyzer`, `RH8401SingleLineCommentsMustNotUseDocumentationStyleSlashesCodeFixProvider` |
| [analyzer/RH8402.md](analyzer/RH8402.md) | RH8402 | `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderAnalyzer`, `RH8402FileMustStartWithConfiguredXmlStyleCopyrightHeaderCodeFixProvider` |
| [analyzer/RH8501.md](analyzer/RH8501.md) | RH8501 | `RH8501CodeAnalysisSuppressionMustHaveJustificationAnalyzer` |
| [cli/reihitsu-format.md](cli/reihitsu-format.md) | CLI | `Program`, `ParseResult`, `FormatCommandHandler`, `BufferedConsoleOutput`, `ExitCodes`, `FileSelection`, `FileProcessResult`, `DefaultFileSystem`, `DefaultConsoleInput`, `DefaultSourceFormatter`, `DiffGenerator`, `DefaultDiffGenerator`, `PathComparison`, `ConfigurationFileLookup`, `EditorConfigLookup`, `FileSettingsLookup`, `ConfigurationFileProblem`, `LanguageVersionValue`, `MaximumLineLengthValue` |
| [playground/playground.md](playground/playground.md) | PLAY | `Home`, `MainLayout`, `PlaygroundFormatter`, `PlaygroundFormatResult`, `PlaygroundHighlighter`, `PlaygroundHighlighting`, `PlaygroundHighlightedLine`, `PlaygroundVersion`, `PlaygroundComplexityCounter`, `PlaygroundComplexity`, `PlaygroundComplexityNote`, `PlaygroundComplexityMargin` |
