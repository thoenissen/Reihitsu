Role: test implementer
Commit: this commit (tests and handover)
Verdict: tests written

Repair round 2: finding 1 of `12-auditor.md`, row 14 of `Decisions taken`, on the specs of `a3fc47f`. 28 new test methods with 86 rows; 14 methods with 48 rows fail on the unchanged production code, each because the element is collapsed, loses its empty line, or keeps the whitespace. No existing test was changed.

`¤` stands for the character in the fixtures; the tests write it from the escapes `\uFEFF` and `\u001A`. No new line of a test file holds a raw `U+FEFF` or `U+001A` byte (checked), and every output is compared exactly.

## Tests

`DocumentationInvisibleCharacterTests` (new, formatter, whole pipeline): helper `AssertRuleResult`, so LF, CRLF, and a second pass. Rows for `U+FEFF` and `U+001A` unless stated.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleOnlyTheCharacterAtTheEndOfTheLineIsNoContent` | FMT-DOC-009, FMT-DOC-010, FMT-DOC-016, FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `ElementWithOneContentLineKeepsItsLines` (7 elements, each with both characters) | FMT-DOC-009, FMT-DOC-010 | `AssertRuleResult` | fail |
| `ElementWithoutContentKeepsItsTwoLines` (7 elements, each with both characters) | FMT-DOC-009, FMT-DOC-010 | `AssertRuleResult` | fail |
| `SummaryIsLaidOutAsWithoutTheCharacter` | FMT-DOC-008, FMT-DOC-009, FMT-DOC-010 | `AssertRuleResult` | pass |
| `MixedWhitespaceBehindTheStartTagIsNoContent` (3 mixtures; `U+00A0`) | FMT-DOC-009, FMT-DOC-010 | `AssertRuleResult` | mixtures fail, `U+00A0` passes |
| `CharacterReferenceIsContent` (one case) | FMT-DOC-009 | `AssertRuleResult` | pass |
| `ContentInFrontOfTheCharacterStandsBesideTheStartTag` | FMT-DOC-009, FMT-DOC-011 | `AssertRuleResult` | pass |
| `CharacterInFrontOfANodeOrTheEndTagIsContent` | FMT-DOC-009, FMT-DOC-010 | `AssertRuleResult` | pass |
| `CharacterInFrontOfAnEndTagOnALaterLineMovesTheEndTag` | FMT-DOC-009, FMT-DOC-011, FMT-DOC-016 | `AssertRuleResult` | pass |
| `CharacterBelowTheStartTagChangesNoLine` | FMT-DOC-010, FMT-CLEAN-012 | `AssertRuleResult` | pass |
| `StartTagThatSpansLinesKeepsItsContentBelow` | FMT-DOC-009, FMT-DOC-010 | `AssertRuleResult` | fail |
| `NestedElementKeepsItsLines` | FMT-DOC-009, FMT-DOC-010, FMT-DOC-011 | `AssertRuleResult` | fail |
| `EndTagBehindCodeStartsItsOwnLine` | FMT-DOC-011, FMT-DOC-016 | `AssertRuleResult` | pass |

`ReihitsuFormatterDocumentationElementTests` (entry point of the fixes): helper `AssertLaysOut`, LF, CRLF, second run.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ElementLosesAnInvisibleCharacterBehindItsStartTag` | FMT-PIPE-032 | `AssertLaysOut` | fail |
| `ElementWithoutContentLosesAnInvisibleCharacterBehindItsStartTag` | FMT-PIPE-032 | `AssertLaysOut` | fail |
| `CanonicalElementLosesTheWhitespaceAtTheEndOfItsLines` (both characters; three spaces) | FMT-PIPE-032 | `AssertLaysOut` | three spaces fail, the characters pass |

RH8307 and RH8305 test classes; the fix tests run for both characters under LF and CRLF.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH8307 `VerifySpecificationExampleFixRemovesAnInvisibleCharacterBehindTheStartTag` | RH8307-001, RH8307-004 | `VerifyCodeFixWithEndOfLine` | fail |
| RH8307 `VerifyFixKeepsTheTwoLinesOfAnElementWithoutContent` | RH8307-001, RH8307-004 | `VerifyCodeFixWithEndOfLine` | fail |
| RH8307 `VerifyFixKeepsAnEmptyLineBelowAnInvisibleCharacter` | RH8307-001, RH8307-004 | `VerifyCodeFixWithEndOfLine` | fail |
| RH8307 `VerifyFixMovesTheEndTagOfAnElementWithAnInvisibleCharacter` | RH8307-001, RH8307-004 | `VerifyCodeFixWithEndOfLine` | fail |
| RH8307 `VerifySummaryWithAnInvisibleCharacterIsReportedAndFixed` | RH8307-001, RH8307-004 | `VerifyCodeFixWithEndOfLine` | pass |
| RH8307 `VerifyFixKeepsAnInvisibleCharacterInFrontOfText` | RH8307-001, RH8307-004 | `VerifyCodeFixWithEndOfLine` | pass |
| RH8307 `VerifyEveryElementWithAnInvisibleCharacterIsFixed` (Fix All and one by one) | RH8307-001, RH8307-004, SHARED-FIX-002 | `VerifyEachCodeFixWithEndOfLine` | fail |
| RH8307 `VerifyInvisibleCharacterElsewhereDoesNotProduceDiagnostics` | RH8307-002 | `Verify` | pass |
| RH8307 `VerifyWhiteSpaceBehindTheStartTagDoesNotProduceDiagnostics` (`U+00A0`, spaces) | RH8307-002 | `Verify` | pass |
| RH8305 `VerifyTwoLineSummaryWithAnInvisibleCharacterIsReportedAndFixed` | RH8305-001, RH8305-004 | `VerifyCodeFixWithEndOfLine` | pass |
| RH8305 `VerifyTwoLineSummaryWithoutOtherTextIsReportedAndFixed` | RH8305-001, RH8305-004 | `VerifyCodeFixWithEndOfLine` | pass |
| RH8305 `VerifyThreeLineSummaryWithAnInvisibleCharacterDoesNotProduceDiagnostics` | RH8305-002 | `Verify` | pass |

In the failing RH8307 tests the diagnostic is found where the markup expects it; only the fixed text differs.

## Scenarios (bug fix)
Not a bug fix.

## Not covered, and why
- Two or more content lines directly below the character, for the auditor's other elements: `EndTagBehindCodeStartsItsOwnLine`, `NestedElementKeepsItsLines`, and the `<example>` of the specification example reach that path.
- `DocumentationCommentUtilities.GetContentSpan` directly: which helper decides is the implementer's choice. The existing Core tests stay valid, and the RH8307 tests pin the reports.
- Inline elements, elements inside `<code>`, and comments left as written: the change does not reach them; `DocumentationInlineElementTests`, `DocumentationCodeElementTests`, and `CommentLineEndWhitespaceTests` pin them.
- Other Unicode white space behind a start tag: `U+00A0` stands for all of it, because one `char.IsWhiteSpace` call in `GetSpanWithoutWhiteSpace` decides it.

## Commands
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationInvisibleCharacterTests|FullyQualifiedName~ReihitsuFormatterDocumentationElementTests"`: 28 of 60 fail, all new.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8305|FullyQualifiedName~RH8307"`: 20 of 195 fail, all new.
- `scripts/test.sh --project architecture`: 368 of 368 pass (before the last fixture lines of `NestedElementKeepsItsLines` were added).

The maintainer's messages copied into the prompt as background were not used.

## Follow-up candidates
_None._
