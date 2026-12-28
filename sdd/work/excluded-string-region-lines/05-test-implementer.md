Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

109 test cases fail and 55 pass on the unchanged code (a data row counts as one case; one of the failing cases is the rewritten existing test). Every failing case was read: it differs from the specified output only on a kept directive line, in the number of diagnostics on it, in the line ending of the file, or in a fix that is or is not offered. The passing cases are the other side of a condition, unless the table says otherwise. The prompt carried no intended fix.

## Tests

`A/` is `tests/Reihitsu.Analyzer.Test/`, `F/` is `tests/Reihitsu.Formatter.Test/`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `F/Regression/FullPipeline/KeptDirectiveLineTests` | | | |
| `RegionLinesInsideAStringOfAnotherBuildStayAsWritten` (space, tab) | FMT-PIPE-003, FMT-PIPE-044, FMT-TAB-002 | `AssertRuleResult` | fail |
| `EveryOtherDirectiveLineInsideAStringOfAnotherBuildStaysAsWritten` | FMT-CLEAN-011, FMT-PIPE-044, FMT-TAB-002 | same | fail |
| `OpeningOnOneLineKeepsTheRegionOfTheUncompiledBranchOnly` | FMT-PIPE-044, FMT-REGION-006 | same | fail |
| `RegularStringKeepsNoRegion` | FMT-PIPE-044, FMT-REGION-006 | same | pass |
| `PragmaInsideAStringOfAnotherBuildKeepsTheWhitespaceAtTheEndOfItsLine` | FMT-CLEAN-011, FMT-PIPE-044 | same | fail |
| `RegionWithoutTextOnItsEndNextToAnOpeningStaysAsWritten` | FMT-PIPE-044, FMT-REGION-006 | same | fail |
| `LineOfEveryInactiveDirectiveStaysAsWritten` (11 rows: every directive kind and place on the line) | FMT-PIPE-044, FMT-TAB-001, FMT-TAB-002; FC-020 | same | fail |
| `EveryOpeningOfAStringThatCanSpanLinesKeepsTheDirectiveLines` (5 openings) | FMT-PIPE-044; FC-022 | same | fail |
| `TextWithoutSuchAnOpeningKeepsNoDirectiveLine` (`"a"`, `$"a"`, `/* a */`) | FMT-PIPE-044; FC-003 | same | pass |
| `OpeningAnywhereInTheDisabledTextKeepsTheDirectiveLines` (4 places) | FMT-PIPE-044; FC-001 | same | fail |
| `OpeningOutsideTheDisabledTextKeepsNoDirectiveLine` | FMT-PIPE-044; FC-003 | same | pass |
| `DirectivesOfTheBranchItselfAreFormattedNextToAnOpening` | FMT-CLEAN-011, FMT-INDENT-009, FMT-PIPE-044, FMT-TAB-002; FC-002 | same | fail |
| `F/Unit/ReihitsuFormatterKeptDirectiveLineEndingTests` | | | |
| `LineBreaksOfKeptDirectiveLinesDoNotDecideTheLineEnding` | FMT-PIPE-007, FMT-PIPE-044 | `FormatSyntaxTree`, two passes | fail |
| `LineBreaksOfDirectiveLinesBelowARegularStringDecideTheLineEnding` | FMT-PIPE-007, FMT-PIPE-044 | same | pass |
| `LineBreakOfADirectiveLineInsideAStringOfAnotherBuildStays` (4 pairs of terminators) | FMT-EOL-002, FMT-PIPE-044 | same | fail |
| `LineBreakOfADirectiveLineBelowARegularStringIsRewritten` | FMT-EOL-002, FMT-PIPE-044 | same | pass |
| `F/Unit/ReihitsuFormatterNodeKeptDirectiveLineTests` | | | |
| `OpeningAnywhereInTheDocumentKeepsTheDirectiveLinesOfTheTarget` (in front, inside, behind; with and without context) | FMT-PIPE-028, FMT-PIPE-044; FC-028 | `FormatNodeInDocumentAsync`, `FormatNodeInDocumentWithContextAsync` | fail |
| `DirectiveLinesOfTheTargetAreFormattedWithoutAnOpeningInTheDocument` | FMT-PIPE-028, FMT-PIPE-044 | same | pass |
| `OpeningInADetachedTargetKeepsItsDirectiveLines` | FMT-PIPE-044 | `FormatNode` | fail |
| `OpeningOutsideADetachedTargetKeepsNoDirectiveLine` | FMT-PIPE-012, FMT-PIPE-044 | `FormatNode` | pass |
| `LineBreakOfADirectiveLineOfTheTargetStaysWithAnOpeningInFrontOfTheTarget` | FMT-EOL-002, FMT-PIPE-044 | `FormatNodeInDocumentAsync` | fail |
| `F/Unit/ReihitsuFormatterLineEndingIndependenceTests.KeptLineBreaksInsideLiteralsAndKeptDisabledTextAreTheSameInTheCopy`: 2 new rows, a kept break behind a `#pragma` | FMT-PIPE-020, FMT-PIPE-043, FMT-PIPE-044 (added) | its own | new rows fail |
| `A/Formatting/RH5601…DirectiveTests` | | | |
| `TabsOnDirectiveLinesInsideAStringOfAnotherBuildAreNotReported` | RH5601-005 | `Verify` | fail |
| `TabInARegionNameOfAnUncompiledBranchBelowARegularStringIsReported` | RH5601-001, RH5601-005 | `Verify` with fix | pass |
| `TabOnTheDirectiveThatOpensTheUncompiledBranchIsReportedNextToAKeptLine` | RH5601-001, RH5601-005, SHARED-FIX-003 | same | fail |
| `TabsOnEveryDirectiveOfAnUncompiledBranchAreNotReportedWithAnOpeningInAnotherBranch` (5 rows) | RH5601-005 | `Verify` | fail |
| `A/Formatter/Formatting/RH5601…FormatterTests` | | | |
| `VerifyFormatterKeepsTabsInRegionLinesThatArePartOfAStringInAnotherBuild` (existing, rewritten) | RH5601-005, FMT-PIPE-044, FMT-TAB-002; FC-013 | `VerifyFormatter` | fail |
| `VerifyFormatterFixesTabsInRegionLinesOfAnUncompiledBranchBelowARegularString` | RH5601-001, RH5601-005, FMT-PIPE-044, FMT-TAB-002 | same | pass |
| `A/Formatting/RH5602…AnalyzerTests` | | | |
| `WhitespaceAtTheEndOfDirectiveLinesInsideAStringOfAnotherBuildIsNotReported` | RH5602-001, RH5602-005 | `Verify` with fix | fail |
| `WhitespaceAtTheEndOfADirectiveOfAnUncompiledBranchBelowARegularStringIsReported` | RH5602-001, RH5602-005 | same | pass |
| `WhitespaceAtTheEndOfEveryDirectiveOfAnUncompiledBranchIsNotReportedWithAnOpeningInAnotherBranch` | RH5602-005 | same | fail |
| `A/Formatter/Formatting/RH5602…FormatterTests.VerifyFormatterKeepsWhitespaceAtTheEndOfDirectiveLinesInsideAStringOfAnotherBuild` | RH5602-005, FMT-CLEAN-011, FMT-PIPE-044; FC-013 | `VerifyFormatter` | fail |
| `A/Formatting/RH5604…AnalyzerTests` (each with both line endings swapped) | | | |
| `LineBreaksOfDirectiveLinesInsideAStringOfAnotherBuildDoNotCount` | RH5604-007, FMT-PIPE-007 | `Verify` | fail |
| `LineBreaksOfDirectiveLinesOfAnUncompiledBranchBelowARegularStringCount` | RH5604-001, RH5604-007, FMT-PIPE-007 | `Verify` with fix, `ApplyCodeFixAsync` | pass |
| `LineBreakOfADirectiveLineInsideAStringOfAnotherBuildIsNeitherReportedNorConverted` | RH5604-005, RH5604-007 | same | fail |
| `LineBreakOfADirectiveLineOfAnUncompiledBranchBelowARegularStringIsReportedAndConverted` | RH5604-001, RH5604-005, RH5604-007 | same | pass |
| `A/Formatter/Formatting/RH5604…FormatterTests.VerifyFormatterKeepsTheLineBreaksOfDirectiveLinesInsideAStringOfAnotherBuild` | RH5604-007, FMT-EOL-002, FMT-PIPE-044; FC-013 | `VerifyFormatter` | fail |
| `A/Formatting/RH7301…AnalyzerTests` | | | |
| `NoFixIsOfferedForARegionInsideAStringOfAnotherBuild` | RH7301-006, SHARED-FIX-018 | `VerifyNoCodeFixIsOffered` | fail |
| `FixAllCorrectsTheCompiledRegionAndKeepsTheOneNextToAnOpeningOfAString` | RH7301-006, SHARED-FIX-018 | `Verify` with fix and Fix All | fail |
| `FixIsOfferedForARegionOfAnUncompiledBranchNextToARegularString` | RH7301-006, SHARED-FIX-018 | same | pass |
| `A/Formatter/Formatting/RH7301…FormatterTests.VerifyFormatterKeepsARegionInsideAStringOfAnotherBuild` | RH7301-006, FMT-PIPE-044, FMT-REGION-006 | `VerifyFormatterKeepsReportedShape` | fail |
| In each of the `…AnalyzerTests` of RH3201 (`A/Clarity`), RH7302, RH7303, RH7306, RH7310 (`A/Formatting`) | | | |
| `NoFixIsOfferedOnADirectiveLineNextToAnOpeningOfAString` | SHARED-FIX-018 | `VerifyNoCodeFixIsOffered` | fail |
| `NoFixIsOfferedOnADirectiveLineInsideAStringOfAnotherBuild` (with a tab on the line) | SHARED-FIX-018 | same | pass; the tab withholds the fix today, and the test guards what change doc section 8 would newly offer |
| `FixAllCorrectsTheCompiledDirectiveAndKeepsTheOneNextToAnOpeningOfAString` | SHARED-FIX-018 | `Verify` with fix and Fix All | fail |
| `FixIsOfferedOnADirectiveLineOfAnUncompiledBranchNextToARegularString` | SHARED-FIX-018 | same | pass |
| In the `…AnalyzerTests` of RH7004 (`A/Formatting`), RH7107 and RH7108 (`A/Ordering`; RH7108 with the opening behind the moved code) | | | |
| `RegionLinesOfAnUncompiledBranchKeepTheirColumnNextToAnOpeningOfAString` | SHARED-FIX-007, FMT-PIPE-044 | `VerifyCodeFixWithEndOfLine` | fail |
| `RegionLinesOfAnUncompiledBranchMoveNextToARegularString` | SHARED-FIX-007 | same | pass |
| RH7004 only: `LineBreaksOfDirectiveLinesInsideAStringOfAnotherBuildDoNotWithholdTheFix` | FMT-PIPE-007, SHARED-FIX-008 | `VerifyExactCodeFix` | fail |
| `A/Formatting/RH5103…TabTests.SpecExampleATabInARegionNameInsideAStringOfAnotherBuildDoesNotWithholdTheFix` | RH5601-005, SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | fail |
| `A/Formatting/RH5103…AnalyzerTests.FixWritesTheLineEndingOfTheLinesOutsideAStringOfAnotherBuild` | FMT-PIPE-007, SHARED-FIX-008 | `VerifyExactCodeFix` | fail |
| `A/Formatting/RH5404…LinesAboveMembersTests` (layout-only mode) | | | |
| `FixKeepsDirectiveLinesOfAMemberThatAreTextOfAStringInAnotherBuild` | FMT-PIPE-035, FMT-PIPE-044 | `VerifyCodeFixWithEndOfLine` | fail |
| `FixLaysOutDirectiveLinesOfAnUncompiledBranchOfAMemberNextToARegularString` | FMT-PIPE-035, FMT-PIPE-044 | same | pass |
| `FixKeepsADirectiveLineWithTheOpeningOfAStringInFrontOfTheType` | FMT-PIPE-044 | same | fail |
| `FixKeepsDirectiveLinesAboveAMemberNextToAnOpeningOfAString` | FMT-PIPE-037, FMT-PIPE-044 | same | fail |
| `FixLaysOutDirectiveLinesOfAnUncompiledBranchAboveAMemberNextToARegularString` | FMT-PIPE-037, FMT-PIPE-044 | same | pass |
| `TabsOnADirectiveLineAboveAMemberNextToAnOpeningOfAStringDoNotWithholdTheFix` | FMT-PIPE-037, FMT-PIPE-044, SHARED-FIX-013, SHARED-FIX-015 | same | fail |
| `A/Shared/KeptDirectiveLineCostTests` (category `Cost`, 5 s in total) | | | |
| `TabsOnManyKeptDirectiveLinesAreSkippedInLinearTime` | RH5601-005; FC-046 | `AnalysisCostVerifier` | fail on the count |
| `WhitespaceAtTheEndOfManyKeptDirectiveLinesIsSkippedInLinearTime` | RH5602-005; FC-046 | same | fail on the count |
| `LineBreaksOfManyKeptDirectiveLinesAreSkippedInLinearTime` | RH5604-007; FC-046 | same | fail on the count |
| `ManyKeptRegionsAreReportedInLinearTime` | RH7301-006; FC-046 | same | pass |
| `FormatterKeepsManyRegionsInLinearTime` | FMT-PIPE-044; FC-046 | `LinearCostVerifier` | fail on the output |
| `FixKeepsTheColumnOfManyRegionLinesInLinearTime` (RH7004) | SHARED-FIX-007; FC-046 | same | fail on the output |

`tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs` lists the new cost class. The opening stands behind every directive in the cost fixtures, so a search that runs once per directive or line reads the whole file. With a regular string and the output of today, a temporary copy of the formatter and the RH7004 test was within the bound, so the bound does not fail on existing cost.

## Existing tests that assert a changed output

Every string literal, concatenation, and interpolated string of the test projects was parsed (markup and markers removed) and searched for disabled text with an opening next to an inactive directive. Three hits:

- `RH5601UseTabsCorrectlyFormatterTests.VerifyFormatterFixesTabsInRegionLinesThatArePartOfAStringInAnotherBuild`, input and output: rewritten and renamed, see the table; its former output is now pinned with a regular string.
- `ReihitsuFormatterHiddenCodeTests.CarrierWhoseDirectiveLinesCloseOnlyItsOwnGroupsCounts`: left; its input holds a hiding carrier (FMT-PIPE-033), so it is returned unchanged.

## Not covered, and why

- `documentation/rules/`, CLI, Playground: no code or text of their own changes (03, *Surfaces*).
- Other side of every directive kind without an opening: pinned by `DirectiveLineEndWhitespaceTests.WhitespaceAtTheEndOfEveryInactiveDirectiveIsRemoved`, `DisabledRegionLayoutTests`, `InactiveDirectiveColumnTests`, and `RH5601UseTabsCorrectlyDirectiveTests`.
- Disabled text next to the kept lines: pinned by `DisabledTextLineEndTests`.
- A directive in an interpolation hole, `# Title` or `#foo` in an uncompiled branch: do not compile (03).
- A kept directive line with another line break inside code a fix moves: 03 leaves the refusal of SHARED-FIX-008 as it is, and nothing the change touches decides it.
- SHARED-FIX-018 for each other fix: its explanation names the six rules; 04 swept all 236 rules with a fix, and no other changes a kept line.
- *Both sides of a removed token*, *Trivia in a gap*, *Parents of the handled node*, and the other catalog matrices: the change removes no token, joins no gap, and handles no new node type. *A directive in the span an ordering fix moves*: whether a move is offered does not change; the column is covered for both accessor fixes.
- FC-010: `AssertRuleResult`, `VerifyFormatter`, and the helpers of the new formatter classes format twice, under LF and CRLF.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~KeptDirectiveLine|FullyQualifiedName~LineEndingIndependence"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~AnotherBuild|FullyQualifiedName~OpeningOfAString|FullyQualifiedName~RegularString|FullyQualifiedName~OpeningInAnotherBranch|FullyQualifiedName~NextToAKeptLine"
scripts/test.sh --project cost --filter "FullyQualifiedName~KeptDirectiveLineCost"
scripts/test.sh --project architecture
```

The analyzer classes that changed ran in full: only the cases above fail. Architecture: all 368 pass, `EveryRequirementOfAnEnforcedSpecIsCovered` included.

## Follow-up candidates

- Formatting many regions in one uncompiled branch, without an opening, takes more than linear time: 200 regions (`#region A`, `int _a;`, `#endregion // A`) against 1600 gave a ratio of 51 for one run, about 1.1 s for the 1600. Existing behavior, output correct; the cause was not looked for. Damages no user code; no corpus hit. The cost test of the formatter therefore puts each region in a branch of its own.
