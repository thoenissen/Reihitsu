Role: test implementer
Commit: ed0318b
Verdict: tests written

Written on the unchanged production code of `bde54e1`. New test cases (each `DataRow` counts): 58 fail, 10 pass. One changed existing test fails as well, because its expected output is that of answer 4A. Every failure is an output difference or a wrong diagnostic, never a compile or helper error.

## Tests

Formatter tests run through `AssertRuleResult`: LF and CRLF, second pass, stability of each phase alone. Paths are below `tests/Reihitsu.Formatter.Test/Unit/`. "spec" marks a specification example, copied from the spec by script.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **`DocumentationComments/DocumentationElementTagLayoutTests`** | | `AssertRuleResult` | |
| `SummaryBehindAStartTagThatSpansLinesGetsItsThreeLines` (spec) | FMT-DOC-008 | | fails |
| `EmptySummaryBehindAStartTagThatSpansLinesGetsItsThreeLines` | FMT-DOC-008 | | passes |
| `ContentBesideTheEndOfAStartTagThatSpansLinesIsLaidOut` (spec) | FMT-DOC-009 | | fails |
| `BlockFormBelowAStartTagThatSpansLinesIsLeftAlone` | FMT-DOC-008, FMT-DOC-010 | | passes |
| `ElementWithTagsOnTheirOwnLinesIsLeftAloneWhateverItsEdges` | FMT-DOC-010 | | passes |
| `EmptyFirstLineGoesOnlyWhenTheElementIsRebuilt` (spec) | FMT-DOC-010, FMT-DOC-011, FMT-DOC-016 | | fails |
| `EveryEmptyFirstLineGoesAndAnInteriorOneStays` | FMT-DOC-011 | | fails |
| `EmptyLinesAtTheEdgeOfACodeSampleGoOnlyWhenTheElementIsRebuilt` (spec) | FMT-DOC-010, FMT-DOC-011, FMT-DOC-018 | | fails |
| `TextBesideTheTagsStaysOnTheLineOfItsTag` (spec) | FMT-DOC-011 | | passes |
| `EndTagBehindTheLastOfSeveralContentLinesStartsItsOwnLine` (spec) | FMT-DOC-016 | | fails |
| `OneContentLineBelowTheStartTagKeepsItsLine` (spec) | FMT-DOC-009, FMT-DOC-016 | | fails |
| `NodeThatEndsBesideTheEndTagIsTheLastContent` (spec) | FMT-DOC-016, FMT-DOC-017 | | fails |
| `EndTagBehindContentOfAStartTagThatSpansLinesMoves` (spec) | FMT-DOC-009, FMT-DOC-016 | | fails |
| `CDataSectionIsTheLastContentOfACodeElement` | FMT-DOC-016 | | fails |
| `OtherNodesThatSpanLinesAreTheLastContent` | FMT-DOC-016 | | fails |
| `SeveralEndTagsBehindOneContentLineEachStartTheirOwnLine` | FMT-DOC-011, FMT-DOC-016 | | passes |
| `ElementThatStartsBehindAMovedEndTagStaysOnItsLine` | FMT-DOC-011, FMT-DOC-016 | | fails |
| `WhiteSpaceBetweenTheLastContentAndTheEndTagIsNoContent` | FMT-DOC-016 | | fails |
| **`DocumentationComments/DocumentationInlineElementTests`** | | `AssertRuleResult` | |
| `InlineElementsInARebuiltElementKeepTheirLineBreaks` (spec) | FMT-DOC-011, FMT-DOC-017 | | fails |
| `InlineElementsAtTheTopLevelKeepTheirLineBreaks` (spec) | FMT-DOC-017 | | fails |
| `OtherElementsAreLaidOutWhereverTheyStand` (spec) | FMT-DOC-017, FMT-DOC-019 | | fails |
| `EveryInlineElementNameKeepsItsLineBreaks` (11 names, 2 casings) | FMT-DOC-017 | | 13 fail |
| `ElementInsideAnInlineElementIsJudgedOnItsOwn` | FMT-DOC-009, FMT-DOC-017 | | fails |
| `EndTagOfAnInlineElementOnItsOwnLineIsAContentLine` | FMT-DOC-017 | | fails |
| `SeparatorsInsideAnInlineElementAreNormalized` | FMT-DOC-005, FMT-DOC-017 | | fails |
| **`DocumentationComments/DocumentationCodeElementTests`** | | `AssertRuleResult` | |
| `ElementsInsideACodeElementStayAsWritten` (spec) | FMT-DOC-016, FMT-DOC-018 | | fails |
| `ElementBesideACodeElementIsLaidOut` (spec) | FMT-DOC-018 | | fails |
| `CodeElementInsideACodeElementStaysAsWritten` | FMT-DOC-018 | | fails |
| `ElementInsideAPrefixedCodeElementIsLaidOut` | FMT-DOC-018 | | passes |
| `SeparatorsInsideACodeElementAreNormalized` | FMT-DOC-005, FMT-DOC-018 | | fails |
| **`DocumentationComments/DocumentationMovedLineIndentationTests`** | | `AssertRuleResult` | |
| `MovedLinesOfListItemsTakeTheIndentationOfTheirStartTag` (spec) | FMT-DOC-011, FMT-DOC-019 | | fails |
| `IndentationIsThatOfTheLineOnWhichTheStartTagBegins` (spec) | FMT-DOC-009, FMT-DOC-019 | | fails |
| `IndentedSummaryIsRebuiltWithItsIndentation` (spec) | FMT-DOC-008, FMT-DOC-010, FMT-DOC-019 | | fails |
| `WhiteSpaceBehindTheStartTagIsNotIndentation` | FMT-DOC-019 | | fails |
| `EmptyIndentedSummaryGetsAnEmptyLineWithoutIndentation` | FMT-DOC-008, FMT-DOC-019 | | fails |
| `IndentedElementIsJoinedBehindItsStartTag` | FMT-DOC-009, FMT-DOC-019 | | passes |
| `TabCountsAsIndentationOnlyBehindTheSeparator` | FMT-DOC-005, FMT-DOC-019 | | fails |
| **`ReihitsuFormatterDocumentationElementTests`** | | `AssertLaysOut` (LF, CRLF, second pass) | |
| `EverythingOutsideTheElementStaysAsWritten` (changed: output of 4A) | FMT-PIPE-032 | | fails |
| `SpecificationExampleIndentedSummaryKeepsItsIndentation` (spec) | FMT-PIPE-032 | | fails |
| `InlineElementIsLeftAsItIs` | FMT-PIPE-032 | | fails |
| `ElementInsideACodeElementIsLeftAsItIs` | FMT-PIPE-032 | | fails |
| `IndentationIsReadPastAByteOrderMark` | FMT-PIPE-032 | | fails |
| `EmptyIndentedSummaryGetsAnEmptyLineWithoutIndentation` | FMT-PIPE-032 | | fails |
| **Existing, changed, still passing** | | | |
| `DocumentationCommentRequirementTests.CanonicalElementsAreLeftAlone` (gains the empty `<example>` of the spec) | FMT-DOC-010 | `AssertRuleResult` | passes |
| `DocCommentElementNormalizerTests.BuildReplacementDoesNotDuplicateLeadingSentenceText` (`<c>` became `<note>`) | FMT-DOC-011 | direct call | passes |
| **Analyzer tests** (`tests/Reihitsu.Analyzer.Test/`) | | | |
| RH8305 `VerifySpecificationExampleIndentationAndNestedInlineElement` (LF, CRLF) | RH8305-004 | `VerifyEachCodeFixWithEndOfLine` | 2 fail |
| RH8307 `VerifySpecificationExampleContentBesideTheEndOfAStartTagThatSpansLinesIsNotReported` | RH8307-001, RH8307-002 | `Verify` | passes |
| RH8307 `VerifySpecificationExampleTopLevelInlineElementIsNotReported` | RH8307-001, RH8307-002 | `Verify` | fails |
| RH8307 `VerifyNoTopLevelInlineElementIsReported` (11 names and `B`) | RH8307-002 | `Verify` | fails |
| RH8307 `VerifyTopLevelElementWithAPrefixIsReportedAndFixed` (LF, CRLF) | RH8307-001, RH8307-004 | `VerifyCodeFixWithEndOfLine` | 2 pass |
| RH8307 `VerifySpecificationExampleFixLaysOutNestedElements` (LF, CRLF) | RH8307-004 | `VerifyCodeFixWithEndOfLine` | 2 fail |
| RH8307 `VerifySpecificationExampleFixKeepsIndentationAndElementsInsideCode` (LF, CRLF) | RH8307-004 | `VerifyCodeFixWithEndOfLine` | 2 fail |
| RH8307 formatter test `VerifyFormatterLeavesTopLevelInlineElementsUnchanged` | SHARED-DIAG-010, RH8307-002 | `VerifyFormatter` | fails |
| RH5205 `FixLaysOutTheDocumentationElementsInsideTheLambda` (LF, CRLF; change-doc item 9) | FMT-DOC-016, FMT-DOC-017 | `VerifyCodeFixWithEndOfLine` | 2 fail |

