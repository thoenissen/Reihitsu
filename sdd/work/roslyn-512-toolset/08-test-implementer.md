Role: test implementer
Commit: 41760b2a67e2dc50dd49fd00da58186462947246
Verdict: tests written

Repair round 1, second pass. The worklist is done; nothing is blocked.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5404...LinesAboveMembersTests.FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesAboveMembersAndKeepsItAroundTheDeclaration` (LF, CRLF), changed: only its `#!y` line is gone from both texts, and its summary names the `#:` line instead | FMT-CLEAN-011, FMT-PIPE-018, FMT-PIPE-037, SHARED-FIX-003 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH5404...LinesAboveMembersTests.NoFixIsOfferedInAFileWithAShebangInABranchTheBuildDoesNotCompile`, new | SHARED-FIX-011 | `VerifyNoCodeFixIsOffered` | pass |
| `ReihitsuFormatterEntryPointTests.FormatSyntaxTreeReturnsTreeWithShebangInInactiveBranchUnchanged`, new | FMT-PIPE-005 | `FormatSyntaxTree` | pass |
| `ReihitsuFormatterEntryPointTests.FormatSyntaxTreeFormatsTreeWithInactiveBranchWithoutShebang`, new | FMT-PIPE-005 | `FormatSyntaxTree` | pass |

The tests cover existing behavior, so they pass on the code as it is. The two new `#!` tests expect the errors of Roslyn 5.12: on a version that reports none, both fail, and their summaries say so. That failure was not run on 5.13.

Coverage check for FMT-PIPE-005: the existing tests use a missing semicolon, `#error`, `#warning`, or an unclosed parameter list. No test sent an inactive `#!` line through a public entry point, so no test pinned the example.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
- The other entry points with an inactive `#!` line: every check goes through `ReihitsuFormatterHelpers.HasSyntaxErrors` (`rg HasSyntaxErrors src`: `ReihitsuFormatter.cs` lines 307 and 598, and `ReihitsuCodeFixProviderBase`), and the existing FMT-PIPE-005 tests pin that each entry point declines a tree with an error.
- CRLF for the three new tests: two return the input or offer no fix, so no layout is written. The third is the formatted side of the same check; its one change is a space inside a line.
- The two `DirectiveLineEndWhitespaceTests` that run the phase directly stay, as decision 7 states.

## Merge and shared helpers
No failure in any run:
- Analyzer, focused: 19,479 passed. The filter selects every class that calls a changed helper of `AnalyzerTestsBase<TAnalyzer, TCodeFix>` (classes derived from a test base that calls one included), everything in the namespace `Reihitsu.Analyzer.Test.Formatter`, which holds the `FormatterTestsBase<TAnalyzer>` classes, the RH5126 and RH5127 classes, and the metadata and resource tests.
- The test helpers' own tests (`Reihitsu.Analyzer.Test.Base`, `FormatterTestsBaseTests` included): 17 passed.
- Cost tests that came with the merge: 25 passed.
- Formatter entry points and `DirectiveLineEndWhitespaceTests`: 124 passed.
- Architecture, which holds the merge's change to `CostTestCategoryTests`: 375 passed.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests"`
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterEntryPointTests|FullyQualifiedName~DirectiveLineEndWhitespaceTests"`
- `scripts/test.sh --project cost --filter "FullyQualifiedName~AttributeArgumentListLayoutCodeFixCostTests|FullyQualifiedName~WrappedListAnalysisCostTests"`
- `scripts/test.sh --project architecture`

## Follow-up candidates
_None._
