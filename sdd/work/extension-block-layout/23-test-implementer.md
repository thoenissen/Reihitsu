Role: test implementer
Commit: 17cdb5c
Verdict: tests written

This round widens the refusal (lead decisions 16 and 17, `00-lead.md`). The requirement is the restated RH5110-006 (2180e68, `22-spec-author.md`). The prompt carried no hoped-for verdict. I took the expected values from the RH5110-006 text and examples and from FMT-INDENT-017, not from the lead's decision text. Per row 17, the tests assert only the diagnostic for a declaration behind `{` or a `case` label with no comment between, as before.

Files:
- (A) `tests/Reihitsu.Analyzer.Test/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineAnalyzerTests.cs`
- (F) `tests/Reihitsu.Analyzer.Test/Formatter/Formatting/RH5110GenericTypeConstraintsShouldBeOnTheirOwnLineFormatterTests.cs`

## Existing tests changed

- A `VerifySpecificationExampleOfDeclarationsBehindACommentOnTheirLineIsNotReported`: the source now follows the restated example 1, with `int _b; /* e */ void P<U>()` and `static int _c; /* z */ extension<T>(T? value)` added. The doc comment is updated to match.
- A `VerifySpecificationExampleOfCommentsThatDoNotStopTheReportIsFixed`: the source and fix result now follow the restated example 2, with `/* f */ int _b; void Q<U>()` added. It is fixed to `/* f */ int _b;` ⏎ `void Q<U>()` ⏎ `    where U : struct`. The doc comment is updated to match.
- Moved to the not-reported side; the fix assertion is gone and the code is unchanged:
  - `VerifyMethodBehindAFieldAndABlockCommentOnItsLineIsReportedAndFixed` is now `VerifyMethodBehindAFieldAndABlockCommentOnItsLineIsNotReported` (LF/CRLF).
  - `VerifyExtensionBlockBehindAFieldAndABlockCommentOnItsLineIsReportedAndFixed` is now `VerifyExtensionBlockBehindAFieldAndABlockCommentOnItsLineIsNotReported` (LF/CRLF).
  - `VerifyMethodBehindAnOpeningBraceAndABlockCommentOnItsLineIsReported` is now `VerifyMethodBehindAnOpeningBraceAndABlockCommentOnItsLineIsNotReported`.
- Left unchanged, because the restatement keeps them on the same side:
  - `VerifyMethodBehindAFieldOnTheLastLineOfAMultiLineCommentIsReported`: `;` stands directly in front of the first token.
  - `VerifyExtensionBlockBehindAFieldOnItsLineIsReportedAndFixed`.
  - `VerifyLocalFunctionBehindACaseLabelIsReported` and `VerifyLocalFunctionBehindAStatementOnItsLineIsReported`: diagnostic only (row 17).
  - `VerifyLocalFunctionBelowItsLabelIsReportedAndFixed`.
  - All of round 21's branch (a) multi-line and label tests.
- The `rg` over the RH5110 test classes for a declaration with `where` behind `*/`, `;`, `{`, or `:` on the same line finds no other test that the restatement moves. The `{ int L<T>() where …` cells inside interpolations are unchanged: no comment, and not a label. No other test project tests RH5110.

