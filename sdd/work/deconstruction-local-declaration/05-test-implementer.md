Role: test implementer
Commit: 1bc4b39
Verdict: tests written

Read: thoenissen/Reihitsu#1095 context through `00-lead.md` (maintainer answers batch 1: Q1 B, Q2 B; batch 2: Q1 A, Q2 A, Q3 A; decisions 1–8), `02-spec-author.md`, `03-skeptic.md`, `04-spec-author.md`, the change doc `sdd/changes/2026-12/deconstruction-local-declaration.md`, and `git diff origin/main -- sdd/specs`. My prompt carried no intended fix, suspected cause, or hoped-for verdict, so I had nothing to ignore. Every expected value comes from a spec example, a requirement's text, or the change doc; none was taken from running a patched tree.

## Tests

Behavior change lane: every new test that asserts the changed behavior fails on 1bc4b39 for the intended reason (missing or extra diagnostic, or a missing or extra blank line / line break), and every pin of unchanged behavior passes. "Fails now" was checked by running each class (see *Commands*); for the formatter failures I checked mechanically that the actual output differs from the expected one only in blank lines, except the FMT-BREAK-006 example, which differs only in the three line breaks the example adds.

Core — `tests/Reihitsu.Core.Test/BlankLineSpacingPolicyTests.cs` (through the existing public `BlankLineSpacingPolicy.RequiresBlankLineBetweenStatements(previous, statement)`; each body is asserted to parse without errors):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RequiresBlankLineBetweenStatementsSeparatesDeconstructionDeclarationFromExpressionStatementInFront` (19 rows: skeptic L1–L12, out var, pattern variable, behind `a++;`) | SHARED-BLANK-009; FC-002, FC-003 | direct call | 10 `true` rows fail, 9 `false` rows pass |
| `RequiresBlankLineBetweenStatementsSeparatesExpressionStatementFromDeconstructionDeclarationInFront` (18 rows, the same shapes in front of `M(a);`) | SHARED-BLANK-009; FC-002, FC-003 | direct call | 10 fail, 8 pass |
| `RequiresBlankLineBetweenStatementsTreatsDeconstructionDeclarationsAsLocalDeclarationsInARun` (16 rows: runs with local, `const`, `using` declarations; simple, compound, deconstructing assignment behind; local declaration behind a deconstructing assignment; out-var call behind a declaration) | SHARED-BLANK-009; FC-003 | direct call | 4 fail, 12 pass |
| `RequiresBlankLineBetweenStatementsTreatsLabeledDeconstructionDeclarationAsLabeledStatement` (4 rows) | SHARED-BLANK-009 | direct call | pass (unchanged from `main`, decision 6) |
| `RequiresBlankLineBetweenStatementsSeparatesDeconstructionDeclarationInSwitchSection` (3 rows) | SHARED-BLANK-009; FC-027 | direct call | 2 fail, 1 passes |
| `RequiresBlankLineBetweenStatementsFindsDeclarationAtTheDeepEndOfANestedLeftSide` (depth 2000, declaration innermost / none) | SHARED-BLANK-009; FC-046 | direct call | `var z` row fails, `a` row passes |
| `RequiresBlankLineBetweenStatementsFindsDeclarationAsTheLastElementOfALongLeftSide` (5000 elements, declaration last / none) | SHARED-BLANK-009; FC-046 | direct call | `var z` row fails, `a` row passes |

RH5029 — new class `tests/Reihitsu.Analyzer.Test/Formatting/RH5029LocalDeclarationsShouldBePrecededByABlankLineDeconstructionTests.cs` (`BatchCodeFixTestsBase`; a new class because adding to the existing class takes it over RH2111's 3000-line limit):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleDeconstructionDeclarationsAreLocalDeclarations` (LF, CRLF) | RH5029-001, RH5029-002, SHARED-BLANK-009; FC-007, FC-008, FC-010 | `VerifyFixAllInOneIterationWithEndOfLine` | fails (1 of 3 diagnostics) |
| `VerifyDiagnosticForTupleOfDeclarationsAndDeclaredDiscardsOnOpeningParenthesis` | RH5029-001, RH5029-002, SHARED-BLANK-009 | `Verify` | fails |
| `VerifyDiagnosticForNestedAndChainedDeconstructionDeclarations` | RH5029-001, RH5029-002, SHARED-BLANK-009; FC-002 | `Verify` | fails |
| `VerifyNoDiagnosticForDeconstructingAssignmentsWithoutDeclaration` | RH5029-001, SHARED-BLANK-009; FC-003 | `Verify` | passes |
| `VerifyNoDiagnosticForDeclarationOutsideTheLeftSideOfADeconstruction` | SHARED-BLANK-009; FC-002 | `Verify` | passes |
| `VerifyNoDiagnosticForDeconstructionDeclarationsInARunOfDeclarations` | RH5029-001, SHARED-BLANK-009 | `Verify` | fails (2 diagnostics today) |
| `VerifyDiagnosticForDeconstructionDeclarationInSwitchSection` | RH5029-001, SHARED-BLANK-009; FC-027 | `Verify` | fails |
| `SpecExampleLabeledDeconstructionIsNotALocalDeclaration` | SHARED-BLANK-009 | `Verify` | passes |
| `VerifyNoDiagnosticForDeconstructionDeclarationOutsideAStatementList` (embedded `if` statement; top-level statements) | SHARED-STMT-002; FC-027 | `Verify` | passes |
| `VerifyNoDiagnosticWhenDeconstructionDeclarationDirectlyFollowsEndIfDirective` | SHARED-STMT-003; FC-020 | `Verify` | passes |
| `VerifyFixInsertsOneBlankLineAboveCommentsInFrontOfDeconstructionDeclaration` (`/* */` on the line, `//` on its own line; one pass each) | SHARED-STMT-004, SHARED-BLANK-009; FC-007, FC-019, FC-021 | `Verify` with iteration counts | fails |
| `VerifyFixInsertsBlankLineBehindEndOfLineCommentInFrontOfDeconstructionDeclaration` (end-of-line `//` on the line in front; two multi-line forms) | SHARED-STMT-004, SHARED-BLANK-009; FC-021, FC-027 | `Verify` | fails |
| `VerifyDiagnosticWhenDeconstructionDeclarationInsideObjectInitializerSharesTheLineOfTheStatementInFront` (first token `(`) | SHARED-STMT-007, SHARED-BLANK-009; FC-027 | `Verify` | fails |
| `VerifyFixMovesDeconstructionDeclarationBehindEmptyStatementAndCommentTailToItsOwnLine` (analyzer side of the FMT-BREAK-006 example) | SHARED-STMT-004, SHARED-BLANK-009 | `Verify` | fails |
| `FixAllCorrectsEveryDiagnostic` (inherited; `GetFixAllScenario` with two deconstruction diagnostics) | FC-008 | base | fails |

