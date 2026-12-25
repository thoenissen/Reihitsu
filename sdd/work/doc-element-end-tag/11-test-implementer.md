Role: test implementer
Commit: a04c955
Verdict: tests written

Second pass, on the production code of `ae57c08` and the specs of `d0848e2`. New test cases (each `DataRow` counts): 28 fail, 44 pass. Of the two changed existing tests, one fails (its expected output is that of 9C) and one passes. Every failure is an output difference, none a compile or helper error. 06-test-implementer.md stays valid, except for its row `ElementThatStartsBehindAMovedEndTagStaysOnItsLine`.

**Finding for the lead: Fix All of RH8305 and RH8307 violates SHARED-FIX-002 on indented, adjacent reported elements** (4 failing cases, see *Finding*).

## Tests

"spec" marks a specification example, copied from the spec by script. Formatter tests are below `tests/Reihitsu.Formatter.Test/Unit/`; `AssertRuleResult` runs LF and CRLF, a second pass, and each phase alone.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| **`DocumentationComments/DocumentationAdjacentElementTests`** (new) | | `AssertRuleResult` | |
| `ListItemBehindAnEndTagStartsItsOwnLine` (spec, 9C) | FMT-DOC-019, FMT-DOC-020 | | fails |
| `TopLevelElementBehindOneThatSpansLinesStartsItsOwnLine` (spec, 9C, decision 17) | FMT-DOC-008, FMT-DOC-020 | | fails |
| `OnlyTheElementThatSpansLinesIsSeparatedFromItsNeighbors` (spec, 9C) | FMT-DOC-020 | | fails |
| `ElementCollapsedOntoOneLineStaysBesideItsNeighbor` (spec, 10A) | FMT-DOC-009, FMT-DOC-020 | | fails |
| `ElementThatConsistsOfOneTagCountsLikeEveryOther` (spec, 11A) | FMT-DOC-020 | | fails |
| `ElementBehindAnInlineElementStaysOnItsLine` (spec, 12A) | FMT-DOC-017, FMT-DOC-020 | | passes |
| `ElementsNestedInAnInlineElementAreSeparated` (spec, decision 20) | FMT-DOC-017, FMT-DOC-020 | | fails |
| `MovedElementIsIndentedAsTheStartTagInFrontOfIt` (spec, 13A) | FMT-DOC-019, FMT-DOC-020 | | fails |
| `TextCommentInlineElementAndCodeKeepTheElementOnItsLine` (spec) | FMT-DOC-017, FMT-DOC-018, FMT-DOC-020 | | passes |
| `CharacterReferenceCDataSectionAndProcessingInstructionKeepTheElementOnItsLine` | FMT-DOC-020 | | passes |
| `SummaryThatGetsItsThreeLinesStartsItsOwnLine` | FMT-DOC-008, FMT-DOC-020 | | fails |
| `ElementsInFrontOfAndBehindTheOneThatSpansLinesAreSeparated` (three, indented) | FMT-DOC-019, FMT-DOC-020 | | fails |
| `TextBehindAMovedElementStaysBehindIt` | FMT-DOC-011, FMT-DOC-020 | | fails |
| `TextInFrontOfThePrecedingStartTagIsNoIndentation` | FMT-DOC-019, FMT-DOC-020 | | fails |
| `CodeElementAndPrefixedElementCountLikeEveryOther` | FMT-DOC-017, FMT-DOC-018, FMT-DOC-020 | | fails |
| `SpacesAndTabsInFrontOfTheMovedElementAreRemoved` | FMT-DOC-020 | | fails |
| `NewLineDoesNotRepeatAByteOrderMark` | FMT-DOC-011, FMT-DOC-020 | | fails |
| `ElementsOfACommentMovedFromBehindCodeAreSeparated` | FMT-DOC-004, FMT-DOC-020 | | fails |
| `ElementsOfCommentsLeftAsWrittenStayOnTheirLine` | FMT-DOC-003, FMT-DOC-012, FMT-DOC-013, FMT-DOC-020 | | passes |
| **`DocumentationComments/DocumentationMovedLineIndentationTests`** | | `AssertRuleResult` | |
| `LineThatAnEndTagMovesToIsReadAsItIsLaidOut` (spec, decision 16) | FMT-DOC-019 | | fails |
| **`DocumentationComments/DocumentationElementTagLayoutTests`** | | `AssertRuleResult` | |
| `ElementThatStartsBehindAMovedEndTagStartsItsOwnLine` (changed; was `…StaysOnItsLine`) | FMT-DOC-016, FMT-DOC-020 | | fails |
| `SlashesBehindTheStartTagAreContent` (decision 14: summary, block form, collapsed, start tag that spans lines) | FMT-DOC-011 | | fails |
| `SlashesBehindTheStartTagOfACommentWithoutIndentationAreContent` (decision 14) | FMT-DOC-011 | | fails |
| **`ReihitsuFormatterDocumentationElementTests`** | | `AssertLaysOut` (LF, CRLF, second pass) | |
| `SpecificationExampleNestedElementsAreSeparatedAndTheNeighborsAreNot` (spec) | FMT-PIPE-032 | | fails |
| `SpecificationExampleIndentationIsThatOfTheLineAsWritten` (spec, 14A) | FMT-PIPE-032 | | passes |
| `NestedElementsBehindADeeperIndentedEndTagTakeTheIndentationOfTheLineAsWritten` | FMT-PIPE-032 | | fails |
| **Analyzer tests** (`tests/Reihitsu.Analyzer.Test/Documentation/`) | | | |
| RH8304 `VerifyElementsOnTheLineOfThePreviousElementAreReported` (changed: gains `D` of the spec; decision 21) | RH8304-001, RH8304-003 | `Verify` | passes |
| RH8305 `VerifySpecificationExampleFixSeparatesNestedElements` (spec; LF, CRLF) | RH8305-004 | `VerifyCodeFixWithEndOfLine` | 2 fail |
| RH8305 `VerifySpecificationExampleFixKeepsTheIndentationOfTheLineAsWritten` (spec, 14A; LF, CRLF) | RH8305-004 | `VerifyCodeFixWithEndOfLine` | 2 pass |
| RH8305 `VerifyFixAllIndentsElementsBehindEachOtherAsFixingThemOneByOne` (LF, CRLF) | SHARED-FIX-002, RH8305-004 | `VerifyEachCodeFixWithEndOfLine` | 2 fail |
| RH8307 `VerifySpecificationExampleFixSeparatesNestedElements` (spec; LF, CRLF) | RH8307-004 | `VerifyCodeFixWithEndOfLine` | 2 fail |
| RH8307 `VerifySpecificationExampleFixKeepsTheIndentationOfTheLineAsWritten` (spec, 14A; LF, CRLF) | RH8307-004 | `VerifyCodeFixWithEndOfLine` | 2 pass |
| RH8307 `VerifyReportedElementsBehindEachOtherAreFixed` (no indentation; LF, CRLF) | RH8307-004 | `VerifyEachCodeFixWithEndOfLine` | 2 pass |
| RH8307 `VerifyFixAllIndentsElementsBehindEachOtherAsFixingThemOneByOne` (LF, CRLF) | SHARED-FIX-002, RH8307-004 | `VerifyEachCodeFixWithEndOfLine` | 2 fail |
| **`tests/Reihitsu.Core.Test/DocumentationCommentUtilitiesTests`** (decision 15) | | direct call | |
| `IsInlineElementDecidesByTheName` (19 names) | FMT-DOC-017 | | 19 pass |
| `GetContentSpanReachesFromTheFirstToTheLastContent` (9 contents) | none (shared utility) | | 9 pass |
| `GetContentSpanReturnsNullWithoutContent` (3 contents) | none | | 3 pass |
| `IsInlineElementRejectsNullElement`, `GetContentSpanRejectsNullElement` | none | | 2 pass |

