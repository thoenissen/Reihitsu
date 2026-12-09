Role: test implementer
Commit: 081f998
Verdict: #1775: tests written; #1961: tests written; #1957: tests written

The prompt carried no intended fix, cause, or hoped-for verdict. Expected values come from the spec examples and requirements of the accepted change doc `sdd/changes/2026-12/shared-line-break-owner.md` (SHARED-FIX-007, SHARED-ATTR-026, SHARED-GETONLY-008, RH3202-002, RH5417-003, RH5110-006), from SHARED-FIX-002 for Fix All (the single fixes in sequence, which the harness checks on the same run), and from SHARED-FIX-006/008 for #1957 (the lines behind the property as written). No value was taken from patched code. Every test below is in `tests/Reihitsu.Analyzer.Test`; production code is untouched.

Test helpers added (test code only):
- `AnalyzerTestsBase<TAnalyzer>.ApplyDocumentationModeToTestProject(solution, projectId, mode)` — a solution transform for any documentation mode (the name avoids the private `ApplyDocumentationMode` of the RH0002 tests).
- `AnalyzerTestsBase<TAnalyzer, TCodeFix>.VerifyEachCodeFixWithEndOfLine` gains an optional `onConfigure`; new `VerifyFixAllInOneIterationWithEndOfLine(source, fixed, eol)` = markup verification with `NumberOfFixAllIterations = 1` (document, project, solution scope) plus the single fixes applied one after another to the raw text, line endings checked after each.

Documentation modes: the markup verifier parses with `Diagnose`, `ApplyCodeFixAsync` (used by `VerifyCodeFixWithEndOfLine`) with `Parse`; the documentation-comment tests set `Parse`, `Diagnose`, or `None` explicitly through the transform.

## thoenissen/Reihitsu#1775

