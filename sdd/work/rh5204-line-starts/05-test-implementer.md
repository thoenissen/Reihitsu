Role: test implementer
Commit: 0f83cf9
Verdict: tests written

New class `RH5204IndentationMustUseFourSpacesPerScopeLevelLineStartTests` (`tests/Reihitsu.Analyzer.Test/Formatting/`), three tests added to `RH5204IndentationMustUseFourSpacesPerScopeLevelFormatterTests`, two existing tests changed. On the unchanged code, the focused run over RH5204 gives 42 red and 118 green of 160. Every red test fails on the number of reported diagnostics, before any fix is compared.

Helpers: `VerifyEveryLineIsFixed` checks the marked diagnostics, one application per diagnostic on the raw text, and one Fix All iteration, under LF and CRLF. `VerifyNothingIsReported` and `VerifyMarkedLinesAreReported` run under LF and CRLF.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `MisindentedMembersAccessorsAndStatementsAndTheirAttributeListsAreReportedAndFixed` | RH5204-001, RH5204-005, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `StatementsThatStartWithATypeAnOperatorOrAParenthesisAndEnumMembersAreReportedAndFixed` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `AttributeListsOfATypeInTheFileAndInAnotherTypeAreReportedAndFixed` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `AttributeListsOfEveryKindOfTypeInANamespaceAreReportedAndFixed` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `MembersThatStartWithANameATildeOrAParenthesisAreReportedAndFixed` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `MembersOfAnExtensionBlockAreReportedAndFixed` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `CommentAndConditionalCodeBetweenAttributeListsAndTheDeclarationAreEachJudgedOnTheirOwn` | RH5204-001, RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `AttributeListOfALocalFunctionIsReportedAndFixed` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `StatementsInUnbracedBodiesSwitchSectionsAndBehindLabelsAreReportedAndFixed` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `TopLevelStatementsAreReportedAndFixed` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `UsingDirectivesAndAttributeListsOfTheFileAreReportedAndFixed` | RH5204-001, RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `ModuleAttributeListIsReportedAndItsWrappedArgumentIsNot` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `EveryKindOfUsingDirectiveIsReportedAndFixed` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `ExternAliasDirectivesAreReportedAndFixed` | RH5204-001, RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `WhileOfADoStatementAndTheCommentAboveItAreReportedAndFixed` | RH5204-001, RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `WhileOfADoStatementStandsAtTheLevelOfItsDoInUnbracedStatements` | RH5204-001, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `TokensInsideAConstructThatStartsOnAnEarlierLineAreNotReported` | RH5204-001 | `VerifyNothingIsReported` | green |
| `ClausesOfADeclarationOrAStatementAreNotReported` | RH5204-001 | `VerifyNothingIsReported` | green |
| `AttributeListsInsideAParameterListOrALambdaAreNotReported` | RH5204-001 | `VerifyNothingIsReported` | green |
| `TokenBehindAConditionalModifierIsNotReported` | RH5204-001 | `VerifyNothingIsReported` | green |
| `SemicolonBehindTheClosingBraceOfATypeIsNotReported` | RH5204-001 | `VerifyNothingIsReported` | green |
| `WrappedLinesOfDirectivesAndFileAttributeListsAndTheirCommentsAreNotReported` | RH5204-001, RH5204-002 | `VerifyNothingIsReported` | green |
| `WrappedLineOfAnExternAliasDirectiveIsNotReported` | RH5204-001 | `VerifyNothingIsReported` | green |
| `LinesInsideTheBlockBodyOfALambdaOrAnAnonymousMethodAreNotReported` | RH5204-001, RH5204-002, RH5204-004 | `VerifyNothingIsReported` | green |
| `TokenBehindTheClosingLineOfAMultiLineCommentIsNotReportedWhateverItIs` | RH5204-001, SHARED-BLANK-008 | `VerifyNothingIsReported` | green |
| `StatementAndMemberBehindACommentThatStartsTheLineAreJudgedByTheComment` | RH5204-001, RH5204-006, SHARED-COMMENT-011 | `VerifyEveryLineIsFixed` | red |
| `TabIndentedLineThatStartsWithATypeOrAnIdentifierIsNotReported` | RH5204-004 | `VerifyNothingIsReported` | green |
| `LinesOnWhichALiteralStandsOrStartsAreReportedAndFixed` | RH5204-001, RH5204-004, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `StartLinesOfEveryKindOfMultiLineLiteralAreReportedAndTheLinesInsideAreKept` | RH5204-001, RH5204-004, RH5204-006, SHARED-DIAG-003 | `VerifyEveryLineIsFixed` | red |
| `LinesThatStartInsideALiteralOrInItsHoleAreNotReported` | RH5204-001, RH5204-002, RH5204-004 | `VerifyNothingIsReported` | green |
| `DocumentationCommentAttributeListAndMemberWithLiteralsAreReportedAndFixed` | RH5204-001, RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `FixKeepsTheLaterLinesOfARawStringAndOfAWrappedCall` | RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `FixMovesFileAttributeListsAndLastCommentAlone` | RH5204-001, RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `CommentsAboveLinesThatStartWithATypeOrAnIdentifierAreReportedAndFixed` | RH5204-002, RH5204-006 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `CommentsAboveUsingDirectivesFileAttributeListsAndWhileAreReportedAndFixed` | RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `CommentAtTheEndOfTheFileIsReportedAndFixed` | RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `EveryKindOfCommentAtTheEndOfTheFileIsReportedAndFixed` | RH5204-002, RH5204-005, RH5204-006 | `VerifyCodeFixInEveryDocumentationMode` | red |
| `RunOfDocumentationCommentLinesAtTheEndOfTheFileMovesAsAWhole` | RH5204-002, RH5204-005, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `CommentAtTheEndOfTheFileBehindADirectiveIsReportedAndFixed` | RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `CommentsInAFileWithoutCodeAreReportedAndFixed` | RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `CommentAtTheEndOfAFileWithAFileScopedNamespaceIsReportedAndFixed` | RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `CommentsInPlaceAtTheEndOfTheFileAreNotReported` | RH5204-002, RH5204-004 | `VerifyNothingIsReported` | green |
| `CommentThatEndsOnTheLineOfTheTokenBehindItIsReportedAndFixed` | RH5204-002, RH5204-006 | `VerifyEveryLineIsFixed` | red |
| `CommentAboveALineIndentedWithATabIsReported` | RH5204-002, RH5204-004 | `VerifyMarkedLinesAreReported` | red |
| `CommentAboveAWrappedArgumentOrALambdaBodyIsNotReported` | RH5204-002 | `VerifyNothingIsReported` | green |
| `CommentBehindAByteOrderMarkIsFixedAndTheMarkIsKept` | RH5204-002, RH5204-006 | `VerifyCodeFixWithEndOfLine` | red |
| `StatementThatStartsWithALongWrappedChainIsAnalyzedInLinearTime` | FC-046 (no tag) | `AssertAnalysisGrowsLinearlyAsync` | red |
| `MemberBehindManyAttributeListsIsAnalyzedInLinearTime` | FC-046 (no tag) | `AssertAnalysisGrowsLinearlyAsync` | red |
| `VerifyFormatterFixesMembersAndStatementsThatStartWithATypeAnIdentifierOrAnAttributeList` | RH5204-001, RH5204-002 | `VerifyFormatter` | red |
| `VerifyFormatterFixesDirectivesFileAttributeListsAndTheLastComment` | RH5204-001, RH5204-002 | `VerifyFormatter` | red |
| `VerifyFormatterFixesLinesThatHoldALiteral` | RH5204-001, RH5204-004 | `VerifyFormatter` | red |
| `FixAllCorrectsEveryDiagnostic` of the new class: a file indented by two spaces with every kind of line, 23 diagnostics | SHARED-FIX-001, SHARED-FIX-002 (tags of the base class) | `BatchCodeFixTestsBase` | red |
| `VerifyEmbeddedIfBehindMultiLineCommentIsFixedWithOneApplicationPerDiagnostic` (changed) | RH5204-006, SHARED-FIX-001 | `Verify` | red |
| `VerifyEmbeddedIfBehindMultiLineCommentIsFixedWithOneApplicationPerDiagnosticWithCarriageReturnLineFeed` (changed) | RH5204-006, SHARED-FIX-001 | `Verify` | red |
| `GetNonFormattableLineIndicesReturnsLinesForAllSupportedStringVariants` in `FormattingTextAnalysisUtilitiesTests` (was `GetStringLineIndices…`) | none | direct call | green |

