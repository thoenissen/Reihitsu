Role: test implementer
Commit: d386a33
Verdict: tests written

No fix or cause was suggested to me. The prompt said that the code already gives these outputs; I checked that by running the tests. `→` stands for one tab. The expected values are option A of `04-spec-author.md`, *Output questions*, which the third batch in `00-lead.md` answers.

## Tests

Each test runs under LF and CRLF, applies the fix in one pass, and compares the exact text. All are green, because they pin existing behavior.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzerTests.VerifyFixKeepsATabInFrontOfALaterDocumentationLine` (new) | RH8304-004, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | green |
| `RH8304XmlDocumentationElementsMustBeOnSeparateLinesAnalyzerTests.VerifyFixKeepsATabInFrontOfADelimitedCommentEnd` (new) | RH8304-004, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | green |
| `RH8305SummaryElementMustSpanAtLeastThreeLinesAnalyzerTests.VerifyFixKeepsATabInFrontOfALaterDocumentationLine` (new) | RH8305-004, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | green |
| `RH8307TextAfterOpeningXmlTagMustBeOnSameLineAsClosingTagAnalyzerTests.VerifyFixKeepsATabInFrontOfALaterDocumentationLine` (new) | RH8307-004, SHARED-FIX-016 | `VerifyCodeFixWithEndOfLine` | green |

The tag SHARED-FIX-016 stands for the side of its condition where RH5601 does not report the copied tab. I tagged against the text at the commit above; the spec author was changing that requirement at the same time.

Existing tests checked first: no test of the three rules or of `ReihitsuFormatterDocumentationElementTests` (FMT-PIPE-032) held a tab. `DocumentationCommentUtilitiesTests.GetContinuationPrefixKeepsTabIndentationInFrontOfCode` and `GetContinuationPrefixKeepsMixedIndentationInFrontOfTheExterior` pin the prefix a helper returns for a tab, not the output of any fix.

## Not covered, and why

- **The other side of the condition** (a copied tab that RH5601 would report becomes one space) — pinned by the SHARED-FIX-016 tests of `05-test-implementer.md`, for a `///` comment by `RH8303ElementDocumentationHeaderMustBePrecededByBlankLineAnalyzerTests.SpecExampleTheMovedCommentCopiesATabInsideACommentAsASpace`.
- **RH8305 and RH8307 behind the end of a delimited comment** — the question lists that input for RH8304 only.
- **RH5601 on the fixed text** — not asserted; `04-spec-author.md` states that it was run on each result.

## Commands

- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8304Xml|FullyQualifiedName~RH8305Summary|FullyQualifiedName~RH8307Text"` — 149 passed.
- `scripts/test.sh --project architecture` — 367 passed, with the spec author's uncommitted changes in the tree.
- `scripts/format.sh` on the three test files — nothing to change.

## Follow-up candidates

_None._
