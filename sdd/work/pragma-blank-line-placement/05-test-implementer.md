Role: test implementer
Commit: 756bd3b72ecf4f9d43a278fab9b4e0bc7cde47b6
Verdict: tests written

55 test cases fail on the unchanged code: 51 in the formatter tests, 4 in the analyzer tests (two code-fix tests, each under LF and CRLF). For every failing formatter test, today's output of its input, taken with `scripts/format.sh --force`, was compared with the expected text: they differ in blank lines next to the directives only. The two code-fix tests show the same in their diffs.

"fails" = red now, has to turn green; "passes" = today's output already is the specified one, and it must stay. An unmarked class is new.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SwitchingAndRestoringDirectiveBlankLineTests.BlankLineGoesInFrontOfSwitchingAndBehindRestoringDirectivesBetweenMembers` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.DirectivesOwnWordsDecideItsKind` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.CommentOrIfBelowSwitchingDirectiveGetsBlankLinesOnBothSidesOfTheDirective` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.RestoringDirectiveBehindEndIfStaysWithTheGroup` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.DirectiveBehindIfIsPlacedByItsKind` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.AuthorsBlankLineOnTheOtherSideDoesNotStandInForTheMissingOne` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.DirectivesNextToARegionGetTheirBlankLineAsElsewhere` | FMT-BLANK-026, FMT-BLANK-021, FMT-BLANK-013 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.FieldsOfOneGroupGetNoBlankLineAroundADirective` | FMT-BLANK-026, FMT-BLANK-022 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `SwitchingAndRestoringDirectiveBlankLineTests.InactiveDirectivesGetNoBlankLine` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `SwitchingAndRestoringDirectiveBlankLineTests.EveryDirectiveThatDoesNotRestoreIsASwitchingOne` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.RestoringDirectiveRestoresWhateverStandsBehindItsWords` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.AlternatingDirectivesAreSeparatedBehindEveryRestoringOne` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.CommentBehindTheCodeInFrontChangesNothing` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.CommentOnTheLineOfTheMemberChangesNothing` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.DelimitedCommentOnItsOwnLineBelowDirectiveGetsItsBlankLine` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.WholeGroupBelowDirectiveIsSeparatedFromIt` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.SeveralDirectivesBehindEndIfAreSeparatedByTheirKind` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.SwitchingDirectiveBetweenEndIfAndCommentGetsBlankLinesOnBothSides` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.AuthorsBlankLineBehindEndIfIsKeptAndTheRestoringDirectiveGetsItsOwn` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.DirectiveBehindElseIsPlacedAsBehindIf` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.DirectiveAloneInAnActiveGroupGetsNoBlankLineInsideTheGroup` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `SwitchingAndRestoringDirectiveBlankLineTests.DirectivesInsideAndBehindARegionArePlacedByTheirKind` | FMT-BLANK-026, FMT-BLANK-021, FMT-BLANK-013 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `SwitchingAndRestoringDirectiveBlankLineTests.FieldsOfTwoGroupsAreSeparatedNextToADirective` | FMT-BLANK-026, FMT-BLANK-021, FMT-BLANK-022 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.DeclarationBehindTopLevelStatementsIsSeparatedNextToADirective` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.AuthorsBlankLinesBetweenDirectivesAreKept` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchingAndRestoringDirectiveBlankLineTests.DirectivesNextToTheBracesOfATypeGetNoBlankLine` | FMT-BLANK-026 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `SwitchingAndRestoringDirectiveBlankLineTests.EnumMembersGetNoBlankLineAroundADirective` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `SwitchingAndRestoringDirectiveBlankLineTests.TypeBehindAFileAttributeListGetsNoBlankLineAroundADirective` | FMT-BLANK-026 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `DirectiveBelowCommentBlankLineTests.DirectiveBetweenCommentAndMemberGetsOnlyTheBlankLineAboveTheComment` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `DirectiveBelowCommentBlankLineTests.CommentKeepsEveryDirectiveBelowItTogether` | FMT-BLANK-026, FMT-BLANK-021, FMT-BLANK-013 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `DirectiveBelowCommentBlankLineTests.CommentKeepsDirectivesTogetherAcrossIfButNotAcrossEndIf` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `DirectiveBelowCommentBlankLineTests.CommentKeepsDirectivesTogetherBehindUsingBlockAndNamespaceHead` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `DirectiveBelowCommentBlankLineTests.CommentKeepsDirectivesTogetherInFrontOfSwitchSection` | FMT-BLANK-026, FMT-BLANK-025 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `DirectiveBelowCommentBlankLineTests.DelimitedCommentAboveDirectiveGetsTheOnlyBlankLine` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `DirectiveBelowCommentBlankLineTests.SeveralDirectivesBelowCommentStayTogetherInEveryOrder` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `DirectiveBelowCommentBlankLineTests.DirectiveBetweenTwoCommentsGetsTheBlankLineAboveTheSecondComment` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `DirectiveBelowCommentBlankLineTests.IfBelowRestoringDirectiveBelowCommentGetsItsBlankLine` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `DirectiveBelowCommentBlankLineTests.WholeGroupEndsWhatTheCommentKeepsTogether` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `DirectiveBelowCommentBlankLineTests.CommentKeepsDirectiveBehindElseWithTheMember` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `DirectiveBelowCommentBlankLineTests.AuthorsBlankLineBelowCommentDoesNotSeparateTheDirectiveFromIt` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.SwitchingDirectiveBehindUsingBlockAndRestoringOneBehindHeadArePlacedByTheirKind` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.RestoringDirectiveBehindUsingBlockAndSwitchingOneBehindHeadArePlacedByTheirKind` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.RestoringDirectiveNextToWholeGroupStaysWithTheGroup` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.DirectivesOnBothSidesOfGroupAtEndOfUsingBlockStayWithTheBlock` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.CommentBelowDirectiveNextToWholeGroupGetsNoBlankLine` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.DirectiveOnTheOuterSideOfWholeGroupIsPlacedAsElsewhere` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.ActiveGroupWithoutCodeBehindHeadStaysInOnePieceWithTheCode` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.RestoringDirectiveBehindEndIfWhoseIfStandsInFrontOfTheHeadGetsBlankLineBehindIt` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.DocumentationCommentBelowDirectiveBelowCommentBehindHeadGetsBlankLine` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.CommentBelowRestoringDirectiveBelowCommentBehindHeadGetsBlankLine` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.IfBelowDirectiveBelowCommentBehindHeadGetsBlankLine` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.CommentsAroundDirectiveBehindUsingBlockGetABlankLineEach` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.CommentOrIfBelowSwitchingDirectiveBehindHeaderGetsBlankLinesOnBothSides` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.RestoringDirectiveIsSeparatedFromSwitchingDirectiveBelowIt` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.SwitchingDirectiveStaysWithRestoringDirectiveBelowIt` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.CommentOrIfBelowRestoringDirectiveGetsTheOnlyBlankLine` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.IfBehindUsingBlockAndCommentBehindHeadBelowSwitchingDirectiveGetBlankLines` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.RestoringDirectiveBehindOpenIfGetsBlankLineBehindIt` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.SwitchingDirectiveBehindOpenIfStaysWithTheCode` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.AuthorsBlankLineOnTheOtherSideDoesNotStandInForTheMissingOne` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.SwitchingDirectiveBehindEndIfWhoseIfStandsInFrontOfTheHeadGetsBlankLineInFrontOfIt` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.CommentBelowRestoringDirectiveBehindGroupAtEndOfUsingBlockGetsTheOnlyBlankLine` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.RestoringDirectiveBetweenHeadAndWholeGroupGetsBlankLineBehindIt` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.IfOfWholeGroupBelowDirectiveBelowCommentBehindHeadGetsBlankLine` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `HeaderGapDirectiveBlankLineTests.DirectiveAndCommentBelowWholeGroupBelowCommentStayTogetherBehindHead` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.ActiveGroupWithoutCodeAtEndOfUsingBlockStaysInOnePiece` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.TwoWholeGroupsStayTogether` | FMT-BLANK-026, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `HeaderGapDirectiveBlankLineTests.DirectiveBetweenTwoWholeGroupsAtEndOfUsingBlockStaysWithTheBlock` | FMT-BLANK-026, FMT-BLANK-023 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | passes |
| `SwitchSectionDirectiveBlankLineTests.BlankLineGoesInFrontOfSwitchingAndBehindRestoringDirectivesBetweenSections` | FMT-BLANK-026, FMT-BLANK-025, FMT-BLANK-006 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchSectionDirectiveBlankLineTests.CommentsAndGroupsNextToDirectivesBetweenSectionsArePlacedAsBetweenMembers` | FMT-BLANK-026, FMT-BLANK-025 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `SwitchSectionDirectiveBlankLineTests.RestoringDirectiveIsSeparatedFromSwitchingDirectiveBetweenSections` | FMT-BLANK-026, FMT-BLANK-025 | `AssertRuleResult` (LF, CRLF, second pass, each phase alone) | fails |
| `BlankLinePhaseDirectiveGapCostTests.ManyDirectivesBelowOneCommentArePlacedAtLinearCost` | FMT-BLANK-026 / FC-046 | phase, time ratio of one large to many small files | passes |
| `RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests.FixWritesTheBlankLinesNextToDirectivesBetweenSwitchSectionsInTheLambdaBody` (new) | FMT-BLANK-026, FMT-BLANK-025 | `VerifyCodeFixWithEndOfLine` (LF, CRLF) | fails |
| `RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests.FixWritesTheBlankLineInFrontOfADirectiveBehindANestedTypeThatLosesItsSemicolon` (new) | FMT-BLANK-026, FMT-BLANK-021, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` (LF, CRLF) | fails |

