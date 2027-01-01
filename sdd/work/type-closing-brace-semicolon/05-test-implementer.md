Role: test implementer
Commit: c70e967
Verdict: tests written

`RH3108*` below stands for `RH3108DeclarationsMustNotHaveSemicolonBehindClosingBrace*` in `tests/Reihitsu.Analyzer.Test/Clarity/`. "Red: type" means that the test does not compile yet, because `RH3108DeclarationsMustNotHaveSemicolonBehindClosingBraceAnalyzer` and `…CodeFixProvider` do not exist; they are the names in the spec's *Code owners*. Until they exist, all of `Reihitsu.Analyzer.Test` and every project that references it fail to compile (`CS0246`, no other error).

## Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH3108*AnalyzerTests.SpecificationExampleOfEveryDeclarationKindIsReportedAndFixed` | RH3108-001, RH3108-004, RH3108-005 | `VerifyFixAllInOneIterationWithEndOfLine` | red: type |
| `….SpecificationExampleOfDeclarationsWithoutTheSemicolonIsNotReported` | RH3108-001 | `Verify` | red: type |
| `….SemicolonOnALineOfItsOwnBehindEveryDeclarationKindIsReportedAndFixed` (9 rows) | RH3108-001, RH3108-005 | `VerifyCodeFixWithEndOfLine`, LF and CRLF | red: type |
| `….SemicolonsInAFileScopedNamespaceAreReportedAndTheNamespacesIsNot` | RH3108-001, RH3108-005 | `VerifyFixAllInOneIterationWithEndOfLine` | red: type |
| `….EveryPartOfAPartialTypeIsReportedOnce` | RH3108-001, RH3108-004 | `Verify` | red: type |
| `….SemicolonBehindAClassOnOneLineIsReportedAndFixed` (decision 3) | RH3108-001, RH3108-005 | `VerifyCodeFixWithEndOfLine` | red: type |
| `….SemicolonWithoutAClosingBraceInFrontOfItIsNotReported` (3 rows) | RH3108-001 | `Verify` | red: type |
| `….SpecificationExampleOfEmptyDeclarationsIsReportedInEveryLanguageVersion` (C# 11, 12, latest) | RH3108-002 | `Verify` | red: type |
| `….SpecificationExampleOfEmptyDeclarationsKeepsTheBraces` | RH3108-002, RH3108-005 | `VerifyFixAllInOneIterationWithEndOfLine` | red: type |
| `….FixesOfAnEmptyClassGiveTheSemicolonDeclarationInEitherOrder` | RH3108-002, RH3108-005 | `Verify`, and RH5412's verifier | red: type |
| `RH3108*AnotherBuildTests.SpecificationExampleOf…` (4 tests) | RH3108-003 | `VerifyWithPreprocessorSymbols` | red: type |
| `….ConditionThatKeepsTheSemicolonKeepsItFromBeingReported` (13 rows) | RH3108-003 | `Verify`, LF and CRLF | red: type |
| `….DirectiveThatKeepsNothingLetsTheSemicolonBeReported` (8 rows) | RH3108-003 | `Verify`, LF and CRLF | red: type |
| `RH3108*SharedLineTests.SpecificationExampleOfRemovedSemicolons`, `….WhitespaceAroundTheRemovedSemicolon` (8 rows), `….ClosingBraceEndsItsLineAsTheLineOfTheSemicolonEnded` | RH3108-005 | `VerifyFixAllInOneIterationWithEndOfLine`, `VerifyCodeFixWithEndOfLine`, `VerifyExactCodeFix` | red: type |
| `….SpecificationExampleOfCodeBehindASemicolonOnTheLineOfTheBrace`, `….SpecificationExampleOfCodeBehindASemicolonThatStartsItsLine`, `….WhitespaceAroundASemicolonWithCodeBehindIt` (7 rows) | RH3108-006 | the same | red: type |
| `….DocumentationCommentBehindTheSemicolonStaysOnItsLine` (5 rows) | RH3108-006 | `VerifyCodeFixInEveryDocumentationMode` | red: type |
| `….FixAllCorrectsSemicolonsThatShareALine` (4 rows; FC-008, FC-026) | RH3108-006 | `VerifyFixAllInOneIterationWithEndOfLine` | red: type |
| `RH3108*CommentTests.SpecificationExampleOfTextInFrontOfTheSemicolonOffersNoFix` | RH3108-007 | `VerifyNoCodeFixIsOffered` | red: type |
| `….TextInFrontOfTheSemicolonOffersNoFix` (16 gaps, each behind a class, an enum, and a namespace) | RH3108-007 | `VerifyNoCodeFixIsOfferedInEveryDocumentationMode` | red: type |
| `….SpecificationExampleOfACommentBelowTheSemicolonIsFixed` | RH3108-007 | `VerifyCodeFixWithEndOfLine` | red: type |
| `….TextBelowTheSemicolonStays` (7 rows) | RH3108-005, RH3108-007 | `VerifyCodeFixWithEndOfLine` | red: type |
| `….CommentOnALineTheFixWouldChangeOffersNoFix` (9 rows) | SHARED-FIX-017 | `VerifyNoCodeFixIsOffered` | red: type |
| `….CommentInFrontOfTheBraceKeepsItsLineWhereTheSemicolonIsOnALaterLine` | RH3108-007, SHARED-FIX-017 | `VerifyCodeFixWithEndOfLine` | red: type |
| `….FixAllLeavesASemicolonBehindACommentUncorrected` | RH3108-007 | `VerifyEachFixAllApplicationWithEndOfLine` | red: type |
| `RH3108*AnalysisCostTests` (3 tests) | none; FC-046 | `AnalysisCostVerifier.AssertNodeAnalysisGrowsLinearlyAsync`, which runs syntax-node actions only | red: type |
| `Formatter/Formatting/RH3108*FormatterTests.VerifyFormatterRemovesTheReportedSemicolons` | FMT-STRUCT-031 | `VerifyFormatter` | red: type |
| `….VerifyFormatterKeepsTheSemicolonThatIsNotReported` (3 rows) | RH3108-003, FMT-STRUCT-031 | `VerifyFormatter` | red: type |
| `DeclarationClosingBraceSemicolonExtensionBlockTests.SpecificationExampleOfExtensionBlockBelowAConditionalDirectiveKeepsTheSemicolon` (`Reihitsu.Formatter.Test/Regression/Structural/`) | FMT-STRUCT-031 | `AssertRuleResult` | red: the semicolon is removed |
| `….SpecificationExampleOfExtensionBlocksNotBelowAConditionalDirectiveLosesTheSemicolon` | FMT-STRUCT-031 | `AssertRuleResult` | green (other side) |
| `….ConditionalDirectiveInFrontOfAnExtensionBlockKeepsTheSemicolon` (6 rows) | FMT-STRUCT-031 | `AssertRuleResult` | red: the semicolon is removed |
| `….ConditionalDirectiveInFrontOfAnotherDeclarationLosesTheSemicolon` (4 rows) | FMT-STRUCT-031 | `AssertRuleResult` | row "second block below the group" red, as its first block loses the semicolon; the other three green (other side) |
| `RH5404ElementMustNotBeOnSingleLineAnotherBuildTests.VerifyOwnSemicolonOfAnExtensionBlockBelowAConditionalDirectiveStaysInTheFix` | RH5404-004, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | red: the semicolon is removed |

The three code-fix classes derive from `BatchCodeFixTestsBase`, so each also verifies one Fix All scenario. `CostTestCategoryTests` in `Reihitsu.ArchitectureTests` lists the new cost class.

**How red and green were observed.** In a throwaway worktree outside the repository, now removed, with a scratch rule that exists only to compile the tests. With a rule that reports nothing, every test that expects a diagnostic failed on the number of diagnostics; the tests that expect none passed, as they must. With a scratch rule and fix, and the scratch condition for an extension block in the shared helper, all 151 tests of the `RH3108` and RH5404 (*another build*) classes, the three cost tests, and the 966 formatter tests whose names contain `Semicolon` or `ExtensionBlock` passed, so the tests agree with each other. Every expected value comes from a spec example or requirement, none from the scratch code; the one spec example that failed on the scratch rule in a further build is under *Spec problem*. The red results of the formatter class were also observed on this branch.

## Existing tests that assert a changed output

None. All RH5404, RH5110, and RH5412 tests and the formatter tests named above pass unchanged with the semicolon of an extension block below a conditional directive kept.

## Spec problem

RH3108-003, third example, class `V`. The example speaks of the build that defines neither symbol, and there the semicolon is reported. In the build that defines `X`, `public` is the declaration's first token, so `#endif` stands in the trivia of `class`, inside the declaration, and FMT-STRUCT-031 keeps the semicolon: it is not reported. This contradicts two statements of the Why: that the directives stand in the same places in every build configuration, and that the reason therefore holds in each of them, which is what the reference to SHARED-DIAG-008 rests on. The normative sentence is not affected, as it speaks of "the syntax tree of the analyzed build". The test runs the example without `X` only, with and without `DEBUG`; the other three examples run in all four builds. No test pins the `X` build of `V`.

## Not covered, and why

- **Deeply nested declarations, each with a semicolon (skeptic's cost cell; FC-046).** No test. Roslyn's own analysis is already quadratic in the nesting depth of types, so a linear bound fails for a rule that does nothing: from depth 100 to 800 (linear is 8), a rule that reports nothing took about 46 and 206 ms (ratio per analysis 36), and a rule that reports every semicolon without calling the shared helper about 124 and 5297 ms (ratio 341). With today's helper the ratios were 52 and 311. Calling the helper at depth 800 cost about 0.2 s in total. The width axis is tested.
- **Cost of the code fix.** The requirements ask for one removal per diagnostic and no walk; if the fix gains one, FC-046 needs a test.
- **A semicolon the parser gives to a declaration with a missing closing brace.** No input found: in 15 fixtures, no declaration with a missing closing brace owned a semicolon. The test uses the nearest inputs, a semicolon behind a body that is never closed.
- **RH5412 silent with C# 11 and reporting an empty class with a semicolon.** Pinned by `RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests` and `EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests`.
- **The RH5110 fix on an extension block below a conditional directive.** Like the RH5404 fix, it formats the block through `ReihitsuFormatter`, whose only decision is `DeclarationClosingBraceSemicolonRemovalTransform` → `KeepsSemicolonBehindClosingBrace` (`rg KeepsSemicolonBehindClosingBrace src`); the RH5404 test covers that call.
- **Title, message, rule page, package README, resources.** Pinned by `AnalyzerPackageMetadataTests`, `AnalyzerResourcesTests`, `CodeFixResourcesTests`, and `RuleDocumentationExampleTests`.
- **A tab in the gap.** SHARED-FIX-015 withholds every fix in such a file.
- **Failure classes that cannot reach the change.** FC-006, FC-018, FC-022 to FC-025, FC-029, FC-036, FC-045: no expression, name, or literal is rewritten or read. FC-038 to FC-043: no shape is declared unsupported. FC-012: no phase writes the semicolon.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH3108|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnotherBuild"
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolon"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH3108"
scripts/test.sh --project architecture
```

`--project architecture` does not compile on this branch before the two types exist, because it references `Reihitsu.Analyzer.Test`. In the worktree with the scratch rule it passed.

## Output questions

_None._

## Architecture findings

_None._

## Follow-up candidates

_None._
