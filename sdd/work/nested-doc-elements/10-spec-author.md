Role: spec author
Commit: a8e3a67
Verdict: change doc written

Repair round 1, finding 1 of `09-spec-checker.md`. The prompt carried no intended fix, suspected cause, or hoped-for verdict.

- `sdd/changes/2026-12/nested-documentation-elements.md`, *Decisions*, *Every nested element the formatter lays out is checked*: names the case of decision 5 next to answer 2A, stated by its cause (a character reference to white space is text the author wrote), with its C# example before and after the fix.
- It follows the answered pattern. The two reasons of answer 2A, "exactly what the formatter lays out" and "the same elements as RH8307 does at the top level", give one output, reported, and both were run (below). Answer 4A does not reach the case.

## Changed requirements

_None._

## Examples for the tests

_None._ Decision 5 asks for no test.

## Examples checked

- Change doc, new example, with `&#32;`, and the same with `&#160;` and `&#xA;`, LF and CRLF: `scripts/compile-fixture.sh` — input and output compile, 0 errors; `scripts/apply-fix.sh --diagnostics-only RH8310` — one diagnostic on the `<para>` element each; `scripts/apply-fix.sh RH8310` — fixed to one line as shown; the output is `no-diagnostic`.
- The formatter's layout: `scripts/format.sh` gives the same output; a second run formats 0 files.
- The top-level shape, `<remarks>&#32;` with the end tag on the next line: `scripts/apply-fix.sh RH8307` — reported and fixed to one line, all three references, LF and CRLF.
- `scripts/test.sh --project architecture`: 368 passed, 0 failed.

## Output questions

_None._

## Internal choices

- The case is recorded in the change doc only. The alternative, a clause in RH8310-002 that "only white space" does not include a character reference, was not taken: RH8307-002 has the same wording, so both would need it, and a new clause would need a test, which decision 5 leaves out.

## Follow-up candidates

_None._
