Role: test implementer
Commit: 59b16bb (tests), written against the specs of 14b17b3
Verdict: tests written

## State of the tree

**`tests/Reihitsu.Analyzer.Test` does not compile until the two new rules exist**, and neither does `tests/Reihitsu.ArchitectureTests`, which references it. The other test projects compile. Five files name the missing types:

- `Formatting/RH6026KeywordsMustBePrecededBySpaceAnalyzerTests.cs`, `Formatting/RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzerTests.cs`
- `Formatter/Formatting/RH6026KeywordsMustBePrecededBySpaceFormatterTests.cs`, `Formatter/Formatting/RH6027RangeOperatorsMustBeSpacedCorrectlyFormatterTests.cs`
- `Shared/SpacingAnalysisCostTests.cs`

They need `RH6026KeywordsMustBePrecededBySpaceAnalyzer` and `RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzer` with `DiagnosticId` (`Reihitsu.Analyzer.Rules.Spacing`) and their `...CodeFixProvider` (`Reihitsu.Analyzer.CodeFixes.Rules.Spacing`) with a Fix All provider. Everything else refers to the new rules by ID or by reflection.

## How the tests were checked

In a worktree outside the repository, removed again; nothing of it is in the branch.

- **Red.** Unchanged production code plus empty types for the two rules (they report nothing) and their resource texts. Analyzer classes of the run: 305 of 744 failed; every failure is a missing diagnostic, a missing fix result, or a different fixed text, none a compiler error in a fixture. Formatter classes: 39 of 275 failed, all on the space behind the brace. New cost tests: the 5 that expect one diagnostic failed. The tests that name what is *not* reported are green before the change, as intended.
- **Satisfiable.** With a throwaway implementation, all 1465 tests of the RH60 and shared spacing classes and the RH3202 class, the 275 formatter tests, and the 12 cost tests passed. It checked that the fixtures compile and that the expected values do not contradict each other. No expected value was taken from it; they come from the specs and the change doc. Three data rows I had first written wrongly were corrected after FMT-SPACE-004 and FMT-SPACE-011 (`for (;;)`, `{;; }`).
- **Architecture.** `scripts/test.sh --project architecture` passed, 375 tests, with the empty types: the 15 new requirements are covered and the test files build with the repository's own analyzers on.
- **Fixture text not in a spec.** The C# 11 output of the second FMT-SPACE-037 example is what the unchanged formatter writes, because the change doc says that output does not change.

## Tests