### Tests
All under LF and CRLF (DataRow or two calls). "Fails" = fails on 081f998 for the reason stated; "passes" = pins behavior the run keeps.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH3202 `FixSeparatesTheMemberBehindTheConvertedMethodAcrossACommentThatStaysBehindTheClosingBrace` (rewritten from `FixKeepsACommentBetweenTheConvertedMethodAndTheMemberBehindItAndDoesNotSeparateThem`) | RH3202-002, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: `} /* c */ private int _x;` stays on one line |
| RH3202 `FixSeparatesTheConvertedMethodFromTheMemberInFrontAcrossACommentThatStaysBehindThatMember` (rewritten from `FixKeepsACommentBetweenTheMemberInFrontAndTheConvertedMethodAndDoesNotSeparateThem`, which is deleted) | RH3202-002, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: method stays behind `/* c */`, body under column 32 |
| RH3202 `VerifyFixMovesDelimitedDocumentationOntoTheNextLineWithTheMethodWhenItSharesTheLineOfThePreviousMember` (rewritten from `VerifyFixKeepsDelimitedDocumentationBehindPreviousMemberWhenMethodSharesItsLine`) | SHARED-FIX-007 | `Verify` ×2 | fails: `private int _a; /** d */ public int M()`, body under column 20 |
| RH3202 `VerifySpecificationExampleOfASharedLineAcrossAComment` | SHARED-FIX-007 | `VerifyEachCodeFixWithEndOfLine` | fails: both comment gaps kept on one line |
| RH3202 `VerifySpecificationExampleOfADocumentationCommentInTheGap` (Parse, Diagnose) | SHARED-FIX-007 | `Verify` + mode transform | fails: `} /** c */ int _b;`, `int _c; /** d */ int N()` |
| RH3202 `FixKeepsADocumentationCommentInTheGapBehindTheTokenInFrontWithoutDocumentationParsing` (None) | SHARED-FIX-007, FC-040 | `Verify` + None | fails: not separated |
| RH3202 `VerifySpecificationExampleOfAnOrdinaryAndADocumentationCommentInOneGap` (Parse, Diagnose) | SHARED-FIX-007 | `Verify` + mode transform | fails: `} /* c */ /** d */ int _b;` |
| RH3202 `FixKeepsAnOrdinaryAndADocumentationCommentInOneGapBehindTheClosingBraceWithoutDocumentationParsing` (None) | SHARED-FIX-007, FC-040 | `Verify` + None | fails: not separated |
| RH3202 `FixKeepsTwoCommentsInTheGapBehindTheClosingBrace` | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: not separated |
| RH3202 `FixKeepsTheWhitespaceInFrontOfACommentInTheGapAndRemovesTheWhitespaceBehindIt` (`int _a;   /* c */   int M()`) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: not separated |
| RH3202 `FixSeparatesTheConvertedMethodAcrossEmptyGaps` (`int _a;int M() => 1;int _b;`) | SHARED-FIX-007, FC-003 | `VerifyCodeFixWithEndOfLine` | passes (empty gap, skeptic item 4) |
| RH3202 `FixSeparatesAcrossACommentInTheGapOnALineThatBeginsWithACommentAndAMember` (`/* x */ int _a; …`) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: `} /* c */ int _b;` (skeptic item 5) |
| RH3202 `FixSeparatesAcrossACommentInTheGapOnATabIndentedLineWithTheTab` | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails only on the comment gap; the body layout from the tab column (` {`, `     return 1;`) already matches |
| RH3203 `VerifyFixSeparatesAConstructorFromAFieldBehindItAcrossAComment` | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: not separated |
| RH3205 `VerifyFixSeparatesAnOperatorFromAFieldBehindItAcrossAComment` | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: not separated |
| RH5110 `VerifyFixSeparatesAClassFromAFieldBehindItAcrossAComment` (change-doc example) | RH5110-006, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: `} /* c */ int _b;` |
| RH5113 `VerifyFixSeparatesADeclarationFromAMemberInFrontAcrossAComment` | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: `int _b; /* c */ int _a;` |
| RH5412 `VerifyFixSeparatesAClassFromAFieldBehindItAcrossAComment` | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: not separated |
| RH5412 `VerifyFixSeparatesATopLevelClassFromAClassBehindItAcrossAComment` (column 0, compilation unit) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: not separated |
| RH5417 `FixSeparatesTheFixedMemberFromTheMemberOnItsLineAcrossAComment` (change-doc example) | RH5417-003, SHARED-FIX-007 | `VerifyEachCodeFixWithEndOfLine` | fails: both gaps kept |
| RH2001 `VerifyFixSeparatesAFieldFromAFieldBehindItAcrossAComment` | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: `private int _value; /* c */ private int _b;` |
| RH3209 `CommentBetweenTheMemberAndAMemberBehindItOnTheSameLineStaysBehindTheConvertedMember` (was `…WithholdsFix`) | SHARED-FIX-007, SHARED-GETONLY-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix offered |
| RH3209 `CommentBetweenTheMemberAndAMemberInFrontOfItOnTheSameLineStaysBehindTheMemberInFront` (was `…WithholdsFix`) | SHARED-FIX-007, SHARED-GETONLY-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix offered |
| RH3209 `CommentBetweenTheMemberAndAMemberBehindItInATypeWrittenOnOneLineKeepsThemOnTheLine` (was `…WithholdsFix`) | SHARED-FIX-007, SHARED-GETONLY-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix offered |
| RH3209 `VerifySpecificationExampleOfAMemberOfATypeWrittenOnOneLineBehindAComment` | SHARED-FIX-007, SHARED-GETONLY-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix offered |
| RH3209 `DocumentationCommentBetweenTheMemberAndAMemberBehindItGoesOntoTheNextLineWithThatMember` (Parse, Diagnose; replaces the six-row `…WithholdsFix`) | SHARED-FIX-007, SHARED-GETONLY-008 | `Verify` + mode transform | fails: no fix offered |
| RH3209 `DocumentationCommentBetweenTheMemberAndAMemberBehindItStaysBehindTheMemberWithoutDocumentationParsing` (None) | SHARED-FIX-007, SHARED-GETONLY-008, FC-040 | `Verify` + None | fails: no fix offered |
| RH3209 `DocumentationCommentBetweenTheMemberAndAMemberInFrontOfItGoesOntoTheNextLineWithTheMember` (Parse, Diagnose) | SHARED-FIX-007, SHARED-GETONLY-008 | `Verify` + mode transform | fails: no fix offered |
| RH3209 `DocumentationCommentBetweenTheMemberAndAMemberInFrontOfItStaysBehindThatMemberWithoutDocumentationParsing` (None) | SHARED-FIX-007, SHARED-GETONLY-008, FC-040 | `Verify` + None | fails: no fix offered |
| RH3209 `VerifySpecificationExampleOfACommentInTheGapToASibling` | SHARED-FIX-007, SHARED-GETONLY-008 | `VerifyEachCodeFixWithEndOfLine` | fails: no fix offered |
| RH3209 `VerifySpecificationExampleOfADocumentationCommentInTheGapToASibling` | SHARED-FIX-007, SHARED-GETONLY-008 | `VerifyEachCodeFixWithEndOfLine` | fails: no fix offered |
| RH3210 `CommentBetweenTheIndexerAndAMemberBehindItOnTheSameLineStaysBehindTheConvertedIndexer` (was `…WithholdsFix`) | SHARED-FIX-007, SHARED-GETONLY-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix offered |
| RH3210 `CommentBetweenTheIndexerAndAMemberInFrontOfItOnTheSameLineStaysBehindTheMemberInFront` | SHARED-FIX-007, SHARED-GETONLY-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix offered |
| RH3210 `CommentBetweenAnIndexerOfATypeWrittenOnOneLineAndAMemberInFrontKeepsThemOnTheLine` | SHARED-FIX-007, SHARED-GETONLY-008 | `VerifyCodeFixWithEndOfLine` | fails: no fix offered |
| RH3210 `DocumentationCommentBetweenTheIndexerAndAMemberBehindItGoesOntoTheNextLineWithThatMember` / `…InFrontOfItGoesOntoTheNextLineWithTheIndexer` (Parse, Diagnose; replace the six-row `…WithholdsFix` tests) | SHARED-FIX-007, SHARED-GETONLY-008 | `Verify` + mode transform | fail: no fix offered |
| RH3210 `DocumentationCommentBetweenTheIndexerAndAMemberBehindItStaysBehindTheIndexerWithoutDocumentationParsing` / `…InFrontOfItStaysBehindThatMemberWithoutDocumentationParsing` (None) | SHARED-FIX-007, SHARED-GETONLY-008, FC-040 | `Verify` + None | fail: no fix offered |
| RH5511 `VerifySpecificationExampleOfMembersOnALineIndentedOffTheDepth` | SHARED-ATTR-026 | `VerifyEachCodeFixWithEndOfLine` | fails: `_y` keeps 8 spaces |
| RH5511 `VerifySpecificationExampleOfMembersOnATabIndentedLine` | SHARED-ATTR-026 | `VerifyEachCodeFixWithEndOfLine` (`→` markers) | fails: `_y` keeps the tab |
| RH5511 `VerifySpecificationExampleOfMembersOfATypeWrittenOnOneLine` | SHARED-ATTR-026 | `VerifyEachCodeFixWithEndOfLine` | fails: `D() { } int _y; }` |
| RH5511 `VerifySpecificationExampleOfACommentInTheGapOnEachSide` | SHARED-ATTR-026, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: neither side separated |
| RH5511 `VerifySpecificationExampleOfADocumentationCommentInTheGapOnEachSide` (Parse, Diagnose) | SHARED-ATTR-026, SHARED-FIX-007 | `Verify` + mode transform | fails: neither side separated |
| RH5511 `VerifyDocumentationCommentsInTheGapStayBehindTheTokenInFrontWithoutDocumentationParsing` (None) | SHARED-ATTR-026, SHARED-FIX-007, FC-040 | `Verify` + None | fails: neither side separated |
| RH5511 `VerifyCodeFixSeparatesBothSidesOnALineThatBeginsWithTheContinuationOfASiblingsInitializer` | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | passes (skeptic item 6; the in-front break makes the line begin with the list) |
| RH5511 `VerifyCodeFixIndentsTheMemberBehindTheDeclarationWithSpacesOnATabIndentedLine` (1b) | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | fails: `\tprivate int _pad;` |
| RH5513 `FixSeparatesTheAttributeListFromAFieldInFrontAcrossACommentThatStaysBehindTheField` (rewritten from `FixKeepsACommentBetweenAFieldAndTheAttributeListAndDoesNotSeparateThem`) | SHARED-ATTR-026, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails: `int _a; /* c */ [Obsolete]` |
| RH5513 `FixIndentsTheMemberBehindTheMethodAtTheDepthOnALineIndentedOffTheDepth` (tab; 8 spaces) | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | fails: `_y` keeps the line's whitespace |
| RH5513 `FixIndentsTheListBehindAFieldAtTheDepthOnALineIndentedOffTheDepth` (tab; 8 spaces) | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | passes (1a, unchanged side) |
| RH5517 `VerifySpecificationExampleOfEnumMembersSeparatedByACommaOnOneLine` | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | passes (boundary: comma belongs to no member) |
| RH5517 `VerifyFixIndentsTheFieldBehindTheDeclarationAtTheDepthOnALineIndentedOffTheDepth` (tab; 8 spaces) | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | fails: `_b` keeps the line's whitespace |
| RH5517 `VerifyFixIndentsTheListBehindAFieldAtTheDepthOnALineIndentedOffTheDepth` (tab; 8 spaces) | SHARED-ATTR-026 | `VerifyCodeFixWithEndOfLine` | passes (1a) |

