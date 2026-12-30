Role: test implementer
Commit: 7fce9f9d92a46a45389c9fd643fe64bb6c71cf78
Verdict: tests written

New files, all in `tests/Reihitsu.Analyzer.Test/`, named `RH5119ExternAliasDirectivesMustBePlacedOnSeparateLines…`: `Formatting/…AnalyzerTests.cs` (A), `Formatter/Formatting/…FormatterTests.cs` (F), `Formatting/…CostTests.cs` (C). Changed: the class list of `tests/Reihitsu.ArchitectureTests/General/CostTestCategoryTests.cs`, one line for C. No existing test asserts an output this change alters. No prompt or handover carried an intended fix.

**`Reihitsu.Analyzer.Test` does not compile on this commit:** the only errors are CS0246 for the analyzer and the code fix provider, which do not exist yet.

## Tests

"Fails" and "passes" in the last column are the results against an analyzer and a provider that exist but never report (see *How the tests were checked*).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `DirectiveBehindAnotherDirectiveIsReported` | RH5119-001, RH5119-002; FC-019 | `Verify` | fails |
| A `NoDiagnosticWhenALineBreakSeparatesTheDirectiveFromTheElementInFront` (10 rows, two documentation modes) | RH5119-001; FC-003, FC-005, FC-020 | `Verify` | passes |
| A `NoDiagnosticBehindTheOpeningBraceOfANamespace` (3 rows) | RH5119-001; FC-003 | `Verify` | passes |
| A `NoDiagnosticBehindANamespaceWithoutAnOpeningBrace` | RH5119-001 | `Verify` | passes |
| A `NoDiagnosticForDirectiveWithOtherCodeBehindIt` (3 rows) | RH5119-001 | `Verify` | passes |
| A `NoDiagnosticBehindAnElementThatMayNotPrecedeADirective` (2 rows) | RH5119-001 | `Verify` | passes |
| A `EveryDirectiveMovesOntoItsOwnLine` (LF, CRLF) | RH5119-001, RH5119-002, RH5119-003, SHARED-USING-010; FC-007, FC-008 | `VerifyEachCodeFixWithEndOfLine` | fails |
| A `WhitespaceBetweenTheDirectivesIsReplaced` (5 rows) | RH5119-001, RH5119-003; FC-003 | `Verify`, `ApplyCodeFixAsync` | fails |
| A `DirectiveBehindFileScopedNamespaceHeadIsMovedWithoutABlankLine` (2 rows) | RH5119-001, RH5119-003 | same | fails |
| A `EveryDirectiveBehindFileScopedNamespaceHeadIsReportedAndMoved` (LF, CRLF) | RH5119-002, RH5119-003, SHARED-USING-010 | `VerifyEachCodeFixWithEndOfLine` | fails |
| A `NamespaceHeadBehindADirectiveOfTheFileStaysOnItsLine` | RH5119-001, RH5119-003 | `Verify`, `ApplyCodeFixAsync` | fails |
| A `DirectiveInNestedNamespaceIsMovedToItsIndentation` | RH5119-001, RH5119-003, SHARED-USING-010; FC-027 | same | fails |
| A `DirectiveBehindTheOneBehindAnOpeningBraceTakesTheIndentationOfTheNamespaceLine` | RH5119-001, RH5119-003, SHARED-USING-010 | same | fails |
| A `IndentationIsNotTheOneOfTheLineThatIsSplit` | RH5119-003, SHARED-USING-010 | same | fails |
| A `IndentationIsNotTheOneOfALaterLineOfTheFirstDirective` (2 rows) | RH5119-003, SHARED-USING-010 | same | fails |
| A `FirstDirectiveBehindAnOpeningBraceDecidesTheIndentationOfALaterLine` | RH5119-003, SHARED-USING-010 | same | fails |
| A `DirectiveBehindWrappedFileScopedNamespaceHeadTakesTheIndentationOfItsLine` | RH5119-003, SHARED-USING-010 | same | fails |
| A `IndentationIsThatOfTheCommentInWhichTheLineOfTheFirstDirectiveBegins` | RH5119-003, SHARED-USING-010 | same | fails |
| A `CodeBehindTheDirectiveStaysOnItsLine` (2 rows) | RH5119-001, RH5119-003 | same | fails |
| A `LaterLineOfTheMovedDirectiveStaysAsWritten` | RH5119-002, RH5119-003; FC-027 | same | fails |
| A `PreprocessorDirectivesAroundTheSplitLineStayAsWritten` | RH5119-001, RH5119-003; FC-005, FC-020 | same | fails |
| A `DirectiveAtTheEndOfTheFileGetsTheLineEndingOfTheFile` (LF, CRLF) | RH5119-003, SHARED-FIX-008 | `ApplyCodeFixAsync` | fails |
| A `FileWithoutALineBreakGetsTheLineEndingOfThePlatform` | SHARED-FIX-008 | `ApplyCodeFixAsync` | fails |
| A `CommentOnTheLineWithholdsTheFix` (8 rows) | RH5119-001, RH5119-003, SHARED-FIX-017; FC-004, FC-021 | `VerifyNoCodeFixIsOffered` | fails |
| A `TabBetweenTheDirectivesWithholdsTheFix` | RH5119-001, SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | fails |
| A `SkippedTextInFrontOfTheDirectiveWithholdsTheFix` (2 rows) | RH5119-004 | `VerifyNoCodeFixIsOffered` | fails |
| A `SkippedTextInAnotherGapDoesNotWithholdTheFix` | RH5119-004; FC-003 | `TryApplyCodeFixAtAsync` | fails |
| A `SkippedTextBehindTheDirectiveDoesNotWithholdTheFix` | RH5119-004; FC-003 | `Verify`, `ApplyCodeFixAsync` | fails |
| A `FixAllCorrectsEveryDiagnostic` (inherited; identical directives, three per block) | SHARED-FIX-001, SHARED-FIX-002; FC-008, FC-026 | `GetFixAllScenario` | fails |
| A `CodeFixProvidesFixAllProvider` (inherited) | none | `BatchCodeFixTestsBase` | passes |
| F `VerifyFormatterSplitsDirectives` | FMT-BREAK-064; FC-013 | `VerifyFormatter` (LF, CRLF, second pass) | fails |
| F `VerifyFormatterSplitsDirectivesBehindFileScopedNamespaceHead` | FMT-BREAK-064; FC-013 | same | fails |
| F `VerifyFormatterSplitsDirectivesBehindOpeningBraceAndComment` | FMT-BREAK-064; FC-013 | same | fails |
| C `ManyDirectivesAreAnalyzedInLinearTime` | FC-046 | `SyntaxNodeActionRecorder`, `LinearCostVerifier` | passes |
| C `RegisteringTheFixOfManyDirectivesGrowsLinearly` | FC-046 | `LinearCostVerifier` | passes |
| C `WithholdingTheFixOfManyDirectivesBehindSkippedTextGrowsLinearly` | FC-046 | `LinearCostVerifier` | fails against a provider whose check asks the tree for all its diagnostics |