New unless marked. Paths below `tests/Reihitsu.Analyzer.Test/` unless another project is named. "Red" fails now for the reason given above; "green" passes now and must stay so.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **`Formatting/RH6001...AnalyzerTests`** | | | |
| `SpecExampleWhenGluedToItsParenthesisIsReported` | RH6001-001, RH6001-003, SHARED-SPACING-001 | Verify | red |
| `SpecExampleSeparatedWhenAndOtherKeywordsAreNotReported` | RH6001-002 | Verify | green |
| `SpecExampleTheFixInsertsASpaceBehindWhen` (LF, CRLF) | RH6001-004, SHARED-FIX-002 | one Fix All iteration | red |
| `WhenIsReportedInFrontOfEveryParenthesis` (6 rows) | RH6001-001, RH6001-004; FC-027 | Verify with fix | red |
| `WhenThatIsNotGluedToAParenthesisIsNotReported` (7 rows) | RH6001-002; FC-003, FC-019 | Verify | green |
| **`Formatting/RH6006...AnalyzerTests`** | | | |
| `SpecExampleWhitespaceInFrontOfAnArgumentListOrAParameterListIsReported` | RH6006-002, RH6006-004, SHARED-SPACING-001 | Verify | red |
| `SpaceInFrontOfEveryArgumentListIsReportedAndDeleted` (17 rows) | RH6006-002, RH6006-003, RH6006-004; FC-016, FC-027 | Verify with fix | red |
| `SpaceInFrontOfEveryParameterListIsReportedAndDeleted` (23 rows) | RH6006-002, RH6006-003, RH6006-004 | Verify with fix | red |
| `SpecExampleWhitespaceBehindAKeywordInFrontOfItsParenthesisIsReported` | RH6006-005, SHARED-SPACING-001 | Verify | red |
| `SpaceBetweenAKeywordAndItsParenthesisIsReportedAndDeleted` (5 rows) | RH6006-002, RH6006-003, RH6006-005 | Verify with fix | red |
| `SpecExampleWhitespaceInFrontOfAnotherParenthesisIsNotReported`, `SpaceInFrontOfAParenthesisOutsideTheListsIsNotReported` (16 rows) | RH6006-006; FC-002 | Verify | green |
| `ParenthesisThatStartsItsLineIsNotReported` (6 rows) | RH6006-004; FC-019, FC-020 | Verify | green |
| `SpecExampleWhitespaceOnBothSidesOfAParenthesisIsReportedPerSide` (LF, CRLF) | RH6006-002, RH6006-003, SHARED-FIX-002 | one Fix All iteration | red |
| `SpecExampleTheFixDeletesTheWhitespaceInFrontOfAParenthesis` (LF, CRLF) | RH6006-003, SHARED-FIX-002, SHARED-WS-001 | one Fix All iteration | red |
| `FixAllCorrectsNestedCallsOnOneLine` (LF, CRLF) | RH6006-003, RH6006-004, SHARED-FIX-002; FC-008, FC-026 | one Fix All iteration | red |
| `CommentOnOneSideOfAParenthesisLeavesTheOtherSideReportedAndFixed` (LF, CRLF) | RH6006-003, RH6006-004, SHARED-WS-002; FC-021, FC-022 | one Fix All iteration | red |
| `TabInFrontOfAParenthesisWithholdsTheFixUntilItIsReplaced` (LF, CRLF) | RH6006-003, RH6006-004, SHARED-FIX-015 | no fix, then exact fix | red |
| **`Formatting/RH6007...AnalyzerTests`** | | | |
| `SpecExampleWhitespaceInFrontOfABracketIsReported` | RH6007-002, RH6007-004, SHARED-SPACING-001 | Verify | red |
| `SpaceInFrontOfEveryAttachedBracketIsReportedAndDeleted` (24 rows) | RH6007-002, RH6007-003, RH6007-004; FC-016, FC-027 | Verify with fix | red |
| `SpecExampleWhitespaceInFrontOfAnotherBracketIsNotReported`, `SpaceInFrontOfABracketOutsideTheListIsNotReported` (10 rows) | RH6007-005; FC-002 | Verify | green |
| `BracketThatStartsItsLineIsNotReported` (6 rows) | RH6007-004; FC-019, FC-020 | Verify | green |
| `SpecExampleWhitespaceOnBothSidesOfABracketIsReportedPerSide` (LF, CRLF) | RH6007-002, RH6007-003, SHARED-FIX-002 | one Fix All iteration | red |
| `SpecExampleTheFixDeletesTheWhitespaceInFrontOfABracket` (LF, CRLF) | RH6007-003, SHARED-FIX-002, SHARED-WS-001 | one Fix All iteration | red |
| `CommentOnOneSideOfABracketLeavesTheOtherSideReportedAndFixed` (LF, CRLF) | RH6007-003, RH6007-004, SHARED-WS-002 | one Fix All iteration | red |
| **`Formatting/RH6009...AnalyzerTests`** | | | |
| 6 existing tests, listed below | unchanged tags | unchanged | red |
| `VerifyEveryBraceOfTheRequirementExampleIsReported` (changed input) | RH6009-001, SHARED-DIAG-003 | Verify | green |
| `SpecExampleBracesGluedToTheTokenBehindThemAreReported` | RH6009-003, RH6009-005, SHARED-SPACING-001 | Verify | red |
| `SpecExampleBracesInAOneLineInterpolationAreReportedInCSharp10` | RH6009-005 | Verify, C# 10 | red |
| `BraceGluedToTheTokenBehindItIsReportedAndFixed` (34 rows) | RH6009-003, RH6009-004, RH6009-005; FC-027 | Verify with fix | red |
| `BraceThatNeedsNoSpaceBehindItIsNotReported` (9 rows) | RH6009-005, SHARED-SPACING-001; FC-003, FC-019 | Verify | green |
| `EmptyPairIsNotReported` | RH6009-005 | Verify | green |
| `SpecExampleTheFixInsertsTheMissingSpaces` (LF, CRLF) | RH6009-003, RH6009-004, SHARED-FIX-002 | one Fix All iteration | red |
| `FixAllWritesOneSpaceIntoEachGapOfThreeBracesInARow` (LF, CRLF) | RH6009-004, RH6009-005, SHARED-FIX-002; FC-008, FC-026 | one Fix All iteration | red |
| `FixesOfTwoAdjacentBracesLeaveOneSpaceInEitherOrder` | RH6009-004 | fixes at chosen locations | red |
| `FixWritesNoSpaceInFrontOfASemicolon` | RH6009-001, RH6009-003, RH6009-004; FC-007 | Verify with fix | green |
| `FixInsertsTheSpaceInAOneLineInterpolationInCSharp10` | RH6009-004, RH6009-005 | Verify with fix, C# 10 | red |
| `SpecExampleACommentOnOneSideLeavesTheOtherSideReportedAndFixed` (LF, CRLF) | RH6009-006, SHARED-SPACING-002 | one Fix All iteration | red |
| `SpecExampleACommentOnTheLineOfTheBraceWithholdsTheFix` | RH6009-006, SHARED-FIX-017 | no fix offered | red |
| **`Formatting/RH6016...AnalyzerTests`** | | | |
| `SpecExampleWhitespaceNextToAnAliasQualifierIsReported` | RH6016-001, RH6016-003 | Verify | red |
| `SpecExampleTightAliasQualifiersAreNotReported` | RH6016-002, SHARED-SPACING-001 | Verify | green |
| `SpacesNextToAnAliasQualifierAreReportedAndDeleted` (7 rows, each in front, behind, both) | RH6016-001, RH6016-003, RH6016-004 | Verify with fix | red |
| `SpecExampleTheFixDeletesTheSpacesNextToAnAliasQualifier` (LF, CRLF) | RH6016-004 | one Fix All iteration | red |
| `AliasQualifierNextToALineBreakIsFixedOnItsOtherSideOnly` (LF, CRLF) | RH6016-001, RH6016-002, RH6016-004; FC-003 | one Fix All iteration | red |
| **`Formatting/RH6026...AnalyzerTests`** | | | |
| `SpecExampleEveryGapOtherThanOneSpaceIsReported` | RH6026-001, RH6026-003 | Verify | red |
| `SpecExampleOneSpaceALineBreakACommentAndOtherKeywordsAreNotReported` | RH6026-002, SHARED-SPACING-001 | Verify | green |
| `KeywordGluedToTheTokenInFrontOfItIsReportedAndFixed` (19 rows), `KeywordBehindTwoSpacesIsReportedAndFixed` (22 rows) | RH6026-001, RH6026-003, RH6026-004; FC-027 | Verify with fix | red |
| `WhenGluedToANumericLiteralIsReportedAndFixed` | RH6026-001, RH6026-004 | Verify with fix | red |
| `AGapOfOtherWhitespaceIsReportedAndBecomesOneSpace` (6 rows, LF and CRLF) | RH6026-001, RH6026-004 | exact fix | red |
| `ATabWithholdsTheFixUntilItIsReplaced` (3 rows, LF and CRLF) | RH6026-001, RH6026-004, SHARED-FIX-015 | no fix, then exact fix | red |
| `KeywordThatStartsItsLineIsNotReported` (7 rows) | RH6026-002; FC-019, FC-020 | Verify | green |
| `OtherKeywordsAndIdentifiersAreNotReported` | RH6026-002; FC-002 | Verify | green |
| `SpecExampleTheFixPutsOneSpaceInFrontOfTheKeyword`, `FixAllCorrectsSeveralKeywordsOnOneLine` (LF, CRLF) | RH6026-004, SHARED-FIX-002; FC-008, FC-026 | one Fix All iteration | red |
| `ACommentOnTheLineOfTheKeywordWithholdsTheFix` | RH6026-004, SHARED-FIX-017 | no fix offered | red |
| `ACommentOutsideTheGapKeepsTheFixInAMultiLineInterpolation` (LF, CRLF) | RH6026-004; FC-022 | one Fix All iteration | red |
| `GetFixAllScenario` (3 diagnostics) | SHARED-FIX-001, SHARED-FIX-002 (base class) | BatchCodeFixTestsBase | red |
| **`Formatting/RH6027...AnalyzerTests`** | | | |
| `SpecExampleWhitespaceBetweenTheOperatorAndABoundIsReported` | RH6027-001, RH6027-003, SHARED-SPACING-001 | Verify | red |
| `SpecExampleOtherGapsAreNotReported` | RH6027-002 | Verify | green |
| `SpecExampleASideWithoutABoundIsNotReported`, `SpecExampleASideNextToADotIsNotReported` | RH6027-002 | Verify | red |
| `FixKeepsTheSpaceNextToADot` | RH6027-002, RH6027-004 | ApplyCodeFixAsync | red |
| `WhitespaceNextToEveryBoundIsReportedAndDeleted` (13 rows, each both sides, in front, behind) | RH6027-001, RH6027-003, RH6027-004; FC-027 | Verify with fix | red |
| `OnlyTheSideOfTheBoundIsReportedAndFixed` (6 rows) | RH6027-001, RH6027-002, RH6027-004 | Verify with fix | red |
| `SpacesNextToAnotherTokenThanABoundAreNotReported` (6 rows) | RH6027-002 | Verify | green |
| `SideWithALineBreakIsNotReported` (5 rows) | RH6027-002; FC-019, FC-020 | Verify | green |
| `SpecExampleTheFixDeletesTheWhitespaceOnEachReportedSide` (LF, CRLF) | RH6027-004, SHARED-FIX-002, SHARED-GAP-001, SHARED-SPACING-002 | one Fix All iteration | red |
| `FixAllCorrectsSeveralOperatorsOnOneLine` (LF, CRLF) | RH6027-004, SHARED-FIX-002; FC-026 | one Fix All iteration | red |
| `DirectiveOnAWrappedSideKeepsTheFix` (LF, CRLF) | RH6027-004, SHARED-GAP-001; FC-005, FC-020 | one Fix All iteration | red |
| `ACommentOnTheLineOfTheOperatorWithholdsTheFix` | RH6027-004, SHARED-FIX-017 | no fix offered | red |
| `ATabWithholdsTheFixUntilItIsReplaced` (LF, CRLF) | RH6027-001, RH6027-004, SHARED-FIX-015 | no fix, then exact fix | red |
| `GetFixAllScenario` (3 diagnostics) | SHARED-FIX-001, SHARED-FIX-002 (base class) | BatchCodeFixTestsBase | red |
| **`Shared/SpacingRulesTogetherTests`** (all spacing rules at once) | | new `Verifiers/SpacingRulesVerifierTest` | |
| `WhenGluedOnBothSidesIsReportedOncePerSide` | RH6026-003, RH6001-001 | reports | red |
| `SideOfARangeWithoutABoundIsReportedByTheNeighboringTokenOnly` | RH6027-002 | reports | red |
| `GapBetweenTwoSymbolsIsReportedByOneRule` (8 rows) | RH6006-004, RH6007-004, RH6007-005, RH6016-001 | reports | 6 rows red, 2 green |
| `FixesOfEveryRuleTightenTheRanges` (LF, CRLF) | RH6027-002, RH6027-004; FC-007 | fixes of all rules | red |
| `FixesOfBothRulesSpaceAWhenGluedOnBothSides` (LF, CRLF) | RH6001-004, RH6026-004 | fixes of all rules | red |
| `FixesKeepASemicolonNextToItsOpeningBrace` (LF, CRLF) | RH6009-004, RH6009-005, SHARED-FIX-004; FC-007 | fixes of all rules | red |
| **`Shared/SpacingNextToCommentsTests`** | | | |
| rows added for RH6001, RH6006, RH6007, RH6009, RH6016, RH6027 to 6 tests; two of them renamed for their wider scope | SHARED-SPACING-001 or SHARED-SPACING-002; FC-019, FC-021 | unchanged | red |
| `VerifyGapWithACommentInFrontOfAKeywordIsNotReported` (5 rows) | RH6026-002, SHARED-SPACING-001 | unchanged | red |
| **`Shared/SpacingAnalysisCostTests`** | | | |
| 5 long-list tests (parentheses, brackets, braces, keywords, ranges, each with a comment) | FC-046 | existing helper | red |
| 4 nesting tests (parentheses, brackets, braces, chained `switch`) | FC-046 | AnalysisCostVerifier | green |
| **`Formatter/Formatting/`** (formatter clears the diagnostic, second pass, LF and CRLF) | | VerifyFormatter | |
| RH6001 `VerifyFormatterFixesGluedWhen` | RH6001-001, RH6001-002, FMT-SPACE-041 | | red |
| RH6006 `VerifyFormatterFixesWhitespaceInFrontOfDeclarationParentheses` | RH6006-004, FMT-SPACE-034, FMT-SPACE-043 | | red |
| RH6006 `VerifyFormatterFixesWhitespaceInFrontOfExpressionParentheses` | RH6006-004, RH6006-005, RH6006-006, FMT-SPACE-034, FMT-SPACE-035 | | red |
| RH6007 `VerifyFormatterFixesWhitespaceInFrontOfBrackets` | RH6007-004, RH6007-005, FMT-SPACE-034, FMT-SPACE-043 | | red |
| RH6009 `VerifyFormatterFixesBracesGluedToTheTokenBehindThem` | RH6009-005, FMT-SPACE-022, FMT-SPACE-037 | | red |
| RH6009 `VerifyFormatterOutputInAOneLineInterpolationIsNotReportedInCSharp10` | RH6009-005, FMT-SPACE-037, SHARED-DIAG-010; FC-013 | FormatterPass, C# 10 | red |
| RH6016 `VerifyFormatterFixesSpacedAliasQualifier` | RH6016-001, FMT-SPACE-036 | | red |
| RH6026 `VerifyFormatterFixesViolation` | RH6026-001, FMT-SPACE-020, FMT-SPACE-025, FMT-SPACE-039 | | red |
| RH6027 `VerifyFormatterFixesViolation` | RH6027-001, RH6027-002, FMT-SPACE-040 | | red |
| **`Formatting/RH3202...AnalyzerTests`** | | | |
| `VerifyFixSpacesTheBraceInAOneLineInterpolationOfTheConvertedMethodInCSharp10` (LF, CRLF) | FMT-SPACE-037; FC-028 | Verify with fix, C# 10 | red |
| **`Reihitsu.Formatter.Test/Regression/Spacing/InitializerBraceSpacingTests`** (LF, CRLF, second pass) | | AssertRuleResult | |
| `SpecExampleBracesInAOneLineInterpolationAreSpacedInCSharp10` | FMT-SPACE-037 | | red |
| `BracesInAnInterpolationEndTheirLinesInCSharp11` | FMT-SPACE-037, FMT-SPACE-001 | | green |
| `BraceOfEveryConstructInAOneLineInterpolationIsSpaced` (14 rows) | FMT-SPACE-037 | | red, "Run of spaces" green |
| `InsertedBraceInAOneLineInterpolationIsSpaced` (8 rows) | FMT-SPACE-037 | | red |
| `BraceInFrontOfASemicolonOrAClosingBraceIsNotSpacedByThisRule` (5 rows) | FMT-SPACE-037, FMT-SPACE-004, FMT-SPACE-009 | | green |
| `CommentBehindTheBraceOfABlockKeepsItsPlace` (2 rows) | FMT-SPACE-037, FMT-SPACE-046 | | documentation comment red, comment green |