## Tests
| Test | Requirement / failure class | Helper | Expected now |
|---|---|---|---|
| A `VerifySpecificationExampleOfDeclarationsBehindACommentOnTheirLineIsNotReported` (example 1, updated) | RH5110-006 | `Verify(source)` | fail: 5 diagnostics |
| A `VerifySpecificationExampleOfCommentsThatDoNotStopTheReportIsFixed` (example 2, updated, LF/CRLF) | RH5110-006, RH5110-003 | `Verify(source, fixed)` | pass |
| A `VerifyMethodBehindAFieldAndABlockCommentOnItsLineIsNotReported` (LF/CRLF, moved) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyMethodBehindAFieldAndABlockCommentOnItsLineIsNotReportedForAClauseOneLevelDeeperThanTheLine` (LF/CRLF): the formatter's column, the line's start + 4 | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyMethodBehindAFieldAndADelimitedDocumentationCommentOnItsLineIsNotReported`: `/** */` in the trailing trivia of the token in front | RH5110-006 | `Verify(source)` | fail: reported |
| A `Verify{Class,Struct,Interface,Record,Delegate}BehindAFieldAndABlockCommentOnItsLineIsNotReported`: one per owner kind, single-line comment in the trailing trivia of the token in front | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyUnionBehindAUsingDirectiveAndABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source, onConfigure)` with `UnionSupport` | fail: reported |
| A `VerifyExtensionBlockBehindAFieldAndABlockCommentOnItsLineIsNotReported` (LF/CRLF, moved) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyLocalFunctionBehindAStatementAndABlockCommentOnItsLineIsNotReported` (`int x = 1; /* c */ void F` in the spec text) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyMethodBehindAnOpeningBraceAndABlockCommentOnItsLineIsNotReported` (moved) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyExtensionBlockBehindAnOpeningBraceAndABlockCommentOnItsLineIsNotReported` | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyLocalFunctionBehindACaseLabelAndABlockCommentOnItsLineIsNotReported` (`case 1: /* c */ void F`) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyLocalFunctionBehindItsLabelAndABlockCommentOnItsLineIsNotReported` (`L: /* c */ void F`) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyLocalFunctionBehindItsLabelBehindABlockCommentOnItsLineIsNotReported` (`/* c */ L: void F`) | RH5110-006 | `Verify(source)` | fail: reported |
| A `VerifyExtensionBlockBehindAFieldBehindABlockCommentOnItsLineIsReportedAndFixed` (LF/CRLF): the run's new owner, the example-2 boundary; the fix follows SHARED-FIX-007 | RH5110-006, RH5110-003 | `VerifyCodeFixWithEndOfLine` | pass |
| A `VerifyLocalFunctionBehindAStatementBehindABlockCommentOnItsLineIsReported` (`/* c */ var value = 1; void Local`) | RH5110-006 | `Verify(source)`, diagnostic | pass |
| A `VerifyMethodBehindAnOpeningBraceBehindABlockCommentOnItsLineIsReported` (`class Container /* c */ { internal void Method`) | RH5110-006 | `Verify(source)`, diagnostic (row 17) | pass |
| A `VerifyExtensionBlockBehindAnOpeningBraceOnItsLineIsReported` | RH5110-006 | `Verify(source)`, diagnostic (row 17) | pass |
| A `VerifyLocalFunctionBehindACaseLabelBehindABlockCommentOnItsLineIsReported` (`/* c */ case 1: void Local`) | RH5110-006 | `Verify(source)`, diagnostic (row 17) | pass |
| F `VerifyFormatterOutputOfALocalFunctionBehindItsLabelAndABlockCommentIsNotReported`: closure; the output keeps `L: /* c */` in front and puts `where` one level deeper than the line | RH5110-006, FMT-BREAK-023 | `VerifyFormatter(input, fixed)`, LF/CRLF, second pass | fail: input reported |
| F `VerifyFormatterOutputOfALocalFunctionBehindItsLabelBehindABlockCommentIsNotReported`: the same closure for `/* c */ L:` | RH5110-006, FMT-BREAK-023 | `VerifyFormatter(input, fixed)`, LF/CRLF, second pass | fail: input reported |

## Focused run on this head (17cdb5c plus these tests)

The run has 189 test cases: 51 fail and 138 pass. Every failure is a diagnostic the analyzer still reports on a declaration that RH5110-006 excludes. Fifty are `expected "0" actual "1"` and one is example 1's `actual "5"`. None is a compile error or a fix-result mismatch.

- 21 failures come from this round's new or moved not-reported tests, counted with LF and CRLF separately: 19 in A and the 2 new F closure tests. The F tests fail at the input's analyzer step, so their formatter half has not run in the test. I checked it on its own: `scripts/format.sh` on a copy of both inputs gives exactly the expected `fixedData`, and a second pass changes nothing.
- 30 failures are round 21's tests, which still wait for the implementer: branch (a) multi-line, branch (b), example 1, and the 4 F closure tests. This matches the 30 that `21-test-implementer.md` reported. Its 4 fix-result failures are now the moved not-reported tests.

The architecture tests pass 282 of 282.

## Scenarios (bug fix)
_Not a bug-fix reproduction; this round widens a refusal._

## Not covered, and why

- **The fix result for the reported `{` and `case` members, with or without a comment earlier on the line.** These tests assert the diagnostic only (row 17). No spec example states that layout, and writing one would copy the code's output (FC-035).
- **The formatter's output for the not-reported cells that formatting breaks away**, such as `int _b; /* e */ void P` and `{ /* c */ void M`. RH5110-006 states that whether formatting the document breaks these cells away depends on what owns the comment, and it gives no layout for them. When the formatter does break a declaration away, the result is a declaration that starts its line. RH5110-001 and RH5110-003 already judge that case, and many existing tests pin it.
- **Per-kind CRLF for the single-line trailing comment.** The comment and the first token are on one line, so no line break decides the branch. CRLF runs where a line break decides it: the multi-line cells from round 21, the moved method and extension-block cells, and the F tests.
- **The column-four-right clause (RH5110-001 column) behind a field and a comment.** I did not add it as its own test. `VerifyNoClauseOfAMethodBehindABlockCommentOnItsLineIsReported` already pins "every clause" for a comment in front, and `VerifyMethodBehindAFieldAndABlockCommentOnItsLineIsNotReportedForAClauseOneLevelDeeperThanTheLine` pins the formatter's column for this cell.
- **Failure classes.**
  - FC-003: covered on both sides. Each kind of token in front (member end, statement, `{`, `case` label, using directive, own label) has a cell with the comment directly in front, which is not reported. The member end, statement, `{`, and `case` label also have a cell with the comment earlier on the line, which is reported: example 2 for the field, plus the new statement, `{`, and `case` cells. The own label has a cell with the comment in front of the label, which is not reported.
  - FC-015: one test per owner kind for the single-line trailing comment, and the union behind a using directive.
  - FC-013: the two new F closure tests.
  - *Trivia in a gap*: `/* */`, `/** */`, and multi-line `/* */` (round 21) are covered. A `//` comment or a directive cannot stand in front of a token on its line.
  - The rest cannot be reached: the change only narrows a report and adds no rewrite.

## Commands

```shell
scripts/test.sh --project analyzer --filter "FullyQualifiedName~RH5110GenericTypeConstraintsShouldBeOnTheirOwnLine"
scripts/test.sh --project architecture
```

## Follow-up candidates

_None._