RH5021 — new class `tests/Reihitsu.Analyzer.Test/Formatting/RH5021LocalDeclarationsShouldBeFollowedByABlankLineDeconstructionTests.cs` (`BatchCodeFixTestsBase`):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleExpressionStatementBehindDeconstructionDeclarationIsReported` (LF, CRLF) | RH5021-001, RH5021-003, SHARED-BLANK-009; FC-007, FC-008, FC-010 | `VerifyFixAllInOneIterationWithEndOfLine` | fails |
| `SpecExampleDeconstructingAssignmentIsExemptAndDeconstructionDeclarationIsNotChecked` | RH5021-001, RH5021-002, SHARED-BLANK-009 | `Verify` | passes (output unchanged, as the change doc states) |
| `VerifyNoDiagnosticForAssignmentsBehindDeconstructionDeclaration` | RH5021-002, SHARED-BLANK-009; FC-003 | `Verify` | passes |
| `VerifyNoDiagnosticForConsecutiveDeconstructionDeclarations` | RH5021-001, SHARED-BLANK-009 | `Verify` | passes |
| `VerifyDiagnosticForExpressionStatementBehindNestedAndChainedDeconstructionDeclarations` | RH5021-001, RH5021-003, SHARED-BLANK-009; FC-002 | `Verify` | fails |
| `VerifyNoDiagnosticBehindDeconstructingAssignmentOrDeclarationOutsideTheLeftSide` | SHARED-BLANK-009; FC-002, FC-003 | `Verify` | passes |
| `VerifyDiagnosticForOutVarCallBehindLocalDeclaration` (non-goal: an out-var call is the statement checked) | RH5021-001, RH5021-003 | `Verify` | passes |
| `SpecExampleExpressionStatementBehindLocalDeclarationBehindLabeledDeconstructionIsReported` | SHARED-BLANK-009 | `Verify` | passes |
| `VerifyNoDiagnosticForExpressionStatementBehindLabeledDeconstruction` | SHARED-BLANK-009; FC-003 | `Verify` | passes |
| `VerifyDiagnosticForExpressionStatementBehindDeconstructionDeclarationInSwitchSection` | RH5021-001, SHARED-BLANK-009; FC-027 | `Verify` | fails |
| `VerifyNoDiagnosticWhenExpressionStatementDirectlyFollowsEndIfDirectiveBehindDeconstructionDeclaration` | SHARED-STMT-003; FC-020 | `Verify` | passes |
| `VerifyFixInsertsOneBlankLineAroundCommentsBehindDeconstructionDeclaration` (`//` on its own line; end-of-line `//`; multi-line form; one pass each) | SHARED-STMT-004, SHARED-BLANK-009; FC-007, FC-019, FC-021, FC-027 | `Verify` with iteration counts | fails |
| `VerifyFixMovesExpressionStatementBehindCommentTailOfDeconstructionDeclarationToItsOwnLine` (analyzer side of the FMT-BREAK-006 example) | SHARED-STMT-004, SHARED-BLANK-009 | `Verify` | fails |
| `FixAllCorrectsEveryDiagnostic` (inherited; two deconstruction diagnostics) | FC-008 | base | fails |

