Role: test implementer
Commit: 37989c4
Verdict: #2117: tests written; #2118: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Inputs: `00-lead.md`, `02-spec-author.md`, `03-skeptic.md`, `04-spec-author.md`, the change doc `sdd/changes/2026-12/declaration-keyword-and-designation-joins.md`, and the spec diff up to ef1afd8. Expected values are copied from the spec examples, the change doc's *Visible output changes* and *Code-fix results*, and the skeptic's derived fixed points (`03-skeptic.md` B2, P1). The *Before* of each code fix was measured with `scripts/apply-fix.sh` on this tree, whose production code equals `main`; each expected fix result is that *Before* with only the specified gap joined.

"Fails now" below means the test was run on this tree (production code unchanged) and fails on the expected-versus-actual difference of the new behavior: the gap is still split, the input is not refused (`actual: null`), the region reason is given instead of the new row's, or the fix is still withheld/offered. No failure is a compile error or an unrelated layout difference; I read every failure message.

New and changed test files:
- `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationKeywordJoinTests.cs` (new)
- `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/PatternDesignationJoinTests.cs` (new)
- `tests/Reihitsu.Formatter.Test/Unit/Precheck/UnsupportedDeclarationKeywordAndDesignationCommentTests.cs` (new; serves both issues)
- `tests/Reihitsu.Cli.Test/EndToEnd/CliDeclarationKeywordAndDesignationCommentEndToEndTests.cs` (new; serves both issues)
- `tests/Reihitsu.Formatter.Test/Regression/LineBreaks/DeclarationTypeNameJoinTests.cs` (two existing tests changed)
- Code-fix tests added to the existing classes of RH5412, RH5110, RH5417, RH7101, RH5401, RH5419, RH5111 (#2117) and RH5302, RH5306 (#2118); one existing RH5412 test removed (see *Existing tests changed*).

## thoenissen/Reihitsu#2117

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DeclarationKeywordJoinTests.SpecExampleNamespaceTypeUsingAndRefKeywordsJoinTheTokenBehindThem` | FMT-BREAK-066 | `AssertRuleResult` | fails |
| `DeclarationKeywordJoinTests.SpecExampleEveryKeywordOfTheRequirementJoinsTheTokenBehindIt` (C# 15 for `union`) | FMT-BREAK-066 | `AssertRuleResult` | fails |
| `DeclarationKeywordJoinTests.SpecExampleTypeParameterListAndUsingStatementKeepTheirLineBreaks` | FMT-BREAK-066 | `AssertRuleResult` | fails (the `class` gap; `<T>` and `using⏎(` already kept) |
| `DeclarationKeywordJoinTests.KeywordGapsJoinBehindModifiersInLoopVariablesAndInFrontOfATupleType` (skeptic B2) | FMT-BREAK-066; FC-016, FC-027 | `AssertRuleResult` | fails |
| `DeclarationKeywordJoinTests.RefKeywordJoinsATupleTypeWithoutASpace` (change doc 4) | FMT-BREAK-066; FC-006 | `AssertRuleResult` | fails |
| `DeclarationKeywordJoinTests.BlankLinesBehindTheKeywordsGoWithTheJoin` | FMT-BREAK-066 | `AssertRuleResult` | fails |
| `DeclarationKeywordJoinTests.KeywordGapsJoinInsideANestedTypeAndInsideAnArgument` | FMT-BREAK-066; FC-027 | `AssertRuleResult` | fails (the nested `struct⏎S;`; `Use(ref⏎int () => …)` already joins on `main`, FMT-BREAK-015 → owner change only) |
| `DeclarationKeywordJoinTests.DocumentationCommentInFrontOfTheKeywordStaysWithTheJoinedDeclaration` | FMT-BREAK-066; FC-040 (ownership matrix, `///` and `/** */`) | `AssertRuleResult` | fails |
| `DeclarationKeywordJoinTests.FinalizerTildeKeepsItsLineBreak` | FMT-BREAK-066; FC-003 | `AssertLineBreakIsKept` | passes |
| `DeclarationKeywordJoinTests.ExtensionKeywordInFrontOfATypeParameterListKeepsItsLineBreak` | FMT-BREAK-066; FC-003 | `AssertLineBreakIsKept` | passes |
| `DeclarationKeywordJoinTests.RefExpressionIsNotARefType` (`return ref⏎s_f`) | FMT-BREAK-066; FC-003 | `AssertLineBreakIsKept` | passes |
| `UnsupportedDeclarationKeywordAndDesignationCommentTests.SpecExampleTypeKeywordRecordAndPatternDesignationGapsAreUnsupported` (location 3,11) | FMT-UNSUP-017 | `AssertUnsupportedFor`, `AssertStartsAt` | fails |
| `…EachPlaceOfTheSpecExampleIsUnsupported` (3 rows; the record row is #2117's) | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `…SpecExampleCommentBehindTheNamespaceKeywordIsUnsupported` (1,11) | FMT-UNSUP-017 | `AssertUnsupportedFor`, `AssertStartsAt` | fails |
| `…SpecExampleConditionalGroupBehindTheUsingOfAUsingDeclarationIsUnsupported` (6,1) | FMT-UNSUP-017 | `AssertUnsupportedFor`, `AssertStartsAt` | fails |
| `…SpecExampleCommentsNextToTheGapsAreSupported` (other-side example, both issues) | FMT-UNSUP-017 | `AssertSupported`, `AssertRuleResult(input)` | passes |
| `…TableExamplesAreUnsupported` (9 rows: every table example of the four rows except `union`) | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `…BlockCommentBehindTheUnionKeywordIsUnsupported` (C# 15) | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `…GapBehindTheKeywordOfEveryTypeDeclarationIsUnsupported` (14 rows: every keyword, both record gaps, modifiers, `ref struct`, nested, constraint, primary constructor) | FMT-UNSUP-017; FC-016 | `AssertUnsupportedFor` | fails |
| `…EveryTriviaBehindATypeKeywordIsUnsupported` (7 rows: EOL `//`, own-line `//` and `/* */`, `/** */`, `#if`, `#if false` disabled text, `#pragma`) | FMT-UNSUP-017; FC-004, FC-005, FC-019, FC-020, FC-021 | `AssertUnsupportedFor` | fails |
| `…RegionDirectiveBehindATypeKeywordGivesTheRowsReason` (change doc 8, location 5,1) | FMT-UNSUP-017 | `AssertUnsupportedFor`, `AssertStartsAt` | fails (gives `a region directive inside a member`) |
| `…EveryTriviaBehindANamespaceKeywordIsUnsupported` (7 rows, block- and file-scoped, qualified name) | FMT-UNSUP-017; FC-019, FC-020 | `AssertUnsupportedFor` | fails |
| `…DirectiveBehindTheUsingOfAUsingDeclarationIsUnsupported` (6 rows: `#if`, disabled text, `#pragma`, `#region`, `await using`, explicit type) | FMT-UNSUP-017; FC-005, FC-020 | `AssertUnsupportedFor` | fails |
| `…GapIsCheckedWhereverItStands` (3 rows; type in nested namespace, nested namespace are #2117's) | FMT-UNSUP-017; FC-039 | `AssertUnsupportedFor` | fails |
| `…DocumentationCommentInEachGapIsUnsupportedInEveryDocumentationMode` (Parse/None/Diagnose; type, record, namespace, pattern, using) | FMT-UNSUP-017; FC-040 | `AssertUnsupportedFor` with parse options | fails |
| `…OtherShapesKeepTheirReason` (7 rows: comment behind `await using`/own-line behind `using` → FMT-UNSUP-004; `ref readonly`, `ref`, delegate `ref`, `foreach (scoped …)` → FMT-UNSUP-024; local `scoped` → FMT-UNSUP-004) | FMT-UNSUP-017, FMT-UNSUP-024 | `AssertUnsupportedFor` | passes |
| `…CommentNextToTheGapsIsSupported` (9 rows) | FMT-UNSUP-017; FC-003 | `AssertSupported` | passes |
| `…GapInDisabledTextIsNotChecked` (X defined / not) | FMT-UNSUP-017 | `AssertUnsupportedFor` / `AssertSupported` | "X defined" fails, "X not defined" passes |
| `…FormatDocumentAsyncRefusesTheShape` | FMT-UNSUP-017 | `FormatDocumentAsync` | fails |
| `…NodeLevelEntryPointsRefuseATargetThatHoldsTheShape` (`FormatNode`, `FormatNodeInDocumentAsync`, `…WithContextAsync`, a formatted method beside) | FMT-UNSUP-017; FC-028 | entry points | fails |
| `…NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape` (namespace name, property clause, designation alone → none; namespace, pattern, `is` expression → reason) | FMT-UNSUP-003, FMT-UNSUP-017; FC-041 | `FindUnsupportedSyntax`, `FormatNode` | fails on the whole-node asserts; the partial-node asserts pass |
| `…FindUnsupportedSyntaxAnswersForABuiltNode` (type, namespace, pattern) | FMT-UNSUP-017; FC-043 | `FindUnsupportedSyntax` | fails |
| `…OutputOfTheFormatterIsNotUnsupported` (7 rows; type, namespace, record, using, `ref` local; plus #2118's rows) | FMT-UNSUP-005, FMT-UNSUP-017; FC-038 | two `FormatSyntaxTree` passes | passes |
| `CliDeclarationKeywordAndDesignationCommentEndToEndTests.TriviaInANewGapIsReportedAsUnsupported` (rows: type 3,11; namespace 1,11; using 6,1; region 5,1) | FMT-UNSUP-017 | `Program.Main` | fails (exit 0 / region reason) |
| `CliDeclarationKeywordAndDesignationCommentEndToEndTests.CommentsNextToTheNewGapsAreNotReported` (`--check`, both issues) | FMT-UNSUP-017 | `Program.Main` | passes |
| `RH5412…Tests.VerifyFixJoinsTheLineBreakBehindTheClassKeyword` (LF, CRLF) | FMT-BREAK-066; FC-030 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH5412…Tests.VerifyCommentBetweenTheKeywordAndTheNameWithholdsFix` (change doc 6) | SHARED-FIX-010; FC-043 | `VerifyNoCodeFixIsOffered` | fails (fix offered today) |
| `RH5110…AnalyzerTests.VerifyFixJoinsTheLineBreakBehindTheClassKeyword` (LF, CRLF) | FMT-BREAK-066 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH5417…AnalyzerTests.VerifyFixJoinsTheLineBreakInsideARefReadonlyReturnType` (LF, CRLF) | FMT-BREAK-066 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH7101DoNotCombineFieldsAnalyzerTests.VerifyFixJoinsTheLineBreakInsideARefReadonlyFieldType` (LF, CRLF) | FMT-BREAK-066 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH5401…AnalyzerTests.VerifyPropertyWithAWrappedRefReturnTypeIsFixed` (LF, CRLF; skeptic B4) | RH5401-003, FMT-BREAK-066; FC-028 | `VerifyCodeFixWithEndOfLine` | fails (no fix offered today) |
| `RH5419…AnalyzerTests.VerifyIndexerWithAWrappedRefReadonlyReturnTypeIsFixed` (LF, CRLF; skeptic B4) | RH5419-003, FMT-BREAK-066; FC-028 | `VerifyCodeFixWithEndOfLine` | fails (no fix offered today) |
| `RH5111…AnalyzerTests.VerifyFixKeepsTheLineBreakBehindTheUsingOfAUsingDeclaration` (LF, CRLF; change doc "RH5111 is unchanged") | FC-030 | `VerifyCodeFixWithEndOfLine` | passes |
| `DeclarationTypeNameJoinTests.SpecExampleOnlyTheFirstDeclaratorJoins` (changed) | FMT-BREAK-056, FMT-SPACE-021 | `AssertRuleResult` | passes |

### Existing tests changed

- `DeclarationTypeNameJoinTests.SpecExampleOnlyTheFirstDeclaratorJoinsAndADesignationBehindAPatternStays` → renamed `SpecExampleOnlyTheFirstDeclaratorJoins`; the `o is { }⏎r` part removed, now FMT-BREAK-056's changed second example word for word (skeptic P4). Its #2118 counterpart is the next item.
- `RH5412EmptyClassesShouldUseSemicolonDeclarationsAnalyzerTests.VerifyCommentInsideHeaderDoesNotWithholdFix` (tagged SHARED-EMPTY-003/004, asserted `class /* c */ A;`) removed. Its input `class /* c */ A⏎{⏎}` is the change doc's withheld-fix example and is now `VerifyCommentBetweenTheKeywordAndTheNameWithholdsFix`. No spec example of SHARED-EMPTY holds that input (`rg "class /\* c \*/" sdd/specs`).

### Existing tests left as they are (they pin a value the change keeps)

- `UnsupportedVariableDeclarationTests.CommentBehindTheUsingKeywordOfAUsingDeclarationIsUnsupported`: a comment behind `using` → FMT-UNSUP-004. The `await using` and own-line variants are new rows of `OtherShapesKeepTheirReason`.
- `UnsupportedDeclarationTypeCommentTests` row "Behind the ref of a ref return type": FMT-UNSUP-024. The `readonly`, delegate, and `scoped` gaps are new rows.
- `ListElementInteriorJoinOwnershipTests` row "Behind a parameter's modifier" (`void L(ref⏎int a)`) and `ListElementInteriorJoinTests.ParameterInteriorWrapHeldByLineCommentBehindAModifierIsUnsupported`: the parameter-modifier side (FMT-BREAK-015).
- `LineBreakRewriterTests.CollapsesSourceDerivedParameterListOpeningGapsAndIsIdempotent` (`extension⏎(string value)` joined) and `UnsupportedDeclarationHeadCommentTests.ParenthesisGapOfAnExtensionBlockIsUnsupported` (`extension /* c */ (…)` keeps the parameter-list reason): the skeptic's `extension` cell.
- `ConstraintClauseLineBreakTests.WrappedAllowsRefStructConstraintJoins` (`allows ref⏎struct`), `ConstructorInitializerColonJoinTests` (`where T :⏎class`), `UnsupportedListSeparatorCommentTests` (`where T : class /* c2 */`), `UnsupportedExpressionBodyArrowLeadingCommentTests` ("Method with a class constraint"), `DeclarationClosingBraceSemicolonRemovalTests` rows "directive"/"disabled text" (`where T : class⏎#if X`): the constraint-keyword side. The skeptic counted `allows ref⏎struct` as unpinned; the first test pins it.
- `RH7109…TypeDeclarationGroupTests.NoCodeFixWhenAConditionalGroupDecidesTheKindOfTheType` (`#if X⏎struct⏎#else⏎class⏎#endif⏎C`): after the change the `#endif` behind `class` is refused by the new row. The test asserts that no fix is offered, so the outcome is the same.

Search used for changed outputs (each run separately over `tests/`): type/namespace keyword ending a line (`rg --pcre2 '^\s*(…modifiers…)*(class|struct|interface|enum|record|record class|record struct|union|namespace)\s*$'` and the `\n`-escaped form); `using`/`ref`/`readonly`/`scoped` ending a line; a comment behind a type/namespace keyword (`'\b(class|…|namespace)\s*(/\*|//)'`); a directive behind those keywords or `using`; a designation on the line after a pattern's `}`, `]`, `)`. The only hits that assert a changed output are the three tests named above.

### Not covered, and why

- **`union` beyond the spec example and the table row** — `union⏎U` is in the spec example (C# 15) and the comment row has a test. No other union cell.
- **Analyzer parity (FC-013, FC-014)** — no rule reports a split type/namespace/using keyword or a `ref` type (skeptic, *Surfaces*). These joins are formatter-only (P11), so there is no `FormatterTestsBase<TAnalyzer>` test.
- **Fix All (FC-008)** — every class I touched already has a `GetFixAllScenario` with several diagnostics in one document. This change only changes what the formatter writes inside each fixed node, so I added no extra Fix All scenario. One-pass convergence (FC-007) is checked by the verifier's iteration count in each `VerifyCodeFixWithEndOfLine`.
- **SHARED-FIX-010 for a pattern** — RH5306 does not report `a is [1,⏎2] /* c */⏎l`: `scripts/apply-fix.sh --diagnostics-only RH5306` gives `no-diagnostic`. So no fix can be withheld there. `FindUnsupportedSyntaxAnswersForABuiltNode` covers the pattern shape for a built node.
- **A comment between `~` and a finalizer's name, behind a ref expression's `ref`, or between `allows ref` and `struct`** — no requirement of this run decides them. The join-side boundaries have tests (above). Writing an expected value for the comment would decide unspecified behavior.
- **FC-022/023 (literals, verbatim identifiers), FC-025, FC-029, FC-036, FC-044, FC-045** — the joins touch whitespace between keyword tokens and names, not literals, member bodies, renames, or types. A verbatim name (`class @class`) reaches the same gap as `class C`.
- **FC-031, FC-042** — comments and leftover guards in production code are the auditor's checks. Tests cannot pin them.
- **FC-046 (cost)** — each join is a per-gap decision with no walk over lists or nesting. No cost matrix applies.
- **Matrices** *Both sides of a removed token*, *Picking the last element*, *Converted type*, *Anchor token*, *Ordering moves* — no token is removed or moved and nothing is picked by position, so they do not apply. *Tokens that touch* is covered by `ref(int, int)` and the `ref int`/`class C` joins. *Documentation-comment ownership* applies only to `class`/`struct` as a declaration's first token, which `DocumentationCommentInFrontOfTheKeywordStaysWithTheJoinedDeclaration` covers.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#2118

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PatternDesignationJoinTests.SpecExampleDesignationJoinsTheRecursiveOrListPatternInFrontOfIt` | FMT-BREAK-067 | `AssertRuleResult` | fails |
| `PatternDesignationJoinTests.SpecExampleOneLinePatternStaysOnOneLineAndTheGapJoinsInsideAnArgument` | FMT-BREAK-067 | `AssertRuleResult` | fails |
| `PatternDesignationJoinTests.SpecExampleWhenGuardStaysOnTheLabelsLineBehindAJoinedDesignation` (change doc 7) | FMT-BREAK-067, FMT-BREAK-028 | `AssertRuleResult` | fails |
| `PatternDesignationJoinTests.SpecExampleWhenGuardStaysOnTheLabelsLineBehindADesignationJoinedOntoItsType` (FMT-BREAK-028's new example) | FMT-BREAK-028 | `AssertRuleResult` | passes (describes `main`'s behavior) |
| `PatternDesignationJoinTests.DesignationJoinsInEveryParentAndEnclosingPatternsKeepTheirLayout` (skeptic P1: discard, nested property/list/parenthesized, combinator, tuple, positional + property, slice, `case … when`, switch arm `when`) | FMT-BREAK-067, FMT-BREAK-063; FC-027, FC-039 | `AssertRuleResult` | fails |
| `PatternDesignationJoinTests.BlankLinesInFrontOfTheDesignationGoWithTheJoin` | FMT-BREAK-067 | `AssertRuleResult` | fails |
| `PatternDesignationJoinTests.DesignationBehindAnArrayTypeOfADeclarationPatternJoinsTheType` (`o is int[]⏎x`, other side) | FMT-BREAK-056; FC-003 | `AssertRuleResult` | passes |
| `DeclarationTypeNameJoinTests.DesignationBehindAListPatternJoinsThePattern` (changed from `…KeepsItsLineBreak`) | FMT-BREAK-067 | `AssertRuleResult` | fails |
| `UnsupportedDeclarationKeywordAndDesignationCommentTests.SpecExampleTypeKeywordRecordAndPatternDesignationGapsAreUnsupported` and `…EachPlaceOfTheSpecExampleIsUnsupported` rows `// c2`, `/* c3 */` | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `…TableExamplesAreUnsupported` rows `o is { } /* c */ r`, `o is [] // c⏎l`, `case R(1) /* c */ p:`, `{ } // c⏎s => 1` | FMT-UNSUP-017 | `AssertUnsupportedFor` | fails |
| `…EveryTriviaInFrontOfADesignationIsUnsupported` (7 rows: EOL, own-line, `/** */`, `#if`, disabled text, `#pragma`, `#region`) | FMT-UNSUP-017; FC-004, FC-019, FC-020, FC-021 | `AssertUnsupportedFor` | fails |
| `…GapInFrontOfTheDesignationOfEveryPatternIsUnsupported` (13 rows: property, typed positional, tuple positional, typed property, positional + property, list, discard, nested in property, nested in slice, combinator, argument, `case … when`, switch arm) | FMT-UNSUP-017; FC-016, FC-027, FC-039 | `AssertUnsupportedFor` | fails |
| `…GapIsCheckedWhereverItStands` row "Pattern inside a lambda in a field's initializer" | FMT-UNSUP-017; FC-039 | `AssertUnsupportedFor` | fails |
| `…DocumentationCommentInEachGapIsUnsupportedInEveryDocumentationMode` (pattern assert) | FMT-UNSUP-017; FC-040 | `AssertUnsupportedFor` | fails |
| `…CommentNextToTheGapsIsSupported` rows inside a property pattern, inside a list pattern, behind a designation | FMT-UNSUP-017; FC-003 | `AssertSupported` | passes |
| `…NodeThatHoldsOnlyOneTokenOfTheGapDoesNotHoldTheShape` (property clause and designation alone) | FMT-UNSUP-003, FMT-UNSUP-017; FC-041 | `FindUnsupportedSyntax` | fails on the whole-node asserts |
| `…FindUnsupportedSyntaxAnswersForABuiltNode` (pattern) | FMT-UNSUP-017 | `FindUnsupportedSyntax` | fails |
| `…OutputOfTheFormatterIsNotUnsupported` rows: designation with comment behind the line; skeptic P3 `o is R { X: 1,⏎Y: 2 /* c */ } r`; line comment behind the last element of a multi-line property pattern | FMT-UNSUP-005, FMT-UNSUP-017; FC-038 | two `FormatSyntaxTree` passes | passes |
| `CliDeclarationKeywordAndDesignationCommentEndToEndTests.TriviaInANewGapIsReportedAsUnsupported` row designation (5,22) | FMT-UNSUP-017 | `Program.Main` | fails |
| `RH5302…AnalyzerTests.VerifyFixJoinsTheDesignationOfAPropertyPattern` (LF, CRLF) | FMT-BREAK-067 | `VerifyCodeFixWithEndOfLine` | fails |
| `RH5306…AnalyzerTests.VerifyFixJoinsTheDesignationOfTheListPattern` (LF, CRLF) | FMT-BREAK-067 | `VerifyCodeFixWithEndOfLine` | fails |

### Not covered, and why

- **A pattern with no designation and a line break behind its last token** (in front of `when`, `=>`, `:`, or a combinator) — FMT-BREAK-067 says this gap is not its own. Other requirements decide it (FMT-UNSUP-017's switch-arm and combinator rows and their joins), and their tests pin it.
- **SHARED-FIX-010 through RH5306** — see #2117, *Not covered*: RH5306 does not report the pattern when a comment stands there.
- Other failure classes and matrices: as for #2117.

### Follow-up candidates

_None._

## Whole run

- `scripts/test.sh --project formatter --configuration Debug --filter "FullyQualifiedName~DeclarationKeywordJoinTests|FullyQualifiedName~PatternDesignationJoinTests|FullyQualifiedName~UnsupportedDeclarationKeywordAndDesignationCommentTests|FullyQualifiedName~DeclarationTypeNameJoinTests"`: 163 total, 96 failed, 67 passed on the unchanged production code. Every failure is a new-behavior assertion from the tables above.
- Analyzer code-fix filter (below): 19 total, 17 failed, 2 passed (RH5111, LF and CRLF).
- CLI filter: 6 total, 5 failed, 1 passed.
- `scripts/test.sh --project architecture --configuration Debug`: 302 passed. `RequirementCoverageTests` now finds FMT-BREAK-066 and FMT-BREAK-067 covered.
- Every changed test file was run through `scripts/format.sh`, and the new files carry a BOM (`.editorconfig`).

## Commands

```shell
scripts/test.sh --project formatter --filter "FullyQualifiedName~DeclarationKeywordJoinTests|FullyQualifiedName~PatternDesignationJoinTests|FullyQualifiedName~UnsupportedDeclarationKeywordAndDesignationCommentTests|FullyQualifiedName~DeclarationTypeNameJoinTests"
scripts/test.sh --project analyzer --filter "Name~VerifyFixJoinsTheLineBreakBehindTheClassKeyword|Name~VerifyCommentBetweenTheKeywordAndTheNameWithholdsFix|Name~VerifyFixJoinsTheLineBreakInsideARefReadonly|Name~VerifyFixJoinsTheDesignation|Name~VerifyPropertyWithAWrappedRefReturnTypeIsFixed|Name~VerifyIndexerWithAWrappedRefReadonlyReturnTypeIsFixed|Name~VerifyFixKeepsTheLineBreakBehindTheUsing"
scripts/test.sh --project cli --filter "FullyQualifiedName~CliDeclarationKeywordAndDesignationCommentEndToEndTests"
scripts/test.sh --project architecture
```