Where the helper is `Verify`, `ApplyCodeFixAsync`, every test runs under LF and CRLF and compares the raw text.

## Scenarios (bug fix)

_N/A._ (new rule)

## How the tests were checked

The expected values come from the spec examples, `SHARED-USING-010`, and the maintainer's answers, and were written before anything ran. In a separate worktree, since deleted, nothing of which was committed or copied into this branch:

- Against an analyzer that never reports: 45 of the 65 tests of A and F fail, all because the marked diagnostic is missing; the other 20 are the "not reported" rows and `CodeFixProvidesFixAllProvider`.
- Against a throwaway rule: all 65 pass, so no two tests contradict each other and every fixture parses as intended; no expected value was changed after a run. The 3 cost tests pass with ratios of 3.7 to 14.2 (bound 20).
- Cost regressions that the tests detect: with Roslyn's `GetPreviousToken` in place of the position-based lookup, all three fail (ratios 30 to 57); with one query of all tree diagnostics per fix, the skipped-text one fails (ratio 74).
- `scripts/test.sh --project architecture` there: 368 passed.

The first version of the analysis cost test measured the whole analysis and failed with a ratio of about 40 whatever the rule did. The driver's own time for a file with many extern aliases grows quadratically, so the test now measures only the rule's calls. The recorder accepts syntax node actions only; a rule that registers another kind of action makes this test throw.

## Not covered, and why

- Title, message, rule page, package README: `AnalyzerPackageMetadataTests` pins them against each other, `AnalyzerResourcesTests` and `CodeFixResourcesTests` check that the resources exist and belong to a rule. No test pins the code-fix title `Move extern alias directive to a new line`; that holds for every rule, and the text is answer 2A of batch 2.
- The severity line in `.editorconfig`: pinned by the self-hosting row `EditorConfigReportsRuleAsWarning`, which CI runs.
- RH5114 on extern alias directives: pinned by its tests `NoDiagnosticForExternAliasDirectives` and `NoDiagnosticForExternAliasDirectiveBehindFileScopedNamespaceHead`; unchanged.
- Formatter output for each single pair of header elements: pinned by `HeaderElementLineStartTests`. F adds only that RH5119 does not report the output.
- `/** */` with the documentation mode `None` and the withheld fix: the comment is then a `/* */` comment, which has its own rows. The "not reported" rows run in both modes.
- A preprocessor directive inside a gap on one line: no input forms it. Around the split line and in a gap with a line break it is covered.
- RH5204 on the moved line of the opening-brace examples: decided by the maintainer, RH5204 does not change.
- FC-006, FC-009, FC-018, FC-022 to FC-025, FC-028 to FC-030, FC-036, FC-038 to FC-045: the fix replaces whitespace between two tokens; it builds no node, renames nothing, formats nothing, and declares no shape unsupported. FC-010 to FC-012: no formatter phase changes.
- `UsingDirectiveOrderingUtilities.GetLineIndentation` for an extern alias directive in `Reihitsu.Core.Test`: every clause is covered through the code fix.

## Commands

```bash
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5119"
scripts/test.sh --project cost --filter "FullyQualifiedName~RH5119"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
