Role: test implementer
Commit: b4c3dab
Verdict: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values come from SHARED-STMT-006 and SHARED-STMT-004 (as amended in 6dd6842), the accepted change doc, and the maintainer's answers in `00-lead.md` (5B: a comment on its own line that opens the gap keeps the blank line above it).

## Tests

All in `tests/Reihitsu.Analyzer.Test/Formatting/`. "R" = RH5002 file, "E" = RH5008 file. `LF+CRLF` = `[DataRow("\n")]` and `[DataRow("\r\n")]`. `VerifyCodeFixWithEndOfLine` runs the verifier (diagnostic, fix, Fix All, re-analysis) and then asserts that one raw application of the fix gives exactly the expected text with its line endings. `VerifyEachCodeFixWithEndOfLine` does the same with one application per diagnostic and checks the line endings after each one.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| R `SpecExampleFixInsertsBlankLineBehindLastDirectiveThatOpensTheGap` (M/N/O, 3 diagnostics; Fix All, FC-008) | SHARED-STMT-006 | `VerifyEachCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `SpecExampleBlankLineGoesAboveCommentThatOpensTheGapAndBehindDirectiveThatOpensIt` (M comment-opened, N `a++; // t`; FC-003, FC-021) | SHARED-STMT-006, SHARED-STMT-004 | `VerifyEachCodeFixWithEndOfLine`, LF+CRLF | fail (N side) |
| R `VerifyFixInsertsBlankLineAboveCommentThatOpensTheGapInFrontOfConditionalGroup` (skeptic cell 12, `//`) | SHARED-STMT-006, SHARED-STMT-004 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | pass (must stay) |
| R `VerifyFixInsertsBlankLineAboveMultiLineBlockCommentThatOpensTheGapInFrontOfDirective` (cell 12, two-line `/* */`) | SHARED-STMT-006, SHARED-STMT-004 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | pass (must stay) |
| R `VerifyFixInsertsBlankLineBehindEndIfOfEmptyConditionalGroup` (issue comment, cell 3) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindEndIfWhenDisabledTextHoldsEmptyLine` (disabled text with an empty line) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindEndIfWhenCommentStandsInsideTheGroup` (cell 11, `#if !NEVER`/`// mid`/`#endif`) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindSecondOfTwoPragmaDirectives` (cell 11, two `#pragma`; two-element cell) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindLastOfThreeDirectives` (cell 13, `#pragma`/`#if`/`#endif`) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindSecondOfTwoIdenticalDirectives` (cell 14, FC-026) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindElseDirectiveThatOpensTheStatementBranch` (cell 15) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindNullableDirective` (cell 16) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindRegionDirectiveInsideMember` (cell 16) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindIndentedEndIfDirective` (cell 17) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindDirectiveAboveBlockCommentStartingStatementLine` (cell 7, `/* c */ if`) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindDirectiveAboveMultiLineBlockComment` (cell 8) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindDirectiveAboveDocumentationComments` (cell 9, `///` and `/** */`) | SHARED-STMT-006 | `VerifyEachCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindDirectiveInsideSwitchSection` (cell 18, parent switch section) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixInsertsBlankLineBehindDirectiveWhenPreviousStatementEndsWithClosingBrace` (cell 19, the RH5030 placement) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| R `VerifyFixMatchesFormatterWhenDirectiveOpensTheGap` (change-doc case 2 shape) | FC-013 | `VerifyCodeFixMatchesFormatter` | fail |
| R `VerifyFixMatchesFormatterWhenCommentOpensTheGapInFrontOfDirective` | FC-013 | `VerifyCodeFixMatchesFormatter` | pass (must stay) |
| E `SpecExampleFixInsertsBlankLineBehindPragmaDirectiveThatOpensTheGap` | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |
| E `VerifyFixInsertsBlankLineBehindEndIfOfInactiveConditionalGroup` (change-doc case 4) | SHARED-STMT-006 | `VerifyCodeFixWithEndOfLine`, LF+CRLF | fail |

On b4c3dab (production code unchanged): 44 new test cases. 39 fail and 5 pass. The 5 passing cases are both rows of the two comment-opened tests and the comment-opened parity test. Each of the 38 failing verifier cases fails with "Iterative code fix application … content did not match". The only lines in the diff are blank lines: a blank line above the first directive (or inside the `#else` branch above `#endif`) instead of behind the last directive. No failure comes from compilation, iteration counts, or markup. The directive-opened parity test fails because `Format` puts the blank line behind `#endif` and the fix puts it above `#endif`. `scripts/test.sh --project architecture` gives 282 passed, so `EveryRequirementOfAnEnforcedSpecIsCovered` now passes for SHARED-STMT-006.

