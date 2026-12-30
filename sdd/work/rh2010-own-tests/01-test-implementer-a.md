Role: test implementer (slice A, `tests/Reihitsu.Formatter.Test/Regression/`)
Commit: 6e94cd50
Verdict: tests written

## Tests

Paths are relative to `tests/Reihitsu.Formatter.Test/Regression/`. The requirement column lists the tags of the split methods.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `Cleanup/DirectiveLineEndWhitespaceTests.cs`, 3 methods split into 7 | FMT-CLEAN-004, FMT-CLEAN-011, FMT-CLEAN-013 | unchanged; private `AssertWhitespaceBehindAPragmaInAClassIsRemoved`, `AssertWhitespaceBehindADirectiveInFrontOfAClassIsRemoved`, `AssertWhitespaceBehindAnInactiveDirectiveIsRemoved` holds the shared body | green |
| `Cleanup/FinalLineBreakTests.cs`, 2 methods split into 7 | FMT-CLEAN-005, FMT-CLEAN-006, FMT-CLEAN-007, FMT-PIPE-004 | unchanged; private `AssertFileEndsWith` holds the shared body | green |
| `DocumentationComments/DocumentationCommentThatDocumentsADeclarationTests.cs`, 1 methods split into 2 | FMT-BLANK-012, FMT-DOC-001 | unchanged; private `AssertCommentBehindAFieldStartsItsOwnLine` holds the shared body | green |
| `FullPipeline/KeptDirectiveLineTests.cs`, 1 methods split into 2 | FMT-PIPE-044, FMT-TAB-001, FMT-TAB-002 | unchanged; private `AssertInactiveDirectivesStayAsWritten` holds the shared body | green |
| `LineBreaks/ArgumentListClosingParenthesisJoinTests.cs`, 1 methods split into 2 | FMT-BREAK-059 | unchanged | green |
| `LineBreaks/ArrayInitializerBraceInListElementTests.cs`, 1 methods split into 3 | FMT-BREAK-046, FMT-BREAK-063 | unchanged | green |
| `LineBreaks/CodeBehindEmptyStatementTests.cs`, 1 methods split into 3 | FMT-BREAK-006 | unchanged | green |
| `LineBreaks/ConstructInsideListElementJoinTests.cs`, 3 methods split into 8 | FMT-BREAK-001, FMT-BREAK-015 | unchanged | green |
| `LineBreaks/ContinuationJoinTests.cs`, 1 methods split into 4 | FMT-BREAK-041 | unchanged | green |
| `LineBreaks/ForHeaderLayoutTests.cs`, 2 methods split into 4 | FMT-BLANK-019, FMT-BREAK-001, FMT-BREAK-012, FMT-BREAK-017, FMT-BREAK-018, FMT-BREAK-022, FMT-BREAK-041, FMT-BREAK-051, FMT-BREAK-056, FMT-BREAK-099, FMT-INDENT-042, SHARED-CHAIN-005 | unchanged | green |
| `LineBreaks/ForHeaderStackedConstructTests.cs`, 1 methods split into 4 | FMT-BREAK-099 | unchanged; private `AssertLaidOutInConditionAndIncrementor` holds the shared body | green |
| `LineBreaks/FunctionPointerAndArrayBracketJoinTests.cs`, 2 methods split into 5 | FMT-BREAK-102 | unchanged | green |
| `LineBreaks/LambdaArrowJoinTests.cs`, 1 methods split into 3 | FMT-BREAK-041 | unchanged | green |
| `LineBreaks/OrderByClauseLayoutTests.cs`, 3 methods split into 8 | FMT-BREAK-063, FMT-BREAK-075, FMT-BREAK-104, FMT-INDENT-034, FMT-INDENT-041 | unchanged | green |
| `LineBreaks/QueryClauseKeywordJoinTests.cs`, 1 methods split into 3 | FMT-BREAK-048 | unchanged | green |
| `LineBreaks/QueryClausePositionTests.cs`, 2 methods split into 10 | FMT-BREAK-104, FMT-INDENT-035 | unchanged | green |
| `LineBreaks/QueryInInterpolatedStringTests.cs`, 1 methods split into 2 | FMT-BREAK-106 | unchanged | green |
| `LineBreaks/QueryInJoinedConstructTests.cs`, 1 methods split into 2 | FMT-BREAK-100, FMT-BREAK-104, FMT-BREAK-105 | unchanged | green |
| `LineBreaks/StatementSemicolonJoinTests.cs`, 1 methods split into 2 | FMT-BREAK-051 | unchanged | green |
| `LineBreaks/TupleLayoutTests.cs`, 2 methods split into 5 | FMT-BLANK-019, FMT-BREAK-012, FMT-BREAK-017, FMT-BREAK-018, FMT-BREAK-022, FMT-BREAK-041, FMT-BREAK-077, FMT-BREAK-100, SHARED-CHAIN-005 | unchanged | green |
| `LineBreaks/TupleTypeLayoutTests.cs`, 3 methods split into 7 | FMT-BLANK-019, FMT-BREAK-001, FMT-BREAK-100, FMT-INDENT-012 | unchanged | green |
| `LineBreaks/TypePartJoinTests.cs`, 1 methods split into 7 | FMT-BREAK-076 | unchanged | green |
| `LineBreaks/UsingAliasEqualsJoinTests.cs`, 1 methods split into 2 | FMT-BREAK-016 | unchanged | green |
| `LineBreaks/WrapByWidthConstructTests.cs`, 1 methods split into 2 | FMT-BREAK-083 | unchanged | green |
| `LineBreaks/WrapByWidthIndexTests.cs`, 2 methods split into 6 | FMT-BREAK-101 | unchanged | green |
| `LineBreaks/WrapByWidthListTests.cs`, 1 methods split into 2 | FMT-BREAK-022, FMT-BREAK-093 | unchanged | green |
| `LineBreaks/WrapByWidthOperatorTests.cs`, 4 methods split into 9 | FMT-BREAK-017, FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-089, FMT-BREAK-090 | unchanged | green |
| `LineBreaks/WrapByWidthOuterConstructTests.cs`, 3 methods split into 6 | FMT-BREAK-079, FMT-BREAK-080, FMT-BREAK-094 | unchanged | green |
| `LineBreaks/WrappedDeclarationAccessorListLayoutTests.cs`, 1 methods split into 2 | FMT-UNSUP-017 | unchanged | green |
| `Spacing/ArgumentListSpacingTests.cs`, 1 methods split into 2 | FMT-SPACE-034 | unchanged | green |
| `Spacing/OpeningBracketCommentSpacingTests.cs`, 4 methods split into 11 | FMT-SPACE-045 | unchanged | green |
| `Spacing/OpeningBracketSpacingTests.cs`, 3 methods split into 13 | FMT-SPACE-043 | unchanged | green |
| `Spacing/QueryKeywordSpacingTests.cs`, 3 methods split into 6 | FMT-BREAK-048, FMT-SPACE-030 | unchanged | green |
| `Spacing/RangeOperatorSpacingTests.cs`, 1 methods split into 2 | FMT-SPACE-040 | unchanged | green |
| `Spacing/SpreadAndSliceSpacingTests.cs`, 2 methods split into 7 | FMT-SPACE-044 | unchanged | green |
| `Spacing/VerbatimIdentifierKeywordSpacingTests.cs`, 1 methods split into 2 | FMT-SPACE-031 | unchanged | green |
| `Structural/DeclarationClosingBraceSemicolonDirectiveInsideTests.cs`, 1 methods split into 2 | FMT-STRUCT-031 | unchanged | green |
| `Structural/ExpressionBodyArrowCommentTests.cs`, 1 methods split into 3 | FMT-UNSUP-013 | unchanged | green |
| `Structural/ExpressionBodyDirectiveGuardTests.cs`, 1 methods split into 2 | FMT-UNSUP-012 | unchanged; private `AssertDirectiveBehindTheArrowIsUnsupported` holds the shared body | green |
| `UsingDirectives/UsingDirectiveDocumentationCommentTests.cs`, 1 methods split into 3 | FMT-SPACE-046, FMT-USING-006 | unchanged; private `AssertCommentsBehindADirectiveMove` holds the shared body | green |

