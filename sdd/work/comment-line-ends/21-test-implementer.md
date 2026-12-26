Role: test implementer
Commit: this commit (tests and handover)
Verdict: tests written

Carries out batch 4 of `Maintainer answers` and row 18 of `Decisions taken`, on the specs of `dfc8c0d`. 4 new test methods, 23 removed, 7 changed. 5 methods with 12 rows fail on the unchanged production code, each because the code removes the character or leaves it out of the comparison. Rows are `U+FEFF` and `U+001A` unless stated.

## Tests

New:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `CommentLineEndWhitespaceTests.InvisibleCharacterAtTheEndOfACommentLineStays` | FMT-CLEAN-001, FMT-CLEAN-012 | `AssertRuleResult` | fail |
| `DisabledTextLineEndTests.InvisibleCharacterAtTheEndOfALineOfDisabledTextStays` | FMT-CLEAN-001, FMT-CLEAN-013 | `AssertRuleResult` | fail |
| `DocumentationInvisibleCharacterTests.CharacterBesideATagIsContent` | FMT-DOC-009, FMT-DOC-011 | `AssertRuleResult` | fail |
| RH8402 `InvisibleCharacterAtTheEndOfAHeaderLineIsReported` | RH8402-003 | `VerifySpecificationFile` | fail |

Changed:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH8307 `VerifyFixKeepsAnInvisibleCharacterBehindTheStartTagAsContent` (was `VerifySpecificationExampleFixRemovesAnInvisibleCharacterBehindTheStartTag`; LF and CRLF) | RH8307-001, RH8307-004 | `VerifyCodeFixWithEndOfLine` | fail |
| `CommentLineEndWhitespaceTests.EveryWhitespaceCharacterAtTheEndOfACommentLineIsRemoved` (two rows removed) | FMT-CLEAN-012 | `AssertRuleResult` | pass |
| `CommentLineEndWhitespaceTests.WhitespaceAtTheEndOfACommentThatEndsTheFileIsRemoved` (`U+FEFF` row removed) | FMT-CLEAN-005, FMT-CLEAN-012 | `AssertRuleResult` | pass |
| `DisabledTextLineEndTests.EveryWhitespaceCharacterAtTheEndOfALineOfDisabledTextIsRemoved` (two rows removed) | FMT-CLEAN-013 | `AssertRuleResult` | pass |
| `DocumentationInvisibleCharacterTests.NoBreakSpaceBehindTheStartTagIsNoContent` (was `MixedWhitespaceBehindTheStartTagIsNoContent`; only the `U+00A0` row is left) | FMT-DOC-009, FMT-DOC-010 | `AssertRuleResult` | pass |
| `ReihitsuFormatterDocumentationElementTests.CanonicalElementLosesTheWhitespaceAtTheEndOfItsLines` (only the row with three spaces is left) | FMT-PIPE-032 | `AssertLaysOut` | pass |
| RH8402 `WhitespaceAtTheEndOfAHeaderLineIsNotReported` (`U+FEFF` taken out of the last row) | RH8402-002, RH8402-003 | `VerifySpecificationFile` | pass |

Kept from 6824e9d without a change, because the specs still demand them: `DocumentationInvisibleCharacterTests.CharacterReferenceIsContent` (FMT-DOC-009) and RH8307 `VerifyWhiteSpaceBehindTheStartTagDoesNotProduceDiagnostics` (RH8307-002).

Removed, all from 6824e9d: 11 methods of `DocumentationInvisibleCharacterTests`, 2 of `ReihitsuFormatterDocumentationElementTests`, 7 of the RH8307 class, and all 3 of the RH8305 class, whose file is identical to 0793fd7 again.

## Scenarios (bug fix)
Not a bug fix.

## Not covered, and why
- The character at the end of a directive's line: `DirectiveLineEndWhitespaceTests.EveryWhitespaceCharacterAtTheEndOfADirectiveLineIsRemoved` pins the removal for both characters, a comment on the directive's line included. Unchanged and green. It guards the trimming that `LineEndingUtilities.TrimLineEnds` shares between comments and directives.
- RH8305 with the character: its fix lays the element out through the same entry point as the RH8307 fix.
- A byte order mark at the start of the text: `ByteOrderMarkTests`, unchanged.

## Commands
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationInvisibleCharacterTests|FullyQualifiedName~ReihitsuFormatterDocumentationElementTests|FullyQualifiedName~CommentLineEndWhitespaceTests|FullyQualifiedName~DisabledTextLineEndTests|FullyQualifiedName~DirectiveLineEndWhitespaceTests"`: 6 of 155 fail, all in the tests above.
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8305|FullyQualifiedName~RH8307|FullyQualifiedName~RH8402"`: 6 of 239 fail, all in the tests above.
- `scripts/test.sh --project architecture`: 368 of 368 pass.

The maintainer's messages copied into the prompt as background were not used; `00-lead.md` holds the answer.

## Follow-up candidates
_None._
