Role: test implementer
Commit: 57399deb4dd8583c7358adeb54169d595d161d9b
Verdict: blocked (7 of 9 repaired; the two RH5404 cases need a decision)

## The difference between the compilers

Measured with a probe that parses the same text with `Microsoft.CodeAnalysis.CSharp` 5.12.0 and 5.13.0:

- For a `#!` line in a branch the build does not compile, 5.12 reports `CS9378` on the `#` and `CS9314` on the `!`. Both are syntax errors of the tree. 5.13 reports nothing there.
- With the `FileBasedProgram` feature, 5.12 drops `CS9314` and keeps `CS9378`, so no parse option makes these inputs error-free.
- An active `#!` and every other inactive directive tried (`#:`, `#r`, `#load`, `#line`, `#error`, `#pragma`, `#nullable`, ...) give the same errors in both versions.

Per failing test, 5.13 (`origin/main` at b919c8af, where all nine pass) against 5.12 (this branch). Every test only gains the two errors, in the source and in the fixed source:

| # in 05-validator.md | Extra on 5.12, source | Outcome |
|---|---|---|
| 1, 2 | CS9378 (4,1), CS9314 (4,2) | repaired |
| 3, 4 | CS9378 (5,1), CS9314 (5,2) | **not repaired**, see below |
| 5 | CS9378 (13,1), CS9314 (13,2) | repaired |
| 6, 7 | CS9378 (4,1) (5,1), CS9314 (4,2) (5,2) | repaired |
| 8, 9 | CS9378 (4,1), CS9314 (4,2) | repaired |

## Blocked: RH5404

`RH5404ElementMustNotBeOnSingleLineLinesAboveMembersTests.FixRemovesTheWhitespaceAtTheEndOfDirectiveLinesAboveMembersAndKeepsItAroundTheDeclaration` (LF and CRLF) is unchanged and still fails.

With both compiler errors marked in source and fixed source (tried, then reverted), the diagnostics match, but no fix is applied: the result equals the input. The RH5404 fix is laid out by the formatter, so it is withheld in a document with a syntax error (SHARED-FIX-011), and on 5.12 the inactive `#!` is one. Passing needs another fixed source, or an input without the `#!` line, which the test's summary names. Both are outside the worklist.

## Visible behavior that changes with the downgrade

Decision 5 states that every fix result stays as asserted. That does not hold for a file with a `#!` line in a branch the build does not compile:

- `reihitsu-format --dry-run` on `class C` with `#if NEVER` / `#!abc` / `#endif` and `int   _a;`: `origin/main` prints `1 of 1 file(s) would be formatted`; this branch prints `Skipped 1 file(s) with syntax errors.`
- Every code fix with `FormatsThroughFormatter` is no longer offered in such a file. RH5404 is shown by its test; the others follow from the shared check in `ReihitsuCodeFixProviderBase.MayOfferFixesAsync` and were not run.
- The rules that report nothing in a file with a syntax error (SHARED-JOIN-002) go silent there. Read from `SyntaxTreeErrorVerdictCache`, not run.

Releases 1.8.0 to 1.11.0 were built on 5.13 and 1.7.0 on 5.12, so this returns to the state of 1.7.0. The behavior follows FMT-PIPE-005, SHARED-FIX-011, and SHARED-JOIN-002 as written. The shape is rare: no C# file under `src/` holds such a line; `thoenissen/Scruffy` was not searched.