Analyzer ↔ formatter parity (FC-013), in the existing classes under `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/`:

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5029LocalDeclarationsShouldBePrecededByABlankLineFormatterTests.VerifyFormatterInsertsBlankLineBeforeDeconstructionDeclaration` | SHARED-BLANK-009; FC-013, FC-010 | `VerifyFormatter(source, fixedSource, …)` | fails |
| `RH5021LocalDeclarationsShouldBeFollowedByABlankLineFormatterTests.VerifyFormatterInsertsBlankLineBehindDeconstructionDeclaration` | SHARED-BLANK-009; FC-013, FC-010 | `VerifyFormatter(source, fixedSource, …)` | fails |

Formatter — new class `tests/Reihitsu.Formatter.Test/Regression/BlankLines/DeconstructionDeclarationBlankLineTests.cs` (every `AssertRuleResult` / `AssertBlankLinesAbove` runs LF and CRLF, a second pass, and the phase stability check):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `SpecExampleEveryDeconstructionDeclarationIsALocalDeclaration` | SHARED-BLANK-009 | `AssertRuleResult` | fails |
| `SpecExampleLabeledDeconstructionDeclarationIsALabeledStatement` | SHARED-BLANK-009 | `AssertRuleResult` | passes |
| `SpecExampleDeconstructionDeclarationsAreSeparatedAsLocalDeclarations` | FMT-BLANK-002, SHARED-BLANK-009 | `AssertRuleResult` | fails |
| `DeconstructionDeclarationsJoinARunOfDeclarationsAndExemptTheAssignmentBehindThem` | FMT-BLANK-002, SHARED-BLANK-009; FC-003 | `AssertRuleResult` | fails |
| `NestedChainedAndDiscardDeconstructionDeclarationsAreSeparatedOnBothSides` | SHARED-BLANK-009; FC-002 | `AssertRuleResult` | fails |
| `DeconstructionDeclarationsInASwitchSectionAreSeparated` | SHARED-BLANK-009; FC-027 | `AssertBlankLinesAbove` | fails |
| `MultiLineDeconstructionDeclarationsAreSeparatedOnBothSides` | SHARED-BLANK-009; FC-027 | `AssertBlankLinesAbove` | fails |
| `BlankLinesAroundDeconstructionDeclarationKeepCommentsOnTheirLines` (`/* */` on the line; end-of-line `//` in front and behind) | FMT-BLANK-002, SHARED-BLANK-009; FC-019, FC-021 | `AssertRuleResult` | fails |
| `BlankLinesAroundDeconstructionDeclarationGoBehindPragmaInFrontOfComment` (both sides) | FMT-BLANK-016, SHARED-BLANK-009; FC-019, FC-020 | `AssertRuleResult` | fails |
| `DeconstructionDeclarationDirectlyBehindConditionalGroupGetsNoBlankLine` (both sides, with disabled text) | FMT-BLANK-006, SHARED-BLANK-009; FC-020 | `AssertRuleResult` (unchanged) | passes |
| `SpecExampleDeconstructionDeclarationIsSplitFromEmptyStatementAndCommentTail` | FMT-BREAK-006, SHARED-BLANK-009; FC-016 | `AssertRuleResult` | fails |
| `EmptyStatementBehindDeconstructionDeclarationStaysOnItsLine` (`var (d, e) = t; ;` → `var (d, e) = t;;`, as the change doc states) | FMT-BREAK-006, SHARED-BLANK-009; FC-003 | `AssertRuleResult` | passes |

