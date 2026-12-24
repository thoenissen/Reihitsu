Role: spec author
Commit: the commit that adds this file, on top of 625cb97
Verdict: spec written

Repair round 2, decision 26. My prompt carried no intended fix, suspected cause, or hoped-for verdict beyond the lead's decision itself.

Decision 26 contradicts no requirement and no recorded maintainer answer, and it decides the output of every case I tried. Two answers come near it and stay as they are: the removal "whatever comment or directive lies in front" (`type-semicolon-removal.md`, questions 5 and 9) is about formatting a document, and RH5404 stays withheld (`rh5404-brace-line-and-trailing-semicolon.md`, question 4).

## Changed requirements
- FMT-STRUCT-031 — A semicolon behind a declaration's closing brace is removed — changed: *Inside the formatted node* now decides the node-level result; second exception in the normative sentence; new example
- FMT-STRUCT-018 — An empty body with trivia keeps its braces — changed: such a kept semicolon keeps the braces
- FMT-INDENT-040 — A semicolon kept behind a declaration's closing brace starts its line in the brace's column — changed: holds for both kinds of kept semicolon
- RH5110-003 — The fix puts each constraint clause on its own line — changed: new bullet *The semicolon behind a body that is laid out*, two examples; "as on `main`" dropped
- RH5404-004 — clarified: what the fix does with whitespace only in front of the semicolon, and why it stays withheld
- Change doc `sdd/changes/2026-12/tabs-withhold-fixes.md` — new section 10 (the general notes are now section 11), one decision, two alternatives, *What*, affected requirements

## The code fixes that format such a declaration

| Fix | Entry point's node | Result with a comment, a directive, or disabled text in front of the declaration's own `;` |
|---|---|---|
| RH5110, body keeps its lines | the declaration | unchanged: `;` and the text stay as written |
| RH5110, body does not keep its lines | the declaration | changed: `;` and the text stay, laid out as in the table below |
| RH5404 | the declaration | unchanged: withheld (RH5404-004) |
| RH5412 to RH5416, RH5418 | the declaration, after the fix has removed `;` | unchanged: SHARED-EMPTY-005 to SHARED-EMPTY-012; the formatter never sees that `;` |
| RH7101 | a field, with its type as context | unchanged: only the field is written back |

No other caller of a node-level entry point passes a type declaration (call sites searched). A type nested in the formatted declaration has a token of the node behind its `;`, so it goes as today and the text stays.

## Examples for the tests
RH5110-003 (the two new examples), FMT-STRUCT-031 (the `FormatNodeInDocumentAsync` example with targets `A` to `F`), FMT-STRUCT-018 (`D` there, `Q` in RH5110-003), FMT-INDENT-040 (`B` and `C` there, `L` to `P` in RH5110-003), section 10 of the change doc.

### Expected layout of the kept semicolon
The declaration stands in column 4 and its body is laid out. `⏎` is a line break. The result is the same whatever column the text or the `;` was written in, unless the row says otherwise.

| Written behind `}` | Result behind `    }` |
|---|---|
| ` /* c */;`, ` /* c */ /* d */;`, ` /** d */;` | the same |
| ` /* a⏎  b */;` | the same; the comment's later line keeps its column |
| ` /* c */; // e` | the same |
| ` // c⏎;`, ` /* c */⏎;` | ` // c⏎    ;`, ` /* c */⏎    ;` |
| ` // c⏎; // e` | ` // c⏎    ; // e` |
| `⏎// c⏎;`, `⏎/// d⏎;` (also with the comment in column 0) | `⏎⏎    // c⏎    ;`, `⏎⏎    /// d⏎    ;` |
| `⏎⏎// c⏎;` | `⏎⏎    // c⏎    ;` |
| ` // c⏎// d⏎;` | ` // c⏎⏎    // d⏎    ;` |
| `⏎/* c */ ;` | `⏎    /* c */ ;`, no blank line |
| ` // c⏎/* d */ ;` | ` // c⏎    /* d */ ;`, no blank line |
| `⏎// c⏎⏎;` | `⏎⏎    // c⏎⏎    ;`; the blank line in front of `;` stays |
| ` // c⏎⏎⏎;` | ` // c⏎⏎    ;` |
| `⏎#pragma warning disable CS0169⏎; // e` | `⏎#pragma warning disable CS0169⏎    ; // e` |
| `⏎#if X⏎#endif⏎;` | `⏎#if X⏎#endif⏎    ;` |
| `⏎#if !X⏎;⏎#endif` | `⏎#if !X⏎    ;⏎#endif` |
| `⏎#if X⏎    class G { }⏎#endif⏎;` | `⏎#if X⏎    class G { }⏎#endif⏎    ;` |
| ` /* c */; class Z`, ` // c⏎; class Z` | `;` stays behind or below the comment, `class Z` on a line of its own in column 4 (SHARED-FIX-007) |
| `;`, `⏎;` | nothing; `;` goes |
| `; // e`, `⏎; // e` | ` // e` |

