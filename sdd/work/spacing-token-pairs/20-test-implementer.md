Role: test implementer
Commit: 6527e7f9aee7f8afce38b57e159d8d4b1ff4f5d6
Verdict: tests written

Repair round 3, the failure of `19-validator.md`: 13 test methods with more than 10 data rows (RH2010). Each is split by what its rows cover, as commit 27e63c0 did. No suppression, exemption, or configuration change; production code is untouched. The prompt carried no intended fix beyond the finding.

## Tests
Every new method keeps the parameters, the body, and every requirement tag of the method it comes from. Helper and expected result are unchanged; all are green, as existing behavior must be.

| Former method | New methods (rows) | Requirement / failure class |
|---|---|---|
| RH6006 `SpaceInFrontOfEveryArgumentListIsReportedAndDeleted` (17) | `SpaceInFrontOfAnInvocationArgumentListIsReportedAndDeleted` (8), `SpaceInFrontOfAConstructorArgumentListIsReportedAndDeleted` (7), `SpaceInFrontOfAnAttributeArgumentListIsReportedAndDeleted` (2) | RH6006-002, RH6006-003, RH6006-004 |
| RH6006 `SpaceInFrontOfEveryParameterListIsReportedAndDeleted` (23) | `SpaceInFrontOfAMethodOrFunctionParameterListIsReportedAndDeleted` (8), `SpaceInFrontOfAnOperatorParameterListIsReportedAndDeleted` (5), `SpaceInFrontOfATypeParenthesisIsReportedAndDeleted` (9), `SpaceInFrontOfAConstructorConstraintParenthesisIsReportedAndDeleted` (1) | RH6006-002, RH6006-003, RH6006-004 |
| RH6006 `SpaceInFrontOfAParenthesisOutsideTheListsIsNotReported` (16) | `SpaceInFrontOfAnOperandOrAStatementHeaderIsNotReported` (7), `SpaceInFrontOfAPatternOrAGuardIsNotReported` (3), `SpaceInFrontOfATupleTypeADesignationOrALambdaParameterListIsNotReported` (6) | RH6006-006 |
| RH6007 `SpaceInFrontOfEveryAttachedBracketIsReportedAndDeleted` (24) | `SpaceInFrontOfAnElementAccessBracketIsReportedAndDeleted` (8), `SpaceInFrontOfAnArrayTypeBracketIsReportedAndDeleted` (8), `SpaceInFrontOfAnArrayCreationBracketIsReportedAndDeleted` (4), `SpaceInFrontOfADeclarationOrCallingConventionBracketIsReportedAndDeleted` (4) | RH6007-002, RH6007-003, RH6007-004 |
| RH6009 `BraceGluedToTheTokenBehindItIsReportedAndFixed` (34) | `GluedBraceOfATypeOrNamespaceBodyIsReportedAndFixed` (7), `GluedBraceOfAMemberOrFunctionBodyIsReportedAndFixed` (7), `GluedBraceOfAStatementIsReportedAndFixed` (5), `GluedBraceOfAnInitializerIsReportedAndFixed` (8), `GluedBraceOfASwitchExpressionOrAPropertyPatternIsReportedAndFixed` (2), `BraceGluedToATokenThatIsNoWordIsReportedAndFixed` (5) | RH6009-003, RH6009-004, RH6009-005 |
| RH6026 `KeywordGluedToTheTokenInFrontOfItIsReportedAndFixed` (19) | `GluedSwitchIsReportedAndFixed` (10), `GluedWithIsReportedAndFixed` (3), `GluedWhenIsReportedAndFixed` (6) | RH6026-001, RH6026-003, RH6026-004 |
| RH6026 `KeywordBehindTwoSpacesIsReportedAndFixed` (22) | `SwitchTwoSpacesBehindAnIdentifierOrALiteralIsReportedAndFixed` (4), `SwitchTwoSpacesBehindPunctuationIsReportedAndFixed` (8), `WithBehindTwoSpacesIsReportedAndFixed` (4), `WhenBehindTwoSpacesIsReportedAndFixed` (6) | RH6026-001, RH6026-003, RH6026-004 |
| RH6027 `WhitespaceNextToEveryBoundIsReportedAndDeleted` (13) | `WhitespaceNextToEveryKindOfBoundIsReportedAndDeleted` (7), `WhitespaceInARangeIsReportedAndDeletedWhereverTheRangeStands` (6) | RH6027-001, RH6027-003, RH6027-004 |
| `SpacingNextToCommentsTests.VerifyGapWithACommentInFrontOfAParenthesisBracketOrBraceIsNotReported` (18) | `VerifyGapWithACommentInFrontOfAParenthesisOrSquareBracketIsNotReported` (10), `VerifyGapWithACommentInFrontOfABraceOrAngleBracketIsNotReported` (8) | SHARED-SPACING-001 |
| `SpacingNextToCommentsTests.VerifyGapWithACommentInFrontOfAPunctuationOrOperatorTokenIsNotReported` (12) | `VerifyGapWithACommentInFrontOfACommaSemicolonOrColonIsNotReported` (5), `VerifyGapWithACommentInFrontOfAnOperatorOrNullableMarkIsNotReported` (7) | SHARED-SPACING-001 |
| `SpacingNextToCommentsTests.VerifySideInFrontOfTheTokenIsReportedWhenACommentIsBehindIt` (13) | `VerifySideInFrontOfPunctuationIsReportedWhenACommentIsBehindIt` (7), `VerifySideInFrontOfAMemberAccessOrRangeOperatorIsReportedWhenACommentIsBehindIt` (6) | SHARED-SPACING-002 |
| `SpacingNextToCommentsTests.VerifySideBehindTheTokenIsReportedWhenACommentIsInFrontOfIt` (14) | `VerifySideBehindPunctuationIsReportedWhenACommentIsInFrontOfIt` (8), `VerifySideBehindAMemberAccessOrRangeOperatorIsReportedWhenACommentIsInFrontOfIt` (6) | SHARED-SPACING-002 |
| `OpeningBraceSpacingTests.BraceOfEveryConstructInAOneLineInterpolationIsSpaced` (14) | `BraceOfABlockOrStatementInAOneLineInterpolationIsSpaced` (8), `BraceOfAnExpressionInAOneLineInterpolationIsSpaced` (2), `BraceInAOneLineInterpolationIsSpacedWhateverStandsBehindIt` (4) | FMT-SPACE-037 |

