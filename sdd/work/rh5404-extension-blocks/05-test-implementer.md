Role: test implementer
Commit: 06a4598
Verdict: #1446: tests written; #1959: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Every expected value comes from a spec example (RH5404-001 to RH5404-006), the accepted change doc, or, where no example gives the fix output, from what the formatter writes for the same input on `main`. RH5404-003 says the fix writes the formatter's output. I checked those outputs with `scripts/format.sh`, twice; the second pass changed nothing. For node-level comment cells I also ran `scripts/apply-fix.sh RH5404` on the one-line forms, which `main` already reports.

Both files are in `tests/Reihitsu.Analyzer.Test`:
- `Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` (abbreviated *A* below)
- `Formatter/Formatting/RH5404ElementMustNotBeOnSingleLineFormatterTests.cs` (abbreviated *F* below)

A new private helper in *A*, `VerifyCodeFixOfTypeWithEndOfLine`, applies the fix at a named type through `TryApplyCodeFixAtAsync`. Where a nested declaration is now reported too, the first diagnostic the analyzer returns is not guaranteed to be the outer one, so `VerifyCodeFixWithEndOfLine` can no longer pick the fix.

## thoenissen/Reihitsu#1446

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `VerifySpecificationExampleOfBracesThatShareTheirLineWithTheBodyIsReported` | RH5404-005 | `Verify(source)` | fails: expected 6 diagnostics, actual 0 |
| A `VerifySpecificationExampleOfBracesThatShareNoLineWithTheBodyIsNotReported` | RH5404-005 | `Verify(source)` | passes (the other side) |
| A `VerifySpecificationExampleOfBracesOnDifferentLinesIsFixed` (LF, CRLF) | RH5404-003, RH5404-005 | `VerifyEachCodeFixWithEndOfLine` | fails: 3 expected, 0 actual |
| A `VerifySpecificationExampleOfAMultiLineTypeIsFormattedAsAWhole` (LF, CRLF) | RH5404-003, RH5404-005 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyExtensionBlockWhoseFirstMemberSharesTheOpeningBraceLineIsReportedAndFixed` (LF, CRLF) | RH5404-002, RH5404-003, RH5404-005 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyExtensionBlockWhoseLastMemberSharesTheClosingBraceLineIsReportedAndFixed` (LF, CRLF) | RH5404-002, RH5404-003, RH5404-005 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyClassWhoseOpeningBraceSharesItsLineWithAnExtensionBlockIsFixed` (LF, CRLF) | RH5404-003, RH5404-005; FC-008 (overlapping X and block) | `VerifyCodeFixOfTypeWithEndOfLine` | fails: 2 expected, 1 actual |
| A `VerifyMembersOnBothBraceLinesAreReportedOnce` | RH5404-002, RH5404-005 | `Verify(source, fixed)` | fails: 1 expected, 0 actual |
| A `VerifyEveryKindWhoseFirstMemberSharesTheOpeningBraceLineIsReportedAndFixed` (LF, CRLF): struct, interface, record with parameter list, record struct, enum | RH5404-003, RH5404-005 | `VerifyEachCodeFixWithEndOfLine` | fails: 5 expected, 0 actual |
| A `VerifyEveryKindWhoseLastMemberSharesTheClosingBraceLineIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005 | `VerifyEachCodeFixWithEndOfLine` | fails: 4 expected, 0 actual |
| A `VerifyUnionWhoseMemberSharesABraceLineIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005 | `Verify(source, fixed, onConfigure)` + `UnionSupport` | fails: 2 expected, 0 actual |
| A `VerifyBlockCommentInFrontOfAFirstMemberOnTheOpeningBraceLineIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005; FC-019, FC-021 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyDocumentationCommentInFrontOfAFirstMemberOnTheOpeningBraceLineIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005; FC-019 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyBlockCommentBehindALastMemberOnTheClosingBraceLineIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005; FC-021 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyMultiLineCommentBehindTheOpeningBraceIsNotReported` | RH5404-005; FC-002, FC-003 | `Verify(source)` | passes (the other side) |
| A `VerifyEmptyBodyWithACommentBehindTheOpeningBraceIsNotReported` | RH5404-005 | `Verify(source)` | passes (the other side) |
| A `VerifyDirectivesBetweenTheBracesAndTheMembersAreNotReported` | RH5404-005; FC-005, FC-020 | `Verify(source)` | passes (the other side) |
| A `VerifyDirectiveInABodyWhoseFirstMemberSharesTheOpeningBraceLineIsKeptByTheFix` (LF, CRLF) | RH5404-003, RH5404-005; FC-004, FC-020 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyAttributeListOnTheOpeningBraceLineIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyEnumTrailingCommaOnTheClosingBraceLineIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyMembersSharingALineAwayFromTheBracesInABodyOfThreeAreNotReported` | RH5404-005; *Picking the last element* | `Verify(source)` | passes (the other side) |
| A `VerifyFirstOrLastOfThreeMembersOnABraceLineIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005; *Picking the last element* | `VerifyEachCodeFixWithEndOfLine` | fails: 2 expected, 0 actual |
| A `VerifyNestedTypeClosingOnTheClosingBraceLineOfItsContainerIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005; FC-027 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyNestedTypeStartingOnTheOpeningBraceLineOfItsContainerIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005; FC-027 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyNestedTypeAndItsContainerOnOneClosingLineAreBothReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005; FC-007, FC-008, FC-027 | `VerifyCodeFixOfTypeWithEndOfLine` (Verify runs Fix All) | fails: 2 expected, 0 actual |
| A `VerifyFixOfAnExtensionBlockOnTheHeaderLineOfItsClassConvergesInOnePass` (LF, CRLF), **changed** | RH5404-005 | `Verify` + `TryApplyCodeFixAtAsync` at the block | fails: 2 expected, 1 actual |
| F `VerifyFormatterFixesBracesThatShareTheirLineWithTheBody` | FC-013 (parity, no tag) | `VerifyFormatter(source, fixed)` | fails: 4 expected, 0 actual |
| F `VerifyFormatterOutputWithACommentBehindTheOpeningBraceIsNotReported` | RH5404-005; FC-013 | `VerifyFormatter(source)` | passes (formatter output is left unchanged and not reported) |

