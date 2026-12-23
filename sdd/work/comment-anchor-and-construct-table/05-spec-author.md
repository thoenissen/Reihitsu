Role: spec author
Commit: 6156f3f
Verdict: spec written (answers of Batch 2 written in; change doc `Status: Accepted`); no output question open

"Main" is this branch, whose `src/` is unchanged. "The prototype" is a copy of the throwaway clone of `04-spec-author.md`, changed for answers 2A and 3A; it is no source of expected values.

## thoenissen/Reihitsu#1097

### Changed requirements

Changed by this amendment:

- SHARED-COMMENT-009 — Inside a region, a comment before an anchored link of a chain stays valid — changed further (2A): the dots of a dotted name in a pattern, or directly behind `is`, are no links

Changed earlier in the run, untouched now: SHARED-COMMENT-007, RH5049-001 (changed), FMT-UNSUP-011 (clarified). SHARED-COMMENT-004 and -008 keep their text and change their reach.

Change doc: *What*, section 1 (three neighbours that keep their verdict), *The anchor of a chain* (2A), *`is` and `as`* (1A), one rejected alternative. The rule page of RH5049 already held 1A and did not change.

### Examples for the tests

The whole spec diff against `origin/main`:

| Requirement or section | What it gives |
|---|---|
| SHARED-COMMENT-007 | Region rules: a comment before `is` in front of a type, a constant's name, and `null`, and before `as`, is reported; before `+`, `&&`, `??` it is not |
| SHARED-COMMENT-009, first example | Anchored links and the positions that are none: element access, `++`, inside the operator, first link, parenthesized root |
| SHARED-COMMENT-009, dotted names | `System.Math /*c*/ .Abs(x)`, `Shapes.Color /*c*/ .Red`, and `global::System.Math /*c*/ .Abs(x)` as arguments are valid; before the first link, behind `new`, in `typeof`, and behind `is`, `not`, `or`, and a relational pattern's `>`, reported |
| SHARED-COMMENT-009, `->` | First link reported, later link valid; needs `unsafe` |
| RH5049-001 | A comment behind `is` and `as` in every form is reported; behind `not` and `or` it is not |
| FMT-UNSUP-011 | Clarified only; its existing examples and tests keep their results |
| Change doc, sections 1 to 3 | Every new, dropped, and kept verdict, `a?[0] /*c*/ .B()` among them |

The verdicts of 2A are today's; the tests for them pin that they stay when the anchor changes.

Existing tests that assert a verdict the issue changes, in the test classes of the named rules (list of `03-skeptic.md`, names checked):

- RH5038: `VerifyCommentBeforeMemberAccessThatIsNotCalledIsReported`, `VerifyCommentBeforeNullForgivingConditionalLinkInArgumentIsReported`, `VerifyCommentBeforePropertyAfterCallInArgumentIsReported`, `VerifyCommentBeforeSecondPrefixLinkInArgumentIsReported`, `VerifyNoDiagnosticForCommentBeforeConditionalElementAccessInArgument`, `VerifyNoDiagnosticForCommentBeforeTypeTest`, `VerifyNoDiagnosticForCommentBeforeAsOperator`
- RH5039: `VerifyNoDiagnosticForCommentBeforeTypeTestInHeader`
- RH5049: `VerifyNoDiagnosticForCommentAfterPatternIsKeyword`

### Examples checked

- SHARED-COMMENT-009, dotted names: `apply-fix.sh --diagnostics-only RH5038` on the prototype gives exactly the marked spans, LF and CRLF; `compile-fixture.sh` compiles it. Main reports the same comments in a pattern, and also the ones the example shows as valid.
- Change doc, section 1, neighbours: main and the prototype both give exactly the marked spans, LF and CRLF. Parsed only: `CS9401: Unsafe or safe declaration modifiers may only appear if compiling with /unsafe`, twice, no other error.
- Every other example is unchanged since `02-spec-author.md` and `04-spec-author.md`, which checked them; not run again. They compile, apart from the `->` example of SHARED-COMMENT-009, which is parsed only with the same `CS9401`.

### Output questions

_None._

### Internal choices

- "Anywhere in a pattern" is written as the cause and so includes a relational pattern's value (`x is > System.Int32 /*c*/ .MinValue`) and a name inside an expression of the pattern (`x is > (System.Int32 /*c*/ .MinValue + 1)`); both are reported, as on main. Alternative: name only the three shown positions, which would leave the others open against 2A.
- The sentence "This requirement decides a dotted name in these positions only" is dropped, because no position is open any more.

### Follow-up candidates

_None._