### Existing tests changed

- `NonVerbatimInterpolationLineBreakTests`: `{return` and the like become `{ return` in the expected text of exactly the 16 tests `04-spec-author.md` lists.
- `RH6009...AnalyzerTests`: `{1 }` becomes `{ 1 }` in the expected text of `VerifyOpeningBracesOfOtherConstructsAreDetectedAndFixed`, `VerifyTheRequirementFixExampleIsFixed`, and the 4 `VerifyArrayInitializerBraceInAHole...`/`...InAMultiLineHole...` tests. `VerifyEveryBraceOfTheRequirementExampleIsReported` now holds the current spec example, `{ 1 }`, so its braces miss the space on one side only.

### Search for inputs the extended rules newly report

Run with the throwaway implementation on the unchanged tests: every class of RH6001 to RH6025, `SpacingNextToCommentsTests`, and the self-hosting classes of the Analyzer project. Besides the metadata tests of the new rules (next section), only the 6 RH6009 tests above failed, so no other existing input holds an unmarked gap. `rg` for the IDs finds them otherwise only in `RemoveWhitespaceRunCodeFixProviderBaseTests`, `RuleDocumentationExampleTests`, and `RequirementCoverageTests`; the last two passed, and the first checks a base class.

### Tests that wait for the implementer's documents