Existing tests whose output the change affects: none. Searches:
- `rg -U '^\s*\n\s*#(if|pragma|endif|else|elif|nullable|region|line|warning|error|define)'` over `tests/Reihitsu.Analyzer.Test/Formatting/RH50*Tests.cs`. The only hits are `#region` markers of the test files themselves and fixtures of RH5023/RH5024, which do not use the statement fixes.
- `rg -l "RH50(0[1-9]|1[0-9]|21|29)\w*CodeFixProvider|StatementShouldBePrecededByABlankLine" tests`. Outside the rules' own test files it finds only `SelfHosting/Utilities/AnalyzerMetadataDiscovery.cs`, which applies no fix.
- `RH5002…VerifyDiagnosticForSpecExampleEmptyLineInsideDisabledText` is analyzer-only (`Verify(testCode)`) and stays as it is. Its fix side is now covered by `VerifyFixInsertsBlankLineBehindEndIfWhenDisabledTextHoldsEmptyLine`.
- The formatter tests under `Formatter/Formatting/RH50*` run no code fix.

## Not covered, and why

- **The other 18 statement rules (RH5001, RH5003–RH5007, RH5009, RH5010, RH5012–RH5019, RH5021, RH5029) and the `await using`/`await foreach` first token (cell 20).** All the fixes share one call site. `rg -n "class RH50\w+CodeFixProvider\s*:" src/Reihitsu.Analyzer.CodeFixes/Rules/Layout | rg StatementShouldBePrecededByABlankLineCodeFixProviderBase` lists 20 providers. `rg -n "override|private|protected"` over those 20 files finds nothing, so each one is only a constructor passing `(DiagnosticId, title)`. The placement is decided in the base's private static `ApplyCodeFixAsync`, its one call to `BlankLineCodeFixUtilities.TryInsertBlankLineBefore(syntaxRoot, statement.GetFirstToken(), …)`. The first token (`await` for the await forms) comes from unchanged code in that same method. RH5002 and RH5008 cover the call site. This is a static proof about today's code. If the implementer adds a per-rule override or condition, the proof no longer holds, and the matrix needs a test per affected rule.
- **The `#line`, `#warning`, `#error`, `#define`, and `#elif` directive kinds.** `#warning` and `#error` raise compiler diagnostics (CS1030/CS1029) in the fixture. `#define` is only legal before the first token (CS1032), so it cannot stand in a statement gap. `#line` and `#elif` were not added. Six kinds are covered (`#if`, `#else`, `#endif`, `#pragma`, `#nullable`, `#region`). The spec decision *The boundary is the last directive trivia, of any kind* singles out no kind, so a kind-specific branch in the implementation would itself be a finding for the auditor.
- **FC-007, the other RH diagnostic in the edited gap.** RH5020 on the comment below the inserted blank line is pinned by `RH5020…VerifyNoDiagnosticForCommentWithPrecedingBlankLine`. RH5020 on a comment directly behind a directive is pinned by `VerifyNoDiagnosticForCommentDirectlyAfterPreprocessorDirective` and `VerifyCommentFollowingCommentOrDirectiveAfterLineBreakIsNotReported`. Every new fix test re-analyzes its output for the rule's own diagnostic.
- **The analyzer side (cell 25).** It is unchanged and already pinned by `RH5002…VerifyNoDiagnosticForIfStatementDirectlyBelowDirective`, `RH5008…VerifyNoDiagnosticForReturnStatementDirectlyAfterEndIfDirective`, `RH5008…VerifyNoDiagnosticForReturnStatementDirectlyAfterPreprocessorDirective`, and `RH5002…VerifyNoDiagnosticWhenEmptyLineFollowsPragmaDirective`.
- **A gap without a directive (cell 1).** Already pinned by the existing SHARED-STMT-004 tests, e.g. `RH5002…VerifyDiagnosticForIfStatementWhenCommentLineDirectlyPrecedesIt`.
- **A trailing `/* t */` on the previous statement's line.** It is trailing trivia of the `;` like `// t`, which the spec example N covers. The condition reads only the statement's leading trivia.
- **Parents other than block and switch section, nesting depth, and statement form.** The analyzer reports only those two parents (SHARED-STMT-002), and the decision reads only the leading trivia of the first token.
- **The formatter (FC-010, FC-012), unsupported shapes (FC-038–043), FC-040, FC-046, naming (FC-018, FC-036), and the semantic classes (FC-006, FC-022–FC-025, FC-045).** No formatter phase changes. No shape is declared. The fix moves no declaration or documentation comment. The fix scans one trivia list, which is linear. Nothing is renamed, and nothing but a line break is inserted.
- **The RH5030 comment-opened divergence and the RH5011 candidate.** Out of scope (`00-lead.md` follow-ups). No test was written.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5002IfStatementsShouldBePrecededByABlankLineAnalyzerTests|FullyQualifiedName~RH5008ReturnStatementsShouldBePrecededByABlankLineAnalyzerTests"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._ The two candidates already in `00-lead.md` stand. No new find.