### Not covered, and why
- **Comment gap per helper caller, beyond the tested ones.** The decision lives in `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync`; callers differ only in the `formatAsync` they pass (`rg -n "FormatMemberOnLinesOfItsOwnAsync" src`). One test per `formatAsync` group: `ExpressionBodyCodeFixUtilities.ConvertBodyAsync` — RH3202, RH3203, RH3205 (the base `ExpressionBodyToBlockCodeFixProviderBase<TNode>.ApplyCodeFixAsync` is not overridden by RH3205–RH3207; RH3206/RH3207 not tested separately); `ConstructPartsCodeFixUtilities.FormatAroundPartsAsync` — RH5417 (RH5404 shares it); the 3-argument overload (default `FormatNodeInDocumentAsync`) — RH5110, RH5412 (RH5111, RH5401, RH5408, RH5419, RH5413–RH5416, RH5418 share it; the empty-type base overrides only properties); `MoveSemicolonAsync` — RH5113; get-only `ConvertAsync` — RH3209/RH3210; identity (attribute base) — RH5511, RH5513; RH2001's own path — RH2001. RH3208 never calls the helper (04-spec-author).
- **Trivia-in-a-gap matrix, directive and `//` cells.** A directive, `//`, and `///` end their line, so a gap holding one is never on one line of the text (SHARED-FIX-007 *Sharing a line*); the separation does not run. Pinned on the other side by RH3209 `CommentBehindTheMemberWithTheSiblingOnTheNextLineKeepsTheFix`.
- **Multi-line comment gap.** Left unspecified for the other fixes (answer 4B); RH3209/RH3210 withholding stays pinned by the unchanged `MultiLineCommentBetween…WithholdsFix` tests; the RH5511 `VerifyCodeFixIndentsCorrectlyWhenTokenPrecedesMultiLineCommentOnSameLine` and `…WhenLineBeginsInsideMultiLineComment` stay unchanged and pass.
- **Helper path on lines that do not begin with a member, with a comment gap.** Covered for the shared decision by the RH3209/RH3210 type-on-one-line comment tests (same helper); the whitespace cells stay pinned by the existing `FixLeavesTheMethodOnALine…` RH3202 tests.
- **Documentation-comment ownership matrix**: `///` cannot stand in a one-line gap; positions between attribute lists or modifiers are not member gaps; covered cells are `/** */` in front of a declaration without attributes (RH3202, RH3209/RH3210) and in front of the first attribute list (RH5511), each in Parse/Diagnose and None.
- FC-046 (cost): the change adds no walk per node visible to a test beyond the helper's two gaps; no time-bounded test written. FC-018/FC-036 (renames), FC-022/FC-023, FC-038–FC-043 (no shape declared), FC-010–FC-012 (no formatter change): do not reach the change.
- Formatter idempotency/CRLF: no formatter phase changes; each fix test runs the verifier's re-analysis and both line endings.

