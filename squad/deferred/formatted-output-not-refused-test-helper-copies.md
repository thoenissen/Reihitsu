# Thirteen precheck test classes hold private copies of `AssertFormattedOutputIsNotRefused`

| | |
|---|---|
| Kind | cleanup |
| Component | formatter test project, precheck tests |

## Input

The private method `AssertFormattedOutputIsNotRefused`, which formats an input under every line ending, expects no refusal, and expects the output to be stable and not refused in a second pass, in `tests/Reihitsu.Formatter.Test/Unit/Precheck/`:

- `UnsupportedAccessorListGapCommentTests.cs`
- `UnsupportedAssignmentCommentTests.cs`
- `UnsupportedAttachedPartCommentTests.cs`
- `UnsupportedBinaryOperatorCommentTests.cs`
- `UnsupportedDeclarationHeadCommentTests.cs`
- `UnsupportedDeclarationKeywordAndDesignationCommentTests.cs`
- `UnsupportedDeclarationTypeCommentTests.cs`
- `UnsupportedExpressionBodyArrowLeadingCommentTests.cs`
- `UnsupportedJoinedGapCommentTests.cs`
- `UnsupportedLinkDotNameCommentTests.cs`
- `UnsupportedLinkOperatorCommentTests.cs`
- `UnsupportedTokenAloneGapCommentTests.cs`
- `UnsupportedUnownedGapCommentTests.cs`

## Output today

The copies come in two variants, checked by comparing their text. The five in the tests of the attached part, the binary operator, the expression body arrow, the link dot, and the link operator take the parse options as a parameter and are textually equal. The other eight parse with the default options and are textually equal; apart from the parse options they do the same.

## Sightings

| Date | Run | Pull request |
|---|---|---|
| 2026-12-31 | rh2010-own-tests | #2560 |