Decision needed: accept this for the release, or not; and if accepted, what the RH5404 test becomes (for example its `#!` line moves to a test that asserts the withheld fix).

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5103...TabTests.NoFixIsOfferedForATabRH5601ReportsOnTheLineOfAnotherDirective`, shebang row | SHARED-FIX-015 | `VerifyNoCodeFixIsOffered` | pass |
| `RH5103...TabTests.FixIsOfferedForATabInTheTextOfADirective`, shebang row | SHARED-FIX-015 | `VerifyCodeFixWithEndOfLine` | pass |
| `RH5601UseTabsCorrectlyDirectiveTests.SpecExampleTabsInTheTextOfDirectivesAreNotReported` | RH5601-002 | `VerifyInEveryDocumentationMode` | pass |
| `RH5601UseTabsCorrectlyDirectiveTests.TheFixReplacesOnlyATabDirectlyBehindTheMarkerOfAFileBasedProgramDirective` (LF, CRLF) | RH5601-001, RH5601-002, RH5601-004 | `VerifyFixAllInOneIterationWithEndOfLine` | pass |
| `RH5601UseTabsCorrectlyFormatterTests.VerifyFormatterKeepsTheTabsInTheTextOfFileBasedProgramDirectivesAndTheyAreNotReported` | RH5601-001, RH5601-002, FMT-TAB-002 | `VerifyFormatter` | pass |
| `RH5601UseTabsCorrectlyFormatterTests.VerifyThePreparationPhaseReplacesExactlyTheReportedTabsOfAnInactiveFileBasedProgramDirective`, shebang row | RH5601-001, RH5601-002, FMT-TAB-002, FMT-TAB-003, FMT-CLEAN-011 | `ObservedPipeline` | pass |
| `RH5404...LinesAboveMembersTests.FixRemovesTheWhitespace...` (LF, CRLF) | FMT-CLEAN-011, FMT-PIPE-018, FMT-PIPE-037, SHARED-FIX-003 | `VerifyCodeFixWithEndOfLine` | **fail** |

The two errors are expected at their exact positions, as `{|CS9378:#|}{|CS9314:!|}` or as `DiagnosticResult.CompilerError`; no check is turned off. No expected RH diagnostic, location, or fixed text changed. On a later Roslyn that drops the errors, these tests fail and the markup has to go.

Helper changes:

- `AnalyzerTestsBase<TAnalyzer, TCodeFix>.VerifyExactCodeFix` and `VerifyEachCodeFixWithEndOfLine` strip markup from the fixed source before the exact text comparison. The second no longer counts `CS` markup as diagnostics to fix. A fixed source without markup is compared as before.
- `FormatterTestsBase<TAnalyzer>.StripMarkup` is now `protected`, body unchanged.

## Tests that pass by accident

Every string literal under `tests/` (123,895) was parsed and, when it has several lines, compiled with both versions. Literals that look like a directive were also placed in an inactive branch. Parse errors, tree shape, and compiler diagnostics differ only for inactive `#!` lines. Texts assembled at run time are not covered.

Beyond the nine, two tests in `Reihitsu.Formatter.Test/Regression/Cleanup/DirectiveLineEndWhitespaceTests.cs` hold such a line and pass with less checking than on `main`:

- `WhitespaceAtTheEndOfADirectivesTokenTextAndOfTheMessageBehindAShebangIsRemoved`
- `WhitespaceAtTheEndOfAnInactiveDirectiveIsRemoved`, row `Shebang`

They run the pipeline directly, without the syntax-error check of the public entry points, so they assert an output that no whole-document caller gets on 5.12. `FormatterPass.Format` also skips its round-trip check for a tree with errors. Both hold for the two repaired `RH5601UseTabsCorrectlyFormatterTests` cases where they use `FormatterPass` or the pipeline. The examples of FMT-CLEAN-011 and FMT-TAB-002 with an inactive `#!` are affected the same way. All are left unchanged; they belong to the decision above.

The `#!` tests of RH8402 use an active `#!`, which behaves the same in both versions.

## Scenarios (bug fix)
_N/A._

## Not covered, and why
No new test: the worklist covers existing tests only, and a test of the withheld fix or the skipped file depends on the decision.

## Commands
- `scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5103|FullyQualifiedName~RH5404|FullyQualifiedName~RH5601|..."` with further classes that use the changed helpers: 2019 passed, 2 failed (the RH5404 cases).
- `scripts/test.sh --project formatter --filter "FullyQualifiedName~DirectiveLineEndWhitespaceTests"`: 88 passed.
- `scripts/test.sh --project architecture`: 375 passed.
- On `origin/main`, the four affected analyzer classes, unchanged: 398 passed. The worktree is removed.

The changed helpers reach more analyzer test classes than were run; the validator's full run covers them.

## Follow-up candidates
_None._