## thoenissen/Reihitsu#1961

### Tests
`VerifyFixAllInOneIterationWithEndOfLine`, LF and CRLF each: Fix All in one iteration equals the single fixes in sequence.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH5412 `FixAllOfTwoTopLevelClassesOnOneLineEqualsTheSingleFixesInOneIteration` | SHARED-FIX-002, SHARED-FIX-007, FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fails: 2 iterations |
| RH5412 `FixAllOfTwoTopLevelClassesWithSemicolonsOnOneLineEqualsTheSingleFixesInOneIteration` | SHARED-FIX-002, SHARED-FIX-007, FC-008 | same | fails: 2 iterations |
| RH5412 `FixAllOfTwoNestedClassesOnOneLineEqualsTheSingleFixesInOneIteration` | SHARED-FIX-002, SHARED-FIX-007, FC-008 | same | fails: whitespace-only line between the classes |
| RH5412 `FixAllOfTwoNestedClassesOnOneLineAcrossACommentEqualsTheSingleFixesInOneIteration` | SHARED-FIX-002, SHARED-FIX-007, FC-008 | same | fails (single fix first: not separated) |
| RH5413 `FixAllOfTwoTopLevelStructsOnOneLineEqualsTheSingleFixesInOneIteration` | SHARED-FIX-002, SHARED-FIX-007, FC-008 | same | fails: 2 iterations |
| RH3203 `FixAllOfTwoConstructorsOnOneLineEqualsTheSingleFixesInOneIteration` | SHARED-FIX-002, SHARED-FIX-007, FC-008 | same | fails: whitespace-only line |
| RH3203 `FixAllOfTwoConstructorsOnOneLineAcrossACommentEqualsTheSingleFixesInOneIteration` | SHARED-FIX-002, SHARED-FIX-007, FC-008 | same | fails (single fix first) |
| RH3205 `FixAllOfTwoOperatorsOnOneLineEqualsTheSingleFixesInOneIteration` | SHARED-FIX-002, SHARED-FIX-007, FC-008 | same | fails: whitespace-only line |
| RH5505/RH5507/RH5509/RH5511/RH5513/RH5515/RH5521 `FixAllOfTheListsOfTwo{Classes,Structs,Enums,Constructors,Methods,Properties,Interfaces}OnOneLineEqualsTheSingleFixesInOneIteration` | SHARED-ATTR-026, SHARED-FIX-002, FC-008 | same | fail: 2 iterations |
| RH5517/RH5519/RH5525 `FixAllOfTheListsOfTwo{Fields,Events,Delegates}OnOneLineEqualsTheSingleFixesInOneIteration` | SHARED-ATTR-026, SHARED-FIX-002, FC-008 | same | pass (other side of the class; same base) |
| RH5511 `FixAllOfTheListsOfTwoConstructorsOnOneLineAcrossACommentEqualsTheSingleFixesInOneIteration` | SHARED-ATTR-026, SHARED-FIX-002, SHARED-FIX-007, FC-008 | same | fails (single fix first) |

