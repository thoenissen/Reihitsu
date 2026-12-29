Role: test implementer
Commit: 818b853
Verdict: tests written

`A` = `Formatting/RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzerTests` (derives from `BatchCodeFixTestsBase`), `F` = `Formatter/Formatting/RH5207AnonymousMethodOpeningBraceShouldBeAlignedFormatterTests`, `L` = `Formatting/RH5205StatementLambdaOpeningBraceShouldBeAlignedAnalyzerTests`, all in `tests/Reihitsu.Analyzer.Test`. Until `RH5207AnonymousMethodOpeningBraceShouldBeAlignedAnalyzer` (`Reihitsu.Analyzer.Rules.Layout`) and `RH5207AnonymousMethodOpeningBraceShouldBeAlignedCodeFixProvider` (`Reihitsu.Analyzer.CodeFixes.Rules.Layout`) exist, the test project does not compile.

## Tests

*Expected now* is the result with a stub analyzer that reports nothing, red or green. The green ones are the not-reported sides of a boundary.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `A.SpecExampleBraceInAnotherColumnOrOnTheLineInFrontIsReported` | RH5207-001, RH5207-003 | `Verify`, LF/CRLF | red |
| `A.SpecExampleBraceInTheAnchorColumnIsNotReported` | RH5207-001 | `Verify`, LF/CRLF | green |
| `A.SpecExampleCommentsNextToTheBraceAreJudgedByTheLineTheyStart` | RH5207-001, SHARED-COMMENT-011, SHARED-COMMENT-012 | `Verify`, LF/CRLF | red |
| `A.DocumentationCommentsNextToTheBraceAreJudgedLikeOrdinaryComments` | RH5207-001, SHARED-COMMENT-011, SHARED-COMMENT-012 | `VerifyInEveryDocumentationMode` | red |
| `A.BraceBehindCommentThatSpansLinesFromAnotherColumnIsReported` (`before`, `tail` of the skeptic) | RH5207-001, SHARED-COMMENT-012 | `Verify`, LF/CRLF | red |
| `A.BraceBelowDelegateOnALineOfItsOwnIsNotReported` | RH5207-001 | `Verify`, LF/CRLF | green |
| `A.BraceInTheAnchorColumnBehindDirectiveIsNotReported` | RH5207-001 | `Verify`, LF/CRLF | green |
| `A.SpecExampleBlockOnOneLineIsNotReported`, `A.EmptyBlockOnOneLineBelowDelegateIsNotReported` | RH5207-002 | `Verify`, LF/CRLF | green |
| `A.SpecExampleBlockWithCodeNextToItsBracesIsReported`, `A.BlockWhoseOnlyLineBreakIsInACommentIsReported` | RH5207-002 | `Verify`, LF/CRLF | red |
| `A.LambdaBlockIsNotReported` | none (non-goal), FC-002 | `Verify` | green |
| `A.MissingBlockIsNotReported` | RH5207-001 | `Verify` without compiler diagnostics, LF/CRLF | green |
| `A.SpecExampleFixLaysOutTheAnonymousMethod` | RH5207-004, SHARED-FIX-002 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `A.SpecExampleFixKeepsTheCodeAroundTheAnonymousMethod` | RH5207-004, SHARED-FIX-006 | `VerifyCodeFixWithEndOfLine` | red |
| `A.SpecExampleFixKeepsDirectivesAndExcludedCode`, `A.FixKeepsConditionalDirectivesAroundTheBraceAndInsideTheBlock` | RH5207-004, SHARED-DIAG-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `A.SpecExampleNoFixIsOfferedForARegionInsideTheBlock`, `A.NoFixIsOfferedForARegionInFrontOfTheBrace` | RH5207-004, SHARED-FIX-010 | `VerifyNoCodeFixIsOffered`, LF/CRLF | red |
| `A.SpecExampleFixAllLaysOutNeighbouringArguments`, `A.FixAllLaysOutThreeAnonymousMethodsInAChain` | RH5207-004, SHARED-FIX-002, FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `A.SpecExampleNoFixIsOfferedForACommentOnTheLineTheFixSplits`, `A.NoFixIsOfferedForBracesBehindCommentsThatSpanLinesOrForACommentInFrontOfDelegate` | RH5207-004, SHARED-FIX-010, SHARED-FIX-017 | `VerifyNoCodeFixIsOffered`, LF/CRLF | red |
| `A.FixLeavesABlockOnOneLineInFrontOfTheReportedOne` | RH5207-002, RH5207-004, FC-026 | `VerifyCodeFixWithEndOfLine` | red |
| `A.FixPutsCodeNextToTheBracesOnLinesOfItsOwn` | RH5207-004, FC-022 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `A.FixKeepsCommentsOnLinesItOnlyMoves` | RH5207-004, SHARED-COMMENT-011, FC-019, FC-021 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `A.FixJoinsAModifierAndDelegateOnSeparateLines` | RH5207-004 | `VerifyFixAllInOneIterationWithEndOfLine` | red |
| `A.FixPutsTheBlockUnderTheAnchorOfEveryCombinationOfModifiers` (7 rows) | RH5207-001, RH5207-004 | `VerifyCodeFixWithEndOfLine`, both causes, LF/CRLF | red |
| `A.FixPutsTheBlockUnderDelegateInEveryParent` (29 rows) | RH5207-001, RH5207-004, FC-027 | `VerifyCodeFixWithEndOfLine`, both causes, LF/CRLF | red |
| `A.NoFixIsOfferedInAFileWithASyntaxError` | SHARED-FIX-011 | `VerifyNoCodeFixIsOfferedOnceASyntaxErrorIsAdded` | red |
| `A.FixAllCorrectsEveryDiagnostic` (inherited; nested scenario) | SHARED-FIX-001, SHARED-FIX-002 | `GetFixAllScenario` | red |
| `F.VerifyFormatterFixesViolation` | RH5207-001, FMT-INDENT-031, FC-013 | `VerifyFormatter` | red |
| `F.FormattedAnonymousMethodsAreNotReported` | RH5207-001, FMT-INDENT-031, FC-013 | `VerifyFormatter` | green |
| `F.FormattedAnonymousMethodsBehindCommentsAndDirectivesAreNotReported` | RH5207-001, SHARED-DIAG-010, FC-013 | `VerifyFormatter` | green |
| `L.FixAllLaysOutNeighbouringLambdasInOneApplication`, `L.FixAllLaysOutLambdasInAChainInOneApplication` (adjacent fix) | SHARED-FIX-002, FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | red on unchanged RH5205: "Expected '1' iterations but found '2'" (neighbours), other content after Fix All (chain) |

