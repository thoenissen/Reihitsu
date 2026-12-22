# Test implementer — wrap-remaining-constructs

Role: test implementer
Commit: the commit that adds this file
Verdict: tests written

Expected values come from the requirements and their examples (examples extracted by script from the specs and change doc). No prompt carried an intended fix. Paths are below `tests/`.

## Issue thoenissen/Reihitsu#2229

### Tests

"Fails" means: fails today with a text difference, because the wrap or join is not implemented. The rows of a class that pass today are the other sides (constructs that stay).

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `WrapByWidthOperatorTests` (new) | FMT-BREAK-089, 090, 091, 077, 078, 079, 080, 084, 085, 017; FC-004, 011, 021, 046 | `AssertRuleResult` | 98 cases fail; rows that stay pass |
| `WrapByWidthPatternTests` (new) | FMT-BREAK-092, 093, 094, 098, 017, 022, 028, 079, 080, 089, FMT-PIPE-042 | `AssertRuleResult` | 35 cases fail; single elements pass |
| `WrapByWidthListTests` (new) | FMT-BREAK-093 to 097, 021, 022, 046, 077, 080, 081, 087, FMT-PIPE-014 | `AssertRuleResult` | 27 cases fail; rows that fit or have one element pass |
| `WrapByWidthPartlyBrokenConstructTests` (new) | FMT-BREAK-077, 079, 082, 089, 091, 095, 096, FMT-PIPE-042, SHARED-CHAIN-002 | `AssertRuleResult` | 11 cases fail; partly broken constructs that fit pass |
| `WrapByWidthOuterConstructTests` (new, replaces `WrapByWidthHeldBackTests`) | FMT-BREAK-079, 080, 087, 090, 094, 096, 100 | `AssertRuleResult` | 39 cases fail |
| `ForHeaderLayoutTests` (new) | FMT-BREAK-099, FMT-INDENT-042, FMT-PIPE-027, 040, 042, FMT-BLANK-019, FMT-BREAK-001, 012, 017, 018, 022, 041, 051, 056, 077, 079, SHARED-CHAIN-005 | `AssertRuleResult`, `PhaseStabilityCheck` | 55 cases fail; the two phase tests also because the indentation phase still moves the parts |
| `PhaseStabilityCheckTests.JoinOfAForHeaderIsAcceptedOnlyWhenItsLineIsTooLong` | FMT-PIPE-027 | constructed changes | passes: it tests the helper |
| `LongExpressionCostTests.OperatorChainWrappedByWidthGrowsLinearly`, `CollectionExpressionWrappedByWidthGrowsLinearly` | FMT-BREAK-089, 093; FC-046 | `AssertWrapGrowsLinearly` | fail: not wrapped |
| `CliMaxLineLengthEndToEndTests.CheckReportsAFileWithAConditionOverTheLength` | CLI-025, FMT-BREAK-089 | `Program.Main` | 2 of 3 rows fail |
| `PlaygroundFormatterTests.FormatWrapsAConditionOverTheDefaultMaximumLineLength` | PLAY-005, FMT-BREAK-089 | – | row 151 fails |
| `RH5302….VerifyConditionInsideAForHeaderIsJoined` | SHARED-FIX-007, FMT-BREAK-099 | `Verify`, LF and CRLF | fails |
| `RH3202…MaximumLineLengthTests.VerifyFixLaysOutForHeadersWithoutAMaximumLineLength` | SHARED-FIX-014, FMT-BREAK-099 | `Verify`, LF and CRLF | fails |

Changed existing tests:

- `PhaseStabilityCheck.IsAccepted` accepts the join of a `for` header that is too long, through the new helper `LengthWrappedForHeaders`; a joined line within the maximum, a join between braces, and any other change stay failures.
- `PrimaryConstructorBaseListTests`: two tags of the retired FMT-BREAK-086 removed; outputs unchanged.
- `WrapByWidthTests.LineBreaksWhenTheLineInFrontOfItBreaksNowhere`: the `+` chain is a break point now, so another line without one takes its place (passes).
- `WrapByWidthConstructTests.ArgumentListBreaksWhereverItStands`: the `for` row has one part per line (fails).
- `StatementSemicolonJoinTests.SemicolonOfAForHeaderIsNotAStatementsSemicolon`, `DeclarationTypeNameJoinTests.LaterDeclaratorsOfAnEventField…`: the header is joined (fail). `ContinuationJoinTests`: the row for the gap behind `for (` is gone; FMT-BREAK-099 joins it.
- `RH5111…LaterLineTests.VerifyForInitializerDeclaratorOnALaterLineJoinsItsWrappedArgument`: renamed, joined (fails). `RH5111…AnalyzerTests.VerifyForStatementVariableFixAlignsARawString`: explicit text instead of a comparison with document formatting, which now gives the empty parts lines the fix does not lay out (passes).
- `MethodChainAlignmentTests.MethodChainInForeachDeclarationRemainsUnchanged`: runs without a maximum; its lines are longer than 150 (passes).
- `LongExpressionCostTests.ArrayInitializerOnOneLine…`, `CollectionExpression…`: run without a maximum, so they still measure a list kept on one line (pass).
- `FormatterSelfHostingTests.FormatterProducesNoChangesOnSourceFile`: uses the default length. 749 files fail today at 150; this stays red until the later step that rewrites the repository's files.