## thoenissen/Reihitsu#1098

### Changed requirements

Changed by this amendment:

- FMT-BREAK-015 — Wraps inside a list element are joined — changed further (3A): the line break between a string over several lines and `switch` is joined, the one in front of such a string is not

Changed earlier in the run, untouched now: SHARED-COMMENT-006, FMT-BREAK-046, FMT-BREAK-063, FMT-PIPE-024 (changed), FMT-INDENT-013 (clarified, no output changes).

Change doc: *What* (Formatter), section 5 (new input, and the list behind "These stay as they are"), *What a construct owns* (3A), one rejected alternative.

### Examples for the tests

The whole spec diff against `origin/main`:

| Requirement or section | What it gives |
|---|---|
| SHARED-COMMENT-006, first example | Every comment between a construct's delimiters, or in a query's clauses behind the first `from` clause, is not reported |
| SHARED-COMMENT-006, second example | Every comment in front of an opening delimiter or behind a closing one is reported |
| FMT-BREAK-015, second example | Line breaks in front of `switch`, a one-line `{ … }`, and a construct behind an argument's name are joined; a multi-line property pattern keeps its brace |
| FMT-BREAK-015, third example (new) | `switch` behind a raw, a verbatim, and an interpolated verbatim string over several lines is joined; `value:` / raw string stays |
| FMT-BREAK-015, last example | The other side: a comment keeps the line, and the same line breaks outside a list element stay |
| FMT-BREAK-046, last example | The brace of an array initializer inside a list element, `new object[]⏎{ Get(⏎a) }` in one pass, with the list around it on one line |
| FMT-BREAK-063 | Names the join; its example is the one of FMT-BREAK-046 |
| FMT-PIPE-024, last example | `FormatNodeInDocumentAsync` with a switch expression as target: joined in an argument, not between the braces of an anonymous object |
| FMT-INDENT-013, new example | Today's output, pinned: a comment keeps the line in front of `checked`'s `(` and of an anonymous object's `{` |
| Change doc, section 4 | Every new report and every comment that stays valid |
| Change doc, section 5 | The joins, `} switch`, the array initializer, a joined line the wrap by width breaks, the strings |
| Change doc, section 6 | Fix results of RH5111, RH5206, RH5302, RH5308, and RH5401, whose fix is offered where it was withheld |

Existing tests that assert a verdict the issue or an answer changes:

- RH5038: `VerifyNoDiagnosticForCommentBeforeLambdaBlock`, `VerifyNoDiagnosticForCommentBeforeSwitchKeyword`, `VerifyNoDiagnosticForCommentBetweenNewAndAnonymousObjectBraces`, `VerifyNoDiagnosticForCommentBeforeCollectionInitializer`, `VerifyNoDiagnosticForCommentBeforeRecursivePatternBraces`, `VerifyNoDiagnosticForCommentBeforeParenthesizedPattern`
- RH5039: `VerifyNoDiagnosticForCommentBeforeLambdaBlockInHeader`

### Examples checked

- FMT-BREAK-015, new example, and the same code in section 5 of the change doc: `format.sh` leaves the input unchanged on main and gives the shown output on the prototype, where a second run changes nothing. Compiles.
- Beyond the examples: an interpolated string whose only line break stands in a hole, and `value:` / verbatim string / `switch`, are joined in front of `switch` and are stable; `apply-fix.sh RH5206` on `"""…"""` / `switch {` and `@"…"` / `switch {` gives `""" switch` and `b" switch` on the prototype, LF and CRLF, and leaves `switch` on its own line on main.
- FMT-BREAK-046, last example, and the array initializer of section 5: no run confirms the one-pass result (`04-spec-author.md`); the tests have to.
- Every other example is unchanged since `02-spec-author.md` and `04-spec-author.md`, which checked them; not run again. They compile, apart from the older first example of FMT-BREAK-015 (`CS0103` for `Foo`, `Bar`, `a`, `b`, `c`).

### Output questions

_None._

### Internal choices

- FMT-BREAK-015 says "a string over several lines" instead of "multi-line literals" and leaves only the gap in front of it, and the breaks inside it, out of the join. Behind such a string, only the gap in front of `switch` had no other owner: a closing delimiter or a comma is a list boundary, and operators and `with` have their own requirements. Alternative: name `switch` as an exception to "multi-line literals".

### Follow-up candidates

_None._ The one in `03-skeptic.md` stays.

## Whole run

- `scripts/test.sh --project architecture`: 367 passed, 0 failed.
- No requirement ID, title, `Uses` row, or code owner changed in this amendment.