## Finding

SHARED-FIX-002: the result of Fix All must equal the result of the single fixes applied one after another in document order. Input, both elements reported by RH8307:

```csharp
///   <remarks>First line.
///       Second line.</remarks><example>Third line.
///   Fourth line.</example>
```

One fix after another (`scripts/apply-fix.sh RH8307`, LF and CRLF), the expected value of the test:

```csharp
///   <remarks>
///   First line.
///       Second line.
///   </remarks><example>
///   Third line.
///   Fourth line.
///   </example>
```

Fix All in the document:

```csharp
///   </remarks><example>
///       Third line.
///   Fourth line.
///       </example>
```

RH8305 does the same with two summaries behind each other. Without the deeper indentation the two results are equal (`VerifyReportedElementsBehindEachOtherAreFixed`). The expected value follows from SHARED-FIX-002 and 14A: the second single fix reads the line that the first one has written. The difference is one of white space alone; no text is lost. It exists since `ae57c08`, through 4A; whether `main` differs was not run. No earlier handover names it, and neither RH8305-004 nor RH8307-004 nor FMT-PIPE-032 mentions Fix All. The corpus was not searched for it.

## Existing outputs searched

A script went through every `///` line of `tests/` for two elements next to each other of which neither is inline: 87 lines in 11 files. Only `ElementThatStartsBehindAMovedEndTagStaysOnItsLine` asserts an output that changes. The rest are, by reading:

- RH8107, RH8202, RH8205, RH8304, RH8308, RH8309: inputs and outputs of rules whose fixes do not lay out documentation elements.
- `DocumentationCommentWithoutOwnEndTagTests`: a comment with an element without an end tag (FMT-DOC-013).

## Not covered, and why

- **FMT-USING-006 and FMT-PIPE-037 with adjacent elements.** Same as in 06-test-implementer.md: the first reaches the same text normalization that `ElementsOfACommentMovedFromBehindCodeAreSeparated` runs, the second never reaches the phase.
- **A second pass after a fix of 14A** (10-spec-author.md, *Internal choices*, last item): it follows from FMT-DOC-010 and 13A, which `MovedElementIsIndentedAsTheStartTagInFrontOfIt` pins.
- **RH8304 fix, RH8305 and RH8307 analyzers.** Unchanged; existing tests pin them.
- **Failure classes.** Covered: FC-002, FC-003, FC-008 (the adjacent spans), FC-010, FC-012, FC-013 (RH8304), FC-017, FC-027, FC-030. No C# token or gap changes, so the gap, ownership, and tab matrices do not apply; no shape is declared unsupported. FC-046: no time-bounded test; whether the change adds a walk per element is for the audit.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DocumentationAdjacentElementTests|FullyQualifiedName~DocumentationElementTagLayoutTests|FullyQualifiedName~DocumentationMovedLineIndentationTests|FullyQualifiedName~ReihitsuFormatterDocumentationElementTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH8304|FullyQualifiedName~RH8305|FullyQualifiedName~RH8307"
scripts/test.sh --project core --filter "FullyQualifiedName~DocumentationCommentUtilitiesTests"
scripts/test.sh --project architecture
```

Results: formatter 21 failed, 42 passed; core 76 passed; architecture 368 passed, so FMT-DOC-020 is covered (run before the two Fix All tests were added). Analyzer: RH8304, RH8305, and RH8307 4 failed, 170 passed; with the Fix All tests, RH8305 and RH8307 8 failed, 134 passed.

## Follow-up candidates

_None._
