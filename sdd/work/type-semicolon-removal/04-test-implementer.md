Role: test implementer
Commit: f77c5ea
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec examples of FMT-STRUCT-031, FMT-STRUCT-018, and the change doc `sdd/changes/2026-12/type-semicolon-removal.md`. Where neither gives an output, the expected value is the requirement's own definition: today's formatter output for the same input with the semicolon removed. I ran each such semicolon-free input through today's pipeline (`FormatterPass.Format`) with a scratch test that I deleted afterwards. No production code was changed or patched (FC-035).

Every new formatter test uses `AssertRuleResult`. It checks LF and CRLF, a second pass, and the phase-stability check. Every code-fix test runs under LF and CRLF (`VerifyCodeFixWithEndOfLine`). That helper runs the Roslyn verifier's iterative and Fix All checks and a one-pass `ApplyCodeFixAsync`.

## Tests

All new and changed tests fail today on the expected-versus-actual difference: the kept `;`, kept braces, or the comment column that the kept `;` drags along. Nothing fails on a compile error or an unrelated layout difference. I checked that by script: for all 56 formatter failures, the expected and actual texts are equal once whitespace, `;`, `{`, and `}` are stripped.

### `tests/Reihitsu.Formatter.Test/Regression/Structural/DeclarationClosingBraceSemicolonRemovalTests.cs` (new)

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecificationExampleOfSemicolonsBehindClosingBracesIsRemoved` (G/H/D/F/E/O) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SpecificationExampleOfExtensionBlockAndNamespaceLosesTheSemicolon` | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SpecificationExampleOfEmptyTypesLeftBracedLosesTheSemicolon` | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SpecificationExampleOfBlankLinesAroundTheSemicolon` | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SpecificationExampleOfTriviaBetweenClosingBraceAndSemicolon` (A–G) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SpecificationExampleOfCommentInFrontOfTheSemicolonOnItsLine` (namespace `/* c */ ;`) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SpecificationExampleOfSemicolonInDisabledTextStays` (`#if X⏎;⏎#endif`, no symbol) | FMT-STRUCT-031 | `AssertRuleResult` (unchanged) | pass |
| `SemicolonInAnActiveConditionalGroupIsRemovedAndTheGroupStays` (same input with symbol `X`; the other side of the disabled-text condition, FC-003) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SpecificationExampleOfEmptyTypesWithTriviaInTheGapAreConverted` | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SemicolonBehindEveryTypeKindWithMembersIsRemoved` (struct, interface, record, record struct; own line and brace line) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SemicolonBehindUnionDeclarationIsRemoved` (C# 15) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SemicolonBehindEnumWithTrailingCommaIsRemovedWithTheComma` (neighbor FMT-STRUCT-019 in the same phase) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SemicolonsBehindNestedNamespacesAndTheirClassAreRemoved` | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SemicolonBehindClassInFileScopedNamespaceIsRemovedAndTheNamespaceSemicolonStays` | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SemicolonBehindClassInFileWithTopLevelStatementsIsRemoved` | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SemicolonOfDeclarationWithoutBodyStays` (`record R(int A);`, `class C;`, `struct S;`; the "behind the closing brace" condition, FC-003) | FMT-STRUCT-031 | `AssertRuleResult` (unchanged) | pass |
| `SemicolonsBehindOneLineBodiesAreRemoved` (`namespace N { class C { int _x; }; enum E { A, B }; }`) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `TwoSemicolonsBehindClassesOnOneLineAreBothRemoved` (FC-026) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `ClassBehindTheSemicolonOnItsLineFollowsTheBrace` (`}; class D`, `};class D`) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `BlockCommentBehindTheSemicolonInFrontOfAClassOnTheSameLineStaysBehindTheBrace` (`}; /* a */ class D`) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `BlockCommentBehindTheSemicolonFollowsTheBrace` (`}; /* c */`) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `CommentInFrontOfTheNextClassStaysThere` (`};⏎// c⏎class D`) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `DirectiveInFrontOfTheNextClassStaysThere` (`};⏎#if X⏎#endif⏎class D`) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `PragmaBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes` | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `DisabledTextBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes` (`#if false` with code) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `BlockCommentOnItsOwnLineBetweenClosingBraceAndSemicolonStaysAndTheSemicolonGoes` | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `DelimitedDocumentationCommentAroundTheSemicolonDocumentsTheNextClass` (7 rows: `} /** c */;`, `}; /** c */` under Parse/Diagnose; own-line `/** c */` under None/Parse/Diagnose) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `DelimitedDocumentationCommentOnTheBraceLineStaysBehindTheBraceWithoutDocumentationParsing` (2 rows, mode None) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SingleLineDocumentationCommentBetweenClosingBraceAndSemicolonDocumentsTheNextClass` (Parse, Diagnose) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SingleLineDocumentationCommentBetweenClosingBraceAndSemicolonStaysWithoutDocumentationParsing` (None) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `SemicolonAtTheEndOfTheFileIsRemoved` (with and without a final line break) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `BlankLineBehindTheSemicolonInFrontOfAnEnclosingBraceIsRemoved` (FC-012 with the blank-line phase) | FMT-STRUCT-031 | `AssertRuleResult` | fail |

