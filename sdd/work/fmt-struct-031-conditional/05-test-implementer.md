Role: test implementer
Commit: 0463651
Verdict: tests written

My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec diff's examples and conditions, the change doc, and the maintainer's answers in `00-lead.md` (1A, 2A, 3B). None comes from a run of patched code. The one exception is noted under *FormatNode text* below.

Every new test, and every rewritten one, fails on the tree as of 0463651. Each fails only because the semicolon is removed or the empty type is converted, or, for the empty-type rules, because a fix is still offered. I read every failure diff. An extension-block fixture first failed on an unrelated expression-bodied method. I changed that fixture to a block body, and it now fails only on the removed semicolon. Every other test in the touched classes passes. `scripts/test.sh --project architecture` passes, so FMT-INDENT-040 is now covered.

## Tests

Path prefixes: `F/` = `tests/Reihitsu.Formatter.Test/`, `A/` = `tests/Reihitsu.Analyzer.Test/Formatting/`. "AssertRuleResult" checks the whole pipeline under LF and CRLF, a second pass that changes nothing, and that each phase alone changes nothing. "Unchanged" means the expected output equals the input.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `F/Regression/Structural/DeclarationClosingBraceSemicolonAnotherBuildTests.SpecificationExampleOfSemicolonAnotherBuildReadsDifferentlyStays` (spec keep example A, B, C, E; h04 = A) | FMT-STRUCT-031 | AssertRuleResult | fail |
| `…AnotherBuildTests.ConditionThatKeepsTheSemicolonLeavesTheInputUnchanged`, 5 rows: `#else` / `#elif` / `#endif` in the gap whose `#if` stands in front (no disabled text); `#if X⏎#else⏎;⏎#endif` (K7, rare shape D); `#if !X⏎;⏎#elif Y⏎;⏎#endif` (K8) | FMT-STRUCT-031; FC-002, FC-003 | AssertRuleResult | fail (all rows) |
| `…AnotherBuildTests.GroupWithAnElseOpenedInTheGapKeepsTheSemicolonParsedWithTheSymbol` (K9, members, parsed with `X`) | FMT-STRUCT-031; FC-044 | AssertRuleResult + `WithPreprocessorSymbols("X")` | fail |
| `…AnotherBuildTests.GroupWithAnElseThatOpensAndClosesInTheGapWithoutDisabledTextLosesTheSemicolon` (R3, the removed side) | FMT-STRUCT-031; FC-003 | AssertRuleResult | pass (stays green) |
| `…AnotherBuildTests.DisabledTextOfAnIfFalseGroupBetweenClosingBraceAndSemicolonKeepsTheSemicolon` (replaces the removed `DisabledTextBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes`; K3 `#if false`) | FMT-STRUCT-031; FC-044 | AssertRuleResult | fail |
| `…AnotherBuildTests.SemicolonAnotherBuildReadsDifferentlyStaysBehindEveryDeclarationKind`, rows: enum, block-scoped namespace, extension block, struct (`#endif`), record (`#if` with `#else`) (D1 to D4) | FMT-STRUCT-031; FC-016 | AssertRuleResult | fail (all rows) |
| `…AnotherBuildTests.SemicolonAnotherBuildReadsDifferentlyStaysInAFileScopedNamespace` | FMT-STRUCT-031; FC-027 | AssertRuleResult | fail |
| `…AnotherBuildTests.CommentNextToTheDirectivesThatKeepTheSemicolonStays`, rows: `// c` on its own line in front of the group (with the FMT-BLANK-011 blank line); `} /* c */` | FMT-STRUCT-031; FC-019, FC-021 | AssertRuleResult | fail (both rows) |
| `…AnotherBuildTests.DeclarationBehindAKeptSemicolonOnItsLineStartsItsOwnLine` (moved from `LineThatEndsAtALineBreak…`, row "class behind disabled text and its directive"; I4: `;⏎class D`, no blank line, FMT-BREAK-007) | FMT-STRUCT-031 | AssertRuleResult | fail |
| `…AnotherBuildTests.KeptSemicolonAtTheEndOfTheFileEndsTheFile`, rows: with and without a final line break (moved from the end-of-file row "disabled text, without a final line break"; FMT-CLEAN-005) | FMT-STRUCT-031 | AssertRuleResult | fail (both rows) |
| `F/Regression/Structural/EmptyTypeDeclarationAnotherBuildTests.SpecificationExampleOfEmptyTypesAnotherBuildReadsASemicolonBehindKeepTheirBraces` (A, B, E, nested H, C; covers the issue's first input and h01 to h05) | FMT-STRUCT-018 | AssertRuleResult | fail |
| `…EmptyTypeDeclarationAnotherBuildTests.SpecificationExampleOfTheNextTokenThatStays` (A converted, B braced) | FMT-STRUCT-018; FC-003 | AssertRuleResult | fail |
| `…EmptyTypeDeclarationAnotherBuildTests.EmptyClassKeepsItsBracesInFrontOfAGroupWithAnElseParsedWithTheSymbol` (K9, empty) | FMT-STRUCT-018 | AssertRuleResult + `X` | fail |
| `…EmptyTypeDeclarationAnotherBuildTests.EveryEmptyTypeKindAnotherBuildReadsASemicolonBehindKeepsItsBraces`, rows: struct, interface, record, record struct with disabled text (E1); struct and record with a kept semicolon | FMT-STRUCT-018; FC-016 | AssertRuleResult | fail (all rows) |
| `…EmptyTypeDeclarationAnotherBuildTests.EmptyUnionDeclarationFollowedByDisabledTextKeepsItsBraces` (C# 15) | FMT-STRUCT-018; FC-016 | AssertRuleResult | fail |
| `…EmptyTypeDeclarationAnotherBuildTests.DisabledDeclarationBehindTheClosingBraceKeepsTheBraces` (E2, rare shape E) | FMT-STRUCT-018 | AssertRuleResult | fail |
| `…EmptyTypeDeclarationAnotherBuildTests.NestedEmptyClassFollowedByDisabledTextInFrontOfTheContainingBraceKeepsItsBraces` (E4) | FMT-STRUCT-018; FC-027 | AssertRuleResult | fail |
| `…EmptyTypeDeclarationAnotherBuildTests.GroupWithoutDisabledTextBehindTheClosingBraceDoesNotKeepTheBraces` (other side of the disabled-text clause) | FMT-STRUCT-018; FC-003 | AssertRuleResult | pass (stays green) |
| `F/Regression/Structural/EmptyTypeDeclarationTrailingSemicolonTests.DisabledTextBetweenClosingBraceAndSemicolonKeepsTheBracesAndTheSemicolon` (renamed from `…StaysBehindTheNewSemicolon`; K4: the expected output is now the input) | FMT-STRUCT-018, FMT-STRUCT-031 | AssertRuleResult | fail |
| `F/Regression/Indentation/KeptDeclarationSemicolonColumnTests.SpecificationExampleOfKeptSemicolonNestedInANamespaceAndAClassIsLeftUnchanged` | FMT-INDENT-040 | AssertRuleResult | fail |
| `…KeptDeclarationSemicolonColumnTests.SpecificationExampleOfKeptSemicolonWrittenDeeperMovesToTheBracesColumn` (`;` and `/* c */ ;` moved to column 0) | FMT-INDENT-040 | AssertRuleResult | fail |
| `…KeptDeclarationSemicolonColumnTests.KeptSemicolonWrittenShallowerThanANestedBraceMovesToItsColumn` (I2) | FMT-INDENT-040; FC-003 | AssertRuleResult | fail |
| `…KeptDeclarationSemicolonColumnTests.KeptSemicolonOfAnExtensionBlockWrittenDeeperMovesToItsBracesColumn` | FMT-INDENT-040; FC-027 | AssertRuleResult | fail |
| `…KeptDeclarationSemicolonColumnTests.KeptSemicolonInAFileScopedNamespaceWrittenDeeperMovesToTheBracesColumn` | FMT-INDENT-040; FC-027 | AssertRuleResult | fail |
| `…KeptDeclarationSemicolonColumnTests.CommentBehindAKeptSemicolonStaysBehindItWhenItMoves` (I3, `; // c`) | FMT-INDENT-040; FC-021 | AssertRuleResult | fail |
| `F/Unit/ReihitsuFormatterNodeClosingBraceSemicolonTests.SemicolonAnotherBuildReadsDifferentlyBehindANestedClassInsideTheTargetStays` (N6, the `;` written deeper) | FMT-STRUCT-031, FMT-INDENT-040; FC-028 | `FormatNodeInDocumentAsync` (two passes) and `FormatNode`, LF and CRLF | fail |
| `…NodeClosingBraceSemicolonTests.EmptyClassTargetKeepsItsBracesWhereDisabledTextBehindItLiesOutsideTheTarget` (the FMT-STRUCT-018 node-level example) | FMT-STRUCT-018; FC-028, FC-041 | same | fail |
| `…NodeClosingBraceSemicolonTests.NestedEmptyClassFollowedByDisabledTextInsideTheTargetKeepsItsBraces` | FMT-STRUCT-018; FC-028 | same | fail |
| `A/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnotherBuildTests.VerifySpecificationExampleOfKeptSemicolonOfANestedClassIsFixed` (N1), LF and CRLF | RH5110-005 | `VerifyCodeFixWithEndOfLine` | fail |
| `…RH5110…AnotherBuildTests.VerifyEmptyClassFollowedByDisabledTextKeepsItsBracesInTheFix` (N3, answer 2A), LF and CRLF | FMT-STRUCT-018 | `VerifyCodeFixWithEndOfLine` | fail |
| `…RH5110…AnotherBuildTests.VerifyNestedEmptyClassFollowedByDisabledTextKeepsItsBracesInTheFix` (N2), LF and CRLF | FMT-STRUCT-018 | `VerifyCodeFixWithEndOfLine` | fail |
| `…RH5110…AnotherBuildTests.FixAllCorrectsEveryDiagnostic` (inherited; two empty generic classes, each followed by disabled `;`) | SHARED-FIX-001, SHARED-FIX-002 (inherited tags); FC-008 | `BatchCodeFixTestsBase` | fail |
| `A/RH5404ElementMustNotBeOnSingleLineAnotherBuildTests.VerifyEmptyClassFollowedByDisabledTextKeepsItsBracesInTheFix` (change doc RH5404 example, answer 2A), LF and CRLF | FMT-STRUCT-018 | `VerifyCodeFixWithEndOfLine` | fail |
| `…RH5404…AnotherBuildTests.VerifyKeptSemicolonOfANestedClassStaysInTheFix` (N4), LF and CRLF | FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | fail |
| `…RH5404…AnotherBuildTests.FixAllCorrectsEveryDiagnostic` (inherited; two `class X { }` each followed by disabled `;`) | SHARED-FIX-001, SHARED-FIX-002 (inherited tags); FC-008 | `BatchCodeFixTestsBase` | fail |
| `A/RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifySpecificationExampleOfDisabledTextBehindTheBracesIsReportedWithoutCodeFix` (N5, E1) | SHARED-EMPTY-004 | `VerifyNoCodeFixIsOffered` | fail (a fix is offered) |
| `…RH5412….VerifyDisabledDeclarationBehindTheBracesIsReportedWithoutCodeFix` (E2) | SHARED-EMPTY-004 | `VerifyNoCodeFixIsOffered` | fail |
| `…RH5412….VerifyGroupWithoutDisabledTextBehindTheBracesKeepsTheFix` (other side), LF and CRLF | SHARED-EMPTY-004; FC-003 | `VerifyCodeFixWithEndOfLine` | pass (stays green) |
| `A/RH5413…`, `RH5414…`, `RH5415…`, `RH5416…`, `RH5418…AnalyzerTests.VerifyDisabledTextBehindTheBracesIsReportedWithoutCodeFix` (E1, one per rule) | SHARED-EMPTY-004; FC-016 | `VerifyNoCodeFixIsOffered` | fail |

Existing tests changed because the spec diff changes their output (I searched `rg` the test projects for directive and disabled-text gaps behind a closing brace, the code-fix tests included):
- `DeclarationClosingBraceSemicolonRemovalTests`:
  - `DisabledTextBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes` is deleted and replaced by the `#if false` test above.
  - The row "class behind disabled text and its directive" of `LineThatEndsAtALineBreakKeepsOneLineBreakInFrontOfTheSemicolon` and the row "disabled text, without a final line break" of `SpecificationExampleOfTheSemicolonAtTheEndOfTheFileLeavesTheFinalLineBreakToCleanup` moved to the two "moved from" tests above, with the new outputs.
  - The summaries of `SpecificationExampleOfTriviaBetweenClosingBraceAndSemicolon` and `SpecificationExampleOfEmptyTypesWithTriviaInTheGapAreConverted` no longer say "disabled text", to match the reworded spec examples. Their assertions are unchanged.
- `EmptyTypeDeclarationTrailingSemicolonTests.DisabledTextBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon`: rewritten (K4, above).

Existing tests checked and left unchanged, because their output does not change:
- `CleanupPhaseTrailingDirectiveAtEndOfFileTests.DisabledTextAtEndOfFileKeepsSeparateLine*`: these run the cleanup phase alone.
- RH5110 `VerifyDisabledTextInFrontOfTheSemicolonIsReportedWithoutCodeFix` and RH5404 `VerifyConditionalDirectiveInFrontOfTheSemicolonOfAClassIsReportedWithoutCodeFix`: the fix is withheld under RH5110-005 / RH5404-004 either way.
- The SHARED-EMPTY-007 tests in RH5412: they are still withheld.
- `EmptyTypeDeclarationSemicolonAnalysisUtilitiesTests`: `HasMeaningfulTriviaInFrontOfSemicolon` is unchanged.
- Every R1, R2, and R4 row in `DeclarationClosingBraceSemicolonRemovalTests`. They are the removed side and stay green.

**FormatNode text.** In `EmptyClassTargetKeepsItsBracesWhereDisabledTextBehindItLiesOutsideTheTarget`, the expected `FormatNode` text `class C<T>⏎    where T : class⏎{⏎}` has no trailing line break. That follows the convention the existing tests of the class pin: `FormatNode`'s node text ends at the closing brace. The `FormatNode` leg of the three node tests cannot run today, because the `FormatNodeInDocumentAsync` assertion in front of it fails first. The implementer sees it only once the document leg passes. A mismatch there that differs only by a trailing line break would come from this convention, not from the spec.

## Not covered, and why

- **Union and interface with members, for the FMT-STRUCT-031 keep.** Static proof: `rg -n "IsSemicolonBehindClosingBrace" src` shows that the removal reaches every kind through `EmptyTypeDeclarationSemicolonAnalysisUtilities.IsSemicolonBehindClosingBrace`, whose switch has two arms. The `BaseTypeDeclarationSyntax` arm covers class, struct, interface, record, record struct, union, enum, and the extension block. The `NamespaceDeclarationSyntax` arm covers the namespace. Both arms are tested (class, struct, record, enum, extension block; namespace). The removal transform calls this check at `DeclarationClosingBraceSemicolonRemovalTransform.cs:79` and `:96`. The empty-type conversion is not shared this way, since each `Visit*` override calls `CanConvertSafely`. So every empty kind, union included, has its own row.
- **Code-fix tests for the empty-type rules.** These are not a single call site under the role's rule, because of the base-class overrides. Each of RH5412 to RH5416 and RH5418 got its own E1 test. The kept-semicolon case for these rules is already withheld and pinned by SHARED-EMPTY-007 (`VerifyDisabledTextOrConditionalDirectiveReachingBeyondTheGapWithholdsTheFix`, `VerifySpecificationExampleOfGapAnotherBuildReadsDifferentlyIsReportedWithoutCodeFix`).
- **R1, R2, R4** (the removed side: a group that opens and closes in the gap, a group of one branch the gap opens, `#pragma`, `#nullable`, `#warning`, comments): already pinned by the existing tests named by the skeptic. No new tests.
- **A node-level target whose own kept semicolon is its last token.** Not tested. FMT-STRUCT-031's *Inside the formatted node* says the requirement does not decide this case, and RH5110-005 and RH5404-004 withhold the fixes there (already pinned).
- **FC-001.** Covered in the matrix: each gap side and the next token's leading trivia are tested, including the trivia of a removed semicolon in the *next token* example.
- **FC-004 and FC-020.** Covered in the matrix: every test asserts the full text with directives and disabled text kept. There is no `#region` in the gap, because SHARED-EMPTY-010 already withholds it and the spec diff does not change it.
- **The `/** */` documentation-mode cells (FC-040).** Not reached: the new condition reads directives and disabled text, not comments. The existing documentation-comment rows stay green.
- **FC-005.** Not reached: no guard covers comments.
- **FC-006.** Covered in the matrix: every kept output equals an input the spec author compiled in both builds.
- **FC-007.** Covered in the matrix: `VerifyCodeFixWithEndOfLine` checks iterative convergence.
- **FC-010 and FC-017.** Covered by AssertRuleResult (second pass, CRLF, phase stability).
- **FC-012 and FC-013.** Covered in the matrix: the skeptic confirmed no layout rule reports the kept line.
- **FC-015 and FC-042.** Architecture concerns for the implementer, not testable here.
- **FC-011, FC-018, FC-022 to FC-026, FC-029, FC-030, FC-036, FC-045, FC-046.** The change does not reach these: no loop, no rename, no literal, no expression-bodied member, no chain, no paired layout, no type reading, and only a constant-cost trivia check.
- **FC-038 to FC-043.** Nothing is declared unsupported (answer 3B).
- **Tooling, rule pages, and the CLI.** No change. `FormatterSelfHostingTests` covers repository stability.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonAnotherBuildTests|FullyQualifiedName~EmptyTypeDeclarationAnotherBuildTests|FullyQualifiedName~KeptDeclarationSemicolonColumnTests|FullyQualifiedName~ReihitsuFormatterNodeClosingBraceSemicolonTests|FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~EmptyTypeDeclarationTrailingSemicolonTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~AnotherBuildTests|FullyQualifiedName~RH541"
scripts/test.sh --project architecture
```

On 0463651: the formatter filter gives 41 failed and 104 passed. The analyzer filter (`AnotherBuildTests` plus the RH541x classes) gives 19 failed and 573 passed. Every failure is a new test or a rewritten one, as listed above.

## Follow-up candidates

_None_ new. The RH5404-003 wording candidate from 02-spec-author.md stands.

Note for the lead: the RH5110 and RH5404 tests are in new classes, `…AnotherBuildTests`, following the existing split pattern of RH5111. Adding them to the existing classes put `RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests` over RH2111's 3000-line limit, which failed the build.