### Not covered, and why
- RH5414–RH5416, RH5418: `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase` seals `GetFixAllProvider` and `ApplyCodeFixAsync` is private static; the rule providers override only `DiagnosticId`, `CodeFixTitle`, `DeclarationKind`, `MinimumLanguageVersion` (`rg -n override src/Reihitsu.Analyzer.CodeFixes/Rules/Layout/RH541[2-8]*CodeFix*.cs`). RH5412 and RH5413 tested.
- RH3206, RH3207: `ExpressionBodyToBlockCodeFixProviderBase<TNode>` seals `GetFixAllProvider`; neither overrides `ApplyCodeFixAsync` (`rg -n override src/Reihitsu.Analyzer.CodeFixes/Rules/Clarity/RH320[5-8]*.cs` shows only RH3208). RH3207 also cannot form the cell (one finalizer per type). RH3208 does not call the helper.
- RH5111, RH5113, RH5401, RH5408, RH5419 (own BatchFixer providers): each reports a member that spans lines, so the second member starts on the first member's last line, which begins with that member's continuation; SHARED-FIX-007 (*The line begins with a member*) lets only the first fix write the shared gap, so two fixes never edit one gap. The skeptic's RH5113 run holds.
- DocumentOrder providers (RH2001, RH3202, RH3209, RH3210, RH5110, RH5404, RH5417): apply fixes in sequence; existing `FixAllPutsTwoConverted…` tests and the new two-diagnostic spec-example tests above run Fix All through the verifier.

