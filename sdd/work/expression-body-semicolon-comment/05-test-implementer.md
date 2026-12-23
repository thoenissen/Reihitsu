Role: test implementer
Commit: 7b1b76c
Verdict: tests written

No production path is touched. Every test passes on the tree as it is, so none was seen failing against a changed behavior.

## Tests

`Formatter.Test` rows without another class name are in the new class `Regression/Structural/ExpressionBodySemicolonCommentTests`. `AssertRuleResult` compares the exact document output under LF and CRLF, with a second pass.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentsBehindTheSemicolonFollowTheCreatedClosingBrace` (spec example) | FMT-STRUCT-006, FMT-PIPE-013 | `AssertRuleResult` | pass |
| `DelimitedDocumentationCommentsBehindTheSemicolonArePlacedByTheTokenBehindThem` (spec example) | FMT-STRUCT-006, FMT-DOC-001, FMT-DOC-003 | `AssertRuleResult` | pass |
| `SingleLineDocumentationCommentsBehindTheSemicolonArePlacedByTheTokenBehindThem` | FMT-STRUCT-006, FMT-DOC-001, FMT-DOC-003 | `AssertRuleResult` | pass |
| `GapsInFrontOfTheCommentsBehindTheSemicolonStayAsWritten` (spec example) | FMT-STRUCT-006, FMT-STRUCT-026 | `AssertRuleResult` | pass |
| `CommentBehindTheSemicolonOfEveryConvertedMemberFollowsTheCreatedClosingBrace` (constructor, static constructor, constructor with `: this()`, finalizer, operator, conversion operator, `throw`) | FMT-STRUCT-006; FC-025 | `AssertRuleResult` | pass |
| `EveryFormOfCommentBehindTheSemicolonFollowsTheCreatedClosingBrace` (`/**/ /***/`, `////`, two lines, two lines with `// c`, tab) | FMT-STRUCT-006; FC-021 | `AssertRuleResult` | pass |
| `CommentsBehindTheSemicolonOfLocalFunctionsFollowTheCreatedClosingBrace` (`// a`; `/* b */` with a statement behind it) | FMT-STRUCT-006; FC-025, FC-021 | `AssertRuleResult` | pass |
| `CommentInFrontOfTheClosingBraceOfTheTypeFollowsTheCreatedClosingBrace` | FMT-STRUCT-006 | `AssertRuleResult` | pass |
| `CommentBehindTheSemicolonLeavesTheStatementThatTakesTheDirectiveInFrontOfIt` (`#pragma`; `#if` group) | FMT-STRUCT-006, FMT-STRUCT-007; FC-003, FC-005 | `AssertRuleResult` | pass |
| `CommentBehindTheSemicolonOfAMethodThatKeepsItsExpressionBodyStays` | FMT-STRUCT-006, FMT-STRUCT-007; FC-003 | `AssertRuleResult` | pass |
| `CommentsBehindTheSemicolonOfMembersTheFormatterDoesNotConvertStay` (indexer, accessors, lambda in a field) | FMT-STRUCT-006; FC-003 | `AssertRuleResult` | pass |
| `CommentBehindALocalFunctionInABracedSwitchSectionStaysInsideTheSection` | FMT-STRUCT-006, FMT-PIPE-013 | `AssertRuleResult` | pass |
| `RH3202…AnalyzerTests.VerifyCommentTrailingTheSemicolonFollowsTheCreatedClosingBrace` (spec example), LF and CRLF | SHARED-BODY-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH3203…AnalyzerTests.VerifyCommentTrailingTheSemicolonFollowsTheCreatedClosingBrace`, LF and CRLF | SHARED-BODY-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `VerifyCommentTrailingTheSemicolonSurvivesFix` of RH3205, RH3206, RH3207, RH3208: existing, only the tag is new | SHARED-BODY-003 | `Verify` | pass |

In the first run two new tests failed, both on layout next to the subject of the test. The fixtures were wrong, not the specs, and the expected place of every comment behind a `;` stayed the same:

| Fixture | Requirement it had missed | Correction |
|---|---|---|
| `/// <summary>About Last</summary>` on one line | FMT-DOC-008: a summary spans three lines | `/// <inheritdoc/>`, as in the example of FMT-DOC-001 |
| A blank line between two adjacent fields | FMT-BLANK-022: such a blank line is removed | one field only |

## Scenarios (bug fix)

_N/A: tests lane._

## Not covered, and why

- Phase-level carry of the trailing trivia: pinned by `StructuralTransformSeparatorTests.CreatedCloseBraceOfAConvertedBodyTakesTheSemicolonsTrailingTrivia`.
- Node-level entry point (FC-028): pinned by `ReihitsuFormatterNodeTrailingLineEndTests.WhitespaceBehindADelimitedCommentBehindAConvertedMethodIsRemoved`.
- A comment in front of the `;`: refused under FMT-UNSUP-017 and pinned by the precheck tests.
- The accessor instance of the FMT-STRUCT-026 bullet, final output with one space: pinned in `ExpressionBodiedAccessorTests` (`} /* note */` becomes `; /* note */`). An accessor with several spaces in that gap has no test; the run changes no code there, and the spec names no example.
- Fix All, and a member or statement behind the comment on its line, in the fixes: pinned by `RH3202…SharedLineTests`, `RH3203…FixAllOfTwoConstructorsOnOneLineAcrossACommentEqualsTheSingleFixesInOneIteration`, and the RH3208 tests that `01-spec-author.md` lists.
- Partial, explicit interface, interface default, and extension methods, further operators, constructors with `: base()`: the six transforms build the block only through `ExpressionBodyToBlockConverter.CreateBlock` (read by the spec author and the skeptic, `02` and `03`), so there is one row per transform. A comment before the end of the file, in an interpolation hole, or on a line longer than 150 characters takes the same path (`03-skeptic.md`).
- The closing brace of a lambda behind the comment: not tested; the closing brace of a type is.
- FC-006, FC-018, FC-036, FC-038 to FC-046 cannot be reached: no code, rename, unsupported shape, type decision, or cost changes.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~ExpressionBodySemicolonCommentTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~VerifyCommentTrailingTheSemicolon"
scripts/test.sh --project architecture
```

Results: formatter 86 passed (the new class with `StructuralTransformSeparatorTests` and `ReihitsuFormatterNodeTrailingLineEndTests`); analyzer 8 passed, and 322 passed for the whole RH3202 and RH3203 classes with these tests; architecture 367 passed; 0 failed.

## Follow-up candidates

_None._
