Role: spec author
Commit: aa438b6
Verdict: change doc written

This is the follow-up after the maintainer answered "as recommended": option A for output question 1 and option A for output question 2 (`00-lead.md`, *Maintainer answers*). My prompt named the answers and the change to make, and carried no intended fix or suspected cause beyond them.

The changed files are `sdd/changes/2026-12/rh5113-fix-guards.md` and `sdd/specs/analyzer/RH5113.md`. The ledger, the rule page, the `Uses` row, and the code owners are unchanged.

## Changed requirements

- RH5113-005: unchanged. It already states answer 1A.
- RH5113-006 — The fix is offered in a file with a syntax error outside the declaration — clarified. It already stated answer 2A. Answer 2A says the four boundary inputs shown stay without a fix, but the spec showed only three of them (`"abc`, `) ;`, `=`). I added the fourth as a negative example: `int _a = M(1` / `] ;`, where the `]` is trivia of the missing `)`. The normative text is unchanged.
- Change doc:
  - `Status: Accepted`.
  - *Decisions*: the "pending" line is replaced by two decisions recording answers 1A and 2A.
  - *Alternatives considered*: the B options of both questions are now listed as rejected by the maintainer. The question 1 B option is new to the list.

## Examples for the tests

- RH5113-005: three examples (unchanged).
- RH5113-006: six examples. Two are offered: an error elsewhere, and a conflict marker above the declaration. Four are withheld: `"abc`, `M(1` / `] ;`, `) ;`, and `=`.
- Everything else in 03-spec-author.md, *Examples for the tests*, still applies, including LF/CRLF and the Fix All case.

## Examples checked

- RH5113-006, new `M(1` / `] ;` example. `scripts/compile-fixture.sh /tmp/rh5113-04/cf` shows it parses only, with CS0103 and CS1026, the same as in 03. Its report and withholding were measured in 03-spec-author.md (row m1: reported, CS1026 inside the declaration span, guard withholds). I did not re-run that measurement, because the example is unchanged from it.
- I did not re-run any other example: none changed.
- I did not run `scripts/test.sh --project architecture`, because no requirement-ID reference, `Uses` row, or code owner changed.

## Output questions

_None._

## Internal choices

- I added the fourth withheld boundary input to RH5113-006 so the spec shows every input the maintainer's answer named. The alternative was to leave it only in the change doc.

## Follow-up candidates

_None._