### `tests/Reihitsu.Formatter.Test/Unit/ReihitsuFormatterNodeClosingBraceSemicolonTests.cs` (new; FC-028)

The target is the nested class `I` inside `class O`.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `NestedClassTargetLosesItsSemicolon` (own-line `;`) | FMT-STRUCT-031 | `FormatNodeInDocumentAsync` (2 passes) + `FormatNode` on the attached target, LF/CRLF | fail |
| `NestedClassTargetLosesTheSemicolonOnItsBraceLine` | FMT-STRUCT-031 | same | fail |
| `LineCommentBehindTheBraceOfATargetStaysWhenTheSemicolonGoes` (`} // c⏎    ;`) | FMT-STRUCT-031 | same | fail |
| `OwnLineCommentBetweenTheBraceOfATargetAndItsSemicolonStaysWhenTheSemicolonGoes` | FMT-STRUCT-031 | document: exact text; `FormatNode`: the node keeps `// c` once and holds only the field's `;` | fail |

### Changed existing tests

`tests/Reihitsu.Formatter.Test/Regression/Structural/EmptyTypeDeclarationTrailingSemicolonTests.cs` — the tests that pinned the dropped FMT-STRUCT-018 gap clause, rewritten to exact outputs. The whitespace-stripped helper `AssertBracesAndTriviaAreKept` is removed, and the class summary is updated.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EmptyClassFollowedByASemicolonKeepsItsBracesAndLosesTheSemicolonUnderCSharp11` (was `…KeepsItsBracesUnderCSharp11`; expected `class A⏎{⏎}`) | FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `LineCommentBetweenClosingBraceAndSemicolonFollowsTheNewSemicolon` (was `…KeepsTheBraces`; `class A; // note`) | FMT-STRUCT-018, FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `CommentOnItsOwnLineBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon` (`class A;⏎⏎// note`) | FMT-STRUCT-018, FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `DirectiveBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon` (`class A;⏎#if X⏎#endif`) | FMT-STRUCT-018, FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `DisabledTextBetweenClosingBraceAndSemicolonStaysBehindTheNewSemicolon` (`class A;⏎#if X⏎class B;⏎#endif`) | FMT-STRUCT-018, FMT-STRUCT-031 | `AssertRuleResult` | fail |
| `DocumentationCommentBetweenClosingBraceAndSemicolonFollowsTheNewSemicolon` (None/Parse/Diagnose; `class A; /** note */`) | FMT-STRUCT-018, FMT-STRUCT-031 | `AssertRuleResult` | fail |

