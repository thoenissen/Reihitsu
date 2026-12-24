Role: test implementer
Commit: the commit that adds this file, on top of 8471492
Verdict: tests written

Repair round 2, decision 26. My prompt carried no intended fix, suspected cause, or hoped-for verdict. No production code changed.

## Tests

"Laid out": a line of the body would start left of the declaration's line, so the fix lays out the whole declaration. "Text": a comment, a directive, or disabled text between the closing brace and the declaration's own `;`.

### `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineTextAroundTheSemicolonTests` (Analyzer.Test/Formatting)

154 cases, each under LF and CRLF apart from the Fix All test: 121 red, 33 green. Helper: `VerifyCodeFixWithEndOfLine`, unless the row names another.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleOfTextInFrontOfTheSemicolonOfABodyThatIsLaidOut` (new) | RH5110-003, FMT-STRUCT-031, FMT-STRUCT-018, FMT-INDENT-040, FMT-BLANK-011 | `VerifyEachCodeFixWithEndOfLine` | red |
| `VerifySpecificationExampleOfTheOtherSideOfTextInFrontOfTheSemicolon` (new) | RH5110-003, FMT-STRUCT-031, FMT-STRUCT-018, FMT-PIPE-035 | `VerifyEachCodeFixWithEndOfLine` | red, only for `/* d */;` behind `M` |
| `CommentOnTheClosingBracesLineStaysWhenTheBodyIsLaidOut` | RH5110-003, FMT-STRUCT-031 | | red |
| `SemicolonBelowACommentStaysInTheColumnOfTheClosingBraceWhenTheBodyIsLaidOut` (`;` written in, right of, and left of the brace's column; blank lines in front of it) | RH5110-003, FMT-STRUCT-031, FMT-INDENT-040 | | red |
| `CommentsInFrontOfAndBehindTheSemicolonStayWhenTheBodyIsLaidOut` | FMT-PIPE-010, RH5110-003, FMT-STRUCT-031 | | red |
| `CommentOnItsOwnLineStaysWhenTheBodyIsLaidOut` | RH5110-003, FMT-STRUCT-031 | | red |
| `CommentOnItsOwnLineGetsTheBlankLineTheFormatterWritesWhenTheBodyIsLaidOut` (three columns, `///`, below another comment) | FMT-BLANK-011, FMT-INDENT-040, RH5110-003, FMT-STRUCT-031 | | red |
| `CommentThatBeginsTheLineOfTheSemicolonStaysInFrontOfItWhenTheBodyIsLaidOut` (new; no blank line, three columns) | FMT-INDENT-040, RH5110-003, FMT-STRUCT-031 | | red |
| `DirectiveInFrontOfTheSemicolonStaysWhenTheBodyIsLaidOut` (`#pragma`, `#if X`/`#endif`, `;` inside `#if !X`) | RH5110-003, FMT-STRUCT-031, FMT-INDENT-040 | | red |
| `DisabledTextInFrontOfTheSemicolonStaysWithTheSemicolonWhenTheBodyIsLaidOut` | RH5110-003, FMT-STRUCT-031 | | green |
| `SemicolonWithOnlyWhitespaceInFrontOfItGoesWhenTheBodyIsLaidOut` (the other side; replaces `CommentBehindTheSemicolonStaysWhenTheBodyIsLaidOut`, whose rows it keeps) | FMT-PIPE-010, RH5110-003, FMT-STRUCT-031 | | green |
| `TextBehindASemicolonOnALaterLineStaysBehindItWhenTheBodyIsLaidOut` (replaces `TextOnTheLineOfTheSemicolonStaysBelowTextThatEndsItsLineWhenTheBodyIsLaidOut`; now exact) | FMT-PIPE-010, RH5110-003, FMT-STRUCT-031 | | red |
| `CommentInFrontOfTheSemicolonStaysForEveryBodyThatCannotKeepItsLines` | FMT-PIPE-035, RH5110-003, FMT-STRUCT-031 | | red |
| `TextAroundTheSemicolonStaysBehindABodyWithAWrappedLineLeftOfTheDeclaration` | FMT-PIPE-010, FMT-PIPE-035, RH5110-003, FMT-STRUCT-031 | | red |
| `LineCommentAndSemicolonStayBehindTheClosingBraceOfATypeInColumnZero` (renamed) | FMT-PIPE-035, RH5110-003, FMT-STRUCT-031 | | red |
| `CommentInFrontOfTheSemicolonStaysForEveryKindOfTypeWhenTheBodyIsLaidOut` (struct, interface, record, union) | RH5110-003, FMT-STRUCT-031 | | red |
| `CommentInFrontOfTheSemicolonOfAnExtensionBlockStaysWhenTheBodyIsLaidOut` | RH5110-003, FMT-STRUCT-031 | | red |
| `EmptyTypeKeepsItsBracesAndItsSemicolonBehindTextWhenItsBodyIsLaidOut` (replaces `TextInFrontOfTheSemicolonStaysWhenAnEmptyBodyIsLaidOut`) | FMT-PIPE-035, FMT-STRUCT-018, RH5110-003, FMT-STRUCT-031 | | red |
| `EmptyTypeBecomesASemicolonDeclarationWithOnlyWhitespaceInFrontOfTheSemicolonWhenItsBodyIsLaidOut` (new, the other side) | FMT-PIPE-035, FMT-STRUCT-018, RH5110-003, FMT-STRUCT-031 | | green |
| `CommentAndSemicolonStayWhenTheNextMemberIsMovedToItsOwnLine` (renamed; `;` on the brace's line and below it) | RH5110-003, SHARED-FIX-007, FMT-STRUCT-031 | | red |
| `TextAroundTheSemicolonStaysWithTheSemicolonWhenTheBodyKeepsItsLines` (unchanged) | FMT-PIPE-010, FMT-PIPE-035, RH5110-003 | | green |
| `FixAllCorrectsEveryDiagnostic` | FC-008 | `GetFixAllScenario` | red |

The two `record struct` rows are gone: RH5110 does not report that kind (`21-spec-author.md`). A union took their place.

### `ReihitsuFormatterNodeClosingBraceSemicolonTests` (Formatter.Test/Unit)

17 tests: 6 red, 11 green, 10 of them unchanged. All use LF and CRLF. `AssertFormatsTarget` is `FormatNodeInDocumentAsync` with a second pass; `AssertFormatsNode` is `FormatNode`.

| New test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleOfTextInFrontOfTheTargetsOwnSemicolon` (`A` to `F`, two passes) | FMT-STRUCT-031, FMT-STRUCT-018, FMT-INDENT-040, FMT-BLANK-011 | `FormatInDocument` | red |
| `NestedClassTargetKeepsItsSemicolonBehindACommentOnItsBraceLine` | FMT-STRUCT-031 | both | red |
| `NestedClassTargetKeepsItsSemicolonBelowACommentOnItsOwnLine` | FMT-STRUCT-031, FMT-INDENT-040, FMT-BLANK-011 | both | red |
| `NestedClassTargetKeepsItsSemicolonBehindACommentThatBeginsItsLine` | FMT-STRUCT-031, FMT-INDENT-040 | `AssertFormatsTarget` | red |
| `NestedClassTargetKeepsItsSemicolonBelowADirective` | FMT-STRUCT-031, FMT-INDENT-040 | `AssertFormatsTarget` | red |
| `EmptyClassTargetKeepsItsBracesAndItsSemicolonBehindAComment` | FMT-STRUCT-018, FMT-STRUCT-031 | both | red |
| `EmptyClassTargetBecomesASemicolonDeclarationWithOnlyWhitespaceInFrontOfItsSemicolon` | FMT-STRUCT-018, FMT-STRUCT-031 | `AssertFormatsTarget` | green |

### Why they fail
I read the difference of every red case. In the analyzer class it is only the lost text and `;`, and for an empty type the lost braces. Exceptions, both from the first defect in the same document: in the RH5110 specification example and in `SpecificationExampleOfTextInFrontOfTheTargetsOwnSemicolon`, the lost `#if !X` leaves an `#endif` alone, so the document has a syntax error and the later classes are not formatted. A test stops at its first failed assertion, so the later assertions of a red formatter test (`FormatNode`, second pass, second input) have not been seen to fail.

### Where the expected values come from
The specs and the layout table of `21-spec-author.md`. I checked 39 of the gaps that hold text, LF and CRLF, with `scripts/format.sh` on this branch, in a class that holds an `#if`, whose `;` the formatter keeps already: all 78 outputs equal the expected gap. FMT-STRUCT-031 states that layout for the new case. This did not cover an empty body, for which only the specs and the examples speak.

## Not covered, and why

- **Whole-document formatting** does not change; pinned by:
  - `;` goes behind a comment or a directive: `DeclarationClosingBraceSemicolonRemovalTests`, among others `SpecificationExampleOfTriviaBetweenClosingBraceAndSemicolon`, `PragmaBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes`, `SemicolonInAnActiveConditionalGroupIsRemovedAndTheGroupStays`.
  - An empty type is converted there: `SpecificationExampleOfEmptyTypesWithTriviaInTheGapAreConverted`, and in `EmptyTypeDeclarationTrailingSemicolonTests` the comment and directive tests.
  - `;` another build reads: `DeclarationClosingBraceSemicolonAnotherBuildTests`, `DeclarationClosingBraceSemicolonDirectiveInsideTests`, `KeptDeclarationSemicolonColumnTests`.
- **Node level, already pinned** in `ReihitsuFormatterNodeClosingBraceSemicolonTests`: whitespace only in front of the target's `;` (`NestedClassTargetLosesItsSemicolon`, `NestedClassTargetLosesTheSemicolonOnItsBraceLine`); text in front of a nested type's `;` (`LineCommentBehindTheBrace…`, `OwnLineCommentInFrontOf…`); an `#if` inside the target (`NestedClassTargetWithADirectiveInsideKeepsItsOwnSemicolon`).
- **RH5404-004**: only its wording changed. Pinned by the `…IsReportedWithoutCodeFix` tests of `RH5404ElementMustNotBeOnSingleLineAnalyzerTests` (block, line, own-line, and documentation comment, `#if`, `#pragma`, enum); the whitespace side by `VerifyCommentBehindTheSemicolonOfAClassIsFixed`. All green.
- **Text where the RH5110 body keeps its lines**: the tests `20-test-implementer.md` names; all green.
- **An enum or a namespace as target, and `FormatNodeInDocumentWithContextAsync`**: no code fix passes one with text in front of its own `;` (`21-spec-author.md`, *The code fixes that format such a declaration*).
- **`#region` in the gap**: refused (FMT-UNSUP-023). **`///` behind `;`**: it belongs to the next member.
- **The empty-type fixes**: they remove `;` before they format; their tests did not run here.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~TextAroundTheSemicolonTests"` — 121 failed, 33 passed
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterNodeClosingBraceSemicolonTests"` — 6 failed, 11 passed
- `scripts/test.sh --project analyzer --filter "(FullyQualifiedName~RH5110|FullyQualifiedName~RH5404)&FullyQualifiedName!~TextAroundTheSemicolonTests"` — 767 passed
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolon|FullyQualifiedName~EmptyTypeDeclaration|FullyQualifiedName~KeptDeclarationSemicolon"` — 196 passed
- `scripts/test.sh --project architecture` — 367 passed

## Follow-up candidates

_None._