## thoenissen/Reihitsu#1957

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH2001 `VerifyFixKeepsTheLinesBehindThePropertyAsWritten`, rows LF and CRLF: indented `#nullable`; blank line + indented `#nullable`; indented `#pragma`; `// c` + indented `#nullable`; comment line at 10 spaces; member at 10 spaces; whitespace-only line + blank line | SHARED-FIX-006, SHARED-FIX-008, FC-030, FC-033 | `VerifyCodeFixWithEndOfLine` (raw text, line endings) | fail: directive at column 0, comment/member re-indented, whitespace removed |
| same test, rows: `#region`/`#endregion` at depth; `// c` at depth; three blank lines | SHARED-FIX-006, SHARED-FIX-008 | same | pass (other side of the boundary) |
| RH2001 `VerifyFixKeepsAnIndentedDirectiveBehindAPropertyWithAnInitializer` | SHARED-FIX-006, SHARED-FIX-008 | same | fails: `#nullable` at column 0 |
| RH2001 `VerifyFixKeepsAnIndentedDirectiveBehindAPropertyWithASetter` | SHARED-FIX-006, SHARED-FIX-008 | same | fails: `#nullable` at column 0 |
| RH2001 `VerifyFixKeepsAnIndentedDirectiveInFrontOfTheClosingBraceBehindTheProperty` | SHARED-FIX-006, SHARED-FIX-008 | same | fails: `#nullable` at column 0 |
| RH2001 `VerifyFixKeepsIndentedDirectivesInFrontOfAndBehindTheProperty` | SHARED-FIX-006, SHARED-FIX-008 | same | fails: only the one behind moves |

The CRLF rows fail today on the column first; the raw-text assertion of `VerifyCodeFixWithEndOfLine` then catches the LF drift (skeptic: CRLF=7, LF=1) once the column holds (FC-033).

### Not covered, and why
- A conditional directive behind a property without an initializer withholds the fix (RH2001-010) and is pinned by existing trivia tests.

## Whole run

- Existing tests changed: RH3202 (3 rewritten, 1 deleted as merged into its rewritten sibling's pair), RH3209 (5 rewritten/split), RH3210 (3 rewritten/split, 1 added), RH5513 (1 rewritten). `rg` over the analyzer tests for `/* … */` and `/** … */` between members on one line found no other fix test asserting the old outputs; the RH5110 hits around lines 2163 and 3250–3393 are analyzer-only RH5110-006 tests (not reported), and the RH7101 hits belong to `FormatSplitFieldInContext`, outside the run.
- Focused run on 081f998 + these tests: 1282 tests, 165 failed, 1117 passed; every failure is a new or rewritten test above, each for the stated reason (`/tmp` log checked line by line). `scripts/test.sh --project architecture`: 282 passed (SHARED-ATTR-026 now tagged). `scripts/format.sh` on the 24 changed files: no change.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH3203ExpressionStyleConstructorsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH3205ExpressionStyleOperatorsShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH3209GetOnlyPropertiesShouldUseAnExpressionBodyAnalyzerTests|FullyQualifiedName~RH3210GetOnlyIndexersShouldUseAnExpressionBodyAnalyzerTests|FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests|FullyQualifiedName~RH5113DeclarationSemicolonMustStayOnDeclarationLineAnalyzerTests|FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests|FullyQualifiedName~RH5413EmptyStructsShouldUseSemicolonDeclarationsAnalyzerTests|FullyQualifiedName~RH5417FunctionAndAccessorBodyBracesMustNotShareLineAnalyzerTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5505ClassAttributes|FullyQualifiedName~RH5507StructAttributes|FullyQualifiedName~RH5509EnumAttributes|FullyQualifiedName~RH5511ConstructorAttributes|FullyQualifiedName~RH5513MethodAttributes|FullyQualifiedName~RH5515PropertyAttributes|FullyQualifiedName~RH5517FieldAttributes|FullyQualifiedName~RH5519EventAttributes|FullyQualifiedName~RH5521InterfaceAttributes|FullyQualifiedName~RH5525DelegateAttributes"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH2001PrivateAutoPropertiesShouldNotBeUsedAnalyzerTests|FullyQualifiedName~RH2001PrivateAutoPropertiesShouldNotBeUsedTriviaTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._ (The two in `00-lead.md` stand.)