The changed existing test, `VerifyFixOfAnExtensionBlockOnTheHeaderLineOfItsClassConvergesInOnePass`, uses `static class X { extension(int value) { ... }⏎}`. Under RH5404-005, `X` is now reported as well, because the block starts on its opening brace's line.
- The test now marks `{|RH5404:X|}`.
- It applies the block's fix at the `extension` keyword.
- It asserts that only the `X` diagnostic remains, at (1,14).

What the test checks, that the block's fix converges, is unchanged. The fix of `X` itself is in the new `VerifyClassWhoseOpeningBraceSharesItsLineWithAnExtensionBlockIsFixed`.

### Not covered, and why
- **Several identical tokens on one line (FC-026, the *Picking the last element* "same element twice" cell).** The analyzer compares token line numbers and does not re-resolve a token after an edit. The fix formats a node; it edits no token. Duplicate enum members do not compile, and duplicate field names do not either.
- **Rule page, README row, code-fix column.** `AnalyzerPackageMetadataTests` and `RuleDocumentationExampleTests` pin them. The architecture suite passes (below).
- **Analyzer-clean shapes with braces on their own lines.** `VerifyNoDiagnosticsWhenCodeIsClean`, `VerifyMultiLineExtensionBlockIsNotFlagged`, `UnionWithoutBodyOrWithBracesOnDifferentLinesIsNotReported`, and `VerifyAttributeOnOwnLineWithMultiLineBodyIsNotFlagged` already pin these shapes. They are unchanged.
- **FC-009, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-038 to FC-043:** they cannot reach this change.
  - The fix's registration is unchanged.
  - There is no rename, literal, member-body form, or key/value layout.
  - No shape is declared unsupported (maintainer answer Q4).
- **FC-030 (the fix formats the whole type).** The maintainer decided it (Q3: A), and the big `K` test pins that outcome.

## thoenissen/Reihitsu#1959

### Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `VerifySpecificationExampleOfASemicolonBehindTheClosingBraceIsReported` | RH5404-006 | `Verify(source)` | fails: 4 expected, 0 actual |
| A `VerifySpecificationExampleOfASemicolonBehindTheClosingBraceIsFixed` (LF, CRLF) | RH5404-003, RH5404-006 | `VerifyEachCodeFixWithEndOfLine` | fails: 2 expected, 0 actual |
| A `VerifyEveryKindWithMembersAndASemicolonBehindItsBracesIsReportedAndFixed` (LF, CRLF): struct, interface, record, record struct | RH5404-003, RH5404-006 | `VerifyEachCodeFixWithEndOfLine` | fails: 4 expected, 0 actual |
| A `VerifyEveryEmptyKindWithASemicolonBehindItsBracesIsReportedAndFixed` (LF, CRLF): struct, interface, record, `record P(int X) { };`, record struct | RH5404-003, RH5404-006 | `VerifyEachCodeFixWithEndOfLine` | fails: 5 expected, 0 actual |
| A `VerifyUnionWithASemicolonBehindItsBracesIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-006 | `Verify(source, fixed, onConfigure)` + `UnionSupport` | fails: 2 expected, 0 actual |
| A `VerifyEmptyExtensionBlockWithASemicolonBehindItsBracesIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-006 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyMemberOnABraceLineWithASemicolonBehindTheClosingBraceIsReportedAndFixed` (LF, CRLF) | RH5404-003, RH5404-005, RH5404-006 | `VerifyEachCodeFixWithEndOfLine` | fails: 2 expected, 0 actual |
| A `VerifyBracesOnTheirOwnLinesWithASemicolonBehindTheClosingBraceAreNotReported` | RH5404-006; FC-003 | `Verify(source)` | passes (the other side) |
| A `VerifyGenericClassWithAConstraintAndASemicolonBodyIsNotReported` | RH5404-006; FC-003 (no brace body) | `Verify(source)` | passes (the other side) |
| A `VerifyEmptyClassWithASemicolonBehindItsBracesIsFixedBelowCSharp12` | RH5404-006; FC-006, FC-007 | `Verify(source, fixed, onConfigure)` with `CreateLanguageVersionTransform(CSharp11)` | fails: 1 expected, 0 actual |
| A `VerifySpecificationExampleOfACommentInFrontOfTheSemicolonOfAClassAndAnExtensionBlockIsReportedWithoutCodeFix` (LF, CRLF) | RH5404-004 | `VerifyNoCodeFixIsOffered` | fails: 2 expected, 0 actual |
| A `VerifyEndOfLineCommentBehindTheClosingBraceOfAClassIsReportedWithoutCodeFix` (LF, CRLF) | RH5404-004; FC-021 | `VerifyNoCodeFixIsOffered` | fails: 1 expected, 0 actual |
| A `VerifyOwnLineCommentInFrontOfTheSemicolonOfAClassIsReportedWithoutCodeFix` (LF, CRLF) | RH5404-004 | `VerifyNoCodeFixIsOffered` | fails: 1 expected, 0 actual |
| A `VerifyDocumentationCommentInFrontOfTheSemicolonOfAClassIsReportedWithoutCodeFix` (LF, CRLF) | RH5404-004; *Trivia in a gap* | `VerifyNoCodeFixIsOffered` | fails: 1 expected, 0 actual |
| A `VerifyConditionalDirectiveInFrontOfTheSemicolonOfAClassIsReportedWithoutCodeFix` (LF, CRLF) | RH5404-004; FC-005, FC-020 | `VerifyNoCodeFixIsOffered` | fails: 1 expected, 0 actual |
| A `VerifyPragmaDirectiveInFrontOfTheSemicolonOfAClassIsReportedWithoutCodeFix` (LF, CRLF) | RH5404-004; FC-020 | `VerifyNoCodeFixIsOffered` | fails: 1 expected, 0 actual |
| A `VerifyCommentBehindTheSemicolonOfAClassIsFixed` (LF, CRLF) | RH5404-003, RH5404-004, RH5404-006 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyCommentAboveTheNextDeclarationKeepsItsPlaceWhenTheSemicolonOfAClassIsRemoved` (LF, CRLF) | RH5404-003, RH5404-006; *Both sides of a removed token* | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifySingleLineExtensionBlockFollowedByASemicolonIsReportedAndFixed` (LF, CRLF), **rewritten** | RH5404-003, RH5404-006 | `VerifyCodeFixWithEndOfLine` | fails: 1 expected, 0 actual |
| A `VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration` (LF, CRLF), **changed** | RH5404-003, RH5404-006; FC-008 | `VerifyCodeFixOfTypeWithEndOfLine` at `H` | fails: 2 expected, 1 actual |
| A `VerifyFixRemovesTheSemicolonBehindANestedClassWithMembers` (LF, CRLF), **changed** | RH5404-003, RH5404-006, FMT-STRUCT-031; FC-008 | `VerifyCodeFixOfTypeWithEndOfLine` at `H` | fails: 2 expected, 1 actual |
| A `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed` (LF, CRLF), **changed** | RH5404-003, RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixOfTypeWithEndOfLine` at `H` + `GetCodeFixActionsAsync` at `I` must be empty | fails: 2 expected, 1 actual |
| F `VerifyFormatterFixesDeclarationsWithASemicolonBehindTheirBraces` | FC-013 (parity, no tag) | `VerifyFormatter(source, fixed)` | fails: 2 expected, 0 actual |