Existing tests changed:

- The two `VerifyEmbeddedIf…` tests share one input. Its statement `X();` stands in the wrong column, so RH5204-001 now demands a third diagnostic and column 16 for it.
- The Core test calls `GetNonFormattableLineIndices` instead of `GetStringLineIndices`, with the same expected lines, so decision 7 of `00-lead.md` stays open to the implementer. Nothing outside `FormattingTextAnalysisUtilities` and the analyzer calls `GetStringLineIndices` now.

Existing tests left: I searched the test projects for `RH5204`, and ran the other classes that could hold a changed output. RH7304 and the tests tagged SHARED-BLANK-008 or SHARED-COMMENT-011 outside RH5204 (104) are green; `02-spec-author.md` reports them green with the changed behavior too. No further test asserts an output the change doc changes.

## Scenarios (bug fix)
_Not a bug fix._

## Expected values and the prototype

Every expected value comes from the spec examples and requirements. After writing them, I ran the tests against the spec author's prototype in `/tmp/proto` to find faulty fixtures. Four failed:

- Three were faults of my tests, corrected from the specs: a file with a tab gets no fix (SHARED-FIX-015), so the comment above a tab line is only checked as reported; the formatter writes a getter with one `return` as `get => …;` (my input held the block form); a `///` run was also checked with documentation comments unparsed, where its lines are separate comments.
- `StatementThatStartsWithALongWrappedChainIsAnalyzedInLinearTime` failed as a real finding, below. With a throwaway change of the prototype's predicate, all 160 tests pass, so the test can be met inside the predicate.