In the five rule classes, the former body, where it rewrites the markers, moved into a private static helper (two in RH6026) that the new methods call.

**No case was lost.** A script compared each changed class at `cf36bc1` and in the tree as a multiset of cases. A case is the full text of its `[DataRow]`, display name included, with the sorted requirement tags, the parameter list, and the body that runs it (helpers inlined); a method without rows is one case. The multisets are identical in all seven classes. The passed counts include inherited tests.

| Class | Cases before / after | Most rows on a method before / after | Passed before / after |
|---|---|---|---|
| `RH6006OpeningParenthesisMustBeSpacedCorrectlyAnalyzerTests` | 89 / 89 | 23 / 9 | 91 / 91 |
| `RH6007OpeningSquareBracketsMustBeSpacedCorrectlyAnalyzerTests` | 57 / 57 | 24 / 10 | 59 / 59 |
| `RH6009OpeningBracesMustBeSpacedCorrectlyAnalyzerTests` | 71 / 71 | 34 / 9 | 73 / 73 |
| `RH6026KeywordsMustBePrecededBySpaceAnalyzerTests` | 68 / 68 | 22 / 10 | 70 / 70 |
| `RH6027RangeOperatorsMustBeSpacedCorrectlyAnalyzerTests` | 44 / 44 | 13 / 7 | 46 / 46 |
| `SpacingNextToCommentsTests` | 95 / 95 | 18 / 10 | 95 / 95 |
| `OpeningBraceSpacingTests` | 44 / 44 | 14 / 8 | 44 / 44 |

No run had a failed or skipped test.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
No new test: the repair changes no behavior. Handovers 05 to 19 name the former methods; the table above maps them.

## Commands
After `scripts/build.sh` (Release, 0 warnings, 0 errors), each with `--no-build`:

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~<class>"` for the six analyzer classes: counts above
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~OpeningBraceSpacingTests"`: 44 passed
- `scripts/test.sh --project selfhosting --filter "Name~AnalyzerReportsNoViolationsOnOwnSourceCode"`: 368 passed, 0 failed, 0 skipped; every analyzer row, RH2010, RH2008, and RH2111 included
- `scripts/test.sh --project architecture`: 375 passed, 0 failed

A first build failed on S2325 (the helpers were not static), and the test runs that followed it used the previous binaries; they are discarded, and the counts above come from the runs after the successful build.

`scripts/format.sh` changed none of the seven files. The other self-hosting rows (formatter, `.editorconfig`) were not run.

## Follow-up candidates
_None._