Every method was split by the behavior its cases cover; no list needed `[DynamicData]`. A part keeps every tag of its original, except the following, whose cases do not reach the requirement; another part of the same original carries each of them:

| Part | Tags not carried |
|---|---|
| `AuthoredLineBreaksBetweenThePartsOfAHeaderThatFitsAreJoined` | FMT-BREAK-012, FMT-BREAK-018, FMT-BREAK-022, SHARED-CHAIN-005 |
| `AuthoredLineBreaksInsideAPartOfAHeaderThatFitsAreJoined` | FMT-BREAK-041, FMT-BREAK-051, FMT-BREAK-056, FMT-BLANK-019 |
| `HeaderWithAConstructOverSeveralLinesGetsOnePartPerLine` | FMT-BREAK-001 |
| `OrderingWithAWrappedExpressionWrapsTheClause` | FMT-INDENT-034 |
| `OrderingThatThePhaseBreaksWrapsTheClause` | FMT-INDENT-034 |
| `OrderingWithANestedQueryWrapsTheClause` | FMT-INDENT-034 |
| `AuthoredLineBreaksOfATupleAreJoined` | FMT-BREAK-012, FMT-BREAK-017, FMT-BREAK-018, FMT-BREAK-022, SHARED-CHAIN-005 |
| `AuthoredLineBreaksOfADeconstructionAreJoined` | FMT-BREAK-012, FMT-BREAK-017, FMT-BREAK-018, FMT-BREAK-022, SHARED-CHAIN-005 |
| `AuthoredLineBreaksInsideAnElementOfATupleAreJoined` | FMT-BLANK-019 |
| `GapInsideTheTypeOfATupleElementIsJoined` | FMT-BLANK-019 |
| `ConstructWithoutABreakPointKeepsNoOtherOnItsLine` | FMT-BREAK-094 |

## Counts

| Measure | Before | After |
|---|---|---|
| Methods above 10 data rows in the directory (Roslyn parser) | 67 in 40 files | 0 |
| Test methods in the directory | 5710 | 5825 |
| Data rows in the directory | 2691 | 2691 |
| Executed tests in the 40 changed classes (`test.sh`, all passed) | 2202 | 2202 |

Case set: a throwaway Roslyn program outside the repository listed, for every test in the directory, the file, the complete `[DataRow]` text with its display name, the parameter list, the attributes other than `[DataRow]` and `[Requirement]`, and the tokens of the body, following a body that only forwards its parameters to a private helper into that helper. The sorted lists of the base and of this commit are byte-identical (7978 lines).

## Scenarios (bug fix)

_Not applicable: refactoring of existing tests._

## Not covered, and why

No reproduction and no matrix: no behavior changes.

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~.<class>.|..."` over the 40 classes: 2202 passed
- `scripts/test.sh --project architecture`: 368 passed
- `scripts/build.sh` (Release): 0 warnings, 0 errors

## Follow-up candidates

_None._