## Finding: cost of a long wrapped chain

A statement that starts with a chain of calls, each on its own line, measured for 250 and 2,000 links (Debug build, wall-clock time of one analysis of the large input). A linear cost gives a ratio of about 8; the test's bound is 20.

| Code | Time | Ratio |
|---|---|---|
| Unchanged analyzer (chain in the right column) | 140 ms | 38 (processor time 28) |
| Prototype | 655 ms | 54 (processor time 53) |

The unchanged analyzer is already quadratic here, and the prototype is about five times slower. The skeptic's measurement ("no growth from 1,000 to 4,000 links") timed the whole script. The catalog's cost matrix demands no quadratic growth in changed code, so the test demands a linear cost.

## Not covered, and why

- **A test of the shared predicate in `Reihitsu.Core`** (decision 6): it does not exist yet, so a test would not compile. Its results are covered through the analyzer tests and, for the formatter, the three new formatter tests and the existing tests tagged FMT-INDENT-034 and FMT-INDENT-040 in `Reihitsu.Formatter.Test`. I did not run those; the implementer's change to the formatter must leave them green.
- **Formatter: CRLF, second pass, single phases:** `VerifyFormatter` checks all three.
- **RH5202 or RH5203 reporting the lines the fix leaves behind** (FC-007): RH5204-006 demands that they stay; `FixKeepsTheLaterLinesOfARawStringAndOfAWrappedCall` pins the columns.
- **Fix in a file with a tab:** SHARED-FIX-015 withholds it in the base class of every provider; `scripts/apply-fix.sh RH5204` on such a file gives `no-fix-offered` on the unchanged code, which this run does not touch.
- **Already pinned by existing RH5204 tests:** misindented braces, `else`, switch labels, enum members without attributes, region directives; keywords and braces behind a multi-line comment; a modifier behind a `/* */` comment; a comment in front of a closing brace; lines indented with a tab that start with a keyword.
- **Gap, removed-token, ordering, tab-width, converted-type, and documentation-ownership matrices:** the fix edits only whitespace at the start of a line.
- **`[return: …]` in front of a finalizer:** not valid on one; the finalizer and the attribute lists are covered apart.
- **FC-031** (summaries in the analyzer) is not testable.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5204"
scripts/test.sh --project analyzer --filter "TestCategory=SHARED-BLANK-008|TestCategory=SHARED-COMMENT-011|FullyQualifiedName~RH7304"
scripts/test.sh --project core --filter "FullyQualifiedName~FormattingTextAnalysisUtilitiesTests"
scripts/test.sh --project formatter --filter "TestCategory=FMT-INDENT-034|TestCategory=FMT-INDENT-040"
scripts/test.sh --project architecture
```

The architecture tests pass (368).

## Follow-up candidates
_None._
