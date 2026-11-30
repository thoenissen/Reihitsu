Role: test implementer
Commit: 42ec84d
Verdict: #1816: tests written; #1723: tests written

The prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the run's recorded answers (Q1 = A, Q2 = A); nothing was ignored. The lane is behavior-change, so the tests are derived from the spec diff and the change doc, and from the cells of `01-skeptic.md` and `03-skeptic.md` that no test pins. No test calls the new formatter query, because its shape is the implementer's choice. Every test goes through a caller: the Playground page, `PlaygroundFormatter`, the CLI (`Program.Main`), the trace, and the two whole-document entry points. No existing test asserts an output that the change doc changes. `git grep auto-generated origin/main -- tests/Reihitsu.Playground.Test` finds nothing, and CLI-007 and CLI-008 are only clarified, so no existing test was changed.

## thoenissen/Reihitsu#1816

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `HomePageTests.SpecExampleGeneratedInputWithHiddenCodeIsShownUnchangedWithoutMessage` (LF, CRLF) | PLAY-009 | bUnit `Home`, `PlaygroundMarkup.Format`/`GetMarks` | **fails**. The output is unchanged (that assertion passes), but one `.playground-message` is shown: the hidden-code message. |
| `HomePageTests.SpecExampleGeneratedInputIsShownUnchangedWithoutMessage` | PLAY-009 | bUnit | passes |
| `HomePageTests.SpecExampleGeneratedInputWithHiddenCodeAndASyntaxErrorShowsTheSyntaxErrorMessage` | PLAY-009 | bUnit | passes. It asserts the full list: `line 15, column 10 — CS1513: } expected`. |
| `HomePageTests.MarkerInsideTheTypeDoesNotSuppressTheHiddenCodeMessage` | PLAY-009 (FC-003, the side of the boundary that keeps the message) | bUnit | passes |
| `HomePageTests.GeneratedInputWithHiddenCodeAndAnUnsupportedShapeShowsNoMessage` | PLAY-009 | bUnit | **fails**: the hidden-code message is shown |
| `HomePageTests.GeneratedInputWithAnUnsupportedShapeShowsNoMessage` | PLAY-008 | bUnit | passes |
| `HomePageTests.GeneratedInputWithHiddenCodeRemovesTheMessageAndTheMarksOfTheFormatBefore` | PLAY-009, PLAY-014 | bUnit | **fails**: after a syntax-error format, the generated + carrier format still shows a message (hidden code) |
| `ErrorListTests.GeneratedInputWithASyntaxErrorListsTheError` | PLAY-006 | `AssertMessageLines` | passes |
| `CliGeneratedSkipEndToEndTests.SpecExampleGeneratedHeaderWithASyntaxErrorIsSkippedForTheSyntaxError` (LF, CRLF) | CLI-008 | `Program.Main`, `ConsoleCapture` | passes. It asserts the full output, the exit code, and the bytes. |
| `CliGeneratedSkipEndToEndTests.SpecExampleGeneratedFileNameWithASyntaxErrorIsSkippedAsGenerated` | CLI-007, CLI-008 | `Program.Main` | passes |
| `CliGeneratedSkipEndToEndTests.GeneratedHeaderBesideHiddenCodeIsSkippedAsGenerated` (without and with an unsupported shape) | CLI-007, CLI-021 | `Program.Main` | passes |
| `CliGeneratedSkipEndToEndTests.GeneratedHeaderBesideAnUnsupportedShapeIsSkippedWithoutAnError` | CLI-007 | `Program.Main` | passes |
| `PipelineTraceCommandTests.ExecuteAsyncEarlierSkipTakesPrecedenceOverUnsupportedSyntax` (generated + unsupported; syntax + unsupported) | none (the trace has no spec; FC-015 cell) | `PipelineTraceCommand.ExecuteAsync` | passes |
| `PipelineTraceCommandTests.ExecuteAsyncSyntaxErrorTakesPrecedenceOverGeneratedHeader` | none (trace; FC-015 cell) | `PipelineTraceCommand.ExecuteAsync` | passes |
| `ReihitsuFormatterHiddenCodeTests.GeneratedHeaderBesideACarrierLeavesTheDocumentUnchanged` (without and with an unsupported shape) | FMT-PIPE-033 | `AssertLeftAlone`: `FormatSyntaxTree` and `FormatDocumentAsync`, LF and CRLF | passes |
| `UnsupportedSyntaxEntryPointTests.GeneratedCodeIsNotReportedAsUnsupportedByEitherDocumentEntryPoint` (generated; generated + syntax error) | FMT-UNSUP-001, FMT-UNSUP-002 | `FormatSyntaxTree`, `FormatDocumentAsync`, LF and CRLF | passes |

The three failing tests fail on the change doc's one visible change, generated input with a hiding carrier in the Playground. The rest pin today's output in every cell that the consolidation must keep, for each caller that will ask the query.

### Not covered, and why

These cells are already pinned (`coverage-first.md`), per `01-skeptic.md`'s matrix:
- syntax alone, generated alone, and carrier alone in the CLI, the trace, and the formatter;
- syntax + carrier in all four callers;
- carrier + unsupported in all four callers;
- the existing PLAY-009 example, which keeps its message: `SpecExampleInputWithHiddenCodeIsShownUnchangedWithMessage`;
- generated + carrier in the trace: `ExecuteAsyncEarlierSkipTakesPrecedenceOverHiddenCode`;
- generated + unsupported through `FormatSyntaxTree`: `GeneratedCodeWithAnUnsupportedShapeIsNotReportedAsUnsupported`. The new test adds `FormatDocumentAsync` and the syntax-error row.

