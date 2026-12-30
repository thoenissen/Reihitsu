Role: test implementer (slice C: `tests/Reihitsu.Formatter.Test/`, except `Regression/`)
Commit: b426785f81b82a21f53532eabd49ff660448a1fa
Verdict: tests written (refactoring of existing tests; no reproduction, no matrix)

## Counts

| Count | Before | After |
|---|---|---|
| Methods with more than 10 `[DataRow]` attributes (parser count) | 64, in 32 files | 0 |
| Executed tests in the 32 changed classes | 4167 passed | 4167 passed |
| `[DataRow]` attributes in the slice | 2698 | 2687, the 11 others are now a data source |

Proof that the cases are unchanged: a throwaway script compared, against the base commit, the multiset of (class, `[DataRow]` text with display name, parameter list, method body with an extracted helper inlined). The only difference is the 11 rows of `DocumentationInlineElementTests` that moved to `[DynamicData]`. The multiset of (class, arguments or display name, outcome) from the two test result files is identical, those 11 cases included.

## Tests

All files are below `tests/Reihitsu.Formatter.Test/Unit/`. A split is by behavior, and each part's name and summary say which.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `StructuralTransforms/AttributeListStructuralTransformTests.cs`: 21 rows in 3 methods | FMT-STRUCT-028 | unchanged | pass |
| `DocumentationComments/DocumentationInlineElementTests.cs`: 1 method, 11 rows, now `[DynamicData(nameof(InlineElementNames))]` | FMT-DOC-017 | unchanged | pass |
| `Indentation/LayoutContributorOwnershipTests.cs`: 12 rows in 3 methods | none | unchanged | pass |
| `LineBreaks/LineBreakResidueWhitespaceTests.cs`: 14 rows in 3 methods | FMT-BREAK-029 | unchanged | pass |
| `LineBreaks/ListElementInteriorJoinOwnershipTests.cs`: 12 rows in 2 methods | FMT-BREAK-015, FMT-BREAK-041 | unchanged | pass |
| `Pipeline/PhaseStabilityCheckTests.cs`: 11 rows in 3 methods | FMT-PIPE-027 | unchanged | pass |
| `Pipeline/PhaseTreeRoundTripTests.cs`: 11 rows in 2 methods | FMT-PIPE-021, FMT-USING-010 | unchanged | pass |
| `ReihitsuFormatterGeneratedMarkerTests.cs`: 12 rows in 2 methods | FMT-PIPE-006, SHARED-GEN-002 | unchanged | pass |
| `ReihitsuFormatterHiddenCodeTests.cs`: 12 rows in 3 methods | FMT-PIPE-033 | unchanged | pass |
| `ReihitsuFormatterNodeJoinedConstructTests.cs`: 19 rows in 2 methods | FMT-BREAK-099, FMT-BREAK-100, FMT-PIPE-024 | unchanged | pass |
| `ReihitsuFormatterSplitsFieldDeclarationTests.cs`: 44 rows in 7 methods | FMT-PIPE-031 | unchanged | pass |
| `Precheck/UnsupportedAccessorListGapCommentTests.cs`: 12 rows in 2 methods | FMT-UNSUP-025 | unchanged | pass |
| `Precheck/UnsupportedAssignmentCommentTests.cs`: 16 rows in 3 methods; 22 rows in 4 methods; 18 rows in 3 methods | FMT-UNSUP-020 | unchanged | pass |
| `Precheck/UnsupportedAttachedPartCommentTests.cs`: 11 rows in 2 methods; 13 rows in 2 methods; 14 rows in 2 methods; 13 rows in 2 methods; 12 rows in 3 methods | FMT-UNSUP-005, FMT-UNSUP-014 | unchanged | pass |
| `Precheck/UnsupportedBinaryOperatorCommentTests.cs`: 22 rows in 3 methods; 12 rows in 2 methods; 14 rows in 2 methods; 13 rows in 2 methods | FMT-UNSUP-005, FMT-UNSUP-011 | unchanged | pass |
| `Precheck/UnsupportedCommentClosingLineCodeTests.cs`: 31 rows in 5 methods; 20 rows in 3 methods; 12 rows in 2 methods | FMT-UNSUP-026 | unchanged | pass |
| `Precheck/UnsupportedDeclarationHeadCommentTests.cs`: 14 rows in 2 methods; 13 rows in 2 methods; 12 rows in 2 methods; 13 rows in 3 methods | FMT-UNSUP-017 | unchanged | pass |
| `Precheck/UnsupportedDeclarationKeywordAndDesignationCommentTests.cs`: 14 rows in 2 methods; 13 rows in 2 methods | FMT-UNSUP-017 | unchanged | pass |
| `Precheck/UnsupportedDeclarationTypeCommentTests.cs`: 15 rows in 3 methods; 13 rows in 3 methods | FMT-UNSUP-024 | unchanged | pass |
| `Precheck/UnsupportedExpressionBodyArrowCommentTests.cs`: 24 rows in 4 methods; 11 rows in 2 methods; 12 rows in 2 methods | FMT-UNSUP-012 | unchanged | pass |
| `Precheck/UnsupportedExpressionBodyArrowLeadingCommentTests.cs`: 27 rows in 4 methods; 15 rows in 2 methods; 14 rows in 2 methods; 11 rows in 2 methods; 20 rows in 3 methods | FMT-UNSUP-005, FMT-UNSUP-013 | unchanged | pass |
| `Precheck/UnsupportedFieldDeclarationDirectiveTests.cs`: 16 rows in 3 methods | FMT-UNSUP-010 | unchanged | pass |
| `Precheck/UnsupportedJoinedGapCommentTests.cs`: 37 rows in 6 methods; 14 rows in 3 methods; 15 rows in 3 methods | FMT-UNSUP-017 | unchanged | pass |
| `Precheck/UnsupportedLambdaArrowLeadingCommentTests.cs`: 20 rows in 4 methods | FMT-UNSUP-017 | unchanged | pass |
| `Precheck/UnsupportedLinkDotNameCommentTests.cs`: 20 rows in 4 methods; 14 rows in 2 methods; 13 rows in 2 methods | FMT-UNSUP-005, FMT-UNSUP-016 | unchanged | pass |
| `Precheck/UnsupportedLinkOperatorCommentTests.cs`: 13 rows in 2 methods; 15 rows in 2 methods; 12 rows in 2 methods | FMT-UNSUP-005, FMT-UNSUP-015 | unchanged | pass |
| `Precheck/UnsupportedListSeparatorCommentTests.cs`: 31 rows in 6 methods; 11 rows in 2 methods | FMT-UNSUP-009 | unchanged | pass |
| `Precheck/UnsupportedOmittedTypeArgumentCommentTests.cs`: 11 rows in 2 methods | FMT-UNSUP-018 | unchanged | pass |
| `Precheck/UnsupportedRegionInsideMemberTests.cs`: 30 rows in 4 methods; 14 rows in 2 methods | FMT-UNSUP-023 | unchanged | pass |
| `Precheck/UnsupportedTokenAloneGapCommentTests.cs`: 13 rows in 4 methods; 11 rows in 2 methods | FMT-UNSUP-017 | unchanged | pass |
| `Precheck/UnsupportedTypePartCommentTests.cs`: 16 rows in 2 methods | FMT-UNSUP-017 | unchanged | pass |
| `Precheck/UnsupportedUnownedGapCommentTests.cs`: 14 rows in 3 methods; 12 rows in 3 methods | FMT-UNSUP-017 | unchanged | pass |

- Tags: each part keeps its method's tags, with two exceptions. The part of `ReihitsuFormatterNodeJoinedConstructTests` for `for` headers without a tuple (9 cases) no longer carries FMT-BREAK-100, the tuple requirement. The part of `PhaseTreeRoundTripTests` for comments above members (3 cases) no longer carries FMT-USING-010, a using-directive requirement. The sibling parts carry both.
- Where a method body had several statements, the parts share a private helper with that body unchanged, because S4144 rejects identical method bodies.
- The summaries of `CommentInFrontOfAParenthesis...` and `CommentInFrontOfAQuestionMark...` in `UnsupportedAttachedPartCommentTests` list only the constructs that have a row, while the old summary also named constructs that never had one.

## Not covered, and why

No new case: the slice changes how existing cases are grouped, not what they check. RH2010 itself was not switched on in this worktree; the `.editorconfig` change belongs to the implementer.

## Commands

- `scripts/test.sh --project formatter --filter "FullyQualifiedName~.<class>.|..."` over the 32 classes: 4167 passed
- `scripts/test.sh --project architecture`: passed
- `scripts/build.sh`: Release, 0 warnings, 0 errors

## Follow-up candidates

_None._