An empty body gives the same rows behind `    {⏎    }`; the last two rows give `class K<T>⏎        where T : class;`, with ` // e` behind it.

### The tests of `20-test-implementer.md`
- Every expected value whose gap holds text gains the `;`; the empty type of `TextInFrontOfTheSemicolonStaysWhenAnEmptyBodyIsLaidOut` keeps its braces. `CommentBehindTheSemicolonStaysWhenTheBodyIsLaidOut`, the disabled-text test, and the test of a body that keeps its lines stand.
- `TextOnTheLineOfTheSemicolonStaysBelowTextThatEndsItsLineWhenTheBodyIsLaidOut` can be exact: the text stays behind `;` on its line, so neither its column nor a blank line is open any more.
- The two `record struct` rows of `CommentInFrontOfTheSemicolonStaysForEveryKindOfTypeWhenTheBodyIsLaidOut` fail for another reason than the lost comment: RH5110 does not report a record struct ("expected 1, actual 0"; `scripts/apply-fix.sh RH5110`: `no-diagnostic`; RH5110-001 does not name it). They cannot turn green and have to go. A union is reported and gives the same result as the other kinds.

## Examples checked
The change is not built. I checked the examples on a copy of the repository outside the branch in which one added condition keeps the declaration's own `;`; the copy is evidence for the outputs, not a proposal for the code.
- RH5110-003, both new examples: `scripts/apply-fix.sh RH5110` on the copy gives the shown output exactly, `fixed` under LF and CRLF; inputs and outputs compile (`scripts/compile-fixture.sh`).
- FMT-STRUCT-031, new example: a test on the copy formats the six targets one after another and gives the shown output, and a second time without a change; both blocks compile.
- "Formatting the document would also …": `scripts/format.sh` on this branch removes each of these semicolons, keeps the text, and converts the empty type.
- Change doc, section 10: *before* with `scripts/apply-fix.sh RH5110` on `origin/main` (2ad336e): the tab input `no-fix-offered`, the wrapped input `invalid-result` with the output shown; *after* on the copy, `fixed`.
- The layout table: 30 gaps, each with a body and an empty body, LF and CRLF, all 120 runs `fixed` on the copy. Ten of the gaps also in a document whose types hold an `#if`, through `scripts/format.sh` on this branch: a `;` that stays today gets the same layout.
- On the copy, all 13471 formatter tests pass (the spec example included), and of 1929 analyzer tests around these rules only the 85 red ones of `20-test-implementer.md` fail.
- `scripts/test.sh --project architecture`: passed.

## Output questions
_None._

## Internal choices
- The column and the blank line of an own-line comment in front of the kept `;` follow the formatter (FMT-INDENT-040, FMT-BLANK-011), as in front of a `;` that stays today. The alternative, leaving the comment line as written, would need a kept gap the formatter does not have.
- FMT-STRUCT-031 states the rule for every node-level entry point and names the RH5110 fix as the only one that reaches it, instead of making it a rule of RH5110.
- The change doc lists the change as decided by the lead for a rare shape, as earlier change docs do; it asks nothing.
- No rule page changes: the case is an exception in a rare shape.

## Follow-up candidates
_None._ The deferred entry `rh5404-rh5110-trivia-between-type-brace-and-semicolon.md` needs, with the run's note, this RH5110 output for a body that is laid out.
