Role: test implementer
Commit: the commit that adds this handover (tests and handover together)
Verdict: tests written

Repair round 3, `00-lead.md` decisions 30–34, auditor 26 findings #6 and #7, and the *Examples for the tests* of spec author 27. My prompt carried no intended fix, suspected cause, or hoped-for verdict. Expected values are FMT-PIPE-035's new examples (spec commit 4e7298c4), taken from the spec text, not from the code. Production code is unchanged by me.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| `RH5403….FixLaysOutAStatementWhoseLineBreakBehindAConditionalAccessLinkMovesAsTheFormatterDoes` (LF, CRLF) — decision 31, `?.` | RH5403-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | **fails** (both): head collapses to `.FirstOrDefault()?.ToString();` and inserts no blank line; spec: the statement as on `main` (`⏎?.ToString();`), a blank line, `return  r;` kept |
| `RH5403….FixLaysOutAStatementWhoseLineBreakBehindANullForgivingLinkMovesAsTheFormatterDoes` (LF, CRLF) — decision 31, `!.` under `#nullable enable`, `string?[]` | RH5403-003, FMT-PIPE-035 | same | **fails** (both): same collapse with `!.` |
| `RH5403….FixKeepsTheLineBreakBehindTheDotOfAChainLinkInAStatement` (LF, CRLF) — decision 31, the holding `.` member | RH5403-003, FMT-PIPE-035 | same | pass: `.FirstOrDefault().⏎                ToString();` kept, no blank line |
| `RH5403….FixKeepsAColumnZeroCommentLineInAHoleOfARawStringInAStatementThatMoves` (LF, CRLF) — decisions 32, 33 | RH5403-003, FMT-PIPE-035 | `Verify` with `MarkupMode.None` and an explicit span, then `ApplyCodeFixAsync` exact text | **fails** (both): head writes `    // c` (column 4); spec: column 0, rest +4 |
| `RH5102….FixKeepsARawStringLiteralArgumentWhoseWhitespaceOnlyLineMovesIntoTheIndentationOfTheList` (LF, CRLF) — decision 30, 11 spaces | RH5102-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` + `ExpandWhitespaceMarkers` | pass: kept, shift −3, line becomes 8 spaces |
| `RH5102….FixLaysOutARawStringLiteralArgumentWhoseWhitespaceOnlyLineWouldMoveLeftOfTheListAsTheFormatterDoes` (LF, CRLF) — decision 30, 10 spaces | RH5102-003, FMT-PIPE-035 | same | pass: laid out as on `main` (column 10, line of 8 spaces) |
| `RH5102….FixKeepsARawStringLiteralArgumentWithAnEmptyContentLineThatMovesLeft` (LF, CRLF) — decision 30, empty line | RH5102-003, FMT-PIPE-035 | `VerifyCodeFixWithEndOfLine` | pass: kept, column 9, line stays empty |
| `RH5101….FixMovesALineInAHoleOfAnInterpolatedStringNestedInARawStringArgumentWithTheRawString` (LF, CRLF) — decision 32, auditor's r3 | RH5101-003, FMT-PIPE-035 | `Verify` with `MarkupMode.None` and span (7,3)–(10,8), then `ApplyCodeFixAsync` exact text | pass: `y}z")}}b` from column 2 to 12 |

`RH5403…`, `RH5102…`, `RH5101…` stand for the classes in `tests/Reihitsu.Analyzer.Test/Formatting/` (`RH5403StatementMustNotBeOnSingleLineAnalyzerTests`, `RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests`, `RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests`).

**Failing on this head: 6 runs, 3 tests × LF/CRLF**, each on exactly the difference spec author 27 measured: the two-token link moves (`?.`, `!.`, auditor #6) and the column-0 comment line in a raw hole (decision 33). The other 5 tests pass on head; spec author 27's table records that head already gives these outputs. Against `main`, the 11-space, empty-line, and `.` tests would fail (main formats those parts). The 10-space test and r3 equal `main`'s output, so they pin one side of the boundary and the class of the classification.

**Test harness note.** `$$` is the caret marker of the Roslyn test markup. The two fixtures holding `$$"""` therefore run with `MarkupMode.None` and a span, as `RH6009…` and `RH5202…HoleTests` already do. `VerifyCodeFixWithEndOfLine`'s exact-text check is repeated by hand with `ApplyCodeFixAsync`. A first attempt with markup failed on CS8999 because the `$$` was stripped. That was my defect and is fixed.

## Scenarios (bug fix)
_N/A (behavior change)._

## Not covered, and why
- **Other rules for decision 31.** RH5101, RH5102, RH5303–RH5305, RH5308, RH5404, and RH5417 take the same `FormatAroundPartsAsync` → `KeptParts.MarkJoinedGaps` path (auditor 26 #6). Spec author 27 lists the RH5403 fixtures only, so one surface is enough.
- **`!?.`** (three tokens; auditor did not run it): it falls in the same "two or more tokens" arm of FMT-PIPE-035, so no separate test.
- **A whitespace-only line under a move to the right**: *cannot keep* applies only to lines that land left. The existing `RH5101….FixMovesTheLinesOfARawStringArgumentToTheLeftAndShortensAWhitespaceOnlyLine` already pins the shortening on a move.
- **Fix All and idempotency.** `VerifyCodeFixWithEndOfLine` and `Verify` re-analyze the fixed state, and the classes' existing `GetFixAllScenario` covers Fix All. None of these examples has two co-occurring diagnostics.
- **Comment and directive in a gap.** The column-0 comment test covers the comment. A directive cannot stand inside a hole (CS1003, spec author 27, `/tmp/sa27/cdir`).
- **Existing tests asserting a changed output.** I searched the layout-rule test classes for a trailing `?.`/`!.` and for `$$"""` fixtures. Only the new tests match, so no existing test changes.

## Commands
```shell
scripts/test.sh --configuration Debug --project analyzer --filter "FullyQualifiedName~RH5101FirstArgumentShouldBeOnSameLineAnalyzerTests|FullyQualifiedName~RH5102ArgumentsShouldBeOnSingleOrSeparateLinesAnalyzerTests|FullyQualifiedName~RH5403StatementMustNotBeOnSingleLineAnalyzerTests"
```
Result on this head: Failed 6, Passed 291 (the 6 listed above). Architecture: Passed 282.

## Follow-up candidates
_None._