Existing tests whose asserted output changes (I searched the test projects for `RH5404`, for `};` fixtures, and for multi-line bodies with a member on a brace line):
- `VerifySingleLineExtensionBlockFollowedByASemicolonIsNotReported` asserted "not reported" (old RH5404-004 example). It is rewritten as `...IsReportedAndFixed`, and its tag changes from RH5404-004 to RH5404-003/RH5404-006.
- `VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration`, `VerifyFixRemovesTheSemicolonBehindANestedClassWithMembers`, and `VerifySpecificationExampleOfCommentInFrontOfTheSemicolonOfANestedClassIsFixed` each gained `{|RH5404:I|}`. Their fixed output is unchanged.
- Left unchanged, still valid:
  - the enum RH5404-004 tests;
  - `VerifyClass/Struct/Record/RecordStruct/InterfaceSemicolonBodyDoesNotProduceDiagnostics`;
  - `VerifyPrimaryConstructorRecordStructDoesNotProduceDiagnostics`;
  - `VerifyFixGivesANestedTypeThatSharesItsLineWithOtherMembersALineOfItsOwn` (braces on lines of their own, so not reported);
  - `GetFixAllScenario`.
- Outside `tests/Reihitsu.Analyzer.Test`, `EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests` (Core) mentions RH5404 only in comments and pins the trivia helper. It is unchanged.

### Not covered, and why
- **Every trivia member in front of the semicolon, for every kind.** `EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests` pins the trivia decision per trivia member for any `BaseTypeDeclarationSyntax`. The provider's guard is one call to that helper. For classes, these tests cover the wiring: same line, own line, `//`, `/* */`, `/** */`, `#if` with disabled text, and `#pragma`. The extension-block wiring is in the spec example test.
- **The fix output in `VerifyCommentAboveTheNextDeclarationKeepsItsPlaceWhenTheSemicolonOfAClassIsRemoved`.** Whole-document formatting would add a blank line above `// next` (FMT-BLANK-011). The fix formats only `C`, and the expected output has no blank line. This follows SHARED-FIX-006 and the "outside the code the fix formats" text of RH5404-004. It matches what `scripts/apply-fix.sh RH5404` writes on `main` for the same shape on an enum (`enum E { A, B };⏎// next⏎enum F ...`: fixed, no blank line, LF and CRLF).
- **FC-009, FC-018, FC-022 to FC-025, FC-036, FC-038 to FC-043:** they cannot reach this change, for the same reasons as under #1446.

## Whole run

### Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5404"`: 162 total, 82 passed, 80 failed. Every failure is a diagnostic-count mismatch: expected N, actual fewer (0, or 1 where only the already-reported outer type counts). No failure is a compile error or a layout difference.
  - The new tests for the other side of each boundary pass: the `...NotReported` tests and `VerifyFormatterOutputWithACommentBehindTheOpeningBraceIsNotReported`.
- `scripts/test.sh --project architecture`: 282 passed, 0 failed. `EveryRequirementOfAnEnforcedSpecIsCovered` now finds RH5404-005 and RH5404-006.
- `scripts/format.sh` was run on both test files.
- Expected-output checks, with fixtures in `/tmp/ti/`:
  - `scripts/format.sh` on `/tmp/ti/f1`, then on a copy in `/tmp/ti/f2`: `Formatted 0 of 2`.
  - `scripts/format.sh /tmp/ti/lv --lang-version 11` (`class D { };` gives `class D⏎{⏎}`).
  - `scripts/apply-fix.sh RH5404 /tmp/ti/one` and `/tmp/ti/en`: 8 fixed, and 2 fixed with 6 no-fix-offered as expected.

### Notes for later roles (facts only)
- I did not check whether the repository's own sources contain RH5404-005 or RH5404-006 shapes. The self-hosting suite (`scripts/test.sh --project selfhosting`) shows it once the analyzer changes.

### Follow-up candidates
_None._