Changed existing test: `AnalyzerPackageMetadataTests` lists RH5207 next to RH5205 among the messages that intentionally differ from their title. No other existing test asserts an output the change doc changes: the RH5205 tests stay as they are, and `rg` for RH5205, anonymous methods, and Fix All found none.

How the tests were checked: expected values come from the spec examples and requirements. In a throwaway worktree, now deleted, all listed tests ran against a stub (results above) and against a trial implementation of the spec's condition, where all of them and `scripts/test.sh --project architecture` (368) passed. The trial supplied no expected value; it only showed that the tests compile and agree with each other.

## Not covered, and why

- **Message and title text:** the architecture test `TestSourcesQuoteNoResourceText` forbids quoting a resource text in a test. The title is pinned against the rule page by `AnalyzerPackageMetadataTests`; no test pins the message, so it has to be compared with `00-lead.md`, answer 2, by reading.
- **Rule page examples, README row, resources:** `RuleDocumentationExampleTests`, `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, and `CodeFixResourcesTests` pin them.
- **Formatter output, second pass, holes of moved literals:** unchanged; `AnonymousMethodAlignmentTests` and `AnonymousMethodHoleAlignmentTests` pin it.
- **A brace of a block whose closing brace is missing:** a syntax error; no requirement states an output.
- **C# 10 interpolation:** a block that spans lines there does not compile (CS8967).
- **Tabs in the file:** SHARED-FIX-015 is applied by the shared provider base, not by the rule.
- **RH5205 and a brace behind a comment tail:** a register entry in `00-lead.md`, not part of this run.
- **FC-006, FC-018, FC-023 to FC-025, FC-036, FC-045:** no token is built, renamed, or typed. **FC-010 to FC-012, FC-038 to FC-043:** no formatter phase or unsupported shape changes. **FC-046:** nothing in the spec asks for a walk over nodes; the auditor checks the code.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5207|FullyQualifiedName~RH5205|FullyQualifiedName~AnalyzerPackageMetadataTests|FullyQualifiedName~RuleDocumentationExample"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