### Not covered, and why

- The sentence of FMT-BREAK-099 that a header broken by the wrap is joined again when a later break moves it into fitting columns: I found no input that reaches it. A `for` statement starts its line, and a line waits for every longer line in front of it (FMT-BREAK-077).
- FMT-UNSUP-017 (comment behind a header's `;`): unchanged and already covered.

### Commands

See *Whole run*.

### Follow-up candidates

_None._

## Issue thoenissen/Reihitsu#2230

### Tests

The array, collection, pattern, and base-list tests are in the classes of the first section.

| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `TupleLayoutTests` (new) | FMT-BREAK-100, 001, 012, 017, 018, 022, 041, 063, 077, 079, 097, FMT-BLANK-019, FMT-INDENT-012, 034, SHARED-CHAIN-005 | `AssertRuleResult` | 35 cases fail; long tuples already on one line pass |
| `ReihitsuFormatterNodeJoinedConstructTests` (new) | FMT-PIPE-024, FMT-BREAK-099, 100 | `FormatNodeInDocumentAsync`, LF and CRLF | 10 rows fail; the rows behind braces or in another construct pass |
| `CliMaxLineLengthEndToEndTests.CheckReportsAFileWithAWrappedTupleAtEveryLength` | CLI-025, FMT-BREAK-100 | `Program.Main` | 3 rows fail |
| `RH5102….VerifyArgumentsInsideATupleAreJoined` | SHARED-FIX-007, FMT-BREAK-100 | `Verify`, two diagnostics, LF and CRLF | fails |
| `RH3202…MaximumLineLengthTests.VerifyFixJoinsATuple` | SHARED-FIX-007, FMT-BREAK-100, 063 | `Verify`, LF and CRLF | fails |

Changed existing tests, all failing today:

- `ArgumentContinuationLineAlignmentTests`: `TupleLeadingCommaIsJoined` replaces the two leading-comma tests; the element behind one that a comment holds on several lines starts its own line.
- `ParenthesizedNestedConditionalLayoutTests.ParenthesizedNestedConditionalInATupleAndAnArrayInitializerIsSpread`, `PositionalPatternLayoutTests.WrappedParenthesizedVariableDesignation…`, `PositionalPatternClosingParenthesisBlankLineTests.RemovesBlankLineBeforeClosingParenthesisOfParenthesizedVariableDesignationWithItsLineBreak`.
- `ArgumentListClosingParenthesisJoinTests.RequirementExampleParenthesizedExpression…`: the new example of FMT-BREAK-059 (passes).

### Not covered, and why

- A row of a multi-dimensional array that the author wrote over two lines inside an array that breaks: FMT-BREAK-095 does not say whether the row keeps its line break.

### Commands

See *Whole run*.

### Follow-up candidates

_None._

## Whole run

- **Finding — wording of FMT-BREAK-100.** It puts the later names behind a `var` "under the first one (… FMT-INDENT-034 for the names behind a `var`)". FMT-INDENT-034 gives them column 12 for `        var (a, // c`, one column left of `a`. The tests follow FMT-INDENT-034, as `05-spec-author.md` states ("in the column FMT-INDENT-034 gives it today"): `TupleThatCannotStandOnOneLineGetsOneElementPerLine`, row "Comment between the names behind var".
- **Check of the expected values.** I formatted every expected text on the current head at its limit. All are stable except `for` headers with one part per line, which `main` joins, and the row whose clause FMT-BREAK-086 still held back. Line lengths of every row were checked by script on both sides of the limit.
- **Limit of the search for affected tests.** I scanned every string literal in `tests/` for long lines and for wrapped headers and tuples. Fixtures that a test assembles from parts are outside that scan, so the implementer's full run can still show one.
- **Formatting.** Only the new files were formatted. The edited files keep their older lines over 150 characters for the later rewrite step.
- **Commands and results.**
  - `scripts/build.sh`: 0 warnings, 0 errors, so everything compiles.
  - `scripts/test.sh --no-build --project architecture`: 331 passed, 0 failed (before: 2 failed).
  - Focused formatter classes: 318 failed, 540 passed, all failures as the tables say.
  - Focused analyzer classes (RH5111, RH5102, RH5302, RH5115, RH3202 maximum line length): 9 failed, 559 passed.
  - `CliMaxLineLengthEndToEndTests`: 5 failed, 23 passed. `PlaygroundFormatterTests`: the new row fails.
  - `scripts/test.sh --no-build --project cost --filter "FullyQualifiedName~LongExpressionCostTests"`: 2 failed (new), 33 passed.
  - `FormatterSelfHostingTests`: 749 failed, 5906 passed.