`tests/Reihitsu.Formatter.Test/Regression/Structural/StructuralTransformRequirementTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `EmptyTypeBodyWithCommentOrDirectiveInsideKeepsItsBraces` — now exactly FMT-STRUCT-018's first example: `Behind` removed, `Commented // note` added | FMT-STRUCT-018 | `AssertRuleResult` (unchanged) | pass |
| `CommentBetweenClosingBraceAndSemicolonDoesNotKeepTheBraces` (new; FMT-STRUCT-018's second example, `class Behind; /* note */`) | FMT-STRUCT-018, FMT-STRUCT-031 | `AssertRuleResult` | fail |

### Code-fix and parity tests

`tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.cs` (new tests, LF and CRLF rows each):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixRemovesTheSemicolonOnALineOfItsOwnBehindTheClass` (change doc) | RH5110-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyFixRemovesTheSemicolonOnTheBraceLineOfAOneLineClass` (change doc) | RH5110-003, FMT-STRUCT-031 | same | fail |
| `VerifyFixRemovesTheSemicolonBehindACommentAndKeepsTheComment` (change doc, two diagnostics in one document, so Fix All) | RH5110-003, FMT-STRUCT-031 | same | fail |
| `VerifyFixOfOneClassRemovesTheSemicolonBehindAnOwnLineComment` (single fix, node-level FC-028 cell) | RH5110-003, FMT-STRUCT-031 | same | fail |
| `VerifyFixOfNestedClassRemovesItsSemicolon` (skeptic F5) | RH5110-003, FMT-STRUCT-031 | same | fail |

`tests/Reihitsu.Analyzer.Test/Formatting/RH5404ElementMustNotBeOnSingleLineAnalyzerTests.cs` (new tests, LF and CRLF rows each):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFixRemovesTheSemicolonBehindANestedClassWithMembers` (change doc, `class H { class I { int _x; }; }`) | RH5404-003, FMT-STRUCT-031 | `VerifyCodeFixWithEndOfLine` | fail |
| `VerifyFixRemovesTheSemicolonBehindOneLineEnums` (change doc, two enums, `// note`; Fix All) | RH5404-003, FMT-STRUCT-031 | same | fail |
| `VerifyFixRemovesTheSemicolonOnALineOfItsOwnBehindAnEnum` (skeptic F2) | RH5404-003, FMT-STRUCT-031 | same | fail |

`tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5412EmptyClassesShouldUseSemicolonDeclarationsFormatterTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifyFormatterFixesEmptyClassWithCommentBetweenClosingBraceAndSemicolon` (the Why of SHARED-EMPTY-005: formatting clears the diagnostic the withheld fix leaves; FC-013) | FMT-STRUCT-031, SHARED-EMPTY-005 | `VerifyFormatter(source, fixed, …)` | fail |

## Not covered, and why

- **Existing tests whose output changes — scan.** I parsed every string literal in `tests/` with Roslyn, after stripping diagnostic markup. The scan found every type, enum, or namespace declaration that has both a closing brace and a semicolon token (scratch tool, deleted). It gave 62 hits in 11 files. Outside the two formatter files changed above, every hit is an empty type that FMT-STRUCT-017 already converts, or an analyzer or code-fix test of RH5404 or RH5412–RH5418. The code fixes write their own single semicolon or are withheld, so those outputs do not change:
  - `RH5404…AnalyzerTests.VerifyNestedEmptyTypeFollowedByASemicolonConvergesToSemicolonDeclaration`
  - the RH5412–RH5418 tests of SHARED-EMPTY-005
  - `UnionDeclarationStructuralTests.EmptyUnionBodyFollowedByASemicolonBecomesOneSemicolon`
  - the FMT-STRUCT-017 tests in `EmptyTypeDeclarationTrailingSemicolonTests` and `StructuralTransformRequirementTests`
  - `RH5412…FormatterTests.VerifyFormatterFixesEmptyClassFollowedByASemicolon`

  They stay, and they pin FMT-STRUCT-017's unchanged example. A `rg` of `documentation/` found no type declaration with `};`.
- **R12** (`class C⏎{⏎}⏎⏎;⏎class D` → `class C;⏎class D`): pinned by `EmptyTypeDeclarationTrailingSemicolonTests.WhitespaceAndBlankLineBetweenClosingBraceAndSemicolonAreRemoved`. No new test.
- **SHARED-EMPTY-005 (restated, same output).** The withheld-fix cases are pinned by the RH5412 analyzer tests:
  - `VerifySpecificationExampleOfCommentBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix`
  - `VerifyCommentOnItsOwnLineBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix`
  - `VerifyDirectiveBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix`
  - `VerifyDisabledTextBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix`
  - `VerifyDocumentationCommentBetweenClosingBraceAndSemicolonIsReportedWithoutCodeFix`

  All of them pass today, as they should.
- **FMT-STRUCT-017 example** (output unchanged): pinned by `StructuralTransformRequirementTests.EmptyTypeBodyFollowedByASemicolonBecomesOneSemicolon`.
- **Region directive between brace and `;`** (skeptic: refused today by FMT-UNSUP-023): unchanged by this change. Pinned by the FMT-UNSUP-023 tests. No new test.
- **K11** (a statement's `;` behind a conditional group stays a continuation line): pinned by `ContinuationLineIndentationTests.SemicolonBehindAConditionalGroupIsAContinuationLine`.
- **FC-005, FC-019 to FC-021 (trivia in the gap).** Covered on every side:
  - leading trivia of the `;`: `//`, `/* */`, `/** */`, `///`, `#if`/`#endif`, `#if false` with disabled text, `#pragma`, own line and same line;
  - trailing trivia of the `;`: `// note`, `/* c */`, `/** c */`;
  - trailing trivia of the brace: `} // c`, `} /* note */`, `} /** c */`;
  - leading trivia of the next token: `// c`, `#if`/`#endif`.
- **FC-040 (documentation mode).** Every `/** */` and `///` cell runs under None, Parse, and Diagnose.
  - Under None, a `/** c */` on the brace's line stays behind the brace (`} /** c */⏎class D`). Under Parse and Diagnose it moves in front of `D`. Both are today's outputs for the input without the `;`, which is how FMT-STRUCT-031 defines the result.
  - The change doc shows the default mode (Parse) only. The mode difference is pre-existing behavior for the semicolon-free code, not introduced here.
- **FC-006 / FC-024.** Partial types, `file` types, and explicit interface implementations are not reached: the removal deletes a token that declares nothing, whatever the declaration's modifiers. The one-call-site proof is the implementer's to give. I did not add a modifier dimension.
- **FC-007 / FC-008 (code fix).** Covered through the verifier's iteration and Fix All checks in the multi-diagnostic tests: RH5110 with two classes, RH5404 with two enums.
- **FC-009, FC-018, FC-036, FC-038 to FC-043.** Not applicable. No code action is added or changed, nothing is renamed, and no shape is declared unsupported (answer 9A made question 8 moot).
- **FC-010 / FC-033.** Every formatter test runs LF and CRLF, with a second pass and the per-phase stability check.
- **FC-022 / FC-023 / FC-025 / FC-029.** Not applicable: no literals, identifiers, expression bodies, or key/value layout are rewritten.
- **FC-031.** For the implementer and auditor.
- **Matrices.** Applied: *Both sides of a removed token*, *Trivia in a gap*, *Parents of the handled node*. The parents covered are compilation unit, block and file-scoped namespace, nested type, static class holding an extension block, and a file with top-level statements; nesting is covered for a `;` inside an outer `;`. *Documentation-comment ownership* does not apply, as the skeptic found: the declaration's first token, modifiers, and attributes are untouched. Its mode axis is covered anyway. *Picking the last element* and *Tokens that touch* do not apply.

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationClosingBraceSemicolonRemovalTests|FullyQualifiedName~EmptyTypeDeclarationTrailingSemicolonTests|FullyQualifiedName~StructuralTransformRequirementTests|FullyQualifiedName~ReihitsuFormatterNodeClosingBraceSemicolonTests"
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests|FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineAnalyzerTests|FullyQualifiedName~RH5412EmptyClassesShouldUseSemicolonDeclarationsFormatterTests"
scripts/test.sh --project architecture
```

Results on this head:
- formatter: 56 failed, 27 passed.
- analyzer: 17 failed (8 new tests × LF/CRLF, plus 1 parity test), 99 passed.
- architecture: 282/282 passed, so FMT-STRUCT-031 now counts as covered.

## Follow-up candidates

_None._ The follow-up candidates already in `00-lead.md` stand.