Other cells:
- **The Playground's generated alone and syntax + generated** are now covered: `SpecExampleGeneratedInputIsShownUnchangedWithoutMessage` and `GeneratedInputWithASyntaxErrorListsTheError`.
- **A CRLF variant** exists for the new visible cell (Playground), the CLI-008 example, and the formatter cells (`AssertLeftAlone`). The other caller cells compare skip reasons, not layout. Line endings reach them only through the header and parse checks, and the CLI-008 CRLF row and the formatter rows already cover those checks.
- **Idempotency, convergence, Fix All, and the Renamer:** not applicable. No formatter output, code fix, or rename changes; every input in the matrix is returned unchanged.
- **Code fixes:** `ReihitsuCodeFixProviderBase` decides a different thing (`01-skeptic.md`: not a member, must stay). No new test; the existing SHARED-FIX-012 tests stay.
- **Failure classes:**
  - FC-015 and FC-016 apply: they are the per-caller cells above.
  - FC-017 applies: the Playground tests assert that no message box and no mark are shown, not only that the output is unchanged; the CLI and trace tests assert the full output.
  - FC-003 applies: both sides of the generated exception (header marker against a marker inside the type) and of the syntax-error-first order (`.cs` against `.g.cs`).
  - FC-031 is the auditor's: it concerns doc comments in production code.
  - The trivia, rewrite, code-fix, stability, and unsupported-shape classes (FC-004 to FC-014, FC-018 to FC-030, FC-038 to FC-043) cannot reach the change: no token is edited, and no shape is declared. None of the *Matrices for every change* applies (`01-skeptic.md`).
- **The "adding a reason reaches every caller" goal** was dropped (decision 5). It is replaced by the per-caller cells above.

### Follow-up candidates

_None_ beyond the #976 note already in `00-lead.md`.

## thoenissen/Reihitsu#1723

### Tests

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `PlaygroundFormatterTests.FormatFormatsInputWhoseOnlyDiagnosticIsAWarning` | PLAY-006 | `PlaygroundFormatter.Format` against `ReihitsuFormatter.FormatSyntaxTree` | passes |
| `ReihitsuFormatterEntryPointTests.FormatSyntaxTreeFormatsTreeWithActiveWarningDirective` | FMT-PIPE-005 | `FormatSyntaxTree` | passes |

These are the warning side of the error-level predicate (FC-003), on both the Playground and the formatter, so the definition the Playground takes from the formatter is pinned on both sides of its boundary. The error side was already pinned:
- `ErrorListTests.ErrorOfAnErrorDirectiveIsListed` and `ReihitsuFormatterEntryPointTests.FormatSyntaxTreeReturnsTreeWithActiveErrorDirectiveUnchanged`;
- the list itself by the other `ErrorListTests`, and `WarningIsNotListedBesideAnError`.

### Not covered, and why

Every candidate input of `01-skeptic.md` (#1723 *Breaking inputs*) is pinned by the test it names. Syntax + generated is covered under #1816 (`GeneratedInputWithASyntaxErrorListsTheError`). The new public member that yields the errors is not tested directly: its shape is the implementer's, and the Playground tests cover its effect.

### Follow-up candidates

_None._

## Whole run

Commands (all on 42ec84d):

```shell
scripts/test.sh --project playground --filter "FullyQualifiedName~HomePageTests.SpecExampleGenerated|FullyQualifiedName~HomePageTests.MarkerInsideTheType|FullyQualifiedName~HomePageTests.GeneratedInput|FullyQualifiedName~ErrorListTests.GeneratedInput|FullyQualifiedName~PlaygroundFormatterTests.FormatFormatsInputWhoseOnlyDiagnosticIsAWarning"
scripts/test.sh --project formatter --filter "FullyQualifiedName~ReihitsuFormatterHiddenCodeTests.GeneratedHeaderBesideACarrier|FullyQualifiedName~UnsupportedSyntaxEntryPointTests.GeneratedCodeIsNotReportedAsUnsupportedByEitherDocumentEntryPoint|FullyQualifiedName~ReihitsuFormatterEntryPointTests.FormatSyntaxTreeFormatsTreeWithActiveWarningDirective"
scripts/test.sh --project cli --filter "FullyQualifiedName~CliGeneratedSkipEndToEndTests|FullyQualifiedName~PipelineTraceCommandTests.ExecuteAsyncEarlierSkipTakesPrecedenceOverUnsupportedSyntax|FullyQualifiedName~PipelineTraceCommandTests.ExecuteAsyncSyntaxErrorTakesPrecedenceOverGeneratedHeader"
scripts/test.sh --project architecture
```

Results:
- Playground: 4 failed (LF, CRLF, `GeneratedInputWithHiddenCodeAndAnUnsupportedShapeShowsNoMessage`, `GeneratedInputWithHiddenCodeRemovesTheMessageAndTheMarksOfTheFormatBefore`), 6 passed.
- Formatter: 5 passed.
- CLI: 9 passed.
- Architecture: 281 passed.

Test files were formatted with `scripts/format.sh`.

Notes for the implementer:
- The CLI unit tests' substitute `ISourceFormatter` setup (`01-skeptic.md`, *Cost to existing tests*) may need configuring if the query moves into that abstraction; their assertions must not change.
- A Playground result with `Formatted == false` and no other flag makes the page show the syntax-error message with an empty list. The new page tests catch that: they assert that no message box is shown.