Existing tests whose expected output the change doc or spec diff changes (each updated to the spec):

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `DeclarationTypeNameJoinTests.SpecExampleEveryDeclarationKindJoinsItsTypeAndName` — blank line between `var (a, b) = t;` and `var q` removed (FMT-BREAK-056 example as amended) | FMT-BREAK-056 (existing tag, unchanged) | `AssertRuleResult` | fails |
| `DeclarationTypeNameJoinTests.DeclarationExpressionsInAnArgumentAndATupleJoinTheirDesignation` — blank line added between `N(out int x);` and `(int c, int d) = t;` | FMT-BREAK-056, FMT-BREAK-015 (existing tags, unchanged) | `AssertRuleResult` | fails |
| `HorizontalSpacingRequirementTests.ModifiersInFrontOfTypesAndRefExpressionsGetOneSpaceBehind` — blank line added behind `var (u, w) = s_t;` (FMT-SPACE-024 example as amended) | FMT-SPACE-024 (existing tag, unchanged) | `AssertRuleResult` | fails |

## Not covered, and why

- **Existing tests searched and left unchanged.** `rg` over every test project for deconstruction statements (`var (…) =`, `(<type> x, …) =`, `(x, var y) =`) in fixture text: `SwitchSectionSharedLocalTests` (line 383, a blank line behind it already), `PrefixKeywordSpacingTests` (line 492, a blank line in front already), `ArgumentListSpacingTests` (line 366, an existing blank line between two declarations, which the formatter keeps), `UnsupportedVariableDeclarationTests` (line 1813) and `UnsupportedAssignmentCommentTests` (refused by the precheck), `RH4115LocalVariableCasingAnalyzerTests` (another rule). Every other hit was test code, not fixture text. These classes ran green on 1bc4b39 (formatter run below, 279 passed).
- **`BlankLineSpacingPolicyTests` calls of `RequiresBlankLineForStatementKind(statement, SyntaxKind, bool)`** (existing, 19 calls): their expected values do not change. If decision row 5 changes that method's signature, those calls need adapting by the implementer through the lead; my new Core tests go only through `RequiresBlankLineBetweenStatements(StatementSyntax, StatementSyntax)`, which takes both statements and which the line-break phase already calls.
- **Skeptic P2 "first statement of a section"** is pinned for RH5029 in `VerifyDiagnosticForDeconstructionDeclarationInSwitchSection` (`var (b, c)` first, not reported) and for the formatter in `DeconstructionDeclarationsInASwitchSectionAreSeparated`.
- **Skeptic T1 `// c` on its own line, formatter side:** no new formatter test. FMT-BLANK-011 already puts a blank line above a comment on its own line on `main`, so the output does not change and the cell cannot discriminate; the analyzer side is in `VerifyFixInsertsOneBlankLineAboveCommentsInFrontOfDeconstructionDeclaration`. Same for a multi-line comment that starts on a line of its own in front of a deconstruction (change doc: "the blank line goes above the comment"): pinned on `main` by `StatementBehindMultiLineCommentTests.ReturnBehindTailOfCommentOnItsOwnLineStaysAndGetsTheBlankLineAboveTheComment`.
- **`/** */` comment in the gap (Trivia-in-a-gap matrix):** no separate cell. The change moves no token and joins no line; it only changes which statements count as declarations. The placement of the blank line next to a delimited comment is decided by FMT-BLANK-011/018 and SHARED-STMT-004 by comment position, not by statement kind; `/* */` on the line and on its own line are covered above.
- **SHARED-STMT-005 (statements inside an interpolation):** not repeated for deconstructions; the interpolation guard is in the shared analyzer base (`StatementShouldBePrecededByABlankLineAnalyzerBase`) and is independent of the statement's kind, pinned by the existing `…InsideANonVerbatimInterpolation…` tests of both rules.
- **FC-028 / node-level entry points:** no node-level test. The change is in `BlankLineSpacingPolicy`, which the phases read identically for every entry point; the RH5029 and RH5021 fixes do not call the formatter (`StatementShouldBePrecededByABlankLineCodeFixProviderBase`).
- **FC-046 time bound:** the cost cells assert correctness at the deep end (nesting depth 2000, 5000 elements) and no time ratio. Nesting depth 10000 overflows the stack in parsing already (observed), 3000 parses; 2000 is used for margin. A predicate that recurses once per tuple level with ordinary frames cannot exhaust the stack at a depth the parser still reads, so the deep cell guards correctness at the deep end; a quadratic walk at 2000 levels (4·10⁶ steps) or 5000 elements would not exceed any bound a ratio test could hold robustly. The analyzer-path cost cell is covered through the Core predicate only, assuming decision row 5 routes both analyzers through it; an analyzer-level deep fixture would need a compiling right side of the same depth, which the compiler's binder handles far more expensively than the rule.
- **FC-004 / FC-005 / Both sides of a removed token / Documentation-comment ownership / Tokens that touch / Picking the last element / Converted type / ordering moves / tab width:** do not apply — the change removes, moves, or builds no token, picks no element by position, reads no type, and touches no declaration's documentation; it changes only which statements the blank-line rules count as declarations.
- **FC-006, FC-022–FC-025, FC-029, FC-036, FC-045, FC-018, FC-009, FC-030:** no rewrite, literal, rename, member kind, type read, or new code action is involved.
- **FC-038–FC-043:** no shape is declared unsupported.
- **FC-011 / FC-012:** the change adds no loop; the neighbor interaction (line-break phase ↔ blank-line phase through the shared policy) is covered by the FMT-BREAK-006 example and the empty-statement pin, each with a second pass.
- **FC-031:** XML summaries of production code are the implementer's and the auditor's check.