`AnalyzerPackageMetadataTests` fails in 4 tests as soon as the types exist and the package README has no rows for RH6026 and RH6027: `PackageReadmeListsEachAnalyzerExactlyOnce`, `PackageReadmeDescriptionsMatchRuleDocumentationTitles`, `PackageReadmeCodeFixColumnMatchesDiscoveredCodeFixProviders`, `PackageReadmeFormatterColumnMatchesDiscoveredFormatterCoverage`. The formatter column counts both rules as covered, because each has a formatter test class.

## Not covered, and why

- **Titles and messages of RH6026 and RH6027** — `AnalyzerPackageMetadataTests` pins title, message, and README row against the rule page; the code-fix titles are pinned by no test, as for the other rules.
- **The other 20 code fixes the change doc names** — all reach the formatter's one spacing phase; RH3202 stands for them, as in the change doc.
- **The whole C# 10 example of FMT-BREAK-044 as one text** — each of its changed lines is the expected text of one of the 16 updated tests.
- **RH6003 on `{ ; }` alone** — unchanged; the combined test runs it next to RH6009.
- **Interpolation braces unreported** — pinned by `VerifyInterpolatedStringsDoNotProduceDiagnostics`, `VerifyNoDiagnosticsForBracesOfNestedInterpolations`, `VerifyNoDiagnosticsForInterpolationBracesOfADoubleDollarRawString`.
- **A comment on every level of a deep nesting (FC-046)** — the lookup of a comment next to a token already runs for the side behind `(`, `[`, and in front of `{`; the change calls it for one more side and adds no other walk.
- **FC-004, FC-006, FC-018, FC-023 to FC-025, FC-029, FC-036, FC-045, FC-038 to FC-043, and the matrices of removed tokens, touching built tokens, last elements, documentation ownership, converted types, anchor columns, and ordering** — no token is removed, built, or moved, no name, type, or column is read, and no shape is declared unsupported. Fixes change whitespace in one gap, and gaps with a comment or directive are covered above.
- **FC-010 to FC-012** — `AssertRuleResult` and `VerifyFormatter` run the second pass, each phase alone, and both line endings for every formatter fixture.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH60|FullyQualifiedName~Shared.Spacing|FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedAnalyzerTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~AnalyzerPackageMetadata|FullyQualifiedName~RuleDocumentationExample"
scripts/test.sh --project formatter --filter "FullyQualifiedName~InitializerBrace|FullyQualifiedName~NonVerbatim"
scripts/test.sh --project architecture
scripts/test.sh --project cost --filter "FullyQualifiedName~SpacingAnalysisCost"   # alone
```

## Follow-up candidates

_None._
