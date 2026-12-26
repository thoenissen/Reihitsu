Role: spec author
Commit: e1e7fc2 (outputs before the change are those of `src/` as on `main` at f1eb98c; the branch changes no code)
Verdict: change doc written

This amends `02-spec-author.md` with answer 2 of `00-lead.md`, rows 2 to 4 of *Decisions taken*, and the skeptic's internal choices. The change doc `sdd/changes/2026-12/code-behind-comment-closing-line.md` is `Accepted`: every visible change it lists has an answer, and I found no further one.

I got no intended fix, suspected cause, or hoped-for verdict in the prompt. A background note in my session said "declare the shape unsupported in this work"; I worked from answer 1 in `00-lead.md`, which says the same.

## What replaces parts of 02 and 03

| Statement | Now |
|---|---|
| 02, *Output questions* 1 and 2; 03, *Output questions* 1 and 2 | Answered, option A in all four. No question is open. |
| 02: "Formatter phases: yes, in two cases" | Four cases: change doc, sections 7 to 10. |
| 02: FMT-USING-005 is "clarified" | Changed: between two directives the sort brings together, a line break inside a comment no longer counts, whichever of the two the comment belongs to. For two neighbors of the source nothing changes. |
| 02: `TokenGapUtilities.HasLineBreakBetween` and `AreSeparatedByEndOfLine` agree (change doc, *Deleted*) | They agree between two tokens with text of a formatted input, not in front of a token a phase creates or moves. |
| 02: FMT-STRUCT-012 (question 1, option A) "not run" | Run, see *Examples checked*. |
| 03: "Output A of question 1 for the fix is not run" | Run, the RH7203 fix is offered and gives output A. |
| 03, *Surfaces*: `Reihitsu.Core` must stay | Holds for `IsBehindMultiLineCommentTail`. The conversion of an accessor block and of a get-only accessor list is in `GetOnlyMemberExpressionBodyRewriteUtilities`, which is in `Reihitsu.Core` too; its output changes (change doc, section 7). |

The four statements that 03 lists as wrong: I checked each, and each was wrong. (1) and (2): the inputs of sections 9 and 10 give code behind the `*/` on `main`. (3): FMT-USING-005 demanded that output; its clause on a documentation comment that leads the second directive was also not what `main` does, which breaks the line there. (4): FMT-STRUCT-026 named no separator for the created `}`. All four are corrected.

## Changed requirements

Besides those of 02:

- FMT-UNSUP-005 — Formatted output is never unsupported — changed: the one statement that a phase that puts a token with text behind a comment that spans several lines writes a line break between them, unless line-break trivia already stands there
- FMT-STRUCT-012, FMT-STRUCT-015, FMT-STRUCT-026 — changed: they point to FMT-UNSUP-005; FMT-STRUCT-026 names the separator, for a created token and for the code behind a removed one
- FMT-USING-005 — changed, with a new title: "A line break inside a comment separates two neighbors of the source"
- FMT-USING-007 — changed: points to FMT-UNSUP-005
- FMT-UNSUP-026 — wording: the five line terminators that make a comment span lines, and a token without text stated by its cause

`sdd/formatter-architecture.md` (`PrecheckPhase` row) states the writing rule. No rule page, no code owner, and no requirement ID changes.

## Examples for the tests

Those of 02, whose reservation "after the answers" is gone, and: FMT-UNSUP-005 (each condition on both sides), FMT-STRUCT-012, FMT-STRUCT-026 (the `else` body and the nested `if`), FMT-USING-005 (the last directive that moves up, formatter and fix), FMT-USING-007, and the change doc's sections 7 to 10. The cells in 03, *Breaking inputs*, apply as listed there; none of their outputs is open. A fixture for sections 9 and 10 must not end with a line break.

Through the RH7203 fix, which refuses no input:

- `using System.Text;⏎using System; /* a⏎b */ using System.Linq;` — source neighbors stay together: the third directive stays behind the `*/`, before and after.
- `using System; using System.Text;⏎/** x⏎y */ using System.Linq;` — brought together: a line break stands behind `using System;`, before and after.
- `using System.Linq; /* a⏎b */ using System;⏎using System.Text;` — no fix is offered, before and after (SHARED-FIX-017).

## Examples checked

"Throwaway copy" is a copy of the repository outside it, with the line break written at the four places and no precheck for the shape: a measurement, not a proposed fix.

- Sections 7 to 10 and the new examples of FMT-UNSUP-005, FMT-STRUCT-012, FMT-STRUCT-026, FMT-USING-005, FMT-USING-007 — `scripts/format.sh`: every *before* is the output of `main`, every *after* that of the throwaway copy, compared mechanically with the blocks in the documents; a second run changes nothing. With CRLF, the outputs are the same.
- `scripts/compile-fixture.sh` — inputs and outputs of sections 7 to 9 compile. The top-level programs of section 10 and FMT-UNSUP-005 are parsed only: `error CS8805: Program using top-level statements must be an executable`; the test has to compile them as a program. The same holds for the `else` body and the nested `if` of FMT-STRUCT-026.
- `scripts/apply-fix.sh`, LF and CRLF, on `main` and on the throwaway copy — RH7203 on sections 8 and 9: `no-fix-offered` before, `fixed` after, with the results shown. RH7201 and RH7204 to RH7207 on inputs of their own: `fixed` after, with a line break behind the comment. RH7202 reported nothing on my inputs, so it is not run; its fix shares the code. RH3209 on section 7: no fix offered, before and after. RH5405 on section 10: `fixed`, the same result before and after.
- RH5110 on a type and RH5302 on an `if` that hold such code: the fixes keep the accessors and the unbraced body as written, before and after.
- The five line terminators: a line comment ended by CR, U+0085, U+2028, or U+2029 ends there for the compiler (`scripts/compile-fixture.sh` reports the code behind it).
- On the throwaway copy, all 14753 formatter tests and the 1046 analyzer tests of RH3209, RH3210, RH5114, RH5405 to RH5407, and RH7201 to RH7207 pass: no existing test pins one of the four outputs. The tests that change because of FMT-UNSUP-026 are those 02 lists.
- `scripts/test.sh --project architecture`: 367 passed, 1 failed, as expected before the tests exist: `FMT-UNSUP-026: no test covers it`.

## Output questions

_None._

## Internal choices

- **The line break is written by the phase that puts the code there**, not by a later one. Alternative: the line-break phase; the RH7201–RH7207 fixes run the using phase alone, so they would keep writing the shape.
- **The tuple requirement's clause on a line break inside the text of a comment stays** (FMT-BREAK-100, and FMT-BREAK-099, which it points to). The skeptic calls dropping it a cleanup. It names what keeps a tuple or a `for` header on several lines, which is still true, and no output depends on it.
- **FMT-USING-005 has a new title**, because the old one claimed more than the requirement now states. Its ID stays.
- The internal choices of 02 stay as they are.

## Follow-up candidates

_None_ beyond the sighting in 02.