One expected value follows from the requirements without an example that shows it. An indented summary without content (`///   <summary></summary>`) keeps the empty line `/// ` that it has on `main`: FMT-DOC-019 indents the end tag and a first content line, and here no content moves. Only trailing white space is at stake. The formatter and the entry point (and with it the RH8305 fix) must agree on it.

## Existing outputs searched

A script went through every `///` run in the test projects, string literals included, for an end tag behind the last content line, an inline element that spans lines, a start tag that spans lines, and an indented element that is rebuilt. Only the two tests above needed a change. Left alone:

- The two-line summaries in the RH8205, RH8303, RH8304, and RH8305 tests: outputs of fixes that do not lay out the element, or inputs without a fix.
- The RH8307 tests with nested or inline elements, and `VerifyCompleteLayoutsDoNotProduceDiagnostics`: analyzer silence, unchanged.
- `ReihitsuFormatterLineEndingTests` and the RH5604 tests with `<para` over two lines: content and end tag stand on the line on which the start tag ends.
- `StrandedDocumentationCommentTextTests`: comments behind code, unchanged.

## Not covered, and why

- **FMT-DOC-003, FMT-DOC-012, FMT-DOC-013 with the new shapes** (skeptic input 8). `rg "NormalizeDocumentationComment\(|IsLeftAsWritten" src/Reihitsu.Formatter`: one place in `DocumentationCommentFormattingPhase.NormalizeDocumentationText`, a kind check and `IsLeftAsWritten`, skips the comment before any element is judged. `StrandedDocumentationCommentTextTests.TwoLineSummaryBehindLastFieldIsNotExpanded`, `DocumentationCommentRequirementTests.DelimitedDocumentationCommentIsNotRewritten`, and `DocumentationCommentWithoutOwnEndTagTests` pin it.
- **FMT-DOC-004 and FMT-USING-006, a moved comment.** Both reach the same `NormalizeDocumentationText`; `StrandedDocumentationCommentTextTests.OneLineSummaryBehindFieldBeforeAnotherMemberIsMovedAndLaidOut` and `UsingDirectiveDocumentationCommentTests.TextOfTheCommentPlacedAboveItsDirectiveIsNormalized` pin that.
- **FMT-PIPE-037.** Lines above a kept part never reach the phase; `RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.FixKeepsAOneLineDocumentationCommentAboveAMember` pins it.
- **RH8307 fix, Fix All.** The provider is unchanged; `GetFixAllScenario` of both rules covers it, and the RH8305 test above has two diagnostics.
- **The shared owner in `Reihitsu.Core` (decision 3).** It does not exist yet, so no test names it. The formatter tests and the RH8307 tests each run all eleven names, so a second list that differs fails.
- **Failure classes.** Covered: FC-002, FC-003, FC-007, FC-010, FC-013, FC-015, FC-017, FC-027; FC-031 is for review. No token, directive, or code gap changes, so FC-004, FC-005, FC-019 to FC-021 and the gap and ownership matrices do not apply. FC-038 to FC-043: no shape is declared unsupported. FC-046: as the skeptic states; the look upward for a `<code>` element is new, and nesting is bounded by the comment.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationElementTagLayoutTests|FullyQualifiedName~DocumentationInlineElementTests|FullyQualifiedName~DocumentationCodeElementTests|FullyQualifiedName~DocumentationMovedLineIndentationTests|FullyQualifiedName~ReihitsuFormatterDocumentationElementTests|FullyQualifiedName~DocumentationCommentRequirementTests|FullyQualifiedName~DocCommentElementNormalizerTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8307|FullyQualifiedName~RH8305|FullyQualifiedName~RH5205"
scripts/test.sh --project architecture
```

Results: formatter 48 failed, 35 passed; analyzer 11 failed, 156 passed; architecture 368 passed, so FMT-DOC-016 to FMT-DOC-019 are covered.

## Follow-up candidates

_None._
