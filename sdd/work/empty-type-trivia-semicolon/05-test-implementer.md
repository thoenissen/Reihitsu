Role: test implementer
Commit: 3be7c7405b2b1fabe082bfe7b82d48657effd5c3
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from SHARED-EMPTY-006 to -008 (spec text and examples) and the change doc; none come from code. `⏎` is a line break below.

All fix tests use `VerifyCodeFixWithEndOfLine`, `VerifyEachCodeFixWithEndOfLine`, or `VerifyFixAllInOneIterationWithEndOfLine`, each under LF and CRLF. These helpers check the markup diagnostics, run the verifier's iterative and Fix All application with re-analysis of the result, and apply the fix once to the raw text with an exact comparison that includes line endings. That covers one-pass convergence (FC-007, FC-017). The no-fix tests use `VerifyNoCodeFixIsOffered`.

On this head, every new fix test fails for the right reason: `Iterative code fix application … did not match`, and the actual text equals the input, because no fix is offered (checked in the diff output of `VerifySpecificationExampleOfDirectivesBetweenClosingBraceAndSemicolonIsFixed`, among others). Every no-fix test passes. Run: 54 failed (27 tests × LF/CRLF) and 385 passed, over `RH541*` and the RH5412 formatter tests. `scripts/test.sh --project architecture` passes 282/282, so SHARED-EMPTY-006, -007, and -008 are now covered.

## Tests

File: `tests/Reihitsu.Analyzer.Test/Formatting/RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.cs` unless noted.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleOfCommentBetweenClosingBraceAndSemicolonIsFixed` (A, B, C, E; replaces the stale `…IsReportedWithoutCodeFix`) | SHARED-EMPTY-006 | `VerifyEachCodeFixWithEndOfLine` | fail (no fix) |
| `VerifySpecificationExampleOfCommentBehindTheSemicolonFollowsOnTheNextLine` (I) | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifySpecificationExampleOfDirectivesBetweenClosingBraceAndSemicolonIsFixed` (P, S; replaces class B of the stale directive test) | SHARED-EMPTY-006, SHARED-EMPTY-007 | `VerifyEachCodeFixWithEndOfLine` | fail |
| `VerifyConditionalGroupWithAnElseThatOpensAndClosesInTheGapKeepsTheFix` (`#if X⏎#else⏎#endif` in the gap) | SHARED-EMPTY-007 (offered side, FC-003) | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifySpecificationExampleOfBlankLinesBetweenClosingBraceAndSemicolonIsFixed` | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifySeveralBlankLinesInFrontOfACommentOfTheGapStayAsWritten` (skeptic cell 16) | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifySpecificationExampleOfCommentOfTheGapKeepsItsColumn` (also skeptic g19: the parent's `}` behind) | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyCommentsOfTheGapInOtherColumnsKeepTheirColumns` (g14: columns 0 and 8) | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyTabInFrontOfACommentOfTheGapStays` (g17) | SHARED-EMPTY-006; tab-width matrix | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifySpecificationExampleOfDeclarationBehindTheSemicolonOnItsLineIsSeparated` | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifySpecificationExampleOfCodeBehindTheSemicolonStartsInTheDeclarationsColumn` (namespace B, C, D, H) | SHARED-EMPTY-006 | `VerifyEachCodeFixWithEndOfLine` | fail |
| `VerifyBlockCommentOnItsOwnLineInFrontOfTheSemicolonKeepsItsLine` (g15: `/* c */ ;⏎class E;` → `class B;⏎/* c */⏎class E;`) | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyDeclarationBehindTheSemicolonStaysBehindABlockCommentOnItsOwnLine` (`/* c */ ; class E;` → `class B;⏎/* c */ class E;`) | SHARED-EMPTY-006 (the "Otherwise it stays behind what precedes it" side, FC-003) | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyBlockCommentThatEndsItsLineInFrontOfTheSemicolonKeepsItsLine` (cell 5; replaces the stale `VerifyCommentOnItsOwnLine…WithoutCodeFix`, whose `// note` input example B now covers) | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyWhitespaceBehindABlockCommentOnTheBraceLineGoesWithTheSemicolon` (g18) | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyMultiLineBlockCommentEndingOnTheSemicolonLineFollowsTheNewSemicolon` (g25) | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyCommentInFrontOfTheNextDeclarationStaysInFrontOfIt` (leading trivia of the token behind the `;`) | SHARED-EMPTY-006; matrix *Both sides of a removed token* | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyOneLineEmptyBodyWithCommentBetweenClosingBraceAndSemicolonIsFixed` (`class A { } // note⏎;`) | SHARED-EMPTY-006; matrix *Parents*, form axis | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyClassInFileScopedNamespaceWithCommentBetweenClosingBraceAndSemicolonIsFixed` (g13) | SHARED-EMPTY-006; *Parents* | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyNestedClassWithCommentBetweenClosingBraceAndSemicolonIsFixed` (g12) | SHARED-EMPTY-006; *Parents* | `VerifyCodeFixWithEndOfLine` | fail |
| `FixAllOfTwoClassesWithCommentsBetweenClosingBraceAndSemicolonEqualsTheSingleFixesInOneIteration` (g24) | SHARED-FIX-002, SHARED-EMPTY-006; FC-008 | `VerifyFixAllInOneIterationWithEndOfLine` | fail |
| `VerifyRegionDirectivesBetweenClosingBraceAndSemicolonAreReportedWithoutCodeFix` (`#region R⏎#endregion⏎;`, and g09 `#region R⏎;⏎#endregion`; replaces class A of the stale directive test) | SHARED-FIX-010 | `VerifyNoCodeFixIsOffered` | pass (today it passes through the gap guard; after the change it must pass through `FindUnsupportedSyntax`, FMT-UNSUP-023) |
| `VerifySpecificationExampleOfGapAnotherBuildReadsDifferentlyIsReportedWithoutCodeFix` (A, B, Q, H; replaces the stale `VerifyDisabledTextBetween…`, which was Q) | SHARED-EMPTY-007 | `VerifyNoCodeFixIsOffered` | pass |
| `VerifyDisabledTextOrConditionalDirectiveReachingBeyondTheGapWithholdsTheFix` (h03; h05; `#if !X … #elif Y⏎#endif⏎;` without disabled text) | SHARED-EMPTY-007 | `VerifyNoCodeFixIsOffered` | pass |
| `VerifyEndifInTheGapOfANestedClassWhoseIfStandsInFrontOfItWithholdsTheFix` (h02) | SHARED-EMPTY-007 | `VerifyNoCodeFixIsOffered` | pass |
| `VerifySpecificationExampleOfDocumentationCommentBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix` (M, K, L × None/Parse/Diagnose; replaces the stale `/** note */` test) | SHARED-EMPTY-008; FC-040 | `VerifyNoCodeFixIsOffered(source, documentationMode)` | pass |
| `VerifySpecificationExampleOfCommentsThatAreNotDocumentationCommentsIsFixed` (`////`, `/**/`) | SHARED-EMPTY-008 (fix side, FC-003) | `VerifyEachCodeFixWithEndOfLine` | fail |
| RH5413 `VerifyEmptyStructWithCommentBetweenClosingBraceAndSemicolonIsFixed` | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| RH5414 `VerifyEmptyInterfaceWithCommentBetweenClosingBraceAndSemicolonIsFixed` | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| RH5415 `VerifyEmptyRecordWithCommentBetweenClosingBraceAndSemicolonIsFixed` (`record R(int Value)`) | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| RH5416 `VerifyEmptyRecordStructWithCommentBetweenClosingBraceAndSemicolonIsFixed` | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |
| RH5418 `UnionWithCommentBetweenClosingBraceAndSemicolonIsFixed` (stale `…IsReportedWithoutFix` rewritten: `} /* note */;` → `union U(int, string); /* note */`) | SHARED-EMPTY-006 | `VerifyCodeFixWithEndOfLine` | fail |