Existing tests whose expected output changed (old name where renamed):

| Test | Old name | Requirement / failure class | Helper | Expected now |
|---|---|---|---|---|
| `MemberGapDirectiveBlankLineTests.SwitchingDirectiveDirectlyAboveCodeGetsTheBlankLineInFrontOfIt` | `DirectiveDirectlyAboveCodeLeavesTheGapAsWritten` | FMT-BLANK-026, FMT-BLANK-021, FMT-BLANK-023, FMT-BLANK-024 | `AssertRuleResult` | fails |
| `MemberGapDirectiveBlankLineTests.AuthorsBlankLinesAroundDirectiveDirectlyAboveMemberAreKept` | kept | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `MemberGapDirectiveBlankLineTests.SwitchingDirectiveFollowedByIfGetsBlankLinesOnBothSides` | `DirectiveFollowedByIfGetsBlankLineBehindIt` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `MemberGapDirectiveBlankLineTests.SwitchingDirectiveAboveGluedCommentGetsTheBlankLineInFrontOfIt` | `DirectiveAboveGluedCommentLeavesTheGapAsWritten` | FMT-BLANK-026, FMT-BLANK-021 | `AssertRuleResult` | fails |
| `MemberGapDirectiveBlankLineTests.SwitchingDirectiveDirectlyAboveSwitchSectionGetsTheBlankLineInFrontOfIt` | `DirectiveDirectlyAboveSwitchSectionLeavesTheGapAsWritten` | FMT-BLANK-026, FMT-BLANK-025 | `AssertRuleResult` | fails |
| `MemberGapDirectiveBlankLineTests.SwitchingDirectiveDirectlyBehindNamespaceHeadGetsTheBlankLineInFrontOfIt` | `DirectiveDirectlyBehindNamespaceHeadLeavesTheGapAsWritten` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` | fails |
| `MemberGapDirectiveBlankLineTests.NullableDirectiveDirectlyBehindNamespaceHeadGetsTheBlankLineInFrontOfIt` | `NullableDirectiveDirectlyBehindNamespaceHeadLeavesTheGapAsWritten` | FMT-BLANK-026, FMT-BLANK-024 | `AssertRuleResult` | fails |
| `HeaderElementLineStartTests.AttributeListBehindPragmaDirectiveStaysOnItsLine` | `AttributeListBehindPragmaDirectiveIsUnchanged` | FMT-BREAK-064, FMT-BLANK-023, FMT-BLANK-026 | `AssertRuleResult` | fails |
| `DeclarationClosingBraceSemicolonRemovalTests.PragmaBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes` | kept | FMT-STRUCT-031, FMT-BLANK-021, FMT-BLANK-026 | `AssertRuleResult` | fails |
| `DeclarationClosingBraceSemicolonRemovalTests.SpecificationExampleOfCodeOrCommentBehindTheSemicolonFollowingACommentOrDirective` | kept | FMT-STRUCT-031 | `AssertRuleResult` | fails |

In `MemberGapDirectiveBlankLineTests`, the summaries of the class and of `ConditionalGroupAboveDirectiveRunKeepsItsPlacement`, `ConditionalGroupAtEndOfUsingBlockBeforeTypeStaysWithTheBlock`, and `DirectiveRunAcrossRegionGetsBlankLineBehindEndIf` described the old rule and are reworded; their inputs and outputs are unchanged.

Three of these ten are not in `03-skeptic.md` by name or were only named by their requirement: the `HeaderElementLineStartTests` one (a file attribute list behind the using block is an element FMT-BLANK-023 names) and the two of `DeclarationClosingBraceSemicolonRemovalTests` (the example of FMT-STRUCT-031, and the same gap with a semicolon alone on its line).

### Search for further tests that pin the old output

Every raw string of every `.cs` file under `tests/` was read with a throwaway script that applies the rules of FMT-BLANK-026 to each gap with such a directive behind a line that ends in `}` or `;`; the rest — escaped strings and `DataRow` values with a directive, and templates with a hole for one — was listed with `rg` and read. Left unchanged, because the output does not change:

- gaps between statements, inside one member, between using directives, between accessors, behind an opening or in front of a closing brace, at the end of the file, and between two fields of one group (`RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests`, `RH2001...TriviaTests`, `RH8302...KeptBlankLineTests`, `OneLineClassBodyMembersFullPipelineTests`, and others);
- sources without a fix, such as the pragma pairs around a field in the RH7102 and RH7109 tests;
- `BlankLineBeforePragmaAtEndOfFileTests`: both gaps between members already hold the blank line on both sides;
- `ReihitsuFormatterNodeDirectiveLineEndTests`: the directives stand outside the formatted target, or at the end of the file;
- the CLI, Playground, Tooling, and Core tests: no such gap in a formatted output.

This is a reading of the sources, not a run against the new behavior; the validator's default run is the proof.

## Scenarios (bug fix)
_N/A_ (behavior change).

## Not covered, and why

- **Pinned already**, so no new test: the examples *a conditional group at the end of the using block*, *a whole conditional group whose code the build does not compile*, *switch sections*, and *behind the head* with a disabled using directive (the first tests of `MemberGapDirectiveBlankLineTests`); a switching directive behind a group at the end of the using block (`EndIfAboveDirectiveRunBehindUsingBlockGetsTheBlankLine`); `#warning` below a comment (`DirectiveBehindCommentStaysWithTheMember`); a statement or a switch section behind an unbraced `break` with a comment below the directive (`RequiredBlankLineBehindDirectiveTests`); a directive at the end of the file (`BlankLineBeforePragmaAtEndOfFileTests`).
- **`#error`**: a file with an active one has a syntax error and is not formatted (`FinalLineBreakTests.FileWithASyntaxErrorKeepsItsFinalLineBreaks`).
- **The other code fixes the change doc lists**: they reach the gap through `ReihitsuFormatter`, which the RH5205 test and the formatter tests cover; the spec author ran them (`02-spec-author.md`). Fix All is not involved: no fix changes.
- **Analyzer parity (FC-013)**: no rule reports these gaps, and the skeptic ran the ten rules that could over the new outputs without a report (`03-skeptic.md`).
- **Several kinds of members, namespaces with a body, extension blocks**: one fixture per gap, since the visitors that dispatch to the gap do not change (`03-skeptic.md`, *Matrix*).
- **Cost of many separation points in one gap**: the cost test covers many directives below one comment, where no blank line is inserted. A gap with thousands of alternating restoring and switching directives without a comment, where one is inserted at each, was not measured.
- **FC-031** (summaries in `BlankLineEditor` and `BlankLineMemberSpacingRewriter`) cannot be tested; it stays for the implementer and the auditor.
- **FC-006 to FC-009, FC-018, FC-022 to FC-030, FC-036, FC-038 to FC-045**: the change removes or rewrites no token, renames nothing, builds no node, changes no fix, and declares no shape unsupported.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveBlankLineTests|FullyQualifiedName~DirectiveBelowCommentBlankLineTests|FullyQualifiedName~HeaderElementLineStartTests|FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~BlankLinePhaseDirectiveGapCostTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5205StatementLambda|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineNestedTypeSemicolonTests"
```

Results on the unchanged production code: formatter 161 passed, 51 failed; analyzer 97 passed, 4 failed. `scripts/test.sh --project architecture`: 368 passed. `scripts/test.sh --project selfhosting --filter "Name~RH2111|Name~RH2008"`: 16 passed. The cost test measured ratios of 1.6 and 0.5 against a bound of 7. The one-second self-hosting entry in the timing log is a `--no-build` call without a build to run and holds no result.

## Follow-up candidates

_None._
