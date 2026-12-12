Role: test implementer
Commit: 10bf7b4
Verdict: tests written

Worked from `00-lead.md` (*Maintainer answers*, *Decisions taken* 1–5), `03-skeptic.md`, `04-spec-author.md`, the change doc `sdd/changes/2026-12/chained-members-fix-order.md`, and `git diff origin/main -- sdd/specs`. The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from the spec examples, the change doc's *Visible output changes*, and, where a cell has no example, from SHARED-FIX-007's rule applied to the cell (the separated member starts with the whitespace of the line where the chain starts and is laid out as a member separated on a line of its own; the layout of each gap is the one existing tests pin for the chain of length 0). No value was taken from patched code; production code is untouched.

Every test below ran on the unchanged tree (Debug build): the 86 failing cases fail on the specified-versus-today difference — the member stays behind the chain's sibling and is laid out from its own column, or, for RH5412, the fix is withheld (`Fix 1 of the chosen order must be offered`) — never on a compile error or a harness fault. The tests marked *passes now* are the other side of a boundary or a guard; they must keep passing. All other tests of the eight touched classes pass (998 passed); `scripts/test.sh --project architecture` passes (282).

## Tests

Shared helper added: `ApplyCodeFixesAtInOrderAsync(source, diagnosticId, params Func<SyntaxNode, Location>[])` in `tests/Reihitsu.Analyzer.Test/Base/AnalyzerTestsBase{TAnalyzer,TCodeFix}.cs`. It applies the fix at each chosen location, in the order given, each to the raw result of the previous fix, and fails when a fix is not offered. The order tests use it, so they pick the diagnostic each single fix corrects rather than taking document order (FC-033).

New class `tests/Reihitsu.Analyzer.Test/Formatting/RH3202ExpressionStyleMethodsShouldNotBeUsedChainedMemberTests.cs` (all cases LF and CRLF):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `VerifySpecificationExampleOfTheFixOnTheMiddleChainedMethodAppliedFirst` | SHARED-FIX-007 | `ApplyCodeFixesAtInOrderAsync` (Q only) | fails |
| `VerifySpecificationExampleOfEveryOrderOfTheSingleFixesOfChainedMethods` (6 orders) — O1 | SHARED-FIX-002, SHARED-FIX-007 | `ApplyCodeFixesAtInOrderAsync`, then `Verify(actual)` | PQR passes, the other 5 fail |
| `FixAllCorrectsEveryDiagnostic` (base; scenario is the same three chained methods, 1 iteration) | SHARED-FIX-001, SHARED-FIX-002 (base tags) | `GetFixAllScenario` | passes now |
| `VerifySpecificationExampleOfAMethodBehindTheEndOfTheMembersInFrontOfIt` — W4, separation before and behind | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `VerifySpecificationExampleOfMethodsBehindABodyARawStringAndANestedMember` — W5 | SHARED-FIX-007 | `VerifyEachCodeFixWithEndOfLine` | fails |
| `VerifySpecificationExampleOfAChainThatStartsOnTheHeaderOfATypeWrittenOnOneLine` — W9 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | passes now |
| `VerifySpecificationExampleOfACommentTailInFrontOfTheMethodsOwnToken` — W11, with a member on the comment's first line | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | passes now |
| `VerifySpecificationExampleOfACommentTailInFrontOfATokenOfTheMemberInFront` — W12, change doc item 7 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixLeavesAMethodWhoseChainStartsOnALineThatBeginsWithACommentTail` — W13 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | passes now |
| `FixLeavesAMethodWhoseChainStartsOnTheConstraintClauseOfTheContainingType` — W10, parent's `where` | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | passes now |
| `FixSeparatesAMethodBehindASiblingsConstraintClause` — W7, other side of W10 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAMethodBehindASiblingsAccessorListThatSpansLines` — W6 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAMethodBehindTheContinuationOfASiblingsParameterList` — W7 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAMethodBehindTheClosingLineOfASiblingsInterpolatedVerbatimString` — W8, closing line in column 0 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAMethodBehindTheClosingLineOfASiblingsInterpolatedRawString` — W8 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAMethodBehindTheClosingLineOfASiblingsUtf8RawString` — W8 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAMethodBehindASiblingsInterpolatedStringWhoseHoleSpansLines` — W8 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAMethodWithTheWhitespaceInFrontOfACommentThatBeginsTheLineWhereTheChainStarts` — W15 (column 4, not the member's 12) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAMethodWithTheTabThatIndentsTheLineWhereTheChainStarts` — W16 | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAMethodInTheColumnOfTheAttributeListOfTheSiblingInFront` — W17 (`[` in column 4, the sibling's type in column 6) | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAChainedMethodInAnExtensionBlock` — list kind | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAChainedMethodAcrossACommentThatStaysBehindTheTokenInFront` — `/* c */` in the newly broken gap | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| `FixSeparatesAChainedMethodWithTheDocumentationCommentInFrontOfIt` (Parse, Diagnose) — `/** d */` | SHARED-FIX-007 | `Verify` with documentation mode | fails |
| `FixSeparatesAChainedMethodBehindADocumentationCommentWithoutDocumentationParsing` — `/** d */`, mode None | SHARED-FIX-007 | `Verify` with mode None | fails |
| `FixSeparatesAMethodBehindASiblingWithAConditionalDirectiveInsideIt` — `#if`/`#else`/`#endif` with disabled text inside the sibling | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |

Changed existing tests (*flips* of `03-skeptic.md`; renamed from `FixLeaves…` to `FixSeparates…`, expected output changed to the spec example or change doc item 4, `SHARED-FIX-007` tag added; LF and CRLF through `VerifyUnderBothLineEndings`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH3202 `FixSeparatesTheMethodOnALineThatBeginsWithTheContinuationOfASiblingsInitializer` — W1 | RH3202-002, SHARED-FIX-007 | `Verify` | fails |
| RH3202 `FixSeparatesTheMethodOnALineThatBeginsWithAStatementOfASiblingsBody` — W2 | RH3202-002, SHARED-FIX-007 | `Verify` | fails |
| RH3202 `FixSeparatesTheMethodOnALineThatBeginsWithTheClosingLineOfASiblingsVerbatimString` — W3 | RH3202-002, SHARED-FIX-007 | `Verify` | fails |
| RH5417 `FixSeparatesTheMemberOnALineThatBeginsWithTheContinuationOfASiblingsInitializer` — W1 | RH5417-003, SHARED-FIX-007 | `Verify` | fails |
| RH5417 `FixSeparatesTheMemberOnALineThatBeginsWithAStatementOfASiblingsBody` — W2 | RH5417-003, SHARED-FIX-007 | `Verify` | fails |
| RH5417 `FixSeparatesTheMemberOnALineThatBeginsWithTheClosingLineOfASiblingsVerbatimString` — W3 | RH5417-003, SHARED-FIX-007 | `Verify` | fails |

New tests in existing classes (all LF and CRLF):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| RH3209 `EveryOrderOfTheSingleFixesOfChainedPropertiesGivesTheResultOfFixAll` (6 orders) — O2, get-only base | SHARED-FIX-002, SHARED-FIX-007, SHARED-GETONLY-008 | `ApplyCodeFixesAtInOrderAsync` | QRP and RQP fail, 4 orders pass |
| RH3209 `FixAllOfThreeChainedPropertiesEqualsTheSingleFixesInOneIteration` | SHARED-FIX-002, SHARED-FIX-007 | `VerifyFixAllInOneIterationWithEndOfLine` | passes now |
| RH5408 `EveryOrderOfTheSingleFixesOfTwoPropertiesChainedAcrossLinesGivesTheResultOfFixAll` (PQ, QP) — O2, direct caller, the issue's own shape | SHARED-FIX-002, SHARED-FIX-007 | `ApplyCodeFixesAtInOrderAsync` | QP fails |
| RH5113 `EveryOrderOfTheSingleFixesOfFieldsChainedBehindTheirSemicolonsGivesTheResultOfFixAll` (6 orders) — O3 | SHARED-FIX-002, SHARED-FIX-007 | `ApplyCodeFixesAtInOrderAsync` | bca and cba fail (`int _b = 2; int _c = 3;` stays joined), 4 orders pass |
| RH5113 `FixAllOfThreeFieldsChainedBehindTheirSemicolonsEqualsTheSingleFixesInOneIteration` — O3 | SHARED-FIX-002, SHARED-FIX-007 | `VerifyFixAllInOneIterationWithEndOfLine` | passes now |
| RH5412 `VerifySpecificationExampleOfDeclarationsBehindTheClosingBraceOfASiblingKeepTheFix` — change doc item 6 | SHARED-EMPTY-011 | `VerifyEachCodeFixWithEndOfLine` | fails |
| RH5412 `VerifySpecificationExampleOfDeclarationBehindTheContinuationOfASiblingsInitializerTakesTheColumnOfTheSiblingsLine` — E1 (column 8, not 25) | SHARED-EMPTY-006, SHARED-EMPTY-011 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5412 `VerifySpecificationExampleOfDeclarationWhoseChainStartsOnANamespacesHeaderWithholdsTheFix` — E2 | SHARED-EMPTY-011 | `VerifyNoCodeFixIsOffered` | passes now |
| RH5412 `EveryOrderOfTheSingleFixesOfChainedEmptyClassesGivesTheResultOfFixAll` (6 orders) — O2, empty-type base with comment and semicolon behind the braces | SHARED-FIX-002, SHARED-FIX-007, SHARED-EMPTY-006 | `ApplyCodeFixesAtInOrderAsync` | PQR passes, the other 5 fail (fix withheld) |
| RH5412 `VerifyDeclarationBehindTheClosingBraceOfASiblingInAFileScopedNamespaceGetsALineOfItsOwn` — list kind | SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |
| RH5412 `VerifyDeclarationBehindTheContinuationOfATopLevelStatementGetsALineOfItsOwn` — compilation unit, global statement as the sibling (column 0, own line indented 4) | SHARED-FIX-007 | `Verify` with `OutputKind.ConsoleApplication` | fails |
| RH5110 `VerifyFixGivesAMethodBehindTheContinuationOfASiblingsInitializerLinesOfItsOwn` — change doc item 5; re-analysis shows RH5110-001 does not report the result | RH5110-006, SHARED-FIX-007 | `VerifyCodeFixWithEndOfLine` | fails |

New class `tests/Reihitsu.Analyzer.Test/Base/ChainedMemberFixCostTests.cs`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `ApplyingTheFixGrowsLinearlyWithTheLengthOfTheChain` — RH3202 fix on the last method of a chain of 250 and of 2000 properties behind a one-line type header; asserts the unseparated output, then a time ratio of at most 16 for 8× the length, LF and CRLF | FC-046 | own, modelled on `TargetAttributePlacementCodeFixProviderBaseCostTests` | passes now: the unchanged code does not follow the chain. It guards the walk the change adds (linear about 8, quadratic about 64) |

## Scenarios (bug fix)

Not a bug-fix run (behavior-change lane). The order tests reproduce the issue's observation on the unchanged tree: the RH3202 Q-first order leaves `R` behind `Q`'s `}` in column 14 (`int R()` / `{` in column 14). The issue's RH5408 shape `int Q { get; } int R { get; }` and the RH5113 shape `int _b = 2; int _c = 3;` both stay joined.

## Not covered, and why

- **W14 (enum comma at the line start):** no caller separates enum members. RH5111 passes only properties to the separating helper (`03-skeptic.md`), and no other fix in the dispatch formats an enum member on lines of its own, so no caller reaches the cell (`sdd/policy.md`, *Supported inputs*).
- **One order test per caller:** decision 5 of `00-lead.md`. One order test per path covers them: expression-body base (RH3202), get-only base (RH3209), empty-type base (RH5412), and a direct caller (RH5408), plus O3 (RH5113). Every caller reaches the decision through `BlankLineCodeFixUtilities.FormatMemberOnLinesOfItsOwnAsync` (`rg "FormatMemberOnLinesOfItsOwnAsync|LineBeginsWithMember" src/` in `03-skeptic.md`'s dispatch table). The empty-type base also reads the column itself (`EmptyTypeDeclarationShouldUseSemicolonCodeFixProviderBase.RemoveSemicolonBehindClosingBrace`), so E1 covers its second read. RH5413–RH5416 and RH5418 share that base with RH5412 and get no own cells.
- **Documentation comment in front of a chained member that has an attribute list:** left out. The SHARED-FIX-007 decision of who owns the comment does not change in this run, and no existing test pins the chain-of-length-0 output for `/** d */ [A] int Q()`. That output (whether the fix moves the attribute list) is not decided by a requirement example. Asserting it would have pinned unspecified behavior outside the change, so I wrote no test.
- **Directive or `//` comment in the gap the fix breaks:** cannot occur, because a gap on one line of the text holds neither (SHARED-FIX-007 *As explanation only*). The directive inside the sibling is covered.
- **Matrices not applicable:** *Both sides of a removed token*, *Tokens that touch*, *Picking the last element*, *Converted type*, *What stands in front of an anchor token*, and *A directive in the span an ordering fix moves*. The change removes, builds, picks, or moves no token beyond what the fixes already do (`03-skeptic.md`).
- **Formatter idempotency and second-pass checks:** not involved, because the change is a code-fix requirement and the formatter is unchanged. Code-fix convergence is covered: every `Verify`-based test re-analyzes the fixed source and expects no diagnostic of its rule.
- **Failure classes walked and dropped:** FC-018 (no rename), FC-036 (no rename), FC-023 to FC-026 (identifiers and member kinds are not read by the chain decision; RH3209 covers the property kind and RH5412 the type kind), FC-029 and FC-045 (no key/value or type reading), FC-038 to FC-043 (no shape declared unsupported), FC-009 (RH5412's withheld side is covered by E2 and the existing namespace-header tests), FC-031 and FC-037 (production comments are the implementer's and auditor's concern).
- **Existing pins kept unchanged:** `FixLeavesTheMemberBehindOnALineThatBeginsWithTheTailOfAMultiLineComment` (RH3202, RH5417; W11 with the comment on its own line), `FixLeavesTheMembersOnTheLinesOfAMethodOfATypeWrittenOnOneLine` (RH3202) and the RH5417 and RH3209/RH3210 one-line-type tests (W9 with chain length 0), `FixSeparatesAcrossACommentInTheGapOnALineThatBeginsWithACommentAndAMember` and `FixSeparatesAcrossACommentInTheGapOnATabIndentedLineWithTheTab` (W15 and W16 with chain length 0), and `VerifySpecificationExampleOfDeclarationBehindANamespacesOpeningBraceOnItsLineWithholdsTheFix`, `VerifyNestedClassBehindItsContainingClassesOpeningBraceOnItsLineWithholdsTheFix`, `VerifySpecificationExampleOfDeclarationWhoseRemovalPutsNothingAtALineStartOrWhoseLineBeginsWithAnAttributeKeepsTheFix`, and `VerifyDeclarationWhoseLineBeginsWithAMemberInFrontOfItKeepsTheFix` (RH5412, SHARED-EMPTY-011 with chain length 0). The existing chained Fix All tests (`FixAllOf…ChainedAcrossLines…` for RH5401, RH5408, RH5419, RH5111, RH5113) pin document order and stay as they are.
- **Search for further changed outputs:** `rg` over the analyzer tests of the 22 affected rules for test names with `BeginsWith|LineThat|Continuation|Sibling|OneLine`, and for fixed outputs where a member stands behind `;` or `}` on a line it does not begin. The search found no further test whose output the change doc changes.

## Commands

```shell
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsedChainedMemberTests"
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~EveryOrderOf|FullyQualifiedName~FixAllOfThree|FullyQualifiedName~VerifySpecificationExampleOfDeclaration|FullyQualifiedName~VerifyDeclarationBehind|FullyQualifiedName~VerifyFixGivesAMethodBehindTheContinuation|FullyQualifiedName~FixSeparatesTheM"
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~ChainedMemberFixCostTests"
scripts/test.sh --project analyzer --configuration Debug --filter "FullyQualifiedName~RH3202ExpressionStyleMethodsShouldNotBeUsed|FullyQualifiedName~RH5417FunctionAndAccessor|FullyQualifiedName~RH3209GetOnly|FullyQualifiedName~RH5408Simple|FullyQualifiedName~RH5113Declaration|FullyQualifiedName~RH5412EmptyClasses|FullyQualifiedName~RH5110Generic|FullyQualifiedName~ChainedMemberFixCostTests"
```

## Follow-up candidates

_None._