Existing tests changed or left:

- Rewritten as listed above: the five stale RH5412 gap tests (the old comment-example, own-line-comment, directive, disabled-text, and documentation-comment no-fix tests) and the RH5418 union no-fix test. None of them is kept as a duplicate.
- `RH5412EmptyClassesShouldUseSemicolonDeclarationsFormatterTests.VerifyFormatterFixesEmptyClassWithCommentBetweenClosingBraceAndSemicolon`: only the summary changed ("which the code fix leaves to the author" removed). Assertion and tags are unchanged.
- Left unchanged, because the change doc keeps their outputs:
  - the RH5404-004 and RH5110-005 tests;
  - the formatter regression tests in `EmptyTypeDeclarationTrailingSemicolonTests` and `DeclarationClosingBraceSemicolonRemovalTests` (the formatter does not change);
  - `Reihitsu.Core.Test` `HasMeaningfulTriviaInFrontOfSemicolon…` (it serves the RH5404 and RH5110 fixes, which do not change).
- No Core test pins `CanConvertSafely` for the gap.

## Not covered, and why

- **End-of-file behind a comment of the gap.** Example: `}⏎// c⏎;` with no line break behind the `;`. SHARED-EMPTY-006 says "exactly one line break stays", but it does not say whether the fix leaves a final line break when the file ended without one. FMT-STRUCT-031 hands this to the cleanup phase, which the node-level fix does not run. Every comment fixture therefore has code or a `}` behind the semicolon. Only spec example I (a comment behind the `;`) and S (a directive, whose line break is part of the directive's structure) end the file. For S I expect the directive's line break to stay (`#pragma warning disable CS0168⏎` at the end). If the lead reads the end of file differently, that one expectation changes.
- **FC-007, other RH diagnostics on the output.** The skeptic observed RH5020 and RH5023 before and after the fix (pre-existing, not raised). The only newly raised one, RH8303 on `} /// d⏎;`, is gone because SHARED-EMPTY-008 withholds that fix.
- **FC-040 on the fix side.** `////` and `/**/` are ordinary comments in every documentation mode, so the fix-side test runs in the harness's default mode only. The withholding side runs in all three modes.
- **Documentation-comment ownership matrix, position axis.** That axis covers attribute lists and modifiers, which the change does not touch. Only the gap's comment kind is reached (SHARED-EMPTY-008).
- **Preprocessor symbol defined.** Example: P with `X` defined. SHARED-EMPTY-007 decides from where the directives stand, not from the evaluated branches, and the undefined-symbol cells already reach both sides of that rule.
- **FC-046, cost.** The change inspects the trivia of one gap, so no walk grows with the input.
- **FC-018, FC-022 to FC-026, FC-029, FC-036, FC-045.** Not reached: no rename, literal, expression body, or type reading is involved.
- **Unsupported shape.** The change doc declares none, so there are no FMT-UNSUP cells beyond the `#region` cell (SHARED-FIX-010).
- **Combined pipeline and formatter idempotency.** The formatter does not change. The CLI path stays pinned by the existing formatter tests and by `VerifyFormatterFixesEmptyClassWithCommentBetweenClosingBraceAndSemicolon`.
- **Per-kind cells.** RH5413 to RH5416 and RH5418 share `EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase`, but through overrides. That is not proof that their arms reach one call site, so each kind gets one gap cell. The full matrix runs on RH5412 only.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~Reihitsu.Analyzer.Test.Formatting.RH541|FullyQualifiedName~Reihitsu.Analyzer.Test.Formatter.Formatting.RH5412"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None_ beyond those already in `00-lead.md`.