## Commands

```shell
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/deconstruction-local-declaration/timing.log scripts/test.sh --project core --filter "FullyQualifiedName~Reihitsu.Core.Test.BlankLineSpacingPolicyTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/deconstruction-local-declaration/timing.log scripts/test.sh --project analyzer --filter "FullyQualifiedName~DeconstructionTests|FullyQualifiedName~RH5021LocalDeclarationsShouldBeFollowedByABlankLineFormatterTests|FullyQualifiedName~RH5029LocalDeclarationsShouldBePrecededByABlankLineFormatterTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/deconstruction-local-declaration/timing.log scripts/test.sh --project formatter --filter "FullyQualifiedName~DeconstructionDeclarationBlankLineTests|FullyQualifiedName~DeclarationTypeNameJoinTests|FullyQualifiedName~HorizontalSpacingRequirementTests|FullyQualifiedName~BlankLineRequirementTests|FullyQualifiedName~RequiredBlankLineBehindDirectiveTests|FullyQualifiedName~StatementBehindMultiLineCommentTests|FullyQualifiedName~EmptyStatementLineBreakTests|FullyQualifiedName~LineBreakRequirementTests|FullyQualifiedName~SwitchSectionSharedLocalTests|FullyQualifiedName~PrefixKeywordSpacingTests|FullyQualifiedName~ArgumentListSpacingTests"
SQUAD_ROLE=test-implementer REIHITSU_TIMING_LOG=/home/user/Reihitsu/sdd/work/deconstruction-local-declaration/timing.log scripts/test.sh --project architecture
```

Results on 1bc4b39 with these tests: core 28 failed / 98 passed; analyzer 20 failed / 22 passed (the existing RH5021/RH5029 analyzer classes were not touched); formatter 12 failed / 279 passed; architecture 331 passed (the `SHARED-BLANK-009: no test covers it` failure the spec author reported is closed).

## Follow-up candidates

_None._
